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

### 2026-12-30T13-00-47: APPROVE: move all six projects to net11.0 and update packages (#14)
**By:** Tester
**References:** #14, #15, #16, #19, #23, Backend, Lead, Docs
**Why:** Verdict: APPROVE for Backend's uncommitted diff to the six csproj files on net11. No changes required.

Evidence, from a fresh scratch copy on SDK 11.0.101:
- Versions: every version in #14 is applied; Asp.Versioning.Http 10.2.3 and xunit 2.9.3 are kept. No net10.0 or 10.0.x package pin remains in src. The 10.0.11 ProductVersion stamps in Migrations belong to #16. No .cs file changed. `--outdated` lists only Aspire.Hosting.AppHost (#15).
- Build: Roastery.slnx 0 errors; 00-start 0 errors, 0 warnings. All warnings are NU1903 from Roastery.AppHost. Tests: 4 of 4 pass.
- Runtime: /openapi/v1.json reports 3.2.0. Scalar 3.6.0 renders the operations at https://localhost:7181/scalar/v1, and GetProduct shows 200 and 404.
- Vulnerabilities: exactly three entries, all in AppHost. Aspire.Hosting.AppHost and Aspire.Hosting 13.6.3 (GHSA-f7vh-h5g3-7jrh, fixed in 13.6.5, macOS only) and YamlDotNet 18.1.0 (GHSA-r5w3-c3gf-w53h, fixed in 18.1.2). Backend's explanations match the advisories.
- A database created by the net10 build opens under net11 with no migrations applied. Sign-in, placing an order and owner-only access behave as before.

Separate finding, not part of the verdict: Scalar 3.6.0 shows a hosting sign-up popup with an email field once per browser profile on localhost, including when the environment is Production. `app.MapScalarApiReference(options => options.HideDeveloperTools());` stops it and also removes the Developer Tools toolbar. Whether to adopt it is open for Chris/Lead; if adopted, it affects src, the snapshots from checkpoint-1 on, and the code shown in Labs 1 and 3, Module 1 concepts, the Module 1 slides and the wrap-up review.

### 2026-12-30T13-28-15: APPROVE: AppHost rewritten for Aspire 17.0.2 (#15)
**By:** Tester
**References:** #15, #27, Backend, Docs
**Why:** Verdict: APPROVE for the uncommitted diff to src/Roastery.AppHost/Roastery.AppHost.csproj and AppHost.cs (base 3080a61). No changes required. #15 can close once this is committed.

All four tasks are done: Microsoft.NET.Sdk with Aspire.Hosting.AppHost and Aspire.Hosting.Dotnet 17.0.2, no project references, AddDotnetProject for both services, and WithReference, WaitFor, WithEnvironment and WithExternalHttpEndpoints kept.

Evidence, from a scratch copy of the combined working tree on SDK 11.0.101:
- Build: 0 errors, no ASPIRE012 or CS0618. The only warning is NU1903 for YamlDotNet 18.1.0. 17.0.2 is the newest Aspire version on NuGet, so no later patch fixes it yet; explaining it in Lab 5 is a task in #27.
- `dotnet run` and `aspire run` both start it, and the dashboard login page returns 200 with each. With `dotnet run`, the resources and traces pages were also viewed in Chrome.
- With Payments moved to 7295 and nothing listening on the appsettings port 7281, 11 of 11 orders returned 201.
- One trace ID covers the api server span, the api client span to https://localhost:7295/charge and the payments server span.

Not tested: Windows, and `dotnet run` without the Aspire CLI installed.

### 2026-12-30T13-28-19: APPROVE: hide Scalar's popup, toolbar and Open API Client button
**By:** Tester
**References:** #19, #20, #21, #23, Backend, Docs
**Why:** Verdict: APPROVE for the uncommitted diff to src/Roastery.Api/Program.cs (HideDeveloperTools and HideClientButton). No changes required.

Evidence: /scalar/v1 on localhost in fresh private headless Chrome profiles with navigator.webdriver false.
- New code, two profiles, checked every 4 s up to 20 s: no popup, email field, toolbar or client.scalar.com link. None appears in the Test Request window either.
- Committed code, same setup, two profiles: the popup and toolbar appear by the 4 s check, and the Test Request window has a visible Open API Client link.
- Both list the same operations, and GetProduct renders with 200 and 404. Nothing was submitted or sent.

Outside the request: Scalar's "Ask AI" button is still in the sidebar, before and after this change. What it does was not tested.

Still showing the old call: Labs 1 and 3, Module 1 concepts and slides, print-all.html and the wrap-up review. A comment on #23 asks for the labs, concepts, slides, wrap-up review and snapshots to be updated; it does not name print-all.html.

### 2026-12-30T13-28-23: APPROVE: migrations regenerated with dotnet-ef 11.0.1 (#16)
**By:** Tester
**References:** #16, #20, #21, Backend, Docs
**Why:** Verdict: APPROVE for the uncommitted changes in src/Roastery.Api/Migrations (20261230130217_InitialCreate, 20261230130235_AddIdentity and the model snapshot). No changes required. #16 can close once this is committed.

Evidence, with dotnet-ef 11.0.1:
- Tester regenerated InitialCreate from checkpoint-2 code and AddIdentity from checkpoint-3 code, both moved to net11.0. All five files match Backend's except for the migration IDs.
- All three ProductVersion stamps are 11.0.1. No pending model changes in the net11 code or in checkpoint-3 code using these files.
- Schema: all 25 objects have the same SQL as the old migrations, and columns, foreign keys and indexes match.
- A fresh database seeds, and all three seeded accounts sign in with the right role, customer_id and order access. 4 of 4 tests pass.
- checkpoint-2 code with the saved checkpoint-2 snapshot builds, has no pending changes and runs. Its database then upgrades under the net11 code to the same schema.

For #20: checkpoint-2 needs its own RoasteryDbContextModelSnapshot.cs. The only copy found is in the session scratchpad, at issue-16/checkpoint-2-migrations, so move it somewhere durable before the scratchpad is cleared.

For anyone with an existing roastery.db from the old migrations: the app stops at startup with `table "Customers" already exists`. Delete roastery.db and its -shm and -wal files first.

### 2026-12-30T13-28-27: APPROVE: build-and-test workflow file (#17); #17 stays open until it passes on GitHub
**By:** Tester
**Status:** The open condition was met afterwards: the workflow passes on GitHub (run 52759963313). #17 is closed. The repo became public on 2026-12-30.
**References:** #17, #37, Backend, Lead
**Why:** Verdict: APPROVE for .github/workflows/build-and-test.yml. No changes required.

#17 status: NOT closable. "The workflow passes on net11" is not met, because GitHub Actions is blocked by billing and the workflow has never run there. It clears with a passing run on net11 after billing is fixed.

Evidence:
- Triggers: every pull request, and pushes to main and net11. Permissions: contents: read only, with persist-credentials false.
- The checkout SHA matches official tag v7.0.1 and the setup-dotnet SHA matches v6.1.0; both are the latest releases.
- The SDK comes from global.json: 11.0.101 was installed.
- Under act on the combined working tree, pull_request and push both pass, with 4 of 4 tests. A compile error in the API fails the solution build, and one in the starter fails the starter build.
- act used Backend's image with libicu-dev added. GitHub's ubuntu-26.04 image list includes libicu-dev, so the workflow does not need that step.

Limits of the act runs: arm64, not GitHub's x64 runner, and branch filters were checked by reading only.

The optional manual run for every checkpoint is not included. Backend's history says it waits until the tags are rebuilt in #37.

### 2026-12-30: Hide Scalar's popup, toolbar and "Open API Client" button everywhere MapScalarApiReference is taught
**By:** Chris Woodruff
**References:** #14, #19, #20, #21, #23
**Why:** Decided by Chris on 2026-12-30: use HideDeveloperTools and HideClientButton everywhere MapScalarApiReference is taught. This settles the question left open in the #14 verdict (2026-12-30T13-00-47).

### 2026-12-30: Windows and Visual Studio checks, and the build on a later 11.0 SDK, move to #33
**By:** Chris Woodruff
**References:** #12, #33
**Why:** Decided by Chris on 2026-12-30: the Windows and Visual Studio checks, and the build on a later 11.0 SDK, are now tracked in #33. For the later-SDK build, this replaces the #12 status in the entries of 2026-12-30T12-34-44 and 2026-12-30T12-36-29. The checks themselves are still to be done.

### 2026-12-30: Correct the staff wording in Phase 4 (#22) and in the slides (#29, #30)
**By:** Chris Woodruff
**References:** #22, #29, #30
**Why:** Decided by Chris on 2026-12-30: the staff wording ("everything a customer can") gets corrected in Phase 4 (#22) and in the slides (#29, #30). The finding and the places are in Lead's entry of 2026-12-30T04-02-39.

### 2026-12-30: docs/ may be edited for Phase 4 issues
**By:** Chris Woodruff
**Why:** Decided by Chris on 2026-12-30: docs/ may be edited for Phase 4 issues.

### 2026-12-30: Fix the extra mistakes found during Phase 4
**By:** Chris Woodruff
**Why:** Decided by Chris on 2026-12-30: fix the extra mistakes found during Phase 4.

### 2026-12-30T13-34-21: #18: APPROVED to push the net10 branch and six net10-* tags; do not close until the post-push checks pass
**By:** Tester
**Status:** Both remaining items were done afterwards: the no-patch decision was recorded on the issue, and a fresh GitHub clone built all six net10-* tags and the net10 branch on SDK 10.0.405 with 0 errors. #18 is closed.
**References:** #18, #37, #10, #31, Lead, Docs
**Why:** Verified 2026-12-30, before push. All six net10-* tags are lightweight and match the public tags on origin; net10 = origin/main = 818ecf1. In a fresh clone of the local repo, with an empty NuGet package folder and SDK 10.0.405 (selected by a temporary untracked global.json), all seven refs built src/Roastery.slnx and 00-start with 0 errors. Tests pass 4/4 at net10-checkpoint-4, net10-checkpoint-5 and net10.

NuGet advisories: none at start, checkpoint-1 and checkpoint-2; moderate and high at checkpoint-3 to checkpoint-5 and net10. Freezing unpatched is accepted: patched tags could not equal today's commits, which #18 requires.

Before closing #18: record the no-patch decision in the issue (its first task), push only net10 and net10-*, then repeat the ref comparison and builds from a fresh GitHub clone.

Follow-up before #37: the README, setup page and labs on net10 tell readers to check out the unprefixed start and checkpoint-N tags. After #37 moves those, the instructions lead to .NET 11 code. The net10 branch can be corrected; the frozen tags cannot, so the .NET 11 README/setup should tell .NET 10 readers to use the net10-* names.

### 2026-12-30T13-44-49: APPROVE: checkpoint-3 snapshot on .NET 11 (#20), security review
**By:** Security
**References:** #20, #16, Backend, Tester, Lead
**Why:** Verdict: APPROVE for the uncommitted .NET 11 snapshot of checkpoint-3 (base ce84fc4). No changes required. Covers checkpoint-3 only; checkpoint-2 in #20 was not reviewed here.

Diff: target frameworks, package versions, global.json (same as the root file), the decided Scalar call and the net11 migrations, byte for byte. Middleware order unchanged; no secrets added.

Evidence, from a scratch copy on SDK 11.0.101, with the same probe run on the .NET 10 tag and the same results:
- Build: 0 errors, 0 warnings. No vulnerable packages, direct or transitive.
- Tokens: altered signature or payload, wrong key, expired, not yet valid, no expiry, wrong or missing issuer or audience, and alg=none all give 401. A correct token gives 200.
- Order 3, created by customer 1: owner 200, customer 2 404, staff 200, anonymous 401. Customer on staff routes 403.
- Sign-in works for all three seeded accounts; refresh works; the sixth auth call in a minute gives 429.
- Database: all 25 objects have the same SQL as .NET 10. Duplicate user names and role names are refused.

Not tested: HTTPS, and http/module-3.http in an HTTP client.

### 2026-12-30T13-44-53: APPROVE: checkpoint-4 snapshot on .NET 11 (#21), security review
**By:** Security
**References:** #21, #16, Backend, Tester, Lead
**Why:** Verdict: APPROVE for the uncommitted .NET 11 snapshot of checkpoint-4 (base 09d0025). No changes required.

Diff: target frameworks, package versions, global.json (same as the root file), the decided Scalar call and the net11 migrations, byte for byte. Middleware order unchanged; no secrets added.

Evidence, from a scratch copy on SDK 11.0.101, with the same probe run on the .NET 10 tag and the same results:
- Build: 0 errors, 0 warnings; 4 of 4 tests pass. No vulnerable packages, direct or transitive.
- Token rejection, claim mapping, order ownership (order 3, created by customer 1), 401/403/404 results, refresh and rate limits all behave as in the checkpoint-3 verdict. Orders were placed through the Payments service.
- Database: all 25 objects have the same SQL as .NET 10. Duplicate user names and role names are refused.

Not tested: HTTPS, and the .http files in an HTTP client.

### 2026-12-30T13-44-56: APPROVE: checkpoint-5 snapshot on .NET 11 (#21), security review
**By:** Security
**References:** #21, #15, #27, Backend, Tester, Lead
**Why:** Verdict: APPROVE for the uncommitted .NET 11 snapshot of checkpoint-5 (base bf2f502). No changes required.

Diff: src is identical to src on branch net11, as #21 requires; global.json is the same as the root file. Middleware order unchanged; no secrets added.

Evidence, from a scratch copy on SDK 11.0.101, with the same probe run on the .NET 10 tag and the same results:
- Build: 0 errors; 4 of 4 tests pass.
- Token rejection, claim mapping, order ownership (order 3, created by customer 1), 401/403/404 results, refresh and rate limits all behave as in the checkpoint-3 verdict, on the /api/v1 routes. Orders were placed through the Payments service.
- Database: all 25 objects have the same SQL as .NET 10. Duplicate user names and role names are refused.
- Vulnerabilities: one, YamlDotNet 18.1.0 (high, GHSA-r5w3-c3gf-w53h), transitive in Roastery.AppHost only. This is the entry already accepted in the #15 verdict and assigned to #27. Aspire 17.0.2 is still the newest on NuGet.

Not tested: the API started through the Aspire AppHost, HTTPS, and the .http files in an HTTP client.

### 2026-12-30T13-49-15: APPROVE: start and checkpoint-1 rebuilt on .NET 11 (#19)
**By:** Tester
**References:** #19, #12, #23, #37, Backend
**Why:** Verdict: APPROVE for Backend's uncommitted snapshots on net11-start and net11-checkpoint-1. No changes required. #19 can close once they are committed.

Evidence, from fresh copies on SDK 11.0.101:
- Diff against the public tags: target frameworks, OpenApi 11.0.1 and Scalar 3.6.0, the Scalar call and global.json only. global.json is identical to the one on net11, and package versions match net11.
- Both build with 0 errors and 0 warnings, including src/00-start.
- start: Lab 1's opening command serves /health on https://localhost:7181.
- checkpoint-1: all 8 requests in module-1.http give the results Lab 1 describes. Scalar shows no popup, toolbar or client link.
- With only SDK 10.0.405 available, dotnet build exits 155 with the custom message.

docs/, http/ and README in the snapshots still describe .NET 10. #19 does not ask for them; they must be synced before the public tags move.

### 2026-12-30T13-49-19: APPROVE: checkpoint-2 and checkpoint-3 rebuilt on .NET 11 (#20)
**By:** Tester
**References:** #20, #16, #37, Backend, Security
**Why:** Verdict: APPROVE for Backend's uncommitted snapshots on net11-checkpoint-2 and net11-checkpoint-3. No changes required from Tester. Security's review of checkpoint-3 auth is separate.

Evidence, from fresh copies on SDK 11.0.101:
- Diff against the public tags: target frameworks, package versions, global.json, the Scalar call and migrations only. Package versions match net11.
- Both build with 0 errors and 0 warnings.
- checkpoint-2's model snapshot matches the one in the #20 comment. Its InitialCreate pair and all of checkpoint-3's migration files are identical to net11, so the IDs match. dotnet-ef 11.0.1 reports no pending model changes in either.
- Fresh databases are created and seeded. A checkpoint-2 database upgrades under checkpoint-3 and keeps its orders and products.
- All 12 requests in module-2.http and all 20 in module-3.http give the results the labs describe, including 429 and the Eve block.
- All three seeded accounts sign in at checkpoint-3 with the right role, customer_id and order access.
- Scalar at both shows no popup, toolbar or client link; a control copy of checkpoint-3 with the old call shows all three.
- With only SDK 10.0.405 available, both fail with the custom message.

docs/, http/ and README in the snapshots still describe .NET 10. #20 does not ask for them; they must be synced before the public tags move.

### 2026-12-30T13-49-24: APPROVE: checkpoint-4 and checkpoint-5 rebuilt on .NET 11 (#21)
**By:** Tester
**References:** #21, #15, #27, #37, Backend, Security
**Why:** Verdict: APPROVE for Backend's uncommitted snapshots on net11-checkpoint-4 and net11-checkpoint-5. No changes required from Tester. Security's review of auth in these checkpoints is separate.

Evidence, from fresh copies on SDK 11.0.101:
- checkpoint-5/src is identical to src on net11 at bafa2f2, including src/README.md. checkpoint-4 differs from its public tag only in target frameworks, package versions, global.json, the Scalar call and migrations. Package versions match net11 in both.
- Both build with 0 errors. The only warning is the known NU1903 for YamlDotNet 18.1.0 in the checkpoint-5 AppHost (#15, #27).
- 4 of 4 tests pass at each, and the test code is unchanged from the tags.
- Every request in module-4.http and module-5.http gives the results the labs describe. At checkpoint-4, caching and eviction, payment retries, the 500 with Payments stopped and the 503 from /health without the database also behave as Lab 4 says.
- AppHost: with Payments moved to 7295 and nothing on the appsettings port 7281, 13 of 13 orders returned 201.
- Scalar at both shows no popup, toolbar or client link.
- With only SDK 10.0.405 available, both fail with the custom message.

Not tested: Lab 5's container step, `aspire run` and Windows.

docs/, http/ and README in the snapshots still describe .NET 10. #21 does not ask for them; they must be synced before the public tags move.

### 2026-12-30T13-58-40: Lab 5 leaves the ServiceDefaults template's package pins as generated
**By:** Docs
**References:** #27, Backend, Tester, Lead
**Why:** Lab 5 tells attendees to leave the ServiceDefaults template's pins (Http.Resilience and ServiceDiscovery 10.10.0, five OpenTelemetry packages at 1.18.0) and says the checkpoint raises them. A scratch run with those pins built with no NU1605, the 4 tests passed, and orders produced cross-service traces. Raising them would add seven version edits to a lab that is already tight on time. Difference from checkpoint-5: ServiceDefaults.csproj versions only; Payments runs on the older packages. Not checked: whether OpenTelemetry 1.18.0 writes duplicate HTTP tags on Payments spans under ASP.NET Core 11.

### 2026-12-30T14-01-46: APPROVE: shared pages and site config for .NET 11 (#22)
**By:** Lead
**References:** #22, #37, Docs
**Why:** Verdict: APPROVE for Docs' uncommitted diff to index, about, introduction, prerequisites, setup, retype.yml and welcome/welcome.md. No changes required. #22 can close once this is committed.

Evidence:
- All six tasks and both comments (staff wording, net10-* note) are done. The title matches the #10 decision. The staff row matches the Staff and OwnsOrder policies and CreateOrder's 403.
- A scratch copy built with Retype 4.6.0: 22 pages, 0 errors, 0 warnings.
- Every .NET 10 left on these pages is deliberate: prerequisites line 15, setup lines 27 and 95-96.
- The Aspire CLI commands match the current install page. The quoted SDK message matches global.json.

Not tested: running the install scripts, and Windows.

### 2026-12-30T14-01-49: REJECT: Module 1 for .NET 11 (#23), Scalar change missing from the slides and unexplained in Lab 3
**By:** Lead
**Status:** Superseded by Lead's #23 APPROVE of 2026-12-30T14-24-50, below. #23 is approved and closed.
**References:** #23, #29, #30, Docs, Tester, Security
**Why:** Verdict: REJECT for #23 as submitted. The Module 1 concepts page itself needs no change.

Chris's comments on #23 ask for the new Scalar call, with a short explanation, in Labs 1 and 3, the Module 1 concepts page and slides, the wrap-up review and the snapshots. Two places are missing:
1. Module 1 slides still show `app.MapScalarApiReference();`: docs/slides/module-1.html line 201, docs/slides/print-all.html line 249, and slide 10 of docs/slides/pptx/module-1.pptx. #29 and #30 do not mention this call.
2. docs/module-3-security/lab.md lines 599-601 have the new call but no explanation.

Clears when the slides show the decided call with a short explanation and Lab 3 has one too. For the slides, it also clears if Chris moves that item to #29 and #30 and it is written there.

Checked and correct: OpenAPI generation since .NET 9, and 3.2 by default in .NET 11 against 3.1 in .NET 10 (Microsoft Learn); Lab 1 pins equal checkpoint-1.

Under reviewer lockout, Docs does not author the next revision.

### 2026-12-30T14-01-52: APPROVE: Module 2 concepts page for .NET 11 (#24)
**By:** Lead
**References:** #24, Docs, Tester
**Why:** Verdict: APPROVE for the diff to docs/module-2-data/concepts.md. No changes required. Tester's lab verdict is separate.

Evidence: the migration class naming matches Microsoft's EF Core 11 breaking-changes page. Built-in validation is dated to .NET 10, which matches the release notes. The DbContext now equals checkpoint-2. Lab 2's EF Core pins equal checkpoint-2.

Closing: the "Lab 2 produces a working database" criterion rests on Tester's walk.

Outside the request: line 57 says decimal ordering and comparisons do not translate on SQLite. Microsoft's current provider page says EF Core does translate them; DateTimeOffset is still not translated. This text predates the change.

### 2026-12-30T14-01-55: APPROVE: Module 4 concepts page, unchanged, for .NET 11 (#26)
**By:** Lead
**References:** #26, Docs, Tester
**Why:** Verdict: APPROVE. docs/module-4-production/concepts.md has no diff and needs none: it names no .NET version or package pin, and its code agrees with checkpoint-4 apart from shortened excerpts. Tester's lab verdict is separate.

The issue's HTTP span tag sentence is in Lab 4 line 302 and matches Microsoft's ASP.NET Core 11 breaking-changes page. Lab 4 pins equal checkpoint-4, and the lab and the checkpoint both have four tests.

Closing: both done criteria are met by comparison. Close after Tester's lab verdict and the commit.

### 2026-12-30T14-01-59: APPROVE: Module 5 concepts page for Aspire 17 (#27); Lab 5 still fits its slot by judgment
**By:** Lead
**References:** #27, Docs, Tester, Backend
**Why:** Verdict: APPROVE for the diff to docs/module-5-shipping/concepts.md. No changes required. Tester's lab verdict is separate.

Evidence: every C# line on the page is in checkpoint-5, including the AppHost. The template commands match setup.md and Lab 5. The LocalRegistry text matches Microsoft Learn. NuGet lists 17.0.2 as the newest Aspire.Cli version.

Pacing: fits by judgment, not by a timed run. The slot is 55 minutes: 20 concepts plus the 30-minute lab. The lab removes the AppHost reference step and adds two flags, one publish option and stopping the AppHost. Doing every step (about 40 minutes) overruns by about 5, as before, and the existing cut order covers it. docs/schedule.md needs no change.

Closing: "Lab 5 gives a running dashboard and container" rests on Tester's walk.

Outside the request, both older text and awaiting Chris:
- Line 154 says every response has api-supported-versions. Tester's history records that output-cache hits do not.
- Line 164 says the README has the azd commands. It has none.

### 2026-12-30T14-02-02: REJECT: wrap-up pages (#28), two recap statements contradict checkpoint-5
**By:** Lead
**Status:** Replaced by Lead's #28 APPROVE of 2026-12-30T15-01-15, below. Earlier status, no longer current: Replaced by Lead's #28 REJECT of 2026-12-30T14-24-45, below. Both recap statements are cleared, and the repo became public on 2026-12-30. #28 is still REJECTED, because of the Bluesky link.
**References:** #28, Docs, Backend
**Why:** Verdict: REJECT for docs/wrap-up. #28 says the recap must match checkpoint-5. The annotated Program.cs does; two explanations in review.md do not.

1. Line 99, "They share a tag so one eviction clears both": ProductEndpoints.cs calls both IOutputCacheStore.EvictByTagAsync and HybridCache.RemoveByTagAsync on every product write. Module 4 concepts line 71 also says they are separate stores. Clears when the page says each cache is evicted by its own call.
2. Line 101, "Why the notifier is out of process": OrderReadyNotifier is a BackgroundService inside the API process. Clears when the page says it runs outside the request, not outside the process.

Both sentences are older than this change, but the done criterion covers them.

Links: the three release-notes links and the other public links in resources.md work. The repo and issues links (lines 12 and 65) return 404 when signed out because the repo is private. The URLs are right, so the page needs no change for them, but "every link works" is not met until Chris makes the repo public or changes the criterion.

#28 cannot close. Under reviewer lockout, Docs does not author the next revision.

### 2026-12-30T14-03-00: APPROVE: Module 3 docs for .NET 11 (#25), with the staff wording and wrap-up auth text
**By:** Security
**References:** #25, #20, #22, Docs, Tester, Lead
**Why:** Verdict: APPROVE for Docs' uncommitted diff to docs/module-3-security/lab.md, the staff row in docs/welcome/welcome.md and the auth parts of docs/wrap-up/review.md. No changes required.

Evidence, from following Lab 3 from checkpoint-2 with the code taken from the pages (SDK 11.0.101, dotnet-ef 11.0.1):
- Pins and all other packages equal net11-checkpoint-3. The finished code matches the checkpoint in all 12 files compared, ignoring comments and using order; the only difference is a parameter name in OwnsOrderHandler.
- NU1903: appears after the JwtBearer command, for Microsoft.Bcl.Cryptography 10.0.2 (transitive, GHSA-jhxf-6qff-p2jg, high). The System.IdentityModel.Tokens.Jwt 8.26.0 command moves it to 10.0.16 and no vulnerable packages remain. The note does not tell attendees to ignore the warning.
- AddIdentity generates the same migration as the checkpoint apart from its ID. Leaving out the AddAuthentication line gives the error the lab quotes.
- All three seeded users sign in after the lab, with the claims the page describes. The Step 6 results match, including 429 after two wrong passwords.
- Staff wording matches the code: staff read and advance any order and get 403 when placing one.

Advisories, none asked for by #25 or a team decision:
1. New text: the `table "Customers" already exists` pitfall fits attendees who generated InitialCreate themselves. Someone who started Lab 3 from checkpoint-2 and then switches to checkpoint-3 sees `table "AspNetRoles" already exists`. The cause and fix are the same.
2. Existing text, same on .NET 10: the IDX10653 pitfall covers only keys of 1 to 15 bytes. Keys of 16 to 31 bytes give IDX10720, and an empty key gives IDX10703 and a 500 on every request tried. 32 bytes works.
3. New text: the wrap-up comment "only for Identity's /login" leaves out /refresh, which the concepts page includes.
4. Existing text: the wrap-up says the notifier is "out of process". It is a BackgroundService inside the API process.

Not tested: HTTPS, the .http file in an HTTP client, Windows, the rendered site.

### 2026-12-30T14-08-06: REJECT: Module 1 .NET 11 docs (#23); Module 1 slides keep the old Scalar call and Lab 3 has no explanation of the new one
**By:** Tester
**Status:** Superseded by Tester's final Phase 4 APPROVE of 2026-12-30T14-36-01, below. #23 is approved and closed.
**References:** #23, #29, #30, Docs, Lead, Security
**Why:** Verdict: REJECT for #23. Docs authored the change, so Docs does not author the revision.

The issue's comment asks for the new `MapScalarApiReference` call "with a short explanation" in the code in Labs 1 and 3, the Module 1 concepts page and slides, and the wrap-up review. Chris's decision of 2026-12-30 says it goes everywhere the call is taught. Two places do not meet that:
1. Module 1 slides still show `app.MapScalarApiReference();`: docs/slides/module-1.html line 201, docs/slides/print-all.html line 249, docs/slides/pptx/module-1.pptx.
2. Lab 3 (docs/module-3-security/lab.md, Step 5 pipeline) has the new call but no explanation, and leaves out the comment that the checkpoint's Program.cs has above it.

Clears when: Lab 3 explains the two options in a line or comment, and the slides show the final call with a short explanation. For the slides, Chris can instead move that part to #29 and #30; neither mentions Scalar today.

Everything else in #23 holds. Lab 1 was followed from net11-start: pins match checkpoint-1, the document is OpenAPI 3.2.0, all module-1.http requests give the listed results, and the rendered Scalar page shows Get a single product with 200 and 404 and no toolbar, popup or client link.

### 2026-12-30T14-08-12: APPROVE: setup and prerequisites (#22, those two pages only) and the lab changes for #24, #25, #26 and #27
**By:** Tester
**References:** #22, #24, #25, #26, #27, Docs, Lead, Security
**Why:** Verdict: APPROVE, no changes required, for docs/setup.md and docs/prerequisites.md (#22), the Lab 2 to Lab 5 pages (#24 to #27) and the .gitignore line. Lead's review of the concepts, shared and wrap-up pages and Security's review of Module 3 are separate, so this alone does not close any issue.

Evidence: one continuous walkthrough of Labs 1 to 5 from net11-start in a scratch clone, on SDK 11.0.101, macOS arm64, using only code and commands from the pages.
- #22: setup and prerequisites commands work, the no-.NET-11 message matches, the Aspire install commands match aspire.dev, and an existing dotnet-ef 10 is updated to 11.0.1 by the documented command. The site builds with 0 errors and 0 warnings.
- #24: pins match checkpoint-2, and the migrations create a working, seeded database.
- #25: pins match checkpoint-3, and all three seeded users sign in.
- #26: pins match checkpoint-4, and 4 of 4 tests pass.
- #27: `dotnet run` and `aspire run` both start the AppHost; api and payments are Running and Healthy; traces cross both services and are named as the lab says; the container serves the menu on aspnet:11.0. The API's packages match checkpoint-5.

#27's "still fits its slot" was judged by reading: the lab has fewer commands than before. It was not timed with a person. The install scripts were not run. Windows, Linux and Podman were not tested.

Found outside these issues, for Chris: the using list in Lab 2 Step 3 includes `Roastery.Api.Domain`, which does not exist until Step 5, so the project fails to build with CS0234 in Steps 3 and 4. The line predates this change.

### 2026-12-30T14-24-45: REJECT: wrap-up pages (#28), the Bluesky link in resources.md leads to no profile
**By:** Lead
**Status:** Replaced by Lead's #28 APPROVE of 2026-12-30T15-01-15, below. It cleared because Chris restored his Bluesky handle woodruff.dev, without a text revision. Earlier status, no longer current: Still REJECTED. The Bluesky link points to a missing profile and is waiting for Chris. #28 stays open.
**References:** #28, #22, Docs, Backend
**Why:** Verdict: REJECT for docs/wrap-up. #28 requires that every link works, and one does not.

docs/wrap-up/resources.md line 63 links to https://bsky.app/profile/woodruff.dev. The page answers 200, but Bluesky's public API says "Unable to resolve handle" and "Profile not found", and woodruff.dev has no _atproto DNS record or /.well-known/atproto-did file. The same API calls find bsky.app and cwoodruff.bsky.social. Whether the second account is Chris's was not confirmed. docs/retype.yml line 28 has the same link.

Correction: Lead's 2026-12-30T14-02-02 entry said the other public links work. That missed this one. The link is older than this change.

Clears when line 63 points to a Bluesky profile that resolves, or is removed. retype.yml line 28 needs the same change. Chris has to supply the handle or restore woodruff.dev as one.

Both earlier rejection reasons are cleared: review.md now names the two eviction calls, matching ProductEndpoints.cs, and says the notifier is a BackgroundService inside the API that runs outside the request. The annotated Program.cs still matches src, which is identical to net11-checkpoint-5.

Links: the repo and issues pages return 200 signed out, and the repo is public. Every other web link in resources.md returns 200, and the #validation-support-in-minimal-apis anchor exists. The mailto address was not tested.

#28 cannot close.

### 2026-12-30T14-24-50: APPROVE: Module 1 for .NET 11 (#23), revised slides and Lab 3 comment
**By:** Lead
**References:** #23, #29, #30, Backend, Docs, Tester
**Why:** Verdict: APPROVE for Lead's part of #23: Module 1 slide 10 in all three files, the Module 1 concepts page and the Scalar comment in Lab 3. No changes required. This replaces Lead's rejection of 2026-12-30T14-01-49. Tester's verdict on the lab steps is separate.

- Slides: module-1.html and print-all.html have the same slide, and the PPTX has the same code lines. Each option has a short explanation beside it.
- Lab 3: the comment above the call says what is hidden (toolbar, sign-up popup, link to the hosted client). It meets "with a short explanation, in the code in Labs 1 and 3", and it is the same comment as in checkpoint-3. No separate sentence is needed.
- Rendered in Chrome at 1280 wide: the slide fits in module-1.html, and in a scratch copy of print-all.html holding only that slide.

PPTX, judged from the file only: the zip and slide XML are valid, only slide10.xml changed, and by the stored positions the code box, caption and footer do not overlap. Not judged: how it looks, real font widths, or whether PowerPoint opens it without a repair prompt. #30 requires opening every changed deck in PowerPoint.

The slide title still says "OpenAPI in .NET 10". #23 covers the lab and concepts pages; the version text in the decks is in #29 and #30.

Closing: #23 can close once this is committed and Tester approves the lab.

### 2026-12-30T14-24-54: APPROVE: later page edits for #22, #24 and #27; earlier approvals of #22, #24, #26 and #27 still hold
**By:** Lead
**References:** #22, #24, #26, #27, Docs, Tester
**Why:** Verdict: APPROVE, no changes required, for the later edits outside the labs. Lead's approvals of #22, #24, #26 and #27 still hold. Tester reviews the lab edits and .http files separately.

- #22, prerequisites.md: letos.org works and says Letos was formerly SQLiteStudio.
- #22, setup.md: the AspNetRoles addition agrees with the case Security reported in the #25 verdict. The error was not reproduced here.
- #24, module-2-data/concepts.md: Microsoft's SQLite limitations page says decimal comparison and ordering are translated and DateTimeOffset is not.
- #26: module-4-production/concepts.md still has no diff.
- #27, module-5-shipping/concepts.md: in a scratch run of the API, the first GET of /api/v1/products and /api/v1/products/1 had api-supported-versions: 1, 2, and the cached repeats had an Age header without it. The Asp.Versioning.Http 10.2.3 pin equals the csproj. The sentence saying the README has the azd commands is gone.
- A scratch copy of the site builds with Retype: 22 pages, 0 errors, 0 warnings.

Closing: each can close once committed, if Tester approves the lab edits for #24, #26 and #27.

The dead Bluesky link in retype.yml line 28 is not part of #22's tasks or done criteria. It is tracked in the #28 rejection.

### 2026-12-30T14-36-01: APPROVE: final Phase 4 lab review for #22, #23, #24, #25, #26 and #27
**By:** Tester
**References:** #22, #23, #24, #25, #26, #27, #29, #30, Docs, Backend, Lead, Security
**Why:** Verdict: APPROVE for #22, #23, #24, #25, #26 and #27 on the uncommitted net11 working tree. No changes required. This replaces Tester's #23 rejection of 2026-12-30T14-08-06. The issues can close once the changes are committed.

Scope: only the changes made since Tester's last review were run again. The rest relies on the earlier verdicts.

Evidence, SDK 11.0.101 and dotnet-ef 11.0.1, macOS arm64, code taken from the pages:
- #23: the Lab 3 comment and Scalar call are the same as in Program.cs. module-1.html, print-all.html and slide 10 of module-1.pptx show the same call with a short explanation. The "OpenAPI in .NET 10" slide title remains; #29 and #30 cover it.
- #24: from net11-checkpoint-1, Lab 2 builds with 0 errors and 0 warnings after each code change in Steps 1 to 5 (Step 6 has no code). All module-1.http and module-2.http requests give the listed results. Registering EfProductCatalog as a singleton stops the app with "Cannot consume scoped service".
- #25: Lab 3 on the same database, which already held Kenya AA: the staff create of Rwanda Nyungwe returns 201. Keys of 1 and 15 bytes give IDX10653, 16 and 31 give IDX10720, empty or missing gives IDX10703, 32 works. A Lab 2 database fails at checkpoint-2 and checkpoint-3 on Customers; a checkpoint-2 database with the attendee's own AddIdentity fails at checkpoint-3 on AspNetRoles.
- #26: with every charge failing, one order makes 4 attempts and returns 500. At the default 30% rate, 299 of 300 orders sent one at a time returned 201 and 1 returned 500. The calculated rate is 0.3^4, 1 in 123.
- #27: Lab 5 Steps 1 and 4 from net11-checkpoint-4: Asp.Versioning.Http 10.2.3 installs, `dotnet test ../Roastery.Tests` from src/Roastery.Api passes 4 of 4, and api-supported-versions is on first responses and missing on cached ones.
- #22: the site builds with 22 pages, 0 errors, 0 warnings.
- API package pins in the labs match all five checkpoints. git status shows only docs/, the two .http files, .gitignore and .squad.

Not run this time: the AppHost, dashboard and container (run in the previous review), the full Lab 4 walk, the "fail closed" block in Lab 3, slides rendered on screen or opened in PowerPoint, the .http files in an editor's HTTP client, Windows, Linux and Podman.

### 2026-12-30T14-49-54: Slides, Bluesky handle and live-site timing
**By:** Chris Woodruff
**References:** #28, #29, #30, #37
**Why:** Decided by Chris on 2026-12-30: (1) fix the three older slide problems: code cut off at 1280x720 (module-1 slide 4, module-2 slide 8, module-4 slide 9, module-5 slide 8, and module-1 slide 9 in print-all), docs/slides.md describing a removed build script, and the test command on module-4 slide 10. (2) His Bluesky handle is woodruff.dev. (3) Commit and push Phase 5 and Phase 6 once approved. (4) Don't publish the live site until it is updated for .NET 11.

### 2026-12-30T14-50-48: REJECT: HTML slide decks (#29), three changed slides lose code when printed
**By:** Lead
**Status:** Replaced by Lead's #29 APPROVE of 2026-12-30T15-01-08, below.
**References:** #29, #30, Docs, Backend
**Why:** Verdict: REJECT for Docs' uncommitted docs/slides/*.html on net11.

#29 requires that changed slides still fit when rendered. On screen they do. In the PDF that Chrome prints at its default US Letter portrait, code is cut off at the right edge of the panel. print-all.html exists for that PDF, and docs/slides.md documents it.
1. module-5 slide 4 (AppHost), in module-5.html and print-all.html: the payments AddDotnetProject line loses the end of its path. It fit before this change.
2. module-2 slide 3 (DbContext): print-all.html loses the end of the class line and of the ApplyConfigurationsFromAssembly line; module-2.html loses the end of the class line. It fit before.
3. module-4 slide 4 (output caching), in module-4.html and print-all.html: the new CacheOutput line loses the end of its comment, "not the group". In print-all.html this line is cut in landscape too. The slide's .Expire line was already cut in print-all.html before.

Clears when all code on the ten changed slides is visible in the default Letter portrait PDF of each deck and of print-all.html, and still fits at 1280x720 and 1920x1080, with print-all.html still identical to the decks. Breaking the long lines is one way.

Everything else asked for is met: title, staff wording, Scalar call, no stale version text, AddDotnetProject code equal to src, print-all.html identical to the 61 deck slides, only ten slides changed, no overflow on them on screen at either size.

Cut off before this change, on slides this change does not touch, so not a breach of #29: at 1280x720, module-1 slide 4, module-2 slide 8, module-4 slide 9, module-5 slide 8 and, in print-all.html, module-1 slide 9, module-2 slide 8 and module-4 slide 9; in print, print-all.html module-1 slide 9, module-2 slide 8 and module-4 slides 5 and 9. The build-script text in docs/slides.md and plain `dotnet test` on module-4 slide 10 are not breaches either.

Under reviewer lockout, Docs does not author the next revision.

### 2026-12-30T14-50-52: APPROVE: PowerPoint deck files as submitted (#30); #30 cannot close
**By:** Lead
**Status:** Replaced by Lead's #30 APPROVE of 2026-12-30T15-01-12, below, which covers the revised files. #30 is still open.
**References:** #30, #29, Docs
**Why:** Verdict: APPROVE for Docs' uncommitted docs/slides/pptx/*.pptx on net11, files only. No changes required to them as they match the HTML submitted with them.

#30 cannot close:
- "Opens without a repair prompt" is not met yet. Chris has to open the five changed decks (welcome, module-1, module-2, module-4, module-5) in PowerPoint.
- #29, which blocks it, is rejected. If its revision changes slide text or code line breaks, the PPTX needs the same change and this approval no longer covers those slides.

Evidence: in all six decks, slide text, code lines and speaker notes equal the HTML (kickers are in capitals and blank code lines hold a space, as before). Only the slides changed in the HTML have changed parts. Zip, XML, relationships and content types are valid, no new XML structures were added, and python-pptx opens every deck. By calculation from Consolas character width and the stored box sizes, the longest code line (101 characters) and the tallest block (15 lines) fit.

Not verified: how the slides look. Quick Look produced no images, and PowerPoint was not started.

### 2026-12-30T15-01-08: APPROVE: HTML slide decks and docs/slides.md (#29), revised by Backend
**By:** Lead
**References:** #29, #30, Backend, Docs
**Why:** Verdict: APPROVE for the uncommitted docs/slides/*.html and docs/slides.md on net11. No changes required. This replaces Lead's #29 REJECT (47c55f76-492b-44e0-ade3-f4b0e69ebb4d). #29 can close once this is committed.

Clearing conditions met, checked in headless Chrome with Lead's own scripts:
- In the Letter portrait PDF of all six decks and print-all.html, every code line is complete; same in landscape. Page counts are unchanged.
- At 1280x720 and 1920x1080, none of the 61 slides overflows, in the decks or print-all.html. This includes the older clipped slides. All code slides were viewed at 1280x720 and clear the footer.
- print-all.html is identical to the 61 deck slides.

Also checked:
- The CSS rule is the same in all seven files; module-3.html has no other change and all its slides fit.
- The re-broken C# has only line-break changes. The AppHost code equals src and the DbContext class equals the concepts page, ignoring whitespace. Compiling six of the seven re-broken snippets alone gave only missing-name errors, no syntax errors; the seventh is the AppHost code.
- Module-4 slide 10 gives the same test command as Lab 4.
- docs/slides.md: no reference to build.py remains, and its statements about the three copies, repeated CSS, line length and logo places match the files.

Not checked: dark theme, other browsers, A4 paper.

### 2026-12-30T15-01-12: APPROVE: revised PowerPoint deck files (#30); #30 stays open until Chris opens them in PowerPoint
**By:** Lead
**Status:** Approved as files only. #30 stays open until Chris opens the decks in PowerPoint.
**References:** #30, #29, Backend
**Why:** Verdict: APPROVE for the uncommitted docs/slides/pptx/*.pptx on net11, files only. No changes required. This replaces Lead's earlier #30 approval (ecf2166f-4ffa-4fed-9881-90c643cbcee4), which covered the files before Backend's revision.

#30 cannot close: "opens without a repair prompt" is not met until Chris opens welcome, module-1, module-2, module-4 and module-5 in PowerPoint.

Evidence: in all six decks, slide text, code line breaks and speaker notes equal the HTML (kickers in capitals and a space in blank code lines, as before). Changed slides are the same as in the HTML: welcome 1 and 5; module-1 9 and 10; module-2 2, 3, 6 and 8; module-4 4, 5, 9 and 10; module-5 4, 7 and 10. module-3.pptx is unchanged. Zip, XML, relationships and content types are valid, no new XML structures, and python-pptx opens every deck. By the stored box sizes and estimated font widths, the text fits; the tallest code panel (module-2 slide 3) ends above the footer.

Not verified: how the slides look, because nothing here could render them.

### 2026-12-30T15-01-15: APPROVE: wrap-up pages (#28), the Bluesky link works again
**By:** Lead
**References:** #28, Docs, Backend
**Why:** Verdict: APPROVE for docs/wrap-up, including the uncommitted resources.md. No changes required. This replaces Lead's #28 REJECT of 2026-12-30T14-24-45. #28 can close once resources.md is committed.

Clearing condition met: Bluesky's public API resolves woodruff.dev to did:plc:7iqavrhpeznxztbhopzuhxlz, display name "Chris Woody Woodruff". The _atproto DNS record holds the same DID, and the DID record names at://woodruff.dev. resources.md line 63 and retype.yml line 28 both link to that profile.

Other links: every web link in docs/wrap-up returns 200, the validation anchor exists, and the internal link's target file exists. The .NET 11, ASP.NET Core, EF Core 11 and Aspire 17 release notes are linked.

Recap: review.md is unchanged since ac5cfcc. Its annotated Program.cs matches src apart from marked abbreviations, and src is identical to net11-checkpoint-5.

Not tested: the mailto address.

### 2026-12-30: Commit and push approved Phase 7 fixes; the release itself still needs Chris's explicit go-ahead
**By:** Chris Woodruff
**References:** #37
**Why:** Decided by Chris on 2026-12-30: commit and push Phase 7 fixes once they are approved. The release itself (merging to main, moving the public tags and publishing the site) still needs his explicit go-ahead.

## Governance

- All meaningful changes require team consensus
- Document architectural decisions here
- Keep history focused on work, decisions focused on direction

## Active Decisions (continued)

### 2026-12-30T15-15-01: REJECT: README for .NET 11 (#31), plain `git fetch` does not always bring the net10-* tags
**By:** Lead
**Status:** Superseded by Lead's #31 APPROVE of 2026-12-30T15-18-15, below.
**References:** #31, #37, Docs
**Why:** Verdict: REJECT for Docs' uncommitted README.md on net11. #31 cannot close yet.

Required change, README lines 82-83: "If Git cannot find these names, run `git fetch` first." This fails for clones made before the last tag sync on 2026-10-24. Git's plain fetch brings only tags whose commits are already local or arrive with a branch, and the net10-* tag commits are on neither main nor net10. Reproduced on a scratch local remote with the repo's own earlier tag commits (start a2c3a14, checkpoint-1 2640d95, checkpoint-5 2d38a34): after `git fetch`, exit 0, there were no net10-* tags and `git checkout net10-start` failed. `git fetch --tags --force` brought all six and the checkout worked.

Clears when the command given there brings net10-* to such a clone. Smallest fix: replace `git fetch` with `git fetch --tags --force`.

Everything else in #31 is met: title equals the #10 decision; stack, SDK link and prerequisites match src, setup.md and prerequisites.md; the `--tags --force` explanation is correct in simulation (moved tags replaced, a local-only tag, branches, commits and an edited file untouched; without --force, exit 1); every remaining ".NET 10" is deliberate. On net11-checkpoint-5, the Quick start run commands worked on SDK 11.0.101 and 4 of 4 tests passed.

No objection to describing the tags as .NET 11 code before #37: the text reaches main with the release. #37 must move the tags in the same step as the merge.

Under reviewer lockout, Docs does not author the next revision.

### 2026-12-30T15-15-04: APPROVE: conference abstract renamed and updated (#32)
**By:** Lead
**Status:** Replaced by Lead's #32 APPROVE of 2026-12-30T15-18-22, below, which covers the revised text.
**References:** #32, #10, Docs
**Why:** Verdict: APPROVE for the uncommitted abstracts/Minimal APIs with ASP.NET Core in .NET 11 Workshop.md on net11. No changes required. #32 can close once this is committed.

- The file name uses the new title's wording and, like the old name, leaves out "Building Secure and Scalable".
- Exactly the four .NET 10 references changed, on four lines. The opening sentence equals docs/introduction.md. The short version is 75 words.
- Chris confirmed that no conference holds the old text, so there is nothing to resubmit.

Older abstract claims that do not match the workshop, for Chris. None breaches #32, which covers only the title and .NET 10 references:
- Wrong: Postman to bring and as a learning point; SQLite to install (prerequisites.md says no separate install); unit tests (only integration tests exist).
- Outdated: Aspire only as a look ahead. Lab 5 builds and runs the AppHost and a container. Cloud deployment is still a look ahead.
- Not wrong: full CRUD. Products have create, read, update and delete.

### 2026-12-30T15-18-15: APPROVE: README for .NET 11 (#31), revised by Backend
**By:** Lead
**References:** #31, #37, Backend, Docs
**Why:** Verdict: APPROVE for the uncommitted README.md on net11. No changes required. This replaces Lead's #31 REJECT (fd1f9de2-c6e6-485c-96a1-246c9f07ed29). #31 can close once this is committed.

Clearing condition met: lines 83-84 now give `git fetch --tags --force`. In the earlier simulation, that command brought all six net10-* tags to a clone with the older tags, and `git checkout net10-start` then worked. The rest of the README is as reviewed before. It agrees with docs/setup.md on the tag names, the update command for older clones, the return to main and the prerequisites.

The statements about start and checkpoint-* become true with #37, which must move the tags in the same step as the merge.

### 2026-12-30T15-18-18: APPROVE: docs/setup.md follow-up to #22, older clones and returning from a checkpoint
**By:** Lead
**References:** #22, #31, #37, Backend
**Why:** Verdict: APPROVE for the uncommitted docs/setup.md on net11. No changes required. #22 is already closed and stays closed.

- Older clones: the new paragraph gives `git fetch --tags --force`, the same as the README, and its reason is correct. It becomes true with #37, like the README text.
- `git switch my-roastery`: Lab 1 creates that branch. In a scratch clone it worked after a stash and two checkpoint checkouts in a row, where `git switch -` fails.
- `git switch main` after the finished-solution check worked and matches the README.
- No `git switch -` remains in docs/*.md, the README or the HTML slides.
- A scratch copy of docs builds in Retype: 22 pages, 0 errors, 0 warnings.

### 2026-12-30T15-18-22: APPROVE: revised conference abstract (#32)
**By:** Lead
**References:** #32, Docs
**Why:** Verdict: APPROVE for the revised, uncommitted abstracts/Minimal APIs with ASP.NET Core in .NET 11 Workshop.md on net11. No changes required. This replaces Lead's earlier #32 approval (d4518a8c-be43-45b3-bd4c-5c90c8312c09), which covered the text before this revision. #32 can close once this is committed.

- Postman, the SQLite install and unit tests are gone. The Bring line matches the required tools in prerequisites.md, and Docker or Podman is recommended there too.
- Both versions now say that attendees run the API under Aspire and that cloud deployment is a look ahead. They do not contradict each other, Lab 5 or docs/introduction.md.
- Full CRUD is unchanged and correct for products. The short version is 78 words, against its "~75 words" label.

Advisory: "with .NET Aspire and container images" in the last bullet would be more concrete than "modern deployment patterns" and match Lab 5. The current wording is not wrong, because Module 5 covers deployment options.

### 2026-12-30T15-26-16: REJECT: release verification of the site, slides and written materials (#35)
**By:** Tester
**Status:** Superseded by Tester's #35 APPROVE of 2026-12-30T15-30-04, below.
**References:** #35, #36, #37, Docs, Lead
**Why:** Verdict: REJECT for #35 at net11 ae772fa. The .NET 11 version text is clean, but five mismatches remain in docs.

Required fixes:
1. Callouts: 34 on 12 pages are written "!!! type Title" with a space. Retype 4.6.0 then ignores the type and prints the word in the title ("warning Short on time?") with an info icon. "!!!warning Title" renders correctly in a scratch build. Example: docs/module-5-shipping/lab.md:12. The live site has the same fault; the build gives no warning.
2. docs/index.md:38 says stretch-goal solutions live in the repo. None were found, and docs/wrap-up/resources.md:12 says they are left for the attendee to build.
3. docs/module-2-data/lab.md:589 links to #concurrency-tokens on the EF Core SQLite limitations page. That anchor does not exist, and the page has no trigger example.
4. docs/module-4-production/lab.md:48 calls HybridCache the first cut on the schedule. docs/schedule.md puts it third, after Lab 5 versioning and the container build.
5. docs/module-4-production/concepts.md:130 adds Microsoft.Extensions.Http.Resilience with no version; Lab 4 and net11-checkpoint-4 use 11.1.0.

Passed: Retype build 22 pages, 0 errors, 0 warnings; 660 unique internal links and anchors on the built site, none broken; every .NET 10 mention in the shipped material is deliberate; every --version value in the labs equals its checkpoint; print-all's 61 sections are identical to the decks; PPTX slide text, code lines and notes equal the HTML; title and .NET 11 label agree; every external URL returned a real page signed out.

For #37: public start and checkpoint-1..5 still hold .NET 10 code. The six net11-* snapshots still carry old README, docs, http/module-3.http and http/module-5.http, so sync them before moving the tags. The GitHub repo description still says "Web APIs with ASP.NET 10".

Clears when the five fixes are made and the site is rebuilt and rechecked.

### 2026-12-30T15-30-04: APPROVE: re-review of the site, slides and written materials (#35), revised by Backend
**By:** Tester
**References:** #35, #36, #37, Backend
**Why:** Verdict: APPROVE for the uncommitted docs changes on net11 (base ae772fa). This replaces Tester's #35 REJECT (e3a3d5f6-3d56-4514-ad4e-a063704e9656). #35 can close once the changes are committed.

- Callouts: all 37 in the rebuilt site have the type given in the source, with the matching colour, checked in headless Chrome. No type word appears in a title. The nine former note callouts are info.
- docs/index.md:38 now agrees with docs/wrap-up/resources.md:12: stretch goals are left for the attendee to build.
- docs/module-2-data/lab.md:589 links to an anchor that exists, and that page supports the sentence: SQLite has no database-generated tokens. docs/module-2-data/concepts.md:216 agrees with it.
- docs/module-4-production/lab.md:48 says "first cut in this lab", which matches docs/schedule.md.
- docs/module-4-production/concepts.md:130 pins 11.1.0, the same as Lab 4 and net11-checkpoint-4.
- Rebuild: 22 pages, 0 errors, 0 warnings; 660 unique internal links and anchors, none broken.
- git diff shows only these edits in 13 docs files, plus Backend's history and the lockout record. Slides, PPTX, README, abstract, http and src are unchanged, so the results from the first pass still apply to them.

For #37, unchanged: sync README, docs and http into the six net11-* snapshots before moving the tags, and update the GitHub repo description.

### 2026-12-30T15-36-55: Release verification: snapshot sync REJECT (stale, re-copy), #33 REJECT (needs Chris on the later-SDK criterion), #34 REJECT (two doc defects)
**By:** Tester
**Status:** All three REJECTs are superseded. Snapshot sync and #34: by Tester's APPROVE of 2026-12-30T15-41-52, below. #33: by Chris's decision of 2026-12-30T15-42-38, below, to release without the later-SDK check; that check was not done and is tracked in #40.
**References:** #33, #34, #37, Docs, Lead
**Why:** Tested the synced snapshot working trees (net11 docs at ae772fa) on 2026-12-30.

SYNC: REJECT for now. All 52 synced files equalled ae772fa in all six worktrees, the old abstract was deleted, nothing under src changed except src/README.md, and there were no ignored files. During the run net11 moved to fbafe35 (c27e0d9), so 13 docs files are stale in every worktree. Copy docs/ again, rerun the hash comparison, then commit. The c27e0d9 changes are callout markup, wording and one version pin in Module 4 concepts; http, src, abstracts and README are unchanged, so the runtime results still apply.

#33: REJECT, on one criterion only. No 11.0 SDK later than 11.0.101 exists (official metadata last modified 2026-12-08), so the global.json roll-forward build could not be done. NOT met; Chris decides whether to release without it. Everything else is met in a Linux container with only SDK 11.0.101: 0 errors at all six snapshots, 4 of 4 tests at checkpoint-4 and checkpoint-5, no net10.0 or 10.0.x in src, all pins match the plan. Only warning: NU1903 YamlDotNet 18.1.0 (AppHost, checkpoint-5). ACCEPT: 17.0.2 is the newest Aspire on NuGet, the AppHost is not deployed, and Lab 5 explains it.

#34: REJECT, two doc defects. All runtime checks passed.
1. docs/setup.md:134 (Docs). The setup page runs the finished API at checkpoint-5, which leaves src/Roastery.Api/roastery.db. Lab 2 Step 1 (docs/module-2-data/lab.md:162, dotnet ef database update) then fails with 'table "Customers" already exists'. Reproduced. Fix: tell readers to delete roastery.db* after exploring. The warnings at setup.md:88 and lab.md:598 cover only switching to a checkpoint and should cover this case too.
2. docs/module-4-production/lab.md:22 (Docs). It says http/module-4.http targets /api/v1 and to drop the /v1 segment. The file uses unversioned routes and works unchanged at checkpoint-4; it returns 404 on main and checkpoint-5. The note should say the reverse.

After the fixes: copy docs again, then recheck the sync and these two passages.

### 2026-12-30T15-41-52: Re-review: APPROVE the net11 doc fixes and the snapshot sync for commit; APPROVE #34; #33 still waits for Chris
**By:** Tester
**Status:** The approvals stand. The open #33 criterion was settled by Chris's decision of 2026-12-30T15-42-38, below.
**References:** #33, #34, #37, Backend, Lead
**Why:** Re-reviewed on 2026-12-30: net11 working tree on top of fbafe35. Replaces the sync and #34 REJECT verdicts from the earlier release verification.

SYNC and FIXES: APPROVE to commit both. All 52 files under docs, http, abstracts, README.md, src/README.md and .gitignore match the net11 working tree in all six worktrees. The old abstract is deleted, nothing else changed, no ignored files. Approval covers this text only: if net11 changes under those paths before the commit, copy and compare again.

#34: APPROVE. Both defects are fixed.
1. Database left by the finished app: in a scratch clone I ran setup.md with the finished API, used its new cleanup commands, then did Lab 1 from the new start snapshot and Lab 2 Step 1. dotnet ef database update succeeded, and the app seeded 5 products, 2 customers and 2 orders. The README Quick start has the same cleanup commands.
2. Lab 4 note: module-4.http works as shipped at checkpoint-4. At checkpoint-5 its product and order requests return 404, and work after the /api/v1 change the note describes.
The other #34 checks passed in the earlier run and were not repeated; src and http have not changed since.

#33: unchanged. No 11.0 SDK later than 11.0.101 exists, so that criterion is NOT met. Chris decides.

### 2026-12-30T15-42-38: Release without a later-SDK check; Windows checks outside Phase 7
**By:** Chris Woodruff
**Status:** Current. The separate release go-ahead it asks for was given in the entry of 2026-12-30T15-46-49, below.
**References:** #32, #33, #37, #39
**Why:** Decided by Chris on 2026-12-30: release the .NET 11 edition without testing an 11.0 SDK later than 11.0.101, the current version; that check has its own issue outside Phase 7. Windows checks moved to #39, also outside Phase 7. The abstract's last bullet says "with .NET Aspire and container images". This is not the release go-ahead: merging to main, moving public tags and publishing (#37) still need his explicit approval.

### 2026-12-30T15-46-49: Release go-ahead for the .NET 11 edition (#37)
**By:** Chris Woodruff
**References:** #36, #37
**Why:** On 2026-12-30 Chris explicitly approved releasing now: merge net11 into main, force-move the public tags start and checkpoint-1..5 to the net11-* snapshots, publish the site and update the repo description. He is not using the .NET 10 edition for any training. The timed walkthrough (#36) was moved out of Phase 7 and doesn't block the release.

### 2026-12-30: Outcome: the .NET 11 edition is released (#37)
**By:** Squad coordinator (recorded by Scribe)
**References:** #36, #37, #39, #40, #42, PR #41
**Why:** The .NET 11 edition was released on 2026-12-30 under Chris's go-ahead of 2026-12-30T15-46-49. PR #41 merged net11 into main, now at 4432528; the public tags moved to the net11 snapshots; #37 is closed. This completes the release that earlier entries describe as pending.

Still open: #36 lab timing, #39 Windows checks, #40 build on a later 11.0 SDK, #42 pre-delivery checklist.

### 2026-12-30: PowerPoint decks confirmed; #30 and Phase 5 are closed
**By:** Chris Woodruff
**References:** #30
**Why:** On 2026-12-30 Chris confirmed that the PowerPoint decks look right and asked to close #30 and Phase 5. Both are closed. This supersedes the "#30 stays open" and "#30 is still open" statuses in the entries of 2026-12-30T15-01-12 and 2026-12-30T14-50-52. Lead's approval of the deck files in 2026-12-30T15-01-12 stands.
