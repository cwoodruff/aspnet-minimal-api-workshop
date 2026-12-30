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
