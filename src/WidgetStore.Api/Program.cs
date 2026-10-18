using WidgetStore.Application.Products.Commands;
using WidgetStore.Infrastructure;
using WidgetStore.Infrastructure.CosmosDb;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddMediatR(configuration =>
{
    configuration.RegisterServicesFromAssembly(
        typeof(CreateProductCommand).Assembly);
});

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

using (var scope = app.Services.CreateScope())
{
    var initializer =
        scope.ServiceProvider.GetRequiredService<CosmosDbInitializer>();

    await initializer.InitializeAsync();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
