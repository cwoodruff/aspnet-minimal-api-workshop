# Backend — History

## Core Context

- **Role:** ASP.NET Core API Engineer
- **Joined:** 2026-12-30

## Learnings

<!-- Append new learnings below -->

- 2026-12-30 (#12): Added root global.json (11.0.100, latestFeature, no previews, custom errorMessage). Solution builds on 11.0.100 and 11.0.101; .NET 10-only exits 155 with the custom message. A build on an SDK later than 11.0.101 is untested because none was published.
- 2026-12-30 (#12): The custom errorMessage replaces the host's default text, including its installed-SDK list and global.json path.
- 2026-12-30 (#12): retypeapp/action-build runs `dotnet --version` in the repo root, so global.json applies to it. With no 11.0 SDK its check falls back to npm.

- 2026-12-30 (#14): Moved all six csproj to net11.0 with the issue's package versions; no C# changes needed. Build 0 errors, 4/4 tests, Scalar 3.6.0 renders OpenAPI 3.2.0. Uncommitted at time of writing.
- 2026-12-30 (#14): AppHost builds on net11.0 with Aspire 13.6.3. Remaining NU1903 entries are only there: Aspire.Hosting(.AppHost) fixed in 13.6.5, YamlDotNet fixed in 18.1.2.
- 2026-12-30 (#14): .NET 11 problem-details traceId ends in -03 where .NET 10 ended in -01. EF 11 reports no pending model changes against the 10.0.11-stamped migrations.
- 2026-12-30 (#14): dotnet build, vstest and local ports need to run outside the sandbox; sandboxed MSBuild hangs instead of failing.

- 2026-12-30 (#13): Aspire 17.0.2 AppHost (Microsoft.NET.Sdk, AddDotnetProject, no project references) runs on this Mac with both `dotnet run` and `aspire run`; only NU1903 (YamlDotNet 18.1.0) remains. One trace ID spans api and payments. Orders: 75 of 75 returned 201 across 5 AppHost starts; the earlier first-order 500s did not reproduce.
- 2026-12-30 (#13): Aspire 17 `dotnet run` hands off to the Aspire CLI; with none on PATH it ran aspire.cli@17.0.2 through `dnx`, which needs NuGet access or a cached package.
- 2026-12-30 (#13): Lab 5's literal Step 1 fails: templates default to net10.0, so the AppHost `dotnet add reference` is rejected, and AddProject<Projects.*> gives CS0234 even with net11.0 and references.
- 2026-12-30 (#13): PublishContainer works with and without LocalRegistry=Docker here (only Docker installed): aspnet:11.0, UID 1654 app, arm64. Orders from the container return 500 (UntrustedRoot), as the lab says.

- 2026-12-30 (#15): AppHost rewritten for Aspire 17.0.2 (latest stable that day). Builds with no ASPIRE012/CS0618; NU1903 for YamlDotNet 18.1.0 remains by decision. Six of six orders returned 201 with Payments on 7295 and nothing listening on the appsettings port 7281. Uncommitted at time of writing.
- 2026-12-30: Scalar's sign-up popup and Developer Tools bar are off via HideDeveloperTools(). Side effect: the sidebar then shows an "Open API Client" link to client.scalar.com; ScalarOptions also has HideClientButton().
- 2026-12-30: AppHost started with nohup/& ignores SIGINT; send SIGTERM to the exact PIDs.

- 2026-12-30 (#17): Added .github/workflows/build-and-test.yml (PRs, pushes to main/net11; solution, 00-start, tests). Under act on arm64 at 3080a61 it passes for pull_request and push, and fails on compile errors in the API and in the starter. It has never run on GitHub: Actions is blocked by billing.
- 2026-12-30 (#17): act 0.2.99 needs an image with libicu-dev added (catthehacker act-26.04 lacks ICU; the GitHub ubuntu-26.04 runner has it) and ignores push branch filters. A checkpoint build job was left out until the tags are rebuilt in #37.

- 2026-12-30 (#16): Regenerated migrations with dotnet-ef 11.0.1: 20261230130217_InitialCreate (from checkpoint-2 code) and 20261230130235_AddIdentity (from checkpoint-3 code). Schema is identical to the old migrations. Uncommitted at time of writing.
- 2026-12-30 (#16): EF 11 model snapshots carry LastMigrationId, so checkpoint-2 needs its own RoasteryDbContextModelSnapshot.cs (LastMigrationId 20261230130217_InitialCreate); checkpoints 3-5 use the net11 one.
- 2026-12-30 (#16): A roastery.db made by the old migration IDs stops the app at startup with SQLite Error 1: 'table "Customers" already exists'. Fix: stop the app, delete roastery.db, -shm and -wal, restart.
- 2026-12-30 (#16): An EF 11 `dotnet ef` command on a never-restored project fails with NETSDK1004; run `dotnet restore` first.

- 2026-12-30: Scalar call now chains HideDeveloperTools() and HideClientButton(), by Chris's decision. No client.scalar.com link remains, and in-page Test Request still returns 200. Test Request on versioned routes does nothing until the `version` variable is filled in; the original code behaves the same.

- 2026-12-30 (#19, #20, #21): Rebuilt start and checkpoint-1 to 5 on .NET 11 in the net11-start and net11-checkpoint-* worktrees. All build with 0 errors, module-1 to module-5 .http requests return the expected statuses, 4/4 tests pass at checkpoint-4 and 5, and checkpoint-5 src is byte-identical to net11 bafa2f2. Uncommitted at time of writing; public tags not moved.
- 2026-12-30 (#20): A roastery.db made by checkpoint-2 upgrades cleanly when checkpoint-3 starts: AddIdentity is applied, existing orders stay readable, and all three seeded users sign in.
- 2026-12-30 (#21): Matching checkpoint-5 to net11 also brings in the src/README.md seed-accounts table change; start to checkpoint-4 still have the old table with "Customer" as a role.
- 2026-12-30: In zsh, write "${c}:src/..." in git show loops; "$c:src" is read as a :s modifier and fails.

- 2026-12-30 (#23, #28): Revised Docs' rejected changes. Module 1 slide 10 (HTML, print-all, PPTX) shows the HideDeveloperTools/HideClientButton call; Lab 3 has checkpoint-3's comment above it; review.md now says two eviction calls, notifier outside the request, and bearer scheme for /login and /refresh. Site builds with 0 warnings. Uncommitted at time of writing.
- 2026-12-30 (#23): PPTX code slides use 310896 EMU per code line; the box is text height + 457200 and the caption moves by the same delta. Editing only slideN.xml and rewriting the zip keeps every other part byte-identical.
- 2026-12-30: pip in the sandbox fails with SSLCertVerificationError OSStatus -26276; `--use-deprecated=legacy-certs` works. Headless Chrome needs to run outside the sandbox even with a private profile.

- 2026-12-30 (#29, #30): Revised the slides after Lead's rejection. Code was broken onto more lines on module-1 9, module-2 3 and 8, module-4 4, 5 and 9, and module-5 4 (HTML, print-all, PPTX); module-4 10 uses the lab's test command; docs/slides.md describes hand editing. No code is cut at 1280x720, 1920x1080 or in portrait and landscape Letter PDFs. Uncommitted at time of writing; PPTX not opened in PowerPoint.
- 2026-12-30 (#29): Every deck and print-all share the `.slide--code` padding rule and a 72vh code-panel limit. In print-all's portrait PDF an 84-character line fits and an 89-character one is cut, so keep code lines under about 80.
- 2026-12-30 (#29): print-all.html prints 67 pages for 61 slides: one blank page after each deck's first slide, already so at HEAD.

- 2026-12-30: README.md now says `git fetch --tags --force` for missing net10-* names; docs/setup.md uses `git switch my-roastery` (during the day) and `git switch main` (after the environment check) instead of `git switch -`, which exits 128 after two tag checkouts in a row. Uncommitted at time of writing.
- 2026-12-30: With git 2.98.0, plain `git fetch` does pick up net10-* tags in a clone that already has the old start/checkpoint-* tags, because the commits are the same ones. It never updates the moved tags; `--tags --force` does both.

- 2026-12-30 (#35): Fixed Tester's five docs findings: 34 callouts on 12 pages, the stretch-goal solutions claim, the SQLite concurrency link, the HybridCache cut order, and the Http.Resilience version. Site builds with 0 warnings; all 37 callouts have the intended type. Uncommitted at time of writing. docs/module-2-data/concepts.md:216 still says the EF Core docs describe a SQLite trigger; they do not.
- 2026-12-30 (#35): Retype 4.6.0 callouts need the type directly after the marks (`!!!warning Title`). `note` is not a Retype type, even as `!!!note`; use `!!!info`. `!!! Title` is a plain primary callout.

- 2026-12-30 (#35): docs/module-2-data/concepts.md:216 is now fixed too: the SQLite trigger is one attendees write themselves, as a Lab 2 stretch goal. This replaces the "still says" note above. Uncommitted at time of writing.

- 2026-12-30 (#34): Fixed Tester's two docs defects. docs/setup.md and README.md now tell attendees to delete src/Roastery.Api/roastery.db* after running the finished API; setup.md and Lab 2 pitfalls cover the `dotnet ef database update` case. The Lab 4 note now says module-4.http works as is at checkpoint-4 and gives 404 for products and orders on the versioned code. Uncommitted at time of writing.
- 2026-12-30 (#34): In a scratch clone with tags pointed at net11-*, only running Roastery.Api from checkpoint-2 code onward leaves a database; Payments, 00-start code, Lab 1 and the tests leave none. It is gitignored, so git switch keeps it.
