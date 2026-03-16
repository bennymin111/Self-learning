const api = require('@opentelemetry/api');
const { NodeSDK } = require('@opentelemetry/sdk-node');
const { getNodeAutoInstrumentations } = require('@opentelemetry/auto-instrumentations-node');
const { ZipkinExporter } = require('@opentelemetry/exporter-zipkin');
const { B3Propagator, B3InjectEncoding } = require('@opentelemetry/propagator-b3');
const { CompositePropagator } = require('@opentelemetry/core');

// Use B3 for trace context propagation
api.propagation.setGlobalPropagator(
    new CompositePropagator({
        propagators: [
            new B3Propagator(),
            new B3Propagator({ injectEncoding: B3InjectEncoding.MULTI_HEADER }),
        ],
    })
);

// Set up the Zipkin exporter
const zipkinExporter = new ZipkinExporter({
    url: 'http://localhost:9411/api/v2/spans',
    serviceName: 'my-opentelemetry-node',
});

// Initialize the SDK
const sdk = new NodeSDK({
    traceExporter: zipkinExporter,
    instrumentations: [getNodeAutoInstrumentations()],
});

// Start the SDK
sdk.start();