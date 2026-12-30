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

## Governance

- All meaningful changes require team consensus
- Document architectural decisions here
- Keep history focused on work, decisions focused on direction
