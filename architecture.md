# Architecture

AuthDemo is split into four projects. The goal is not to show off patterns. It is to keep each piece of code in an obvious place, so the project stays easy to read when it grows.

## The layers

```mermaid
flowchart LR
    Web --> Application
    Web --> Infrastructure
    Infrastructure --> Application
    Application --> Domain
```

| Project | Depends on | What lives here |
|---|---|---|
| `AuthDemo.Domain` | nothing | Role names and other core constants |
| `AuthDemo.Application` | Domain | Interfaces such as `IAuthService`, request and response DTOs, a `Result` type |
| `AuthDemo.Infrastructure` | Application | `AppDbContext`, `ApplicationUser`, Identity configuration, migrations, service implementations |
| `AuthDemo.Web` | Application, Infrastructure | Controllers, views, view models, cookie and Google setup, `Program.cs` |

## The rules

1. **Dependencies point inward.** Domain knows nothing about the others. Application knows only Domain.
2. **Controllers don't touch Identity or EF Core.** They call interfaces from Application. If a controller needs `UserManager`, something is in the wrong layer.
3. **Web references Infrastructure for one reason:** `Program.cs` needs it to register services. Nothing else in Web should use Infrastructure types.
4. **HTTP concerns stay in Web.** Cookie settings, login paths and the Google handler are configured there. Database and Identity setup is in Infrastructure.

## Where new code goes

| I want to add... | It goes in... |
|---|---|
| A new role name | `Domain/Constants/Roles.cs` |
| A new operation the app can perform (e.g. change password) | An interface in `Application`, an implementation in `Infrastructure` |
| A new column on the user | `ApplicationUser` in `Infrastructure`, then a migration |
| A new page | A controller action, view and view model in `Web` |
| A password rule or lockout setting | `DependencyInjection.cs` in `Infrastructure` |

## Decisions

### MVC first, not a SPA

The whole login flow happens on the server, so every step is visible in one place: redirects, cookies, callbacks. That makes it a better way to learn OAuth than splitting the work between Angular and an API. A SPA version could come later.

### ASP.NET Core Identity instead of writing my own

Password hashing, lockout, security stamps and external login linking are easy to get subtly wrong. Identity already handles them, and the point of this project is to understand the flow, not to reinvent the crypto.

### Cookies instead of JWTs in the browser

For a server-rendered app, an encrypted HttpOnly cookie is simpler and safer than keeping tokens in browser storage, where JavaScript can read them. There is no server-side session table. The cookie itself carries the signed-in user.

### SQLite

Zero setup, one file. Because everything goes through EF Core, moving to SQL Server or PostgreSQL means changing the provider call and the connection string.

### Wrapping Identity behind `IAuthService`

`UserManager` and `SignInManager` are already abstractions, so this adds some code that, strictly speaking, isn't needed. I'm doing it on purpose. It keeps Identity types out of the web layer, makes the layering easy to see, and makes the auth logic testable without HTTP. For a larger real-world app I'd weigh that cost more carefully.

## Conventions

- **Commits** use short prefixes: `feat:`, `fix:`, `docs:`, `chore:`, `test:`. One logical step per commit.
- **Secrets** go in `dotnet user-secrets`, never in committed files.
- **Warnings are errors** (see `Directory.Build.props`), and nullable reference types are on everywhere.
- **Migrations** live in `Infrastructure/Persistence/Migrations` and are committed.