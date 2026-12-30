# .NET 11 upgrade plan for the Minimal API workshop

Dec 29, 2026 · @Chris Woody Woodruff

## Summary

The move to .NET 11 is low risk for the code and is mostly a documentation and packaging job. In a trial run, the finished Roastery solution compiled on .NET 11 and passed its 4 tests with no C# source changes, once the target framework and the packages were moved to their .NET 11 releases. The one part that needs real rewriting is Module 5, because Aspire 17 replaced Aspire 13 in November 2026 and changed how an AppHost project is written.

The work falls into six pieces, in this order:

1. Upgrade the finished solution on a `net11` branch, including the Aspire 17 AppHost.
2. Rebuild the starter and the five checkpoint tags on .NET 11, keeping the .NET 10 edition under `net10-*` names.
3. Update twelve Retype pages and the site config, with Module 5 Step 1 rewritten.
4. Update the four slide decks and three PowerPoint files that name .NET 10.
5. Update the README and the conference abstract.
6. Verify every checkpoint, then do a timed walkthrough of the labs.

Four decisions are yours before the writing starts: whether .NET 11 replaces the .NET 10 edition or sits beside it, whether Module 5 moves to Aspire 17, whether this is a straight port or also adds new .NET 11 material, and what the title should say. My recommendations are to replace, to move to Aspire 17 and to port first; the reasons are in the risks section.

Three things are not yet verified, because my trial workspace had no container runtime or Aspire CLI: starting the Aspire 17 dashboard, publishing and running the container image, and anything specific to Visual Studio. Those are the first things to test on your own machine.

## Where the workshop stands today

Everything in the repo targets .NET 10: six projects, six git tags, twelve doc pages and the site config, four slide files, the README and the conference abstract. This inventory is from `main` at commit `f3dafa0`.

| Area | What is pinned to .NET 10 | Where |
| --- | --- | --- |
| Project files | `net10.0` in all six projects | `src/*/*.csproj` |
| Microsoft packages | 10.0.13 for ASP.NET Core, EF Core, Identity, JwtBearer, OpenApi and Mvc.Testing; 10.11.0 for HybridCache, Http.Resilience and ServiceDiscovery | Roastery.Api, Roastery.Tests, Roastery.ServiceDefaults |
| Other packages | Aspire SDK and AppHost 13.6.3, Asp.Versioning.Http 10.2.3, Scalar.AspNetCore 2.18.3, OpenTelemetry 1.20.1, System.IdentityModel.Tokens.Jwt 8.23.0, xunit 2.9.3 | Roastery.Api, Roastery.AppHost, Roastery.Tests |
| EF Core migrations | `ProductVersion` 10.0.11 in three generated files | `src/Roastery.Api/Migrations` |
| Git tags | `start` and `checkpoint-1` to `checkpoint-5` are standalone `net10.0` snapshots that pin 10.0.11, older than `main` | repo tags |
| Lab commands | `--version 10.0.11` on eight `dotnet add package` lines, `-f net10.0` on `dotnet new xunit`, Scalar pinned to 2.17.1, OpenTelemetry pinned to 1.18.0 | Labs 1 to 4 |
| Docs prose | Workshop title “ASP.NET 10”, “.NET 10 SDK” install steps and download links, “Validation in .NET 10”, “OpenAPI in .NET 10”, the `aspnet:10.0` base image | `index`, `introduction`, `about`, `prerequisites`, `setup`, Module 1, 2 and 5 concepts |
| Site config | Branding label `.NET 10` | `docs/retype.yml` |
| Slides | Four HTML files name .NET 10 (`welcome`, `module-1`, `module-2`, `print-all`), as do three of the six `.pptx` exports | `docs/slides` |
| README and abstract | Title, stack line, SDK link; the abstract’s file name is “ASP.NET 10 Minimal APIs Workshop.md” | repo root, `abstracts/` |
| CI | Nothing .NET-specific: the one workflow only builds the Retype site | `.github/workflows` |

Three things in that table shape the plan:

- **The slide build scripts are gone.** Commit `38b0d11` removed them, so the HTML decks and the `.pptx` files are now edited by hand or regenerated from a restored script.
- **The labs already drift from the code.** Lab commands pin 10.0.11 while the project files are on 10.0.13, and Lab 1 pins Scalar 2.17.1 against 2.18.3 in the project.
- **No CI builds the code.** Nothing catches a checkpoint that stops compiling, so the upgrade has to be verified by hand or gain a build workflow.

## What .NET 11 changes for this workshop

.NET 11 shipped on November 10, 2026 as a Standard Term Support release, and the current patch is 11.0.1 from December 8, 2026. Microsoft supports it until November 14, 2028, which is the same day .NET 10 support ends, so moving the workshop costs nothing in support runway ([.NET support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core)). Projects that target `net11.0` compile with C# 15 by default ([What’s new in C# 15](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-15)).

Microsoft’s [migration guide](https://learn.microsoft.com/aspnet/core/migration/100-to-110?view=aspnetcore-11.0) reduces the mechanical part to two edits: change the target framework to `net11.0` and move every `Microsoft.AspNetCore.*`, `Microsoft.EntityFrameworkCore.*` and `Microsoft.Extensions.*` package to 11.0.0 or later. The rest of the work comes from the changes below.

### Changes that force an edit

| Change | What it does | Where it lands in Roastery |
| --- | --- | --- |
| [OpenAPI 3.2 by default](https://learn.microsoft.com/en-us/aspnet/core/breaking-changes/11/openapi-version-default-3-2?view=aspnetcore-11.0) | `AddOpenApi()` now emits an OpenAPI 3.2 document, built on [Microsoft.OpenApi 3.x](https://learn.microsoft.com/aspnet/core/breaking-changes/11/microsoft-openapi-3x?view=aspnetcore-11.0) | Module 1. Roastery has no custom transformers, so nothing needs recompiling, but the lab text and the Scalar version change |
| [Built-in OpenTelemetry HTTP tags](https://learn.microsoft.com/en-us/aspnet/core/breaking-changes/11/http-activity-otel-semconv?view=aspnetcore-11.0) | ASP.NET Core now writes the HTTP server-span tags itself. Microsoft’s advice is to run the latest `OpenTelemetry.Instrumentation.AspNetCore`, which skips tags the framework already added | Module 4 and `ServiceDefaults`. Lab 4 pins the instrumentation package at 1.18.0 |
| [Container publish prefers native runtimes](https://learn.microsoft.com/en-us/dotnet/core/compatibility/sdk/11/native-local-container-runtimes) | `dotnet publish /t:PublishContainer` loads the image into `wslc` on Windows or Apple’s `container` CLI on macOS when one is running, ahead of Docker and Podman | Module 5, Step 3. The lab’s `docker images roastery-api` can come back empty unless the command adds `-p:LocalRegistry=Docker` |
| [EF Core 11 migration class names](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-11.0/breaking-changes) | `dotnet ef migrations add InitialCreate` now scaffolds a class named after the full migration ID, such as `_20261118152232_InitialCreate` | Modules 2 and 3. Attendee-generated files no longer look like the checkpoint’s files |
| Aspire 17 | Released November 17, 2026. `Aspire.AppHost.Sdk` and `AddProject<T>` are obsolete; an AppHost is now a plain `Microsoft.NET.Sdk` project that calls `AddDotnetProject(name, path)` from `Aspire.Hosting.Dotnet` ([upgrade guide](https://aspire.dev/whats-new/upgrade-aspire/)) | Module 5, Step 1, the concepts page and `Roastery.AppHost`. This is the largest content change |

### Changes to know about, with no edit needed

| Change | Why Roastery is unaffected |
| --- | --- |
| [A failing `BackgroundService` now makes the host exit with an error](https://learn.microsoft.com/en-us/dotnet/core/compatibility/extensions/11/ihost-runasync-stopasync-throw-backgroundservice-failure) | `OrderReadyNotifier` already catches exceptions inside its loop. It is a good talking point for Module 4 |
| [Nine `Microsoft.Extensions.*` packages moved into the shared framework](https://learn.microsoft.com/en-us/dotnet/core/compatibility/extensions/11/extensions-in-shared-framework) | No Roastery project references any of the nine directly, so warning NU1510 does not appear |
| [EF Core throws when `Migrate()` finds no migrations](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-11.0/breaking-changes) | Lab 2 creates `InitialCreate` before it adds the `MigrateAsync()` call |
| [EF tools packages no longer pull in `Microsoft.EntityFrameworkCore.Design`](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-11.0/breaking-changes) | The API project already references the Design package directly |
| Development-mode binding failures still throw `BadHttpRequestException` | `BadRequestExceptionHandler` from Lab 2 still does its job; the trial run returned the same problem-details body |

### New features worth teaching

None of these is required for the port. Each fits an existing module without changing the schedule ([What’s new in ASP.NET Core in .NET 11](https://learn.microsoft.com/aspnet/core/release-notes/aspnetcore-11?view=aspnetcore-11.0)).

| Feature | Natural home |
| --- | --- |
| Async validation with `AsyncValidationAttribute` and `IAsyncValidatableObject` | Module 2, next to the existing `IValidatableObject` on the order request |
| `ValidatableType` and `SkipValidation` are no longer experimental | Module 2, one sentence |
| Endpoint filters now see parameter-binding failures | Module 1 or 2, alongside the timing filter |
| `[ShortCircuit]` attribute | Module 1, on the `/health` endpoint |
| ASP.NET Core Identity uses `TimeProvider` | Module 3. Roastery already registers `TimeProvider.System` |
| Accurate `Retry-After` from the fixed-window limiter | Module 3, the `auth` limiter |
| C# 15 union types as request and response bodies | Wrap-up, as a pointer for further study |

## What a trial upgrade showed

I copied `src` from `main` into a scratch workspace, installed .NET SDK 11.0.101 and upgraded the copy. Nothing in your repo was changed. The trial ran on Linux without a container runtime or the Aspire CLI, so the container image, the Aspire dashboard and Visual Studio are untested.

| Step | Result |
| --- | --- |
| Build the unchanged .NET 10 code with the .NET 11 SDK | Builds, with security advisories on the current pins: `Microsoft.AspNetCore.Identity.EntityFrameworkCore` 10.0.13, `Microsoft.Extensions.Identity.Core` 10.0.13, `Microsoft.Bcl.Cryptography` 10.0.2 and Aspire 13.6.3 |
| Change only the target framework to `net11.0` | All six projects compile with no errors |
| Move every package to its latest release | API and tests compile with 0 warnings and 0 errors; no C# source change was needed |
| `dotnet test` | 4 of 4 tests pass on `net11.0` |
| Run the API and the payments service | `/openapi/v1.json` reports `3.2.0`; Scalar 3.6.0 renders it in a browser with no console errors; v1 and v2 product routes, validation `400`, order `201`, anonymous `401` and the auth limiter’s `429` all behave as the labs describe |
| `dotnet ef` 11.0.1 against the existing migrations | No pending model changes. A new migration gets the class name `_20261229225212_TrialProbe` and stamps `ProductVersion` 11.0.1 |
| Container base image | The SDK infers `mcr.microsoft.com/dotnet/aspnet:11.0` |
| AppHost on Aspire 13.6.3 | Compiles on `net11.0`, with a high-severity advisory on `Aspire.Hosting` 13.6.3 |
| AppHost on Aspire 17.0.2, old project form | Compiles with warnings ASPIRE012 (obsolete SDK) and CS0618 (obsolete `AddProject<T>`) |
| AppHost rewritten to the Aspire 17 form | Compiles clean apart from an advisory on a transitive `YamlDotNet` 18.1.0. The whole solution builds with 0 errors |
| Project templates on the new tooling | `dotnet new xunit` targets `net11.0` by default. `aspire-apphost` and `aspire-servicedefaults` 17.0.2 still default to `net10.0` and need `-f net11.0` |

The port itself is low risk: the code compiles and passes its tests on .NET 11 without source edits. Most of the effort is in Module 5, the six tags and the written material.

## Upgrade phases

The phases run in order. Each one ends in a state you can commit, and I can prepare the file changes for any of them for you to review and commit under your own name.

### Phase 1: Decide scope and set up tooling

Settle the three open decisions in the risks section first, because they change how much of Module 5 and the labs gets rewritten. Then install the .NET 11 SDK (11.0.101 or later), update the tools with `dotnet tool update --global dotnet-ef` and move the Aspire CLI and templates to 17.x with `aspire update --self` and `dotnet new install Aspire.ProjectTemplates`.

Consider adding a `global.json` at the repo root that pins the SDK to the 11.0 band. The current Lab 4 carries a `-f net10.0` workaround for attendees who had a .NET 11 preview installed; a `global.json` prevents the same problem when .NET 12 previews appear.

### Phase 2: Upgrade the finished solution on a branch

Work on a `net11` branch from `main`. Change `net10.0` to `net11.0` in all six project files and move the packages to these versions, which are the ones the trial built and tested.

| Package | Now | Target |
| --- | --- | --- |
| `Microsoft.AspNetCore.*`, `Microsoft.EntityFrameworkCore.*`, `Microsoft.AspNetCore.Mvc.Testing`, health checks for EF Core | 10.0.13 | 11.0.1 |
| `Microsoft.Extensions.Caching.Hybrid`, `Http.Resilience`, `ServiceDiscovery` | 10.11.0 | 11.1.0 |
| `OpenTelemetry.*` (five packages, two projects) | 1.20.1 | 1.22.0 |
| `Scalar.AspNetCore` | 2.18.3 | 3.6.0 |
| `System.IdentityModel.Tokens.Jwt` | 8.23.0 | 8.26.0 |
| `Asp.Versioning.Http` | 10.2.3 | 10.2.3 (no newer stable release; works on `net11.0`) |
| Aspire AppHost | SDK 13.6.3 | `Aspire.Hosting.AppHost` and `Aspire.Hosting.Dotnet` 17.0.2 |
| `Microsoft.NET.Test.Sdk` | 17.14.1 | 18.13.0 |
| `xunit.runner.visualstudio` | 3.1.4 | 4.0.2 |
| `coverlet.collector` | 6.0.4 | 10.1.1 |
| `xunit` | 2.9.3 | 2.9.3 (still what `dotnet new xunit` generates) |

Rewrite `Roastery.AppHost` to the Aspire 17 form: the project file uses `Microsoft.NET.Sdk` with the two Aspire packages and no project references, and `AppHost.cs` calls `AddDotnetProject("payments", "../Roastery.Payments/Roastery.Payments.csproj")` in place of `AddProject<Projects.Roastery_Payments>("payments")`. The `WithReference`, `WaitFor`, `WithEnvironment` and `WithExternalHttpEndpoints` calls stay as they are.

Regenerate the two EF Core migrations with `dotnet ef` 11 so the checked-in files carry the new class-name style and the 11.0.1 stamp that attendees will see when they run the same commands.

### Phase 3: Rebuild the starter and the five checkpoints

Apply the same framework and package changes to each of the six snapshots, then build and test each one. The tag strategy section covers how to publish them without breaking anyone who cloned the .NET 10 edition.

### Phase 4: Update the Retype site

Work through the module-by-module table. Replace every version pin in the lab commands, rewrite Module 5 Step 1 for Aspire 17, and change the .NET 10 wording on the twelve pages listed in the inventory. Set the branding label in `docs/retype.yml` to `.NET 11` and build the site locally before pushing.

### Phase 5: Update the slides

Four HTML files and three PowerPoint files name .NET 10 (`welcome`, `module-1`, `module-2`, plus the combined `print-all` page). Because the generator scripts were removed from the repo, either edit those strings in place or restore the scripts from git history and regenerate every deck. Regenerating is the better choice if Module 5’s slides also change for Aspire 17.

### Phase 6: Update the README, the abstract and the published site

Change the title, the stack line and the SDK link in `README.md`. Rename `abstracts/ASP.NET 10 Minimal APIs Workshop.md` and update its four .NET 10 references, then resubmit the abstract wherever conferences already hold the old text. Merge `net11` into `main` to publish.

### Phase 7: Verify

Run the verification checklist at the end of this plan, then do one timed walkthrough of every lab on a clean machine, as you did for Labs 3 and 4 on the .NET 10 edition.

## Module-by-module changes

A blind search-and-replace of “10” with “11” would make several sentences false. Built-in validation and the built-in OpenAPI generator both arrived in .NET 10, so headings such as “Validation in .NET 10” should become statements about the feature (“Built-in validation”) or say what .NET 11 adds, and the text that introduces them should keep the history right.

| Area | Required changes | Optional additions |
| --- | --- | --- |
| Home, introduction, about | Workshop title and the two “.NET 10 built-in validation” phrases (`index.md`, `introduction.md`, `about.md`) | A short “what’s new in this edition” note |
| Prerequisites and setup | SDK name, download links to `/dotnet/11.0`, the expected `dotnet --list-sdks` output (`11.0.1xx`), `dotnet-ef` 11. Check that the Aspire CLI install commands on the setup page still match [the current install page](https://aspire.dev/get-started/install-cli/), which now shows `https://aspire.dev/install.sh` | Tell Visual Studio 2026 users to update to a build that includes the .NET 11 SDK |
| Module 1: Fundamentals | Lab 1 package pins (`Microsoft.AspNetCore.OpenApi` 11.0.1, `Scalar.AspNetCore` 3.6.0). Reword “OpenAPI in .NET 10” and say the document is now OpenAPI 3.2 | `[ShortCircuit]` on `/health`; endpoint filters that see binding failures |
| Module 2: Data and validation | Lab 2 package pins for EF Core 11.0.1. Add one line explaining that the generated migration class is now named with its timestamp. Reword the two “Validation in .NET 10” passages | Async validation as a stretch goal on the order request |
| Module 3: Security | Lab 3 package pins for Identity and JwtBearer 11.0.1 | Identity’s use of `TimeProvider`; the accurate `Retry-After` value on the `auth` limiter |
| Module 4: Production | Lab 4 package pins (health checks 11.0.1, OpenTelemetry 1.22.0, `Mvc.Testing` 11.0.1). Remove `-f net10.0` and its comment from the `dotnet new xunit` command. Add a sentence that ASP.NET Core 11 writes the HTTP span tags itself | The non-zero exit code when a `BackgroundService` fails; `IOutputCachePolicyProvider` as further reading |
| Module 5: Shipping | Rewrite Step 1: add `-f net11.0` to both `dotnet new aspire-*` commands, drop the `dotnet add reference` from the AppHost to the API and payments projects, and replace the `AddProject<T>` snippet with `AddDotnetProject`. Update the note about the Aspire CLI and the matching troubleshooting entries. Change `aspnet:10.0` to `aspnet:11.0`. Add `-p:LocalRegistry=Docker` (or `Podman`) to the publish command | A mention of the single-file AppHost template (`aspire-apphost-singlefile`) |
| Wrap-up | Check the annotated `Program.cs` recap in `review.md` against the final code; confirm the links in `resources.md` | Links to the .NET 11 and Aspire 17 release notes |
| Slides | The four .NET 10 strings in the HTML decks, their PowerPoint copies, and the Module 5 slides if they show the AppHost code | A “what changed in .NET 11” slide in the welcome deck |

One detail in Module 5 needs a decision while writing, because the Aspire 17 templates are not fully current. The `aspire-servicedefaults` template still pins `Microsoft.Extensions.Http.Resilience` 10.10.0 and OpenTelemetry 1.18.0, older than the versions in the finished solution. The generated project builds on `net11.0`, so the lab can leave those pins or add an update step. The five `.http` files carry no version strings, so they need a re-run but no version edits.

## Checkpoint tag strategy

The labs tell attendees to run `git checkout checkpoint-N`, so the tags are part of the course material. Today the six tags are standalone snapshots: none is an ancestor of `main` or of the next tag. They also pin older packages than `main` does (10.0.11 and Scalar 2.17.1, against 10.0.13 and 2.18.3), which is why the lab commands say 10.0.11. The source at `checkpoint-5` differs from `main` only in four project files.

I recommend keeping the tag names and moving them to new .NET 11 snapshots, with the .NET 10 edition preserved under new names. The lab text then needs no changes to its `git checkout` lines, and the old edition stays reachable.

| Step | Action |
| --- | --- |
| 1. Preserve .NET 10 | Create a `net10` branch from the current `main`, and tag the six existing snapshots again as `net10-start` and `net10-checkpoint-1` to `net10-checkpoint-5` |
| 2. Build each new snapshot | For each old tag, start a branch from it, apply the Phase 2 changes that exist at that point in the course, build, test and commit |
| 3. Move the tags | Point `start` and `checkpoint-1` to `checkpoint-5` at the new commits and force-push the six tags |
| 4. Tell earlier attendees | Anyone with an existing clone runs `git fetch --tags --force` to pick up the moved tags |

What changes at each snapshot is small until the last one. `start` has no packages and needs only the target framework. `checkpoint-1` adds the OpenAPI and Scalar pins. `checkpoint-2` and `checkpoint-3` add the EF Core, Identity and JWT pins and the regenerated migrations. `checkpoint-4` adds the caching, resilience, OpenTelemetry and test packages. `checkpoint-5` adds the Aspire 17 AppHost and should end up identical to `src` on the `net11` branch.

While rebuilding, align the package versions across all six snapshots and the lab commands, so that the 10.0.11 against 10.0.13 drift does not carry over into the new edition.

Git commands that write to the repo have to run on your machine, since running them through my link to your computer leaves lock files behind. I can write the script for steps 1 to 3 for you to review and run.

## Risks and open decisions

### Decisions for you

**1. Replace the .NET 10 edition, or run both?** I recommend replacing it on `main` and keeping .NET 10 as a frozen branch and tag set. Both releases are supported to the same date, the code is nearly identical, and one edition is far less upkeep. The case for keeping .NET 10 live is an audience from organizations that only adopt Long Term Support releases; a short note that the finished API also runs on .NET 10 may be enough for them.

**2. Move Module 5 to Aspire 17, or stay on 13.6.3?** I recommend Aspire 17. Staying on 13 compiles, but it carries a high-severity advisory, and `dotnet new install Aspire.ProjectTemplates` now installs the 17.0.2 templates, so attendees would generate projects that do not match a lab written for 13.

**3. Straight port, or port plus new .NET 11 content?** I recommend the straight port first. Labs 3 and 4 were already trimmed to fit their 45-minute slots, so new material should go in as optional notes or stretch goals. Async validation in Module 2 and the built-in telemetry tags in Module 4 are the two best candidates.

**4. What should the title say?** The current title is “Building Secure and Scalable Minimal APIs with ASP.NET 10”. Microsoft’s name for the product is ASP.NET Core in .NET 11, and your request called it ASP.NET Core 11. The title appears on the home page, the README, the abstract and the welcome deck, so choose it once before Phase 4.

### Risks

| Risk | Why it matters | Mitigation |
| --- | --- | --- |
| Aspire 17 is unverified at run time | The trial compiled the new AppHost but could not start it, because my workspace has no Aspire CLI or container runtime | Run Module 5 end to end on your Mac as the first task in Phase 2, before rewriting the lab |
| The container step loads the image somewhere unexpected | On Windows and macOS the SDK now prefers `wslc` or Apple’s `container` CLI when one is running | Add `-p:LocalRegistry=Docker` to the lab command and test on both platforms |
| Template drift | The Aspire templates default to `net10.0` and pin older packages, and a later template release can change the generated code again | Pin the template version in the lab (`dotnet new install Aspire.ProjectTemplates::17.0.2`) and re-check before each delivery |
| Version pins go stale | Lab commands pin exact versions, and .NET ships patches regularly. The .NET 10 edition sits at 10.0.11 in the labs and 10.0.13 on `main`, while 10.0.16 is current | Add `dotnet list package --outdated` and `--vulnerable` to a pre-delivery checklist |
| A security warning in Module 5 output | Aspire 17.0.2 brings in `YamlDotNet` 18.1.0, which has a high-severity advisory, so attendees see warning NU1903 | Explain it in the lab, or take a later Aspire patch if one fixes it |
| Scalar’s major version changed | Lab 1 describes the Scalar page, and 3.6.0 may not look the way the text says | Re-read Lab 1 against the running page |
| Moved tags confuse earlier attendees | Their clones still point at the .NET 10 snapshots | Keep the `net10-*` tags and document `git fetch --tags --force` |
| Attendees arrive with only the .NET 10 SDK | A `net11.0` project does not build on the .NET 10 SDK | Lead the prerequisites page with the SDK check |
| Nothing builds the code automatically | A broken checkpoint would only surface in the room | Add a GitHub Actions workflow that builds and tests the solution on every push |

## Verification checklist

The upgrade is done when every item below holds on a machine that has only the .NET 11 SDK installed.

### Code, at each of the six snapshots

- `dotnet build` on the solution finishes with 0 errors, and any remaining warning is one you have decided to accept.
- `dotnet test src/Roastery.Tests` reports 4 passed, at `checkpoint-4` and `checkpoint-5`.
- A search of `src` for `net10.0` and for package versions starting `10.0.` returns nothing.
- `dotnet list package --vulnerable --include-transitive` has been read and each entry explained.

### Behavior

- Every request in the five `.http` files returns the status its lab describes, with the API and the payments service running.
- `/openapi/v1.json` reports `"openapi": "3.2.0"`, and the Scalar page loads and can send a request.
- Following Lab 2 and Lab 3 from `checkpoint-1` with `dotnet ef` 11 produces a working database and the seeded users can sign in.
- The AppHost starts, the dashboard opens, and one order shows a trace that crosses from the API to the payments service.
- The container image publishes, appears in `docker images`, runs on port 8080 and reports the base image and user that Lab 5 states.

### Site and materials

- A local `retype build` completes without warnings.
- A search of `docs` for `.NET 10`, `ASP.NET 10`, `net10` and `10.0.` finds only deliberate historical mentions.
- Every `--version` value in a lab matches the project file at the matching checkpoint.
- The six decks, the print page and the six PowerPoint files show no stale version text.
- The README, the abstract and the site’s branding label all say .NET 11.

### Delivery

- One timed walkthrough of all five labs on a clean macOS machine and one on Windows.
- The published site at minimalapiworkshop.com shows the new label and the new home page title.

## Sources

- [.NET and .NET Core official support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core), Microsoft, last updated December 8, 2026
- [What’s new in ASP.NET Core in .NET 11](https://learn.microsoft.com/aspnet/core/release-notes/aspnetcore-11?view=aspnetcore-11.0), Microsoft Learn
- [Migrate from ASP.NET Core in .NET 10 to ASP.NET Core in .NET 11](https://learn.microsoft.com/aspnet/core/migration/100-to-110?view=aspnetcore-11.0), Microsoft Learn
- [Breaking changes in ASP.NET Core 11](https://learn.microsoft.com/en-us/aspnet/core/breaking-changes/11/overview), Microsoft Learn
- [Breaking changes in .NET 11](https://learn.microsoft.com/en-us/dotnet/core/compatibility/11), Microsoft Learn
- [Breaking changes in EF Core 11](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-11.0/breaking-changes), Microsoft Learn
- [What’s new in C# 15](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-15), Microsoft Learn
- [Aspire 17.0 release notes](https://aspire.dev/whats-new/aspire-17/), [Upgrade Aspire](https://aspire.dev/whats-new/upgrade-aspire/) and [Install the Aspire CLI](https://aspire.dev/get-started/install-cli/), aspire.dev
- [Aspire 17 is ready for primetime](https://devblogs.microsoft.com/aspire/whats-new-aspire-17/), Microsoft DevBlogs, November 17, 2026
- [Aspire.AppHost.Sdk on NuGet](https://www.nuget.org/packages/Aspire.AppHost.Sdk)
- [.NET 11 Release Date, LTS or STS, and End of Support](https://milanjovanovic.tech/blog/dotnet-11-release-date-support), Milan Jovanović, November 19, 2026

Package versions and build results come from the trial upgrade run on December 29, 2026 with .NET SDK 11.0.101.
