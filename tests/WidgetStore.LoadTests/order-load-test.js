import http from "k6/http";
import { check } from "k6";
import { Rate } from "k6/metrics";

const acceptedRate = new Rate("orders_accepted");

const baseUrl = __ENV.BASE_URL || "http://localhost:5008";
const customerId = __ENV.CUSTOMER_ID;
const productId = __ENV.PRODUCT_ID;
const categoryId = __ENV.CATEGORY_ID || "widgets";

if (!customerId) {
    throw new Error("CUSTOMER_ID is required.");
}

if (!productId) {
    throw new Error("PRODUCT_ID is required.");
}

export const options = {
    discardResponseBodies: true,

    scenarios: {
        warmup: {
            executor: "constant-arrival-rate",
            rate: 5,
            timeUnit: "1s",
            duration: "10s",
            preAllocatedVUs: 5,
            maxVUs: 20
        },

        normal_load: {
            executor: "constant-arrival-rate",
            startTime: "10s",
            rate: 15,
            timeUnit: "1s",
            duration: "20s",
            preAllocatedVUs: 10,
            maxVUs: 40
        },

        peak_load: {
            executor: "constant-arrival-rate",
            startTime: "30s",
            rate: 40,
            timeUnit: "1s",
            duration: "20s",
            preAllocatedVUs: 20,
            maxVUs: 80
        }
    },

    thresholds: {
        http_req_failed: ["rate<0.01"],
        http_req_duration: ["p(95)<1000"],
        orders_accepted: ["rate>0.99"]
    }
};

const payload = JSON.stringify({
    items: [
        {
            productId: productId,
            categoryId: categoryId,
            quantity: 1
        }
    ]
});

const parameters = {
    headers: {
        "Content-Type": "application/json"
    }
};

export default function () {
    const response = http.post(
        `${baseUrl}/api/customers/${customerId}/orders`,
        payload,
        parameters
    );

    const accepted = check(response, {
        "order accepted with HTTP 202": (result) =>
            result.status === 202
    });

    acceptedRate.add(accepted);
}
