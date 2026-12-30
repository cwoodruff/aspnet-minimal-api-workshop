# Backend — History

## Core Context

- **Role:** ASP.NET Core API Engineer
- **Joined:** 2026-12-30

## Learnings

<!-- Append new learnings below -->

- 2026-12-30 (#12): Added root global.json (11.0.100, latestFeature, no previews, custom errorMessage). Solution builds on 11.0.100 and 11.0.101; .NET 10-only exits 155 with the custom message. A build on an SDK later than 11.0.101 is untested because none was published.
- 2026-12-30 (#12): The custom errorMessage replaces the host's default text, including its installed-SDK list and global.json path.
- 2026-12-30 (#12): retypeapp/action-build runs `dotnet --version` in the repo root, so global.json applies to it. With no 11.0 SDK its check falls back to npm.
