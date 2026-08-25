---
order: 60
icon: desktop-download
label: Setting Up Your Machine
---
# Setting Up Your Machine

This page walks through each install in more detail than the [Prerequisites](prerequisites.md) checklist.

## .NET 10 SDK

1. Download the .NET 10 SDK installer for your operating system from [dotnet.microsoft.com](https://dotnet.microsoft.com/download/dotnet/10.0). Choose the **SDK**, not the runtime.
2. Run the installer.
3. Open a new terminal (PowerShell, Command Prompt, or a shell) and confirm:

   ```bash
   dotnet --list-sdks
   ```

   ```output
   10.0.100 [C:\Program Files\dotnet\sdk]
   ```

4. Trust the HTTPS development certificate so the API runs over `https://localhost` without warnings:

   ```bash
   dotnet dev-certs https --trust
   ```

## EF Core tools

Module 2 uses the EF Core command-line tools to create migrations. Install them once as a global tool:

```bash
dotnet tool install --global dotnet-ef
dotnet ef --version
```

## Editor

Any of these work well for the workshop. Choose the one you already know.

+++ Visual Studio 2026
Install the **ASP.NET and web development** workload. `.http` files open in the built-in HTTP editor with a **Send Request** link above each request.
+++ VS Code
Install the **C# Dev Kit** extension. For `.http` files, install **REST Client** (by Huachao Mao). Optionally add **SQLite Viewer** to inspect the database.
+++ Rider
Rider includes C# support and an HTTP client for `.http` files out of the box.
+++

## Git and the workshop repo

```bash
git clone https://github.com/cwoodruff/aspnet-minimal-api-workshop.git
cd aspnet-minimal-api-workshop
git tag
```

You should see `checkpoint-1` through `checkpoint-5`. During the day, if you fall behind, `git checkout checkpoint-N` puts you at the end of lab N.

## Docker Desktop or Podman (recommended)

Module 5 builds an OCI image with `dotnet publish` and runs it locally. Install [Docker Desktop](https://www.docker.com/products/docker-desktop/) or [Podman](https://podman.io/) and confirm the daemon is running:

```bash
docker run --rm hello-world
```

The .NET Aspire AppHost also uses a container runtime when you swap in a Postgres resource during the Module 5 stretch goal.

## .NET Aspire

Aspire templates and the dashboard ship as NuGet packages, so there is nothing extra to install. Module 5 adds the `Aspire.AppHost.Sdk` project and its packages restore on first build. If you want to pre-cache them, run the following in the `src/05-checkpoint` folder before the workshop:

```bash
dotnet restore
```

## A lifeboat

If corporate policy blocks downloads on your laptop, ask the instructor at the start of the day. A shared drive with the SDK installers and a zipped copy of the repo is available in the room.
