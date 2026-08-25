// Paste into Program.cs during Lab 4, Step 5. In Lab 5 this moves into
// Roastery.ServiceDefaults, which is where Aspire expects it.
//
// Packages:
//   dotnet add package OpenTelemetry.Extensions.Hosting
//   dotnet add package OpenTelemetry.Exporter.OpenTelemetryProtocol
//   dotnet add package OpenTelemetry.Instrumentation.AspNetCore
//   dotnet add package OpenTelemetry.Instrumentation.Http
//   dotnet add package OpenTelemetry.Instrumentation.EntityFrameworkCore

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
        .AddHttpClientInstrumentation()
        .AddEntityFrameworkCoreInstrumentation())
    .UseOtlpExporter();   // reads OTEL_EXPORTER_OTLP_ENDPOINT; the Aspire dashboard sets it for you
