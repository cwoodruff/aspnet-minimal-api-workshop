# Docs — History

## Core Context

- **Role:** Workshop Content Developer
- **Joined:** 2026-12-30

## Learnings

<!-- Append new learnings below -->

- 2026-12-29: The docs site is public at https://minimalapiworkshop.com/ (Pages serves the `retype` branch root; the old github.io URLs 301 to it with paths preserved). The build needs no Retype key or password; README.md updated to match, pending Lead review. `retype watch` is obsolete in Retype 4.6.0; use `retype start`.
- 2026-12-29: The GitHub repo was PRIVATE when checked, so the `git clone` steps in README.md, docs/setup.md and docs/prerequisites.md fail for anyone without access. Reported to the coordinator.

- 2026-12-29: Seed data has one Identity role, `Staff`. Sam and Jordan have no role; their `customer_id` claim (1 and 2) identifies them. Write "kinds of users", not "roles". The AppHost runs the API as a project; the container is run separately with `docker run` in Lab 5 Step 3. The Aspire CLI is needed only to build and run the AppHost.

- 2026-12-30: get.aspire.dev and get.aspire.dev/install.ps1 now redirect to an HTML page, so piping them to a shell fails. Use https://aspire.dev/install.sh and https://aspire.dev/install.ps1. A 200 status does not prove a script URL or a #anchor works: check the content.
- 2026-12-30: Built-in validation arrived in .NET 10; built-in OpenAPI document generation arrived in .NET 9 (Microsoft Learn release notes).
- 2026-12-30: docs/wrap-up/review.md mirrors src/Roastery.Api/Program.cs in source order (net11-checkpoint-5 has the same src). When Program.cs changes, update that page.

- 2026-12-30: Modules 1-3 docs moved to .NET 11 (#23, #24, #25), checked by building Labs 1-3 from the page text. History of features: built-in OpenAPI arrived in .NET 9, built-in validation in .NET 10, OpenAPI 3.2 became the default in .NET 11. Error `traceId` samples end in `-02` on .NET 11. `.Produces<int>()` on the string-returning `/health` now gives two 200 content types (JSON integer and text/plain string), not only the integer. JwtBearer 11.0.1 on its own prints NU1903 for Microsoft.Bcl.Cryptography; System.IdentityModel.Tokens.Jwt 8.26.0 clears it.

- 2026-12-30: Module 4 and 5 pages moved to .NET 11 and Aspire 17.0.2 (#26, #27), pending review. Labs 4 and 5 were run from the page text on SDK 11.0.101, macOS arm64. The ServiceDefaults template pins (Resilience 10.10.0, OpenTelemetry 1.18.0) build with the API's Lab 4 packages without NU1605, so the lab leaves them; checkpoint-5 has 11.1.0 and 1.22.0. To read traces without a browser, run `aspire otel traces --format Json` in the AppHost folder. In a scratch run of Lab 5 Step 3, use a different `ContainerRepository`: `roastery-api:latest` may already exist, and publishing moves its tag.

- 2026-12-30: Fixed 11 lab and page mistakes found in Phase 4, pending review. Lab 2 was built at every step from the page text, then Lab 3 ran on the same database. Facts: product names must differ between Lab 2 (`Kenya AA`) and Lab 3 (`Rwanda Nyungwe`), because the name is unique and the database carries over. EF Core 11 SQLite translates `decimal` ordering and comparison, but not `DateTimeOffset`. Responses replayed from the output cache have no `api-supported-versions` header. `dotnet test` in `src/Roastery.Api` exits 0 and runs nothing; use `dotnet test ../Roastery.Tests`. In the sandbox `dotnet test` aborts or hangs because vstest needs local sockets.

- 2026-12-30: HTML and PPTX slide decks moved to .NET 11 and Aspire 17 (#29, #30), pending review; nobody has opened the PPTX files in PowerPoint yet. Decks are edited in place: `slides-src/build.py` was removed in 38b0d11 and would overwrite later hand edits. Each `print-all.html` section is byte-identical to its deck section, so apply every edit to both. PPTX slides hold one paragraph per code line; edit the slide XML in the zip and copy the other parts unchanged. At 1280x720 a code slide with a two-line caption holds about 9 lines at the default size; longer ones use an inline `font-size:clamp(13px,1.25vw,20px)` on the `pre`. Module-1 slide 4, module-2 slide 8, module-4 slide 9 and module-5 slide 8 already clip code at 1280x720. Headless Chrome needs to run outside the sandbox.

- 2026-12-30: README.md and the abstract moved to .NET 11 (#31, #32), pending review. The abstract is now `abstracts/Minimal APIs with ASP.NET Core in .NET 11 Workshop.md`; Chris confirmed no conference holds the old text. `git switch -` fails with exit 128 after two tag checkouts in a row, so the README uses `git switch main`. Simulated on a local remote: plain `git fetch` brings the `net10` branch and `net10-*` tags to an old clone; `git fetch --tags` rejects moved tags with exit 1; `git fetch --tags --force` replaces same-named local tags and leaves branches and the checked-out files alone. The README's statements about `start` and `checkpoint-*` become true only when #37 moves the tags.

- 2026-12-30: Abstract claims corrected to match the workshop (approved by Chris): attendees bring the .NET 11 SDK, Git and a code editor (Docker or Podman recommended); no Postman or unit-test claims; attendees run the API under Aspire and build a container image, while cloud deployment is only a look ahead. docs/introduction.md already said the same. Keep the two in step when either changes.
