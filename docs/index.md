---
order: 100
icon: home
label: Workshop Home
---
# Building Secure and Scalable Minimal APIs with ASP.NET Core in .NET 11

A full-day, hands-on workshop in which you build **Roastery**, a complete ordering API for a small coffee roaster, from an empty project to a finished service that you run under .NET Aspire and package as a container image.

!!! Start here
New to the workshop? Read the [Introduction](introduction.md), check the [Schedule](schedule.md), and complete the [Prerequisites](prerequisites.md) before the day begins. The pre-work takes about fifteen minutes and catches almost every environment problem in advance.
!!!

## What you will build

Roastery has three sides:

| Side | Who uses it | What it does |
|---|---|---|
| **Menu** | Anyone | Browse coffee products, filter by roast, check stock |
| **Orders** | Signed-in customers | Place orders, watch them move through the lifecycle |
| **Fulfillment** | Staff (baristas) | Manage products, advance orders from `Pending` to `PickedUp` |

Every module of the day adds something real to this API. By 5 PM it is persisted with EF Core, secured with JWT bearer tokens and authorization policies, cached, resilient to a flaky payment provider, covered by integration tests, and running in the Aspire dashboard.

## The five modules

1. [Fundamentals and the endpoint pipeline](module-1-fundamentals/concepts.md)
2. [Data, validation, and the shape of a good API](module-2-data/concepts.md)
3. [Identity, tokens, and authorization](module-3-security/concepts.md)
4. [Performance, resilience, and testing](module-4-production/concepts.md)
5. [Aspire, containers, and shipping](module-5-shipping/concepts.md)

Each module is a short instructor-led segment followed by a lab, and each lab ends at a git checkpoint tag so you can always catch up.

## Source code

The starter and the five checkpoints live in the [ASP.NET Minimal API Workshop](https://github.com/cwoodruff/aspnet-minimal-api-workshop) GitHub repo. The stretch goals are left for you to build.

Interested in running this workshop for your team or conference? Email [cwoodruff@live.com](mailto:cwoodruff@live.com).
