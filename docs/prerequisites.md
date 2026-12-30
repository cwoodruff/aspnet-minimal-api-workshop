---
order: 70
icon: checklist
---
# Prerequisites

Please have everything on this page installed and verified **before** the workshop. Conference Wi-Fi is not a place to download an SDK.

## Required

| Tool | Notes | Download |
|---|---|---|
| .NET 10 SDK | Verify with `dotnet --list-sdks` | [dotnet.microsoft.com](https://dotnet.microsoft.com/download/dotnet/10.0) |
| An editor | Visual Studio 2026, VS Code with the C# Dev Kit, or JetBrains Rider | [VS](https://visualstudio.microsoft.com/) · [VS Code](https://code.visualstudio.com/) · [Rider](https://www.jetbrains.com/rider/) |
| Git | Any recent version | [git-scm.com](https://git-scm.com/downloads) |
| The workshop repo | `git clone https://github.com/cwoodruff/aspnet-minimal-api-workshop.git` | [GitHub](https://github.com/cwoodruff/aspnet-minimal-api-workshop) |

SQLite itself needs no separate install: the EF Core provider bundles the native library.

## Recommended

| Tool | Why | Download |
|---|---|---|
| Docker Desktop or Podman | Module 5 builds and runs a container image. Without it you can still follow the Aspire portion. | [Docker](https://www.docker.com/products/docker-desktop/) · [Podman](https://podman.io/) |
| Aspire CLI | Module 5 needs it to build and run the AppHost and its dashboard. Nothing else in the workshop depends on it. | [Setup steps](setup.md) |
| A SQLite browser | Handy for peeking at the database during Module 2. SQLiteStudio or the VS Code *SQLite Viewer* extension both work. | [SQLiteStudio](https://sqlitestudio.pl/) |

## HTTP client

Every lab ships with a `.http` file that contains the requests you need, with variables for the base URL and the tokens from Module 3, so nobody types a JWT by hand. Visual Studio, VS Code (with the REST Client extension), and Rider all run `.http` files natively. If you prefer Postman or another client, import the requests from the `.http` files by hand; there is no separate collection.

## Pre-work (about 15 minutes)

1. Install the .NET 10 SDK and confirm it:

   ```bash
   dotnet --list-sdks
   ```

   You should see a line beginning with `10.0.`.

2. Clone the repo and run the starter:

   ```bash
   git clone https://github.com/cwoodruff/aspnet-minimal-api-workshop.git
   cd aspnet-minimal-api-workshop/src/00-start
   dotnet run --launch-profile https
   ```

3. Open `https://localhost:7181/health` in a browser. You should see `Healthy`.

!!! note Why `--launch-profile https`?
The first profile in `launchSettings.json` is `http`, which listens only on `http://localhost:5181`. Every page and `.http` file in the workshop uses `https://localhost:7181`, so always start the API with `--launch-profile https` (your IDE's **https** run profile does the same thing).
!!!

!!! success
If `/health` returns `Healthy`, your machine is ready. That one check exercises the SDK, the HTTPS development certificate, and the project restore, which covers nearly every environment problem we see on the day.
!!!

!!! warning Trouble with HTTPS?
If the browser complains about the certificate, run `dotnet dev-certs https --trust` once and restart the app. On Linux, follow the [dev-certs guidance](https://learn.microsoft.com/aspnet/core/security/enforcing-ssl) for your distribution.
!!!

Detailed installation steps for the SDK and the supporting tools are on the [Setting Up Your Machine](setup.md) page.
