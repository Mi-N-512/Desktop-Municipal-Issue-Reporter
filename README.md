# Desktop Municipal Issue Reporter

Records municipal issues and feedback, displays submissions, and searches local sample events with recommendations.

## Implemented behavior and limitations

Records municipal issues and feedback, displays submissions, and searches local sample events with recommendations.

Service-request status is a coming-soon placeholder; local JSON storage only and no municipal API. Desktop UI interaction was not manually verified.

## Technology and architecture

- Language: C#.
- Framework: Windows Forms / .NET Framework.
- Application type: Windows desktop application.
- Target framework(s): v4.7.2.
- Build system: Visual Studio MSBuild.

The entry point and supporting classes implement the behavior directly; no separate backend is included.

Entry points: `PROG7312_POE/Program.cs`.

## Important structure

- `PROG7312_POE_PT2.sln`
- `PROG7312_POE/PROG7312_POE.csproj`
- `PROG7312_POE/Models/`
- `PROG7312_POE/DataStructures/`

## Prerequisites and setup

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

## Environment and local configuration

No required environment variables are read by the implemented code.

Example (PowerShell):

```powershell
# No secret configuration required for this sample.
```

## Database, datasets and external systems

Uses local JSON files written by the data-structure helpers and fictional events defined in source. No municipal API or external database is integrated.

## Verification

Build passed but no meaningful tests exist. Verified on Windows on 2026-09-10 using the declared project files. No automated test suite was present; compilation alone does not prove runtime behavior.

Repairs made in the sanitized copy:

- Correct the event-window type spelling to match its existing implementation.
- Use the existing browse label for event search feedback instead of dereferencing an unassigned field.

## Security and privacy

Original Git metadata, build output, dependency caches, user settings, deployment profiles and private signing material are excluded. Machine-specific configuration, embedded credentials and personal identifiers were removed or replaced where present. Required source, designer resources, migrations and assets remain in their original relative structure except privacy-safe identifier substitutions and companion-test grouping. Populate local credentials through the configuration described above; never commit real secrets. The ignore rules exclude local secret files. Third-party frontend assets are retained where the pages depend on them and marked as vendored.
