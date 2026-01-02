# Repository Guidelines

## Project Structure & Module Organization
- `IP_Web.sln` is the main solution; most projects are classic .NET Framework (ex: `TargetFrameworkVersion v4.8`).
- Domain layers live in `IP_Web.Domain.*` and common abstractions in `IP_Web.Domain.Common`.
- Data access/infrastructure projects are in `IP_Web.DataAccess.*` and `Infrastructure.*`.
- Service layers are in `IP_Web.Service.*` plus `Service/` and `ServicesAndWebApps/` for application hosts.
- Tests are spread across `*UnitTests` projects and `ImportExcel.functionalTests`; auxiliary docs and tools are under `Docs/`, `Tools/`, and `Scripts/`.

## Build, Test, and Development Commands
- Build the solution (Developer Command Prompt):
  - `msbuild IP_Web.sln /t:Build /p:Configuration=Debug`
- Run unit tests with VS Test (after build):
  - `vstest.console.exe <path>\\bin\\Debug\\*.UnitTests.dll /Settings:TestSettings.runsettings`
- For SDK-style projects (if present), `dotnet test <project.csproj>` also works; prefer the solution-level approach above for consistency.

## Coding Style & Naming Conventions
- Follow existing C# style: 4-space indentation, PascalCase for types/methods, camelCase for locals and parameters.
- Keep namespaces aligned with folder structure (ex: `IP_Web.Domain.Student`).
- New projects should follow the `IP_Web.*` naming pattern to match existing layers.

## Testing Guidelines
- Test frameworks in use: MSTest (`MSTest.TestFramework`) and xUnit (`xunit`).
- Unit tests are typically named with a `_Spec` suffix (ex: `Entities/University_Spec.cs`).
- Use `TestSettings.runsettings` when running the full test suite to keep environment-specific settings consistent.

## Commit & Pull Request Guidelines
- Use the commit format from `.vscode/commit-message.md`:
  - `<type>:(subject)</type>` with optional body and footer blocks separated by blank lines.
  - Types include `feat`, `fix`, `docs`, `style`, `refactor`, `perf`, `test`, `ci`.
  - Subject is imperative, max 75 characters; body lines max 100 characters.
- Follow templates in `PULL_REQUEST.md` and `PULL_REQUEST_DESCRIPTION.md`:
  - Describe scope, list major changes, and note tooling/data updates.
  - Link related issues and include screenshots/logs when UI or reports change.

## Configuration & Data Notes
- JSON/report tooling and documentation live under `Docs/統計說明/報表清單程式/`.
- Keep sensitive connection details out of source; use local settings or runsettings files instead of hardcoding.
