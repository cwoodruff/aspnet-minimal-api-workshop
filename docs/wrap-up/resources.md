---
order: 1
icon: link-external
label: Resources & Next Steps
---
# Resources and Next Steps

**4:55 – 5:00 PM**

## The workshop code

All five checkpoints are tags in the [ASP.NET Minimal API Workshop](https://github.com/cwoodruff/aspnet-minimal-api-workshop) repo (`start`, `checkpoint-1` … `checkpoint-5`). Stretch goals are left for you to build; open an issue on the repo if you get stuck on one.

## Official documentation used today

| Topic | Link |
|---|---|
| Minimal APIs overview | [learn.microsoft.com/aspnet/core/fundamentals/minimal-apis](https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis) |
| Route groups, binding, `TypedResults` | [Minimal API route handlers](https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis/route-handlers) |
| Endpoint filters | [Filters in Minimal API apps](https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis/min-api-filters) |
| OpenAPI in ASP.NET Core | [Generate OpenAPI documents](https://learn.microsoft.com/aspnet/core/fundamentals/openapi/aspnetcore-openapi) |
| Validation in Minimal APIs | [Parameter validation](https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis#validation-support-in-minimal-apis) |
| `ProblemDetails` | [Handle errors in ASP.NET Core](https://learn.microsoft.com/aspnet/core/fundamentals/error-handling) |
| EF Core with SQLite | [SQLite provider](https://learn.microsoft.com/ef/core/providers/sqlite/) |
| Identity API endpoints | [Identity in Minimal APIs](https://learn.microsoft.com/aspnet/core/security/authentication/identity-api-authorization) |
| JWT bearer | [JWT bearer authentication](https://learn.microsoft.com/aspnet/core/security/authentication/jwt-authn) |
| Policy and resource-based authorization | [Authorization](https://learn.microsoft.com/aspnet/core/security/authorization/introduction) |
| Rate limiting | [Rate limiting middleware](https://learn.microsoft.com/aspnet/core/performance/rate-limit) |
| Output caching | [Output caching middleware](https://learn.microsoft.com/aspnet/core/performance/caching/output) |
| `HybridCache` | [HybridCache library](https://learn.microsoft.com/aspnet/core/performance/caching/hybrid) |
| Resilient `HttpClient` | [Build resilient HTTP apps](https://learn.microsoft.com/dotnet/core/resilience/http-resilience) |
| Background services | [Background tasks with hosted services](https://learn.microsoft.com/aspnet/core/fundamentals/host/hosted-services) |
| Integration tests | [Integration tests in ASP.NET Core](https://learn.microsoft.com/aspnet/core/test/integration-tests) |
| .NET Aspire | [aspire.dev](https://aspire.dev) |
| Container images from the SDK | [Containerize a .NET app with `dotnet publish`](https://learn.microsoft.com/dotnet/core/docker/publish-as-container) |
| API versioning | [Asp.Versioning on GitHub](https://github.com/dotnet/aspnet-api-versioning) |
| OWASP API Security Top 10 | [owasp.org/API-Security](https://owasp.org/API-Security/) |

## Release notes

| Release | Link |
|---|---|
| .NET 11 | [What's new in .NET 11](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-11/overview) |
| ASP.NET Core in .NET 11 | [What's new in ASP.NET Core in .NET 11](https://learn.microsoft.com/aspnet/core/release-notes/aspnetcore-11) |
| EF Core 11 | [What's new in EF Core 11](https://learn.microsoft.com/ef/core/what-is-new/ef-core-11.0/whatsnew) |
| Aspire 17 | [What's new in Aspire 17](https://aspire.dev/whats-new/aspire-17/) |

## Where to go from here

**Real-time.** Roastery's order status is a natural fit for Server-Sent Events (the Lab 4 stretch goal) or SignalR when you need two-way communication. Both sit beside Minimal APIs in the same host.

**gRPC.** For service-to-service calls inside your own system, gRPC gives you a typed contract and better throughput than JSON. The payment client is a good candidate to convert.

**Aspire integrations.** Postgres, Redis, RabbitMQ, Azure Storage, and dozens more are one `builder.Add…` call in the AppHost. The Module 5 stretch goals are the first steps.

**Security, continued.** Read the OWASP API Top 10 in full and audit one of your own APIs against the table in [Module 3](../module-3-security/concepts.md). Then look at the [ASP.NET Core security guidance](https://learn.microsoft.com/aspnet/core/security/) for data protection, secret management, and OpenID Connect.

**Performance, measured.** Before optimizing anything else, add [`dotnet-counters`](https://learn.microsoft.com/dotnet/core/diagnostics/dotnet-counters) and a load-testing tool to your workflow and let the numbers choose your next target.

## Stay in touch

- Email: [cwoodruff@live.com](mailto:cwoodruff@live.com)
- Bluesky: [@woodruff.dev](https://bsky.app/profile/woodruff.dev)
- Mastodon: [@cwoodruff@mastodon.social](https://mastodon.social/@cwoodruff)
- Issues and questions about the workshop material: [GitHub Issues](https://github.com/cwoodruff/aspnet-minimal-api-workshop/issues)

Thank you for spending the day building Roastery.
