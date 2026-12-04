# O-Auth Implementation - .NET Core MVC Template

A small ASP.NET Core MVC app for learning authentication and authorization properly: email and password login, "Sign in with Google", a protected dashboard, and a clean logout.

It uses ASP.NET Core Identity, EF Core and SQLite, split into layers so the code stays easy to read and easy to change.

> **Status:** work in progress. I'm building it one step at a time and committing after each step, so the git history reads like a tutorial.


## Why this exists

I've worked with .NET for a couple of years (MVC, Blazor, Angular), but OAuth and OpenID Connect were always the part I copied from somewhere else and hoped for the best. This project is me learning it for real, and writing down what I find along the way.

It is deliberately small. There are no product features here, only authentication done carefully.

## What it does

| Feature | Status |
|---|---|
| Layered solution structure | Done |
| Database, Identity tables, migrations | Done |
| Register, login and logout with email and password | Next |
| Dashboard protected with `[Authorize]` | Planned |
| Roles (Admin / User) | Planned |
| Sign in with Google (account picker, account linking) | Planned |

## Tech stack

| Area | Choice |
|---|---|
| Framework | ASP.NET Core MVC |
| Users and passwords | ASP.NET Core Identity |
| Data access | Entity Framework Core |
| Database | SQLite (easy to swap for SQL Server or PostgreSQL) |
| Sessions | Encrypted auth cookie |
| External login | Google (OpenID Connect) |

## How it's organised

```
AuthDemo/
├── src/
│   ├── AuthDemo.Domain/           Role names and core constants
│   ├── AuthDemo.Application/      Interfaces, DTOs, Result type
│   ├── AuthDemo.Infrastructure/   EF Core, Identity, migrations
│   └── AuthDemo.Web/              Controllers, views, Program.cs
├── tests/
├── docs/
├── Directory.Build.props          Shared build settings
└── README.md
```

Dependencies only point inward. Controllers talk to interfaces in `Application`, and never touch `DbContext` or `UserManager` directly. The full reasoning is in [docs/architecture.md](docs/architecture.md).

## Running it locally

You need the .NET SDK (8 or newer), Git and the EF Core CLI (`dotnet tool install --global dotnet-ef`).

```bash
git clone https://github.com/<your-username>/AuthDemo.git
cd AuthDemo

dotnet dev-certs https --trust
dotnet ef database update --project src/AuthDemo.Infrastructure --startup-project src/AuthDemo.Web
dotnet run --project src/AuthDemo.Web --launch-profile https
```

Use the HTTPS profile. The auth cookie is marked `Secure`, so it won't be set over plain HTTP.

More detail, including Google setup and troubleshooting, is in [docs/getting-started.md](docs/getting-started.md).

## Roadmap

- [x] Step 1: repo, `.gitignore`, solution structure
- [x] Step 2: Identity, EF Core, SQLite, first migration
- [ ] Step 3: register, login and logout with email and password
- [ ] Step 4: dashboard, `[Authorize]`, roles
- [ ] Step 5: Sign in with Google
- [ ] Step 6: tests for the auth service, screenshots, a final README pass

Ideas for later, not planned yet: refresh tokens, a second provider (GitHub or Microsoft), and an Angular front end with the API handling login on its behalf.

## Documentation

- [Getting started](docs/getting-started.md): setup, configuration, troubleshooting
- [Architecture](docs/architecture.md): layers, dependency rules, and why I made the choices I did
- [Authentication](docs/authentication.md): how login, cookies and the Google flow work

## What I've learned so far

- There is no session table. Identity stores the logged-in user in an encrypted cookie, and the server just decrypts it on each request.
- Every 30 minutes by default, Identity checks the user's security stamp in the database. That is how a password change can invalidate old cookies.
- When the DbContext lives in a different project from the web app, every `dotnet ef` command needs both `--project` and `--startup-project`.
- Secrets belong in `dotnet user-secrets`, not in `appsettings.json`. Ignoring a file in Git after you've committed it doesn't remove it from history, so set up `.gitignore` first.

## License

Released under the MIT License. See [LICENSE](LICENSE).
