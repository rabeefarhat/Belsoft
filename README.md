# Belsoft

An order management system, built step by step to learn professional .NET and Azure development.

This is a learning project. It has no real users and stores no real data.

## What works today

| Request | Answer |
|---|---|
| `GET /api/health` | 200, the service is running |
| `GET /api/orders` | 200, all orders |
| `GET /api/orders/2` | 200, one order · 404 if unknown |
| `POST /api/orders` | 201, a new order and its address |
| `PUT /api/orders/2` | 204, the order is replaced · 404 if unknown |
| `DELETE /api/orders/2` | 204, the order is removed · 404 if unknown |
| `GET /api/preferences` | 200, the language stored in a cookie |
| `PUT /api/preferences` | 204, the cookie is set · 400 for an unknown language |

The rules behind the URLs, verbs and status codes are in [docs/api/conventions.md](docs/api/conventions.md).

The orders are sample data in memory: a restart brings back the first three. There is no database, no sign-in and no automated test yet.

## Run it

You need Visual Studio 2026 with the workload *ASP.NET and web development*, which includes the .NET 10 SDK.

1. Open `Belsoft.slnx`.
2. Choose the `http` profile next to the green Run button and press **F5**.
3. Open `src/BelSoft.Api/BelSoft.Api.http` and select **Send request** above any request.

The API listens on `http://localhost:5018`.

## How the history is organised

- `main` always builds and runs.
- Each finished step has a tag: `P01`, `P02` and so on.
- To see one step, compare two tags on GitHub, for example `compare/P01...P02`.

## Technology

.NET 10 · C# 14 · ASP.NET Core Web API with controllers