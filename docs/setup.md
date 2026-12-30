---
order: 60
icon: desktop-download
label: Setting Up Your Machine
---
# Setting Up Your Machine

This page walks through each install in more detail than the [Prerequisites](prerequisites.md) checklist.

## .NET 11 SDK

1. Download the .NET 11 SDK installer for your operating system from [dotnet.microsoft.com](https://dotnet.microsoft.com/download/dotnet/11.0). Choose the **SDK**, not the runtime.
2. Run the installer.
3. Open a new terminal (PowerShell, Command Prompt, or a shell) and confirm:

   ```bash
   dotnet --list-sdks
   ```

   ```output
   11.0.101 [C:\Program Files\dotnet\sdk]
   ```

   Any `11.0.x` version works. The `global.json` file in the repo rejects other versions, so if no .NET 11 SDK is installed, commands such as `dotnet build` and `dotnet run` stop with this message when you run them in the repo:

   ```output
   This workshop needs a .NET 11.0 SDK (11.0.100 or later; .NET 10 and .NET 12 will not work). Install it from https://dotnet.microsoft.com/download/dotnet/11.0, open a new terminal, and check that 'dotnet --list-sdks' shows 11.0.x.
   ```

4. Trust the HTTPS development certificate so the API runs over `https://localhost` without warnings:

   ```bash
   dotnet dev-certs https --trust
   ```

## EF Core tools

Module 2 uses the EF Core command-line tools to create migrations. Install them once as a global tool:

```bash
dotnet tool install --global dotnet-ef --version "11.0.*"
dotnet ef --version
```

You should see a version beginning with `11.0.`. If you already have an older version, the same command updates it.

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

You should see `start` and `checkpoint-1` through `checkpoint-5`. These tags are the backbone of the day:

- `start` is the empty starter, identical to the `src/00-start` project. Begin here.
- `checkpoint-N` is the code exactly as it stands at the end of Lab N.

If you cloned the repo before the .NET 11 release, run `git fetch --tags --force` once. Git does not move tags you already have, so without it `start` and `checkpoint-N` still give you .NET 10 code.

During the day, if you fall behind or something breaks that you cannot fix in a minute, jump to the nearest checkpoint and keep going with the group:

```bash
git stash            # optional: keep your work to look at later
git checkout checkpoint-2
```

When you want to return to the branch you were building on, switch to it by name: `git switch my-roastery`, or whichever branch you created in the labs.

!!!warning Detached HEAD is expected
`git checkout checkpoint-2` leaves you on a tag, not a branch, so Git prints a "detached HEAD" notice. That is fine for following along. If you want to keep commits from a checkpoint, branch first with `git switch -c my-lab2 checkpoint-2`.
!!!

!!!warning `table "Customers" already exists`
You see this error, or the same one for `AspNetRoles`, when your database was created by different migrations from the ones in your code. The API stops at startup with it after you jump to a checkpoint, and `dotnet ef database update` fails with it in Lab 2 if you ran the finished API earlier and left its database behind. Stop the app and delete `roastery.db`, `roastery.db-shm`, and `roastery.db-wal` from `src/Roastery.Api`:

```bash
rm src/Roastery.Api/roastery.db*
```

Start the app again, or in Lab 2 run `dotnet ef database update` again. Either one creates a new database, and the app adds the seed data when it starts. Anything you added to the old database is gone.
!!!

!!!info Staying on .NET 10?
`start` and `checkpoint-1` through `checkpoint-5` need .NET 11. The .NET 10 edition of the workshop is kept under `net10-start` and `net10-checkpoint-1` through `net10-checkpoint-5`, and its docs are on the `net10` branch. Use those tags wherever these pages say `start` or `checkpoint-N`.
!!!

## The source layout

Everything you run during the day lives under `src/`, described in `src/README.md`:

| Project | What it is |
|---|---|
| `Roastery.Api` | The API you build all day |
| `Roastery.Payments` | A fake payment provider that fails ~30% of requests on purpose (Module 4) |
| `Roastery.Tests` | Integration tests (Module 4) |
| `Roastery.AppHost`, `Roastery.ServiceDefaults` | .NET Aspire orchestration (Module 5) |
| `00-start` | A frozen copy of the starting point for the environment check |

The `.http` request files for each module are in the `http/` folder at the repo root.

## Verify the whole thing builds

From the `start` tag (or any checkpoint), a full restore and build confirms your SDK and packages are healthy:

```bash
git checkout checkpoint-5     # the finished solution
dotnet build src/Roastery.slnx
dotnet test  src/Roastery.Tests
```

You should see a successful build and four passing tests. Then run the finished API to see where the day is headed:

```bash
dotnet run --project src/Roastery.Payments --launch-profile https   # https://localhost:7281
dotnet run --project src/Roastery.Api --launch-profile https        # https://localhost:7181
```

Run each in its own terminal. Without `--launch-profile https`, `dotnet run` picks the first profile (`http`) and listens only on the `http://localhost:51xx/52xx` ports, which the `.http` files do not use.

Browse to `https://localhost:7181/scalar/v1` for the API document, and sign in with a seed account (listed in `src/README.md`, e.g. `barista@roastery.dev` / `Barista1!`).

When you are done exploring, stop both apps with `Ctrl+C` and delete the database the API created. If you leave it there, Lab 2's `dotnet ef database update` fails with `table "Customers" already exists`. From the repo root, in bash, zsh, or PowerShell:

```bash
rm src/Roastery.Api/roastery.db*
git switch main      # back to the main line
```

## Docker Desktop or Podman (recommended)

Module 5 builds an OCI image with `dotnet publish` and runs it locally. Install [Docker Desktop](https://www.docker.com/products/docker-desktop/) or [Podman](https://podman.io/) and confirm the daemon is running:

```bash
docker run --rm hello-world
```

The .NET Aspire AppHost also uses a container runtime when you swap in a Postgres resource during the Module 5 stretch goal.

## .NET Aspire

Module 5 uses .NET Aspire for local orchestration and the dashboard. The Aspire packages restore with the rest of the solution, but the **AppHost** also needs the Aspire CLI (the dashboard and orchestrator bundle). If the CLI is missing, `dotnet run` on the AppHost downloads it. Install it before the day anyway, so you are not waiting on conference Wi-Fi:

+++ macOS / Linux
```bash
curl -sSL https://aspire.dev/install.sh | bash
aspire --version
```
+++ Windows (PowerShell)
```powershell
irm https://aspire.dev/install.ps1 | iex
aspire --version
```
+++

You should see a version beginning with `17.`. For Homebrew, WinGet, and other ways to install it, see [Install the Aspire CLI](https://aspire.dev/get-started/install-cli/).

Module 5 also creates the AppHost and ServiceDefaults projects from templates. Install them once:

```bash
dotnet new install Aspire.ProjectTemplates@17.0.2
dotnet new list aspire
```

You should see `aspire-apphost` and `aspire-servicedefaults` in the list.

To pre-cache the Aspire packages before the day, restore the finished solution once:

```bash
git checkout checkpoint-5
dotnet restore src/Roastery.slnx
```

The other four projects (API, Payments, Tests, ServiceDefaults) build and run without the Aspire CLI, so you can complete most of Module 5 even if this install gives you trouble; only running the AppHost and its dashboard depends on it.