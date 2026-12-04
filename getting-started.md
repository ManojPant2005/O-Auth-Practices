# Getting started

How to get AuthDemo running on your machine.

## What you need

- .NET SDK 8 or newer. Check with `dotnet --version`.
- Git.
- The EF Core command line tool: `dotnet tool install --global dotnet-ef`
- Optional but handy: [DB Browser for SQLite](https://sqlitebrowser.org/), or a SQLite extension for VS Code, so you can look inside the database.

## Run it

```bash
git clone https://github.com/<your-username>/AuthDemo.git
cd AuthDemo
```

Trust the local HTTPS certificate (once per machine):

```bash
dotnet dev-certs https --trust
```

Create the database:

```bash
dotnet ef database update --project src/AuthDemo.Infrastructure --startup-project src/AuthDemo.Web
```

This creates `authdemo.db` inside `src/AuthDemo.Web/` with all the Identity tables.

Start the app:

```bash
dotnet run --project src/AuthDemo.Web --launch-profile https
```

Open the HTTPS address printed in the console.

**Why the HTTPS profile?** The auth cookie is marked `Secure`, which means the browser only accepts it over HTTPS. On plain HTTP, sign-in will appear to work and then you'll be logged out immediately.

## Configuration

| Setting | Where | Notes |
|---|---|---|
| `ConnectionStrings:DefaultConnection` | `appsettings.json` | Defaults to `Data Source=authdemo.db`. Not a secret. |
| `Authentication:Google:ClientId` | user-secrets | Needed from Step 5 |
| `Authentication:Google:ClientSecret` | user-secrets | Needed from Step 5 |

Real secrets never go into a file that is committed. `appsettings.Development.json` and `*.db` files are in `.gitignore` too.

### Google sign-in setup

This arrives with Step 5 and will be written up properly then. The short version: create an OAuth client in Google Cloud Console, add `https://localhost:<port>/signin-google` as an authorized redirect URI (the port is in `Properties/launchSettings.json`), then store the two values:

```bash
dotnet user-secrets init --project src/AuthDemo.Web
dotnet user-secrets set "Authentication:Google:ClientId" "<your-client-id>" --project src/AuthDemo.Web
dotnet user-secrets set "Authentication:Google:ClientSecret" "<your-client-secret>" --project src/AuthDemo.Web
```

## Working with the database

Add a migration after changing `ApplicationUser` or the DbContext:

```bash
dotnet ef migrations add <MigrationName> --project src/AuthDemo.Infrastructure --startup-project src/AuthDemo.Web --output-dir Persistence/Migrations
```

Apply pending migrations:

```bash
dotnet ef database update --project src/AuthDemo.Infrastructure --startup-project src/AuthDemo.Web
```

Start over with a clean database: stop the app, delete `src/AuthDemo.Web/authdemo.db`, and run `database update` again.

Migration files are committed to Git. The `.db` file is not.

## Troubleshooting

**Browser says the connection is not private.**
Run `dotnet dev-certs https --trust` and restart the browser.

**I log in and get sent straight back to the login page.**
You're probably on the HTTP profile. Run with `--launch-profile https`.

**`dotnet ef` says it can't find a DbContext, or can't create one.**
Pass both `--project` (Infrastructure, where the DbContext lives) and `--startup-project` (Web, where the configuration lives).

**`dotnet ef` is not recognised.**
Install it: `dotnet tool install --global dotnet-ef`.

**Build fails on warnings.**
`Directory.Build.props` turns warnings into errors on purpose. Fix the warning, or remove `TreatWarningsAsErrors` while experimenting.