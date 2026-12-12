# Commune

Blank C# project skeleton using the APJ framework.

## Structure

- `src/ApjCore/`: copy the APJ C# framework source here manually.
- `src/Commune.Ejb/`: project entities and business logic.
- `src/Commune.War/`: ASP.NET Core Razor Pages application.
- `sql/Commune.sql`: SQL*Plus entry point for schema and seed scripts.
- `sql/data/001-schema.sql`: project database schema.
- `sql/data/002-seed.sql`: project-specific initial data.

Copy APJ sources into `src/ApjCore/` and add EJB classes to `src/Commune.Ejb/`.
Run the APJ database bootstrap first, then execute `sql/Commune.sql`.

## Oracle connection string

The web project reads `APJ_ORACLE_CONNECTION_STRING` first, then
`ConnectionStrings:Oracle`. For local development, set it in the shell.
Do not commit passwords or connection strings.

```bash
export APJ_ORACLE_CONNECTION_STRING='User Id=...;Password=...;Data Source=host:1521/service'
dotnet run --project src/Commune.War/Commune.War.csproj
```

Alternatively, place `ConnectionStrings:Oracle` in an untracked
`appsettings.Development.json`. For GitHub Actions, add a secret named
`APJ_ORACLE_CONNECTION_STRING`.

## Build

After copying the APJ framework sources:

```bash
dotnet restore Commune.sln
dotnet build Commune.sln
```

Merge any additional package references required by the APJ version you copy.
