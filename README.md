<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/images/banner-dark.png">
    <img src="docs/images/banner-light.png" width="820" alt="Craft Showcase: Presents craft collections, a themed gallery, company information and a contact page.">
  </picture>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-512bd4?logo=dotnet&logoColor=white" alt=".NET">
  <img src="https://img.shields.io/badge/ASP.NET%20Core-6e7681" alt="ASP.NET Core">
</p>

<p align="center">
  <a href="#see-it-in-action">See it in action</a> ·
  <a href="#main-features">Features</a> ·
  <a href="#build-and-run">Build and run</a>
</p>

Presents craft collections, a themed gallery, company information and a contact page.

## See it in action

<p align="center">
  <img src="docs/images/demo.webp" width="760" alt="Animated walkthrough of the screens shown below">
</p>

<table>
  <tr>
    <td align="center" width="50%"><img src="docs/screenshots/home.png" width="400" alt="Home: Welcome, story and promise."></td>
    <td align="center" width="50%"><img src="docs/screenshots/gallery.webp" width="400" alt="My Work: The month&#x27;s theme, with pictures, artists and prices."></td>
  </tr>
  <tr>
    <td align="center"><b>Home.</b> Welcome, story and promise.</td>
    <td align="center"><b>My Work.</b> The month&#x27;s theme, with pictures, artists and prices.</td>
  </tr>
  <tr>
    <td align="center" width="50%"><img src="docs/screenshots/about.png" width="400" alt="About us: The philosophy and monthly events."></td>
    <td align="center" width="50%"><img src="docs/screenshots/contact.png" width="400" alt="Contact us: A contact form in the same style."></td>
  </tr>
  <tr>
    <td align="center"><b>About us.</b> The philosophy and monthly events.</td>
    <td align="center"><b>Contact us.</b> A contact form in the same style.</td>
  </tr>
</table>

<details>
<summary><b>About these pictures</b></summary>

- The pictures come from the real pages, running on a local computer.

</details>

## Main features

Presents craft collections, a themed gallery, company information and a contact page.

Static showcase with a basic contact handler; no checkout or real ordering workflow.

## Build and run

### Prerequisites and setup

Install a .NET SDK compatible with the target framework listed in the technical notes.  Clone the repository and run commands from its root.

#### Restore dependencies

```powershell
dotnet restore "KhumaloCraft_POE.csproj"
```

Declared dependencies:

Only framework-provided libraries are declared.

#### Build

```powershell
dotnet build "KhumaloCraft_POE.csproj"
```

#### Tests

No automated test project is included. A successful build is not a functional test.

#### Run

```powershell
dotnet run --project "KhumaloCraft_POE.csproj" --no-launch-profile
```

### Good to know

- The Bootstrap and jQuery files these pages link to are not stored in this repository, so a fresh clone looks unstyled. The pictures use the standard copies from the .NET template. To get the same look, run `dotnet new mvc -o ../template` and copy its `wwwroot/lib` folder into the project's `wwwroot`.

## Image credits

The steampunk product pictures are AI-generated (Microsoft Image Creator from Designer, 2024). The page background is an original drawing.

<details>
<summary><b>Technical notes</b></summary>

### Technology and architecture

- Language: C#.
- Framework: ASP.NET Core Razor Pages.
- Application type: Web application.
- Target framework(s): net8.0.
- Build system: .NET SDK / MSBuild.

HTTP requests flow through controllers/page handlers and their model/service classes.

Entry points: `Program.cs`.

### Important structure

- `KhumaloCraft_POE.csproj`
- `KhumaloCraft_POE.sln`
- `Pages/`

### Environment and local configuration

No required environment variables are read by the implemented code.

Configuration files: `appsettings.Development.json`, `appsettings.json`. Replace placeholder values locally; use environment variables for secret values. ASP.NET Core maps double underscores in environment variable names to nested configuration keys.

Example (PowerShell):

```powershell
# No secret configuration required for this sample.
```

### Database, datasets and external systems

No external dataset or database is required; sample data is defined in source.

### Verification

Build passed but no meaningful tests exist. Verified on Windows on 2026-09-10 using the declared project files. No automated test suite was present; compilation alone does not prove runtime behavior.

### Security and privacy

Original Git metadata, build output, dependency caches, user settings, deployment profiles and private signing material are excluded. Machine-specific configuration, embedded credentials and personal identifiers were removed or replaced where present. Required source, designer resources, migrations and assets remain in their original relative structure except privacy-safe identifier substitutions and companion-test grouping. Populate local credentials through the configuration described above; never commit real secrets. The ignore rules exclude local secret files. Third-party frontend assets are retained where the pages depend on them and marked as vendored.

</details>
