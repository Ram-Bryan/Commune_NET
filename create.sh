#!/usr/bin/env bash
set -euo pipefail
umask 002

script_dir="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"

if [[ $# -gt 1 ]]; then
    printf 'Usage: %s [ProjectName]\n' "$0" >&2
    exit 1
fi

if ! command -v dotnet >/dev/null 2>&1; then
    printf 'Erreur: installe le SDK .NET avant de créer le projet.\n' >&2
    exit 1
fi

project_name="${1:-}"
while [[ -z "$project_name" ]]; do
    if [[ ! -t 0 ]]; then
        printf 'Erreur: donne le nom en argument hors terminal interactif.\n' >&2
        printf 'Usage: %s ProjectName\n' "$0" >&2
        exit 1
    fi
    read -r -p 'Nom du projet: ' project_name
done

if [[ ! "$project_name" =~ ^[A-Za-z_][A-Za-z0-9_]*$ ]]; then
    printf 'Erreur: utilise un nom simple sans espace, par exemple Commune.\n' >&2
    exit 1
fi

project_root="$script_dir/$project_name"
if [[ -e "$project_root" ]]; then
    printf 'Erreur: le dossier existe déjà: %s\n' "$project_root" >&2
    exit 1
fi

mkdir -p \
    "$project_root/.github/workflows" \
    "$project_root/src/ApjCore" \
    "$project_root/src/$project_name.Ejb/Models" \
    "$project_root/src/$project_name.Ejb/User" \
    "$project_root/src/$project_name.War/Pages/Domaine" \
    "$project_root/src/$project_name.War/Web" \
    "$project_root/src/$project_name.War/wwwroot/css" \
    "$project_root/src/$project_name.War/wwwroot/js" \
    "$project_root/sql/data"

dotnet new sln --name "$project_name" --format sln --output "$project_root" >/dev/null

cat > "$project_root/src/ApjCore/ApjCore.csproj" <<'EOF'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>disable</Nullable>
  </PropertyGroup>
</Project>
EOF

cat > "$project_root/src/$project_name.Ejb/$project_name.Ejb.csproj" <<EOF
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>disable</Nullable>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Oracle.ManagedDataAccess.Core" Version="23.26.401" />
    <ProjectReference Include="../ApjCore/ApjCore.csproj" />
  </ItemGroup>
</Project>
EOF

cat > "$project_root/src/$project_name.War/$project_name.War.csproj" <<EOF
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>disable</Nullable>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Oracle.ManagedDataAccess.Core" Version="23.26.401" />
    <ProjectReference Include="../ApjCore/ApjCore.csproj" />
    <ProjectReference Include="../$project_name.Ejb/$project_name.Ejb.csproj" />
  </ItemGroup>
</Project>
EOF

dotnet sln "$project_root/$project_name.sln" add \
    "$project_root/src/ApjCore/ApjCore.csproj" \
    "$project_root/src/$project_name.Ejb/$project_name.Ejb.csproj" \
    "$project_root/src/$project_name.War/$project_name.War.csproj" >/dev/null

cat > "$project_root/src/$project_name.War/Program.cs" <<'EOF'
using ApjCore.Utilitaire;
using Oracle.ManagedDataAccess.Client;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();

string oracleConnection = Environment.GetEnvironmentVariable("APJ_ORACLE_CONNECTION_STRING")
    ?? builder.Configuration.GetConnectionString("Oracle")
    ?? string.Empty;
if (string.IsNullOrWhiteSpace(oracleConnection))
{
    throw new InvalidOperationException(
        "Oracle is not configured. Set APJ_ORACLE_CONNECTION_STRING or ConnectionStrings:Oracle.");
}

UtilDB.ConnectionFactory = () => new OracleConnection(oracleConnection);

var app = builder.Build();
app.UseStaticFiles();
app.MapRazorPages();
app.Run();
EOF

cat > "$project_root/src/$project_name.War/Pages/Module.cshtml" <<'EOF'
@page "/"
@{
  Layout = "_Layout";
    ViewData["Title"] = "Module";
}
<h1>@ViewData["Title"]</h1>
EOF

cat > "$project_root/src/$project_name.War/Pages/Domaine/Index.cshtml" <<'EOF'
@page "/domaine"
@{
  Layout = "_Layout";
  ViewData["Title"] = "Domaine";
}
<section>
  <h1>@ViewData["Title"]</h1>
  <p>Commence ici les pages métier de ton application.</p>
</section>
EOF

cat > "$project_root/src/$project_name.War/Pages/_ViewImports.cshtml" <<EOF
@using Microsoft.AspNetCore.Mvc
@namespace $project_name.War.Pages
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
EOF

cat > "$project_root/src/$project_name.War/Pages/_Layout.cshtml" <<'EOF'
<!DOCTYPE html>
<html lang="fr">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>@ViewData["Title"]</title>
    <link rel="stylesheet" href="~/css/site.css" />
</head>
<body>
    <main>
        @RenderBody()
    </main>
    <script src="~/js/site.js"></script>
</body>
</html>
EOF

cat > "$project_root/src/$project_name.War/wwwroot/css/site.css" <<'EOF'
body {
    font-family: system-ui, sans-serif;
    margin: 2rem auto;
    max-width: 70rem;
    padding: 0 1rem;
}
EOF

cat > "$project_root/src/$project_name.War/wwwroot/js/site.js" <<'EOF'
"use strict";
EOF

cat > "$project_root/.gitignore" <<'EOF'
**/bin/
**/obj/
.vs/
.idea/
publish/
appsettings.Development.json
appsettings.*.json
EOF

cat > "$project_root/.github/workflows/build.yml" <<EOF
name: build

on:
  push:
  pull_request:

jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-dotnet@v4
        with:
          dotnet-version: 8.0.x
      - run: dotnet restore $project_name.sln
      - run: dotnet build $project_name.sln --no-restore --configuration Release
EOF

cat > "$project_root/sql/$project_name.sql" <<'EOF'
-- Run this SQL*Plus entrypoint to apply schema, then initial seed data.
@@data/001-schema.sql
@@data/002-seed.sql
EOF

cat > "$project_root/sql/data/001-schema.sql" <<EOF
-- Domain schema for $project_name.
-- Add this project's tables here. APJ shared objects are maintained separately.
EOF

cat > "$project_root/sql/data/002-seed.sql" <<EOF
-- Initial reference data for $project_name.
-- Add only project-specific seed data here.
EOF

cat > "$project_root/README.md" <<'README'
# __PROJECT_NAME__

Blank C# project skeleton using the APJ framework.

## Structure

- `src/ApjCore/`: copy the APJ C# framework source here manually.
- `src/__PROJECT_NAME__.Ejb/`: project entities and business logic.
- `src/__PROJECT_NAME__.War/`: ASP.NET Core Razor Pages application.
- `sql/__PROJECT_NAME__.sql`: SQL*Plus entry point for schema and seed scripts.
- `sql/data/001-schema.sql`: project database schema.
- `sql/data/002-seed.sql`: project-specific initial data.

Copy APJ sources into `src/ApjCore/` and add EJB classes to `src/__PROJECT_NAME__.Ejb/`.
Run the APJ database bootstrap first, then execute `sql/__PROJECT_NAME__.sql`.

## Oracle connection string

The web project reads `APJ_ORACLE_CONNECTION_STRING` first, then
`ConnectionStrings:Oracle`. For local development, set it in the shell.
Do not commit passwords or connection strings.

```bash
export APJ_ORACLE_CONNECTION_STRING='User Id=...;Password=...;Data Source=host:1521/service'
dotnet run --project src/__PROJECT_NAME__.War/__PROJECT_NAME__.War.csproj
```

Alternatively, place `ConnectionStrings:Oracle` in an untracked
`appsettings.Development.json`. For GitHub Actions, add a secret named
`APJ_ORACLE_CONNECTION_STRING`.

## Build

After copying the APJ framework sources:

```bash
dotnet restore __PROJECT_NAME__.sln
dotnet build __PROJECT_NAME__.sln
```

Merge any additional package references required by the APJ version you copy.
README
sed -i "s/__PROJECT_NAME__/$project_name/g" "$project_root/README.md"

touch \
    "$project_root/src/ApjCore/.gitkeep" \
    "$project_root/src/$project_name.Ejb/Models/.gitkeep" \
    "$project_root/src/$project_name.Ejb/User/.gitkeep" \
    "$project_root/src/$project_name.War/Pages/Domaine/.gitkeep" \
    "$project_root/src/$project_name.War/Web/.gitkeep"

chmod -R ug+rwX,o+rX "$project_root"

printf '\nProjet cree: %s\n' "$project_root"
printf 'Copie les sources APJ dans %s/src/ApjCore puis ajoute tes EJB dans %s/src/%s.Ejb.\n' \
    "$project_name" "$project_name" "$project_name"