# Tester — History

## Core Context

- **Role:** Test Engineer & Lab Verifier
- **Joined:** 2026-12-30

## Learnings

<!-- Append new learnings below -->

- 2026-12-29: Added `Order_is_visible_only_to_its_owner_and_staff` to `OrderApiTests.cs` (seeded order 2, customer 2). Suite is now 5 tests; labs, slides, setup.md and checkpoint-4/5 still say or hold four. Pending Lead and Security review.
- Copies tested under `$TMPDIR` must be built from `/private/tmp/...`, not `/tmp/...`: the symlinked path gave false CS0311/CS0012 errors in `RoasteryFactory.cs`. NuGet restore needs to run outside the sandbox (NU1301 SSL).
