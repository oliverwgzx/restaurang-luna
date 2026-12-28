# Restaurang Luna – agent instructions

Monorepo for a restaurant booking system.
Priorities: security, correctness, tests, readable code, clear README.

## Structure
- `api/`  ASP.NET Core Web API (.NET 10), EF Core + SQL Server (LocalDB `LunaDB`),
          JWT in HttpOnly cookie `AuthToken`. Namespace `Restaurang_luna`. https://localhost:7013
- `mvc/`  ASP.NET Core MVC admin panel, calls the API via IHttpClientFactory ("LunaApi").
- `web/`  React 19 + Vite (JavaScript), public booking flow. http://localhost:5173
- `docs/` Design system (read before larger frontend changes).

## Commands
- Build API:   `dotnet build api`
- Run API:     `dotnet run --project api`
- Tests:       `dotnet test` (from repo root, once tests/ exists)
- Web:         `cd web && npm ci && npm run build && npm run lint`
- Migrations:  `dotnet ef migrations add <Name> --project api`

## Conventions
- Pattern: Controller → Service (interface, AddScoped) → LunaDbContext. DTOs for all API input/output.
- New async methods end in `Async`; `CancellationToken ct` is the last parameter.
- Errors: ProblemDetails (RFC 7807). Never swallow exceptions – log with ILogger<T>.
- Money is `decimal`, never `double`.
- Frontend: Tailwind v4 tokens from docs/03-designsystem.md only – no new colors or fonts.
  API calls only in `web/src/api/`.
- Comments: 1–2 lines, explain why, not what. Prefer clear names over comments. Delete commented-out code.
  Longer only for security decisions, unusual workarounds and XML docs on public API methods.
- Commits: English, imperative mood ("Add capacity check to booking creation").

## Hard rules
- NEVER put secrets in code, appsettings or commits. JWT key lives in `dotnet user-secrets` (api/).
  `"Key": ""` in appsettings is intentional.
- Do not weaken [Authorize] on any endpoint without saying so explicitly.
- Never commit or push directly to `main`. Use a feature branch and open a pull request.
- Run build (and tests if present) before declaring a task done.
- After each task, briefly explain what changed and why.
