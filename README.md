# Web Craft Showcase

Presents craft collections, a themed gallery, company information and a contact page.

## Implemented behavior and limitations

Presents craft collections, a themed gallery, company information and a contact page.

Static showcase with a basic contact handler; no checkout or real ordering workflow.

## Technology and architecture

- Language: C#.
- Framework: ASP.NET Core Razor Pages.
- Application type: Web application.
- Target framework(s): net8.0.
- Build system: .NET SDK / MSBuild.

HTTP requests flow through controllers/page handlers and their model/service classes.

Entry points: `Program.cs`.

## Important structure

- `KhumaloCraft_POE.csproj`
- `KhumaloCraft_POE.sln`
- `Pages/`

## Prerequisites and setup

Install a .NET SDK compatible with the target framework listed above.  Clone the repository and run commands from its root.

### Restore dependencies

```powershell
dotnet restore "KhumaloCraft_POE.csproj"
```

Declared dependencies:

Only framework-provided libraries are declared.

### Build

```powershell
dotnet build "KhumaloCraft_POE.csproj"
```

### Tests

No automated test project is included. A successful build is not a functional test.

### Run

```powershell
dotnet run --project "KhumaloCraft_POE.csproj" --no-launch-profile
```

## Environment and local configuration

No required environment variables are read by the implemented code.

Configuration files: `appsettings.Development.json`, `appsettings.json`. Replace placeholder values locally; use environment variables for secret values. ASP.NET Core maps double underscores in environment variable names to nested configuration keys.

Example (PowerShell):

```powershell
# No secret configuration required for this sample.
```

## Database, datasets and external systems

No external dataset or database is required; sample data is defined in source.

## Verification

Build passed but no meaningful tests exist. Verified on Windows on 2026-09-10 using the declared project files. No automated test suite was present; compilation alone does not prove runtime behavior.

## Security and privacy

Original Git metadata, build output, dependency caches, user settings, deployment profiles and private signing material are excluded. Machine-specific configuration, embedded credentials and personal identifiers were removed or replaced where present. Required source, designer resources, migrations and assets remain in their original relative structure except privacy-safe identifier substitutions and companion-test grouping. Populate local credentials through the configuration described above; never commit real secrets. The ignore rules exclude local secret files. Third-party frontend assets are retained where the pages depend on them and marked as vendored.

## Image credits

The steampunk product pictures are AI-generated (Microsoft Image Creator from Designer, 2024). The page background is an original drawing.
