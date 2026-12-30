# Security — History

## Core Context

- **Role:** Identity & API Security Engineer
- **Joined:** 2026-12-30

## Learnings

<!-- Append new learnings below -->

- 2026-12-29: Rejected Tester's `OwnsOrder` test. Seeded order ids equal their customer ids (1/1, 2/2), so tests on seeded orders cannot tell `resource.CustomerId` from `resource.Id`; use a created order (id 3).
- `dotnet test` needs to run outside the sandbox: vstest cannot bind its local socket inside it. Add `-p:UseSharedCompilation=false` if the compile stalls.
