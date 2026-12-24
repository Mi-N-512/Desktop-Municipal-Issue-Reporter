<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/images/banner-dark.png">
    <img src="docs/images/banner-light.png" width="820" alt="Municipal Issue Reporter: Records municipal issues and feedback, displays submissions, and searches local sample events with recommendations.">
  </picture>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET%20Framework-512bd4?logo=dotnet&logoColor=white" alt=".NET Framework">
  <img src="https://img.shields.io/badge/Windows%20Forms-6e7681" alt="Windows Forms">
</p>

<p align="center">
  <a href="#see-it-in-action">See it in action</a> ·
  <a href="#main-features">Features</a> ·
  <a href="#build-and-run">Build and run</a>
</p>

Records municipal issues and feedback, displays submissions, and searches local sample events with recommendations.

## See it in action

<p align="center">
  <img src="docs/images/demo.webp" width="760" alt="Animated walkthrough of the screens shown below">
</p>

<table>
  <tr>
    <td align="center" width="50%"><img src="docs/screenshots/home.png" width="400" alt="Home: Everything starts from one menu."></td>
    <td align="center" width="50%"><img src="docs/screenshots/report-empty.png" width="400" alt="Report an issue: Location, category, description and attachments."></td>
  </tr>
  <tr>
    <td align="center"><b>Home.</b> Everything starts from one menu.</td>
    <td align="center"><b>Report an issue.</b> Location, category, description and attachments.</td>
  </tr>
  <tr>
    <td align="center" width="50%"><img src="docs/screenshots/report-filled.png" width="400" alt="Progress: The boxes on the right fill in as you complete each part."></td>
    <td align="center" width="50%"><img src="docs/screenshots/submissions.png" width="400" alt="Submissions: Reported issues in a table."></td>
  </tr>
  <tr>
    <td align="center"><b>Progress.</b> The boxes on the right fill in as you complete each part.</td>
    <td align="center"><b>Submissions.</b> Reported issues in a table.</td>
  </tr>
  <tr>
    <td align="center" width="50%"><img src="docs/screenshots/events.png" width="400" alt="Local events: Upcoming events and announcements."></td>
    <td align="center" width="50%"><img src="docs/screenshots/feedback.png" width="400" alt="Feedback: Three quick questions about the app."></td>
  </tr>
  <tr>
    <td align="center"><b>Local events.</b> Upcoming events and announcements.</td>
    <td align="center"><b>Feedback.</b> Three quick questions about the app.</td>
  </tr>
</table>

<details>
<summary><b>About these pictures</b></summary>

- The pictures come from the real program, run on a separate hidden desktop with sample input.
- The issue in the pictures is made up.

</details>

## Main features

Records municipal issues and feedback, displays submissions, and searches local sample events with recommendations.

Service-request status is a coming-soon placeholder; local JSON storage only and no municipal API.

## Build and run

Install Visual Studio 2022 with .NET desktop development and the .NET Framework 4.7.2 targeting pack. Windows is required. Clone the repository and run commands from its root.

### Restore dependencies

```powershell
MSBuild "PROG7312_POE_PT2.sln" -t:Restore -p:RestorePackagesConfig=true
```

Declared dependencies:

- `Microsoft.Bcl.AsyncInterfaces` 9.0.8
- `System.Buffers` 4.5.1
- `System.IO.Pipelines` 9.0.8
- `System.Memory` 4.5.5
- `System.Numerics.Vectors` 4.5.0
- `System.Runtime.CompilerServices.Unsafe` 6.0.0
- `System.Text.Encodings.Web` 9.0.8
- `System.Text.Json` 9.0.8
- `System.Threading.Tasks.Extensions` 4.5.4
- `System.ValueTuple` 4.5.0

### Build

```powershell
MSBuild "PROG7312_POE_PT2.sln" -restore -p:RestorePackagesConfig=true
```

### Tests

No automated test project is included. A successful build is not a functional test.

### Run

Run the built PROG7312_POE/bin/Debug/PROG7312_POE.exe on Windows.

<details>
<summary><b>Technical notes</b></summary>

### Technology and architecture

- Language: C#.
- Framework: Windows Forms / .NET Framework.
- Application type: Windows desktop application.
- Target framework(s): v4.7.2.
- Build system: Visual Studio MSBuild.

The entry point and supporting classes implement the behavior directly; no separate backend is included.

Entry points: `PROG7312_POE/Program.cs`.

### Important structure

- `PROG7312_POE_PT2.sln`
- `PROG7312_POE/PROG7312_POE.csproj`
- `PROG7312_POE/Models/`
- `PROG7312_POE/DataStructures/`

### Environment and local configuration

No required environment variables are read by the implemented code.

Example (PowerShell):

```powershell
# No secret configuration required for this sample.
```

### Database, datasets and external systems

Uses local JSON files written by the data-structure helpers and fictional events defined in source. No municipal API or external database is integrated.

### Verification

Build passed but no meaningful tests exist. Verified on Windows on 2026-09-10 using the declared project files. No automated test suite was present; compilation alone does not prove runtime behavior.

Repairs made in the sanitized copy:

- Correct the event-window type spelling to match its existing implementation.
- Use the existing browse label for event search feedback instead of dereferencing an unassigned field.

### Security and privacy

Original Git metadata, build output, dependency caches, user settings, deployment profiles and private signing material are excluded. Machine-specific configuration, embedded credentials and personal identifiers were removed or replaced where present. Required source, designer resources, migrations and assets remain in their original relative structure except privacy-safe identifier substitutions and companion-test grouping. Populate local credentials through the configuration described above; never commit real secrets. The ignore rules exclude local secret files. Third-party frontend assets are retained where the pages depend on them and marked as vendored.

</details>
