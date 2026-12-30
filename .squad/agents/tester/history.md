# Tester — History

## Core Context

- **Role:** Test Engineer & Lab Verifier
- **Joined:** 2026-12-30

## Learnings

<!-- Append new learnings below -->

- 2026-12-29: Added `Order_is_visible_only_to_its_owner_and_staff` to `OrderApiTests.cs` (seeded order 2, customer 2). Suite is now 5 tests; labs, slides, setup.md and checkpoint-4/5 still say or hold four. Pending Lead and Security review.
- Copies tested under `$TMPDIR` must be built from `/private/tmp/...`, not `/tmp/...`: the symlinked path gave false CS0311/CS0012 errors in `RoasteryFactory.cs`. NuGet restore needs to run outside the sandbox (NU1301 SSL).

- 2026-12-29 checkpoint verification (tags at 13c4672..bf2f502, main baseline f3dafa0): all seven refs build with SDK 10.0.405 and 11.0.101; .http smoke passes. Tag end states match the labs. The breaks are in the steps BETWEEN tags: (1) Module 2 concepts `RoasteryDbContext` lacks `base.OnModelCreating`, so Lab 3 `ef migrations add AddIdentity` fails; (2) current Aspire templates (17.0.2) give NU1605 against the Lab 4 pin Http.Resilience 10.9.0, and their AppHost csproj no longer generates `Projects.*`. Always replay unpinned `dotnet new`/`dotnet add` steps, not just the tags.
- `api-supported-versions` is absent on output-cache hits; assert it only on a cache miss.
- Payments returns 503 at ~30%, so 4 in a row (order 500) is ~0.8% per order: do not assert that every order returns 201.
- AppHost shutdown: DCP children outlive the AppHost by several seconds; wait for ports 7181/7281 to free before the next run.

- 2026-12-30 (#14): APPROVED Backend's net11.0 csproj move. A database created by the net10 build opens under net11 with no migrations applied.
- 2026-12-30: Scalar 3.6.0's hosting popup is skipped when navigator.webdriver is true, waits 1.5 s without input, and needs a visible tab. To test it, start Chrome with --disable-blink-features=AutomationControlled and bring each page to the front. HideDeveloperTools() stops it.
- 2026-12-30: Background `dotnet run` started with nohup ignores SIGINT. Stop it with SIGTERM by exact PID and confirm the port is free before starting the next build, or the old server answers the checks.

- 2026-12-30 (#19, #20, #21): APPROVED Backend's six .NET 11 snapshots. A sandboxed `dotnet build` stalls for minutes instead of failing, so run builds outside the sandbox. In module-3.http, wait 62 s between the rate-limit request and the Eve block.

- 2026-12-30 (#22-#27 labs): Labs 1-5 work in one continuous run from net11-start. APPROVED #22 (setup, prerequisites), #24-#27; REJECTED #23 (slides and Lab 3 Scalar explanation). For a scratch run, set APPDATA to a scratch folder so `dotnet user-secrets` stays out of the home folder. AppHost console output contains the dashboard login token in two places (the hyperlink and the visible text): never print that log. Lab 2 Step 3's usings do not compile until Step 5.

- 2026-12-30 (final Phase 4 review): APPROVED #22-#27. When copying a SQLite database between checkpoints, copy the -wal and -shm files too, or the copy misses recent migrations and hides the "already exists" error. When measuring order failures, send orders one at a time about 0.5 s apart: a burst trips the global rate limiter (429) and the circuit breaker (500).
