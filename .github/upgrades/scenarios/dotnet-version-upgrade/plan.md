# .NET Version Upgrade Plan

## Overview

**Target**: Upgrade AuthAPI solution to .NET 10.0 (LTS)  
**Scope**: 5 projects total (1 requires framework upgrade from net8.0 to net10.0, 4 already on net10.0); update deprecated/outdated NuGet packages; straightforward upgrade with no breaking API changes expected.

### Selected Strategy
**All-At-Once** — All projects upgraded simultaneously in a single atomic operation.  
**Rationale**: Only 1 project (AuthApi.csproj) needs framework update; 4 projects already on net10.0; assessment shows clear compatible package versions and no API incompatibilities. Straightforward, low-risk upgrade.

## Tasks

### 01-framework-and-packages: Update Target Frameworks and NuGet Packages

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

---

### 02-validation: Verify Build and Tests

Ensure the solution builds cleanly after all upgrades and all tests pass.

**Done when**:
- Solution compiles with 0 errors
- All unit tests pass
- Solution is ready for integration/deployment

