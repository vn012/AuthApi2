# 01-framework-and-packages: Update Target Frameworks and NuGet Packages

Upgrade the primary application project (`AuthApi.csproj`) from .NET 8.0 to .NET 10.0, and update deprecated/outdated NuGet packages across all projects.

**Key changes**:
- Update `AuthApi.csproj` TargetFramework: net8.0 → net10.0
- Replace deprecated `FluentValidation.AspNetCore` 11.3.0 with current `FluentValidation` package compatible with net10.0
- Update `Microsoft.AspNetCore.OpenApi` from 10.0.11 → 10.0.7
- Update `Microsoft.EntityFrameworkCore.Design` from 10.0.11 → 10.0.7

All other projects already target net10.0 and use compatible packages.

**Done when**: 
- AuthApi.csproj target framework updated to net10.0
- All deprecated packages replaced
- Solution builds without errors
- No compilation warnings related to framework or package incompatibilities

