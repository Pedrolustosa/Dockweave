# Dockweave

Smart dock and yard orchestration for distribution centers and carriers.

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![Angular 22](https://img.shields.io/badge/Angular-22-DD0031?logo=angular&logoColor=white)
![Tailwind CSS 4](https://img.shields.io/badge/Tailwind_CSS-4-06B6D4?logo=tailwindcss&logoColor=white)
![SQLite](https://img.shields.io/badge/SQLite-EF_Core_10-003B57?logo=sqlite&logoColor=white)
![SignalR](https://img.shields.io/badge/SignalR-real--time-0078D4)

Dockweave coordinates, in real time, the arrival, waiting and movement of trucks at the dock doors of warehouses and distribution centers. Instead of a static schedule it behaves as a living fabric of service windows: when a truck is late, a dock frees up earlier than planned or a load takes longer than expected, the following appointments reorganize themselves, the people involved are notified, and idle docks and yard queues are minimized.

This repository is the starting skeleton of that platform: authentication, authorization, profile, localization, maps and real-time notifications are in place. The scheduling domain is not implemented yet, and the dock occupancy chart on the dashboard shows illustrative sample data.

## Features

- Clean Architecture on .NET 10 (`API -> Application -> Domain <- Infrastructure <- IoC`) with an in-house CQRS dispatcher (no MediatR) and FluentValidation.
- ASP.NET Identity with JWT; permissions are stored as role claims and enforced with one policy per permission.
- E-mail confirmation flow (the link is written to the log in development), resend with a minimum interval, login lockout and rate limiting.
- RFC 9457 `ProblemDetails` for every error, carrying a machine-readable `code` and a `traceId`.
- EF Core 10 on SQLite, created on startup.
- Swagger UI at `/swagger` with Bearer authentication.
- SignalR hub at `/hubs/notifications` delivering notifications to the signed-in user; the dashboard can send a test notification.
- Postal code lookup (BrasilAPI) and Brazilian states and municipalities (IBGE).
- Maps BFF: geocoding through Nominatim and road routing through OSRM, with no API key required.
- Angular 22 client: standalone components, signals, Tailwind CSS v4, Chart.js, ngx-toastr, ngx-translate (pt-BR, en-US, es-ES), Heroicons, dark theme (light theme available from the navbar).
- Screens: sign in (with remember me), sign up, e-mail confirmation, dashboard, profile (personal data, address with CEP autofill and IBGE selects, account), maps, administration (users and the role/permission matrix), and 403/404/500 pages.

## Repository layout

```
DockweaveServer/
  Dockweave.slnx
  src/
    Dockweave.Domain/          constants and enums
    Dockweave.Application/     CQRS, validators, handlers, DTOs, interfaces, settings
    Dockweave.Infrastructure/  EF Core, Identity, JWT, e-mail, rate limiting, BrasilAPI, IBGE, Nominatim, OSRM
    Dockweave.IoC/             service registration
    Dockweave.API/             controllers, SignalR hub, ProblemDetails, OpenAPI, bootstrapper
  tests/
    Dockweave.UnitTests/
    Dockweave.IntegrationTests/
DockweaveClient/
  src/app/{core,shared,layout,features}
  public/i18n/                 pt-BR.json, en-US.json, es-ES.json
  scripts/                     i18n parity check and Heroicons generator
setup-secrets.sh | setup-secrets.ps1
.env.example
```

## Running locally

Requirements: .NET 10 SDK and Node.js 22 or newer.

```bash
dotnet run --project DockweaveServer/src/Dockweave.API
```

The API listens on `http://localhost:5080`; Swagger is at `http://localhost:5080/swagger`.

```bash
cd DockweaveClient
npm install
npm start
```

The client runs on `http://localhost:4200` and proxies `/api` and `/hubs` to the API through `proxy.conf.json`.

## Default users

| Role  | E-mail                  |
|-------|-------------------------|
| Admin | `admin@dockweave.local` |
| User  | `user@dockweave.local`  |

Both accounts are created on startup with a confirmed e-mail. Their passwords are not versioned: on the first `dotnet run` in Development they are generated and stored in the user secrets (see below). The `Admin` role always holds every permission and cannot be edited; the `User` role starts with the profile and location permissions and can be adjusted in the administration screen.

## Secrets

Nothing sensitive is committed. The sensitive settings are empty in `appsettings.json`:

| Setting                                  | Purpose                         |
|------------------------------------------|---------------------------------|
| `Jwt:Secret`                             | JWT signing key (32+ characters) |
| `Seed:Admin:Password`, `Seed:User:Password` | Passwords of the default users |
| `Email:Password`                         | SMTP password (only with the SMTP provider) |
| `Routing:ApiKey`                         | Optional OpenRouteService key   |

In Development, `DevelopmentSecretsBootstrapper` runs before the options are registered and generates and persists the JWT secret and the seed passwords in the user secrets when they are missing; valid existing values are never overwritten. Read them with:

```bash
dotnet user-secrets list --project DockweaveServer/src/Dockweave.API
```

Outside Development the API refuses to start without `Jwt:Secret`; provide it with `dotnet user-secrets set "Jwt:Secret" "<value>"` or the `Jwt__Secret` environment variable. `setup-secrets.sh` and `setup-secrets.ps1` set the secrets from a local `.env` (copy `.env.example`), which is useful for CI and for the routing key. The client holds no secrets.

## Location and maps

`/maps` offers origin and destination autocomplete (debounced, backed by `POST /api/location/geocode`), a transport mode selector, and a route drawn along the streets with distance and duration. Navigation uses the browser geolocation and recalculates the route when the position drifts more than 60 m from the drawn path.

Provider selection happens on the server:

- Without `Routing:ApiKey`: Nominatim for geocoding and OSRM for road routing (`overview=full&geometries=geojson`). Requests carry a non-empty `User-Agent` and OSRM falls back across `Routing:RoutingFallbackBaseUrls`, because public instances reject clients without it.
- With `Routing:ApiKey`: OpenRouteService.
- In the `Testing` environment: offline demo providers, so the tests never touch the network.

Public Nominatim and OSRM instances are shared infrastructure with usage limits; use your own instances or a keyed provider beyond development.

Postal codes use BrasilAPI and states/municipalities use IBGE (`GET /api/location/cep/{cep}`, `/states`, `/states/{code}/municipalities`).

## Running the tests

```bash
dotnet test DockweaveServer/Dockweave.slnx
```

```bash
cd DockweaveClient
npm test -- --watch=false
npm run i18n:check
```

Integration tests start the API with `WebApplicationFactory<Program>` in the `Testing` environment, a temporary SQLite file, fake JWT and seed values, and a captured e-mail sender.

## Verification status

What was executed while this skeleton was produced:

- `ng build` (production): passes without warnings.
- `ng test`: 15 files, 36 tests pass.
- `npm run i18n:check`: pt-BR, en-US and es-ES have identical key sets.
- Headless Chromium against `ng serve`: the sign in, sign up and 404 pages render in pt-BR, en-US and es-ES without raw translation keys, and the dark theme is active.
- C# sources (237 files): parsed with a C# syntax parser, no syntax errors.

What was not executed: `dotnet build`, `dotnet test` and running the API. The authoring environment had no .NET SDK and could not reach NuGet, so the backend and its unit and integration tests have not been compiled or run, and the end-to-end flow (register, confirm through the logged link, sign in, maps) has not been exercised against a live server. Package versions in the csproj files use floating ranges (for example `10.0.*`), so the first `dotnet restore` may resolve newer patch versions. Expect to fix a few compile errors on the first build.
