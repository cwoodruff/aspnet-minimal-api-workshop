# Docs — History

## Core Context

- **Role:** Workshop Content Developer
- **Joined:** 2026-12-30

## Learnings

<!-- Append new learnings below -->

- 2026-12-29: The docs site is public at https://minimalapiworkshop.com/ (Pages serves the `retype` branch root; the old github.io URLs 301 to it with paths preserved). The build needs no Retype key or password; README.md updated to match, pending Lead review. `retype watch` is obsolete in Retype 4.6.0; use `retype start`.
- 2026-12-29: The GitHub repo was PRIVATE when checked, so the `git clone` steps in README.md, docs/setup.md and docs/prerequisites.md fail for anyone without access. Reported to the coordinator.

- 2026-12-29: Seed data has one Identity role, `Staff`. Sam and Jordan have no role; their `customer_id` claim (1 and 2) identifies them. Write "kinds of users", not "roles". The AppHost runs the API as a project; the container is run separately with `docker run` in Lab 5 Step 3. The Aspire CLI is needed only to build and run the AppHost.
