# Roastery source

| Folder | Purpose |
|---|---|
| `00-start` | Frozen copy of the starting point. Run it for the pre-workshop environment check. |
| `Roastery.Api` | The project you build all day. At tag `start` it is identical to `00-start`. |
| `Roastery.Payments` | A fake payment provider that fails ~30% of requests on purpose (Module 4). |
| `Roastery.Tests` | Integration tests (added in Lab 4). |
| `Roastery.AppHost`, `Roastery.ServiceDefaults` | .NET Aspire orchestration (added in Lab 5). |

## Checkpoints

```
git checkout start          # the empty starter
git checkout checkpoint-1   # end of Lab 1
…
git checkout checkpoint-5   # the finished API
```

## Seed accounts (Module 3 onward)

| Email | Password | Access |
|---|---|---|
| `barista@roastery.dev` | `Barista1!` | `Staff` role |
| `sam@example.com` | `Customer1!` | No role; `customer_id` claim is `1` |
| `jordan@example.com` | `Customer1!` | No role; `customer_id` claim is `2` |

These exist only for the workshop. Never reuse them.

## Ports

| Project | HTTPS |
|---|---|
| `Roastery.Api` / `00-start` | `https://localhost:7181` |
| `Roastery.Payments` | `https://localhost:7281` |
