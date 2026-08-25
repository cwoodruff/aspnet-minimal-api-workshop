// The telemetry registration used from Lab 4 onward. In the starter this lives in
// Roastery.Api/Observability/Telemetry.cs and is called with builder.AddRoasteryTelemetry().
// In Lab 5 the same logic moves into Roastery.ServiceDefaults, where Aspire expects it.
//
// Packages:
//   dotnet add package OpenTelemetry.Extensions.Hosting
//   dotnet add package OpenTelemetry.Exporter.OpenTelemetryProtocol
//   dotnet add package OpenTelemetry.Instrumentation.AspNetCore
//   dotnet add package OpenTelemetry.Instrumentation.Http
//   dotnet add package OpenTelemetry.Instrumentation.Runtime

builder.Logging.AddOpenTelemetry(logging =>
{
    logging.IncludeFormattedMessage = true;
    logging.IncludeScopes = true;
});

builder.Services.AddOpenTelemetry()
    .ConfigureResource(r => r.AddService("roastery-api"))
    .WithMetrics(metrics => metrics
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddRuntimeInstrumentation())
    .WithTracing(tracing => tracing
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation());

// Export only when an OTLP endpoint is configured. The Aspire dashboard (Module 5)
// sets OTEL_EXPORTER_OTLP_ENDPOINT automatically.
if (!string.IsNullOrWhiteSpace(builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"]))
    builder.Services.AddOpenTelemetry().UseOtlpExporter();
