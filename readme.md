# Building Secure and Scalable Minimal APIs with ASP.NET 10

A full-day, hands-on workshop. Over five modules you build **Roastery**, a complete
ordering API for a small coffee roaster, from an empty project to a container running
under .NET Aspire. Security, testing, caching, and observability are woven into the
build rather than bolted on at the end.

- **Workshop site:** https://cwoodruff.github.io/aspnet-minimal-api-workshop/
- **Format:** 9:00 AM – 5:00 PM, five modules, each a short talk followed by a lab
- **Stack:** .NET 10, ASP.NET Core Minimal APIs, EF Core + SQLite, .NET Aspire

---

## What you build

Roastery has three sides: a public **menu**, customer **orders**, and a staff-only
**fulfillment** flow. Each module adds something real to the same API.

| Module | Theme | You add |
|---|---|---|
| 1 | Fundamentals & the endpoint pipeline | Route groups, binding, `TypedResults`, endpoint filters, OpenAPI |
| 2 | Data, validation & the shape of a good API | EF Core + SQLite, DTOs, validation, `ProblemDetails`, paging |
| 3 | Identity, tokens & authorization | Identity, JWT, policy- and resource-based authz, rate limiting, CORS, headers |
| 4 | Performance, resilience & testing | Output + hybrid caching, background work, resilient `HttpClient`, health checks, OpenTelemetry, integration tests |
| 5 | Aspire, containers & shipping | AppHost + ServiceDefaults, container image, API versioning |

## Repository layout

```
docs/                    Retype documentation site (the workshop content)
src/
  00-start/              Frozen starting point; run it for the environment check
  Roastery.Api/          The project you build all day
  Roastery.Payments/     A fake payment provider that fails ~30% on purpose (Module 4)
  Roastery.Tests/        Integration tests (Module 4)
  Roastery.AppHost/      .NET Aspire orchestration (Module 5)
  Roastery.ServiceDefaults/
  Roastery.slnx          Solution
http/                    module-1.http … module-5.http request files
snippets/                Paste-in code referenced by the labs
```

## Checkpoints

Every lab ends at a git tag, so you can jump to the end of any lab or recover if you
fall behind:

```bash
git checkout start          # the empty starter
git checkout checkpoint-1   # end of Lab 1
git checkout checkpoint-2   # …and so on
git checkout checkpoint-5   # the finished API
```

To return to the main line after exploring a tag: `git switch -`.

## Prerequisites

| Tool | Notes |
|---|---|
| [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) | `dotnet --list-sdks` should show `10.0.x` |
| An editor | Visual Studio 2026, VS Code + C# Dev Kit, or JetBrains Rider |
| Git | To clone and move between checkpoints |
| [Docker](https://www.docker.com/products/docker-desktop/) or Podman *(recommended)* | Module 5 builds and runs a container |
| EF Core tools | `dotnet tool install --global dotnet-ef` (Module 2) |

SQLite needs no separate install; the EF Core provider bundles it. Full setup steps are
on the [Setting Up Your Machine](https://cwoodruff.github.io/aspnet-minimal-api-workshop/setup/) page.

## Quick start

```bash
git clone https://github.com/cwoodruff/aspnet-minimal-api-workshop.git
cd aspnet-minimal-api-workshop

# Environment check: run the starter and confirm the health endpoint
cd src/00-start
dotnet run --launch-profile https
# then open https://localhost:7181/health  →  "Healthy"
```

To follow along from the beginning, create your own branch from the starter with
`git switch -c my-roastery start`, then work through the labs on the workshop site in
`src/Roastery.Api`. To run the finished API:

```bash
git checkout checkpoint-5
dotnet run --project src/Roastery.Api --launch-profile https        # https://localhost:7181
dotnet run --project src/Roastery.Payments --launch-profile https   # https://localhost:7281 (for the order flow)
```

The API applies migrations and seeds data automatically in Development. Browse the API
document at `https://localhost:7181/scalar/v1`.

## Seed accounts

From Module 3 onward the API uses these development-only accounts:

| Email | Password | Role |
|---|---|---|
| `barista@roastery.dev` | `Barista1!` | Staff |
| `sam@example.com` | `Customer1!` | Customer |
| `jordan@example.com` | `Customer1!` | Customer |

## Configuration

| Setting | Where | Notes |
|---|---|---|
| `ConnectionStrings:Roastery` | `appsettings.Development.json` | SQLite file; created on first run |
| `Jwt:SigningKey` | user secrets (dev), env var (prod) | HS256 key, at least 32 bytes; a dev value ships in `appsettings.Development.json` so the checkpoints run out of the box |
| `Payments:BaseUrl` | `appsettings.json` / env | Address of the payment provider. When set it wins; remove it to let Aspire service discovery resolve `https+http://payments` |

## Tests

```bash
dotnet test src/Roastery.Tests
```

The tests boot the real API in memory with `WebApplicationFactory`, an in-memory SQLite
database, and a test authentication scheme, so routing, validation, and the authorization
policies are all exercised.

## Running the workshop

Interested in delivering this workshop for your team or conference? Email
[cwoodruff@live.com](mailto:cwoodruff@live.com).

## Building the docs site

The site is built with [Retype](https://retype.com/):

```bash
cd docs
retype build --key "$RETYPE_KEY" --password "$RETYPE_PASSWORD" # output in docs/.retype
retype watch --key "$RETYPE_KEY" --password "$RETYPE_PASSWORD" # live preview
```

GitHub Actions publishes it to GitHub Pages on every push to `main`
(`.github/workflows/retype-action.yml`).

The workshop pages use `visibility: protected`. The workflow uses Retype's public
[GitHub Pages community key](https://retype.com/community/), which unlocks Pro
features for `*.github.io` sites and requires the Powered by Retype branding.
A license key registered for a different host will fail to build this site.

Before publishing, configure `RETYPE_PASSWORD` in repository **Settings → Secrets
and variables → Actions** with the password attendees use to unlock protected pages.
The workflow checks that this secret is set and passes it to the build action.
No `RETYPE_KEY` secret is needed.

For local builds and previews, set `RETYPE_KEY` to the public community key and
`RETYPE_PASSWORD` to the workshop password. Pass them without saving the password
in `docs/retype.yml` or committing it to the repository:

```bash
retype build --key "$RETYPE_KEY" --password "$RETYPE_PASSWORD"   # run from docs
```

## License

MIT. See [LICENSE](LICENSE).
