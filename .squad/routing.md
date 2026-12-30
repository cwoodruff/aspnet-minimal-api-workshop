# Work Routing

How to decide who handles what.

## Routing Table

| Work Type | Route To | Examples |
|-----------|----------|----------|
| Curriculum, pacing, architecture, checkpoint strategy | Lead | "Cut Lab 3 by 10 minutes", "Which tags need this fix?" |
| API features, EF Core, caching, resilience, observability | Backend | Endpoints, DTOs, migrations, HybridCache, `PaymentClient` |
| Aspire, containers, API versioning, NuGet versions | Backend | AppHost, ServiceDefaults, package bumps |
| Identity, JWT, authorization, rate limiting, CORS, headers | Security | `Auth/`, `OwnsOrder`, token endpoint, Module 3 accuracy |
| Labs, concepts, slides, `.http` files, README | Docs | Lab steps, HTML and PPTX decks, setup guide |
| Docs site and publishing | Docs | `docs/retype.yml`, `retype-action.yml` |
| Tests, lab walkthroughs, checkpoint verification | Tester | `Roastery.Tests`, "Does Lab 4 work from checkpoint-3?" |

## Review Gates

The reviewer is never an author of the work.

- **Application code:** Tester reviews.
- **Auth, order ownership, secrets, middleware order:** Security and Tester review; if Security wrote it, Lead and Tester.
- **Lab steps, commands, expected output, `.http` files:** Tester reviews.
- **Concepts, slides, schedule, other docs:** Lead reviews; Security reviews Module 3 technical content.
- **Tests:** Lead reviews.

## Workshop Sync Rule

A change to code taught in a lab is done only when its lab text, concepts, `.http` file, slides (HTML, `print-all.html`, PPTX) and affected checkpoint tags have each been updated or confirmed unaffected. Checkpoint tags are public: ask the user before moving or force-pushing one.

## Issue Routing

| Label | Action | Who |
|-------|--------|-----|
| `squad` | Triage: analyze issue, assign `squad:{member}` label | Lead |
| `squad:{name}` | Pick up issue and complete the work | Named member |

### How Issue Assignment Works

1. When a GitHub issue gets the `squad` label, the **Lead** triages it — analyzing content, assigning the right `squad:{member}` label, and commenting with triage notes.
2. When a `squad:{member}` label is applied, that member picks up the issue in their next session.
3. Members can reassign by removing their label and adding another member's label.
4. The `squad` label is the "inbox" — untriaged issues waiting for Lead review.

## Rules

1. **Eager by default** — spawn all agents who could usefully start work, including anticipatory downstream work.
2. **Scribe always runs** after substantial work, always as `mode: "background"`. Never blocks.
3. **Quick facts → coordinator answers directly.** Don't spawn an agent for "what port does the server run on?"
4. **When two agents could handle it**, pick the one whose domain is the primary concern.
5. **"Team, ..." → fan-out.** Spawn all relevant agents in parallel as `mode: "background"`.
6. **Anticipate downstream work.** If a feature is being built, spawn the tester to write test cases from requirements simultaneously.
7. **Issue-labeled work** — when a `squad:{member}` label is applied to an issue, route to that member. The Lead handles all `squad` (base label) triage.

## Work Type → Agent

| Work Type | Primary | Secondary |
|-----------|---------|----------|
