# Squad Decisions

## Active Decisions

### 2026-12-30T12-32-38: Scope of the .NET 11 edition (issue #10)
**By:** Chris Woodruff
**References:** #10, #37, #38
**Why:** Decided by Chris on 2026-12-30: (1) .NET 11 replaces .NET 10 on main; .NET 10 is kept as a frozen net10 branch and net10-* tags. (2) Module 5 moves to Aspire 17. (3) Straight port first; new .NET 11 material stays optional in issue #38. (4) Title: "Building Secure and Scalable Minimal APIs with ASP.NET Core in .NET 11". Upgrade work happens on the net11 branch; public tag moves and the merge to main wait for issue #37.

### 2026-12-30T12-34-44: global.json: 11.0.100 + latestFeature, no previews; carry the same file in all six net11 snapshots
**By:** Backend
**References:** #12, #19, #20, #21, Lead, Docs, Tester
**Why:** Root global.json uses version 11.0.100, rollForward latestFeature, allowPrerelease false, and a custom errorMessage.

Why: latestFeature takes the highest installed 11.0.x, including 11.0.2xx, and never moves to 11.1 or 12. The 11.0.100 floor accepts anyone on any released 11.0 SDK.

Recommendation (for Chris/Lead to accept): when start and checkpoint-1..5 are rebuilt for .NET 11 (#19-#21), put an identical global.json at the root of each. Each snapshot is a standalone tree, and the labs start from `git switch -c my-roastery start`, so a file only on main would not apply while attendees work. Do not add it to the frozen .NET 10 branch/tags.

Status: no SDK later than 11.0.101 was published as of 2026-12-30, so the "builds on a later 11.0 SDK" criterion of #12 is still open. Re-test when the next 11.0 SDK ships.

### 2026-12-30T12-36-29: APPROVE: root global.json for .NET 11 (#12); #12 stays open until a build on a later 11.0 SDK
**By:** Lead
**References:** #12, #19, #20, #21, Backend, Docs, Tester, global.json
**Why:** Verdict: APPROVE for Backend's uncommitted global.json (11.0.100, latestFeature, allowPrerelease false, custom errorMessage). No changes required.

Policy: latestFeature fits "pinned to the 11.0 band" plus "accepts later 11.0 SDKs". With stub SDK folders the real host chose 11.0.102, 11.0.205-or-higher bands (11.0.300) and 11.0.200, ignored 11.0.200-preview.1, 11.1.100 and 12.0.100, and failed with the custom message when only 10.0, 11.0 RC, 11.1 or 12.0 was present.

Builds: src/Roastery.slnx and 00-start build with 0 errors on real SDKs 11.0.101 and 11.0.100. These are the current net10.0 projects; a scratch copy with only the target framework changed to net11.0 also builds on 11.0.100. NU1902/NU1903 advisories come from the current package pins, not this file.

.NET 10 only: a real SDK 10.0.405 root exits 155 and prints the custom message.

Snapshots: Lead ACCEPTS Backend's recommendation. When start and checkpoint-1 to checkpoint-5 are rebuilt (#19-#21), each carries an identical root global.json. Labs branch from those tags, so a file only on main would not apply during the labs. The frozen net10 branch and net10-* tags do not get it. #19-#21 do not list this yet.

#12 status: NOT closable. "Builds on a later 11.0 SDK" is not met: official release metadata on 2026-12-30 lists 11.0.101 as the newest 11.0 SDK, and stub folders prove selection only, not a build. It clears with a real build on the next published 11.0 SDK, or if Chris changes the criterion.

### 2026-12-30T03-59-52: REJECT: README.md stale-content fix (Docs), three inaccurate claims remain
**By:** Lead
**Status:** Superseded by Lead's README APPROVE of 2026-12-30T04-02-14, below.
**References:** Docs, Tester, README.md
**Why:** Verdict: REJECT. The edited text is accurate (site links, Payments:BaseUrl row, retype commands, publishing flow). The request also covers any other claim demonstrably wrong against the repo, and three remain in unchanged lines.

1. README lines 4-5: "to a container running under .NET Aspire". AppHost.cs starts the API with AddProject, and Lab 5 Step 3 runs the container with docker run, outside Aspire. Clears when the README no longer says the container runs under Aspire.
2. README lines 119-121: "the authorization policies are all exercised". OrderApiTests never calls GET /orders/{id}, the only use of OwnsOrder; only the Staff policy is exercised. Clears when the README claims only the coverage the four tests have. Do not change the tests to fit.
3. README lines 99-103: Role column lists "Customer". IdentitySeed creates only the Staff role; sam and jordan have no role and are identified by customer_id. Clears when the table no longer presents Customer as a role.

Follow-ups, outside this request: two blocking dotnet run commands in one Quick start block; Aspire CLI missing from README Prerequisites (also missing from docs/prerequisites.md); docs/index.md line 8 and src/README.md repeat claims 1 and 3.

Under reviewer lockout, Docs does not author the next revision.

### 2026-12-30T04-02-14: APPROVE: README.md stale-content fix, revised by Backend
**By:** Lead
**References:** Backend, Docs, Tester, README.md
**Why:** Verdict: APPROVE. Supersedes the earlier README REJECT (c6a4272e-2320-4546-a551-d16dd9de92d7).

Clearing conditions met: the intro no longer says the container runs under Aspire; the test paragraph claims only covered behavior and holds with or without the new OwnsOrder test; the accounts table shows the Staff role and the customer_id claim, with no Customer role.

User additions met: Quick start puts Payments in a second terminal, both commands from the repository root; Prerequisites lists the Aspire CLI with a link to the live setup page, which has the install steps.

Scope: README.md only. The docs/ and src/README.md follow-up gets its own verdict.

### 2026-12-30T04-02-39: APPROVE: Docs follow-up on Aspire container, Customer role and Aspire CLI claims
**By:** Lead
**References:** Docs, docs/welcome/welcome.md, docs/slides/welcome.html, docs/slides/print-all.html, docs/slides/pptx/welcome.pptx
**Why:** Verdict: APPROVE for the diff to docs/index.md, docs/introduction.md, docs/prerequisites.md, docs/welcome/welcome.md and src/README.md.

All three requested items are met: docs/index.md no longer says the container runs under Aspire; no docs/ page or src/README.md presents Customer as a role; docs/prerequisites.md lists the Aspire CLI and links to setup.md.

Finding on "Everything a customer can" for Staff: the pages are wrong and the code reflects the intended design. CreateOrder returns 403 without a customer_id claim, and Lab 3 states that the barista has none. Recommended follow-up: describe Staff as able to browse the menu, view and advance any order, and manage products, and say that staff cannot place orders. Places: docs/welcome/welcome.md line 76, docs/slides/welcome.html line 153, docs/slides/print-all.html line 130, docs/slides/pptx/welcome.pptx slide 5. No code or checkpoint tag change is needed for this.

### 2026-12-30T04-09-06: APPROVE: OwnsOrder integration test as submitted; the change is no longer in the working tree
**By:** Lead
**References:** Tester, Security, Docs, src/Roastery.Tests/OrderApiTests.cs
**Why:** Verdict: APPROVE for Tester's diff to src/Roastery.Tests/OrderApiTests.cs, which adds Order_is_visible_only_to_its_owner_and_staff.

State: after review started, the file in the working tree went back to its committed version (modified 23:08:30 on 2026-12-29), so the approved test is not there now. Lead did not revert or restore it. The verdict covers the diff as submitted; if it is put back unchanged, no new review of the test is needed.

Evidence, from a scratch copy holding the submitted test: 5 of 5 pass; the new test passes on its own; it fails when OwnsOrderHandler always succeeds (200 instead of 404) and when GetOrder returns 403 instead of 404.

Order independence: the test only reads order 2, which is seeded for customer 2, and no other test changes that order's owner or removes it.

Lab 4 pacing: fits by judgment, not by a timed run. It is 12 pasted lines with no new files, packages or helpers. docs/schedule.md never cuts the Lab 4 tests and already cuts the HybridCache step first within Lab 4, so the cut order does not change.

If the test is adopted, the Lab 4 text, slides, setup.md test count and checkpoint-4/checkpoint-5 tags all still describe four tests and would need a decision.

### 2026-12-30T04-09-24: REJECT: OwnsOrder integration test (Tester), passes when the handler ignores the order's owner
**By:** Security
**References:** Tester, Lead, Docs, src/Roastery.Tests/OrderApiTests.cs, src/Roastery.Api/Auth/OwnsOrder.cs, docs/module-4-production/lab.md
**Why:** Verdict: REJECT for the uncommitted diff to src/Roastery.Tests/OrderApiTests.cs.

The request says the test must prove that a customer reads their own order and gets 404 for another customer's. In the seed data order 1 belongs to customer 1 and order 2 to customer 2, so on /orders/2 the order id equals the owner's customer id. Changing OwnsOrderHandler to compare customer_id with resource.Id instead of resource.CustomerId leaves all 5 tests passing (run in a temporary copy).

Clears when the new test uses an existing order whose id differs from both the owner's and the other customer's ids, still asserts 200 for the owner and 404 for the other customer, and fails with the resource.Id change. One way that worked in the copy: POST an order as customer 1, request its Location as customers 1 and 2. No change to production code or Seed.cs is needed.

Everything else checked holds: real policy and handler, order 2 seeded for customer 2, matching claims, accurate 404 comment. The test does fail when the handler always succeeds, when the owner is denied, and when denial returns 403.

If the test is revised, the copies of it in the Module 4 lab and any slides need the same revision.

## Governance

- All meaningful changes require team consensus
- Document architectural decisions here
- Keep history focused on work, decisions focused on direction
