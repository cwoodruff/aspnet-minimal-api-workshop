# Squad Team

> aspnet-minimal-api-workshop

## Coordinator

| Name | Role | Notes |
|------|------|-------|
| Squad | Coordinator | Routes work, enforces handoffs and reviewer gates. |

## Members

| Name | Role | Charter | Status |
|------|------|---------|--------|
| Lead | Workshop Lead & Curriculum Architect | `.squad/agents/lead/charter.md` | ✅ Active |
| Backend | ASP.NET Core API Engineer | `.squad/agents/backend/charter.md` | ✅ Active |
| Security | Identity & API Security Engineer | `.squad/agents/security/charter.md` | ✅ Active |
| Docs | Workshop Content Developer | `.squad/agents/docs/charter.md` | ✅ Active |
| Tester | Test Engineer & Lab Verifier | `.squad/agents/tester/charter.md` | ✅ Active |


## Built-in Support Agents

| Name | Role | Charter | Status |
|------|------|---------|--------|
| Scribe | Decision Merger | `.squad/agents/scribe/charter.md` | 📋 Silent |
| Ralph | Work Monitor | `.squad/agents/ralph/charter.md` | 🔄 Monitor |
| Rai | RAI Reviewer | `.squad/agents/rai/charter.md` | 🛡️ RAI |
| Fact Checker | Devil's Advocate & Verification Agent | `.squad/agents/fact-checker/charter.md` | 🔍 Verifier |

## Coding Agent

<!-- copilot-auto-assign: false -->

| Name | Role | Charter | Status |
|------|------|---------|--------|
| @copilot | Coding Agent | — | 🤖 Coding Agent |

### Capabilities

**🟢 Good fit — auto-route when enabled:**
- Bug fixes with clear reproduction steps
- Test coverage (adding missing tests, fixing flaky tests)
- Lint/format fixes and code style cleanup
- Dependency updates and version bumps
- Small isolated features with clear specs
- Boilerplate/scaffolding generation
- Documentation fixes and README updates

**🟡 Needs review — route to @copilot but flag for squad member PR review:**
- Medium features with clear specs and acceptance criteria
- Refactoring with existing test coverage
- API endpoint additions following established patterns
- Migration scripts with well-defined schemas

**🔴 Not suitable — route to squad member instead:**
- Architecture decisions and system design
- Multi-system integration requiring coordination
- Ambiguous requirements needing clarification
- Security-critical changes (auth, encryption, access control)
- Performance-critical paths requiring benchmarking
- Changes requiring cross-team discussion

## Project Context

- **Project:** aspnet-minimal-api-workshop
- **Created:** 2026-12-30
- **Purpose:** Full-day (9:00 to 5:00), five-module workshop, "Building Secure and Scalable Minimal APIs with ASP.NET 10". Attendees build Roastery, a coffee-roaster ordering API.
- **Owner:** Chris Woodruff
- **Stack:** .NET 10, ASP.NET Core Minimal APIs, EF Core + SQLite, Identity + JWT, HybridCache, OpenTelemetry, .NET Aspire, xUnit; Retype docs on GitHub Pages; HTML and PPTX slides
- **Structure:** `src/` finished code, `docs/` site and labs, `http/` requests, `snippets/`; tags `start` and `checkpoint-1` to `checkpoint-5` hold each lab's end state
- **Assumptions:** Ongoing work is maintaining and refining an already-built workshop. Descriptive names come from the casting policy default.
