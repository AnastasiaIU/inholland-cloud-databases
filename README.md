# Widget and Co Online Store PoC

A cloud-database proof of concept for an online store with peak order traffic. The frontend is out of scope.

## Architecture

- **ASP.NET Core Web API** with simplified CQRS and MediatR.
- **Azure Cosmos DB for NoSQL** for products, customers, orders and anonymous reviews.
- **Azure Queue Storage** for load levelling during order peaks.
- **Azure Functions** for queued order processing and scheduled order metrics.
- **Azure Blob Storage** for product images.
- **Azurite** and the **Cosmos DB Emulator** for local development and testing.

## Project resources:

- [C1 System Context](docs/C4_Context_Diagram.png)
- [C2 Container Diagram](docs/C4_Container_Diagram.png)
- [API request examples](src/WidgetStore.Api/WidgetStore.Api.http)
- [Load-test report](tests/WidgetStore.LoadTests/results/order-load-summary.json)

## Main design choices

- Separate Cosmos DB containers allow different workloads and partition strategies:
  - Products: `/categoryId`, for category browsing.
  - Customers: `/id`, for customer point reads.
  - Orders: `/customerId`, for customer order history.
  - Reviews: `/productId`, for product review queries.
- Product images are stored in Blob Storage instead of increasing Cosmos DB document size and request-unit usage.
- Order placement returns `202 Accepted` after queueing. `ProcessOrderFunction` stores the order asynchronously.
- Commands and queries have separate MediatR requests and handlers. Both use the same database because this is simplified CQRS.
- Repository, queue and blob interfaces keep application logic independent from Azure SDKs and easy to unit test.
- Order updates use Cosmos DB patch operations and ETags for optimistic concurrency.
- Product data is migrated from the existing SQL database to Cosmos DB for NoSQL to keep all operational business data in one database technology.

## Repository structure

```text
src/
├── WidgetStore.Api              HTTP controllers and request contracts
├── WidgetStore.Application      Commands, queries, handlers, models and interfaces
├── WidgetStore.Infrastructure   Cosmos DB, Queue Storage and Blob Storage adapters
└── WidgetStore.Functions        Queue-triggered and timer-triggered Azure Functions

tests/
├── WidgetStore.Tests            Unit tests with mocked infrastructure
└── WidgetStore.LoadTests        Dockerized k6 load test and result

docs/                            C1, C2 diagrams
```

## Prerequisites

- .NET 10 SDK
- Docker Desktop with Docker Compose
- Azure Functions Core Tools 4 (`func --version`)

## Local configuration

`src/WidgetStore.Functions/local.settings.json` is intentionally excluded from Git. Create it with:

```json
{
  "IsEncrypted": false,
  "Values": {
    "AzureWebJobsStorage": "UseDevelopmentStorage=true",
    "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated",
    "OrdersQueueName": "orders",
    "OrderMetricsSchedule": "0 0 2 * * *",
    "CosmosDb:Endpoint": "http://localhost:8081",
    "CosmosDb:Key": "C2y6yDjf5/R+ob0N8A7Cgv30VRDJIWEHLM+4QDU5DE2nQ9nDuVTqobD4b8mGGyPMbIZnqyMsEcaGQy67XIw/Jw==",
    "CosmosDb:DatabaseName": "WidgetStore",
    "CosmosDb:ProductsContainerName": "Products",
    "CosmosDb:OrdersContainerName": "Orders",
    "CosmosDb:CustomersContainerName": "Customers",
    "CosmosDb:ReviewsContainerName": "Reviews",
    "QueueStorage:ConnectionString": "UseDevelopmentStorage=true",
    "QueueStorage:OrdersQueueName": "orders",
    "BlobStorage:ConnectionString": "UseDevelopmentStorage=true",
    "BlobStorage:ProductImagesContainerName": "product-images"
  }
}
```

### Configuration notes

- `CosmosDb:Key` is the public, well-known development key used by the local Cosmos DB Emulator. It is not an Azure production credential and is safe to include in this repository.
- `OrderMetricsSchedule` uses the six-part Azure Functions NCRONTAB format. The configured value `0 0 2 * * *` runs the metrics function daily at 02:00 UTC, preventing it from interfering with the load test. For local testing, change it to `*/30 * * * * *` to run every 30 seconds, then restart the Functions host.

The API uses the equivalent settings from `src/WidgetStore.Api/appsettings.Development.json`.

## Run locally

From the repository root:

```powershell
docker compose up -d cosmos azurite
```

Start the API:

```powershell
dotnet run --project src/WidgetStore.Api
```

Start the Functions host in a second terminal:

```powershell
cd src/WidgetStore.Functions; func start
```

Local services:

- API: `http://localhost:5008`
- Cosmos DB Data Explorer: `http://localhost:1234`
- Azurite Blob endpoint: `http://localhost:10000`
- Azurite Queue endpoint: `http://localhost:10001`

## Tests

Run unit tests without the emulators:

```powershell
dotnet test
```

## Load test

The load test requires an existing customer and product.

### Create test data

Start the emulators, API, and Functions host before creating the test data.

Create a customer:

```powershell
$customerBody = @{ name = "Load Test Customer"; email = "loadtest@example.com"; address = @{ street = "Test Street 1"; city = "Haarlem"; postalCode = "2000 AA"; country = "NL" } } | ConvertTo-Json -Depth 5
$customer = Invoke-RestMethod -Method Post -Uri "http://localhost:5008/api/customers" -ContentType "application/json" -Body $customerBody
$customer.id
```

Create a product:

```powershell
$productBody = @{ categoryId = "widgets"; name = "Load Test Widget"; description = "Product used for the local load test"; price = 19.95; imageBlobName = $null; isAvailable = $true } | ConvertTo-Json
$product = Invoke-RestMethod -Method Post -Uri "http://localhost:5008/api/products" -ContentType "application/json" -Body $productBody
$product.id
```

Copy the example environment file:

```powershell
Copy-Item .env.example .env
```

Add the returned IDs to `.env`:

```text
CUSTOMER_ID=customer-replace-with-returned-id
PRODUCT_ID=product-replace-with-returned-id
CATEGORY_ID=widgets
```

Keep the API, Functions host, Cosmos DB Emulator, and Azurite running. Run the Dockerized load test from the repository root:

```powershell
docker compose --profile load-test run --rm k6
```

The supplied test reaches 40 order requests per second. The recorded run accepted all 1,151 orders with no HTTP failures. The average response time was 19.79 ms, and 95% of requests completed within 30.71 ms. This is a local architecture test, not a production Azure benchmark. See the [load-test report](tests/WidgetStore.LoadTests/results/order-load-summary.json).

## Stop and clean up

Stop containers while keeping emulator data:

```powershell
docker compose stop
```

Delete containers and emulator data:

```powershell
docker compose down -v
```
