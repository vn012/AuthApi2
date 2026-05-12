# Projects and dependencies analysis

This document provides a comprehensive overview of the projects and their dependencies in the context of upgrading to .NETCoreApp,Version=v10.0.

## Table of Contents

- [Executive Summary](#executive-Summary)
  - [Highlevel Metrics](#highlevel-metrics)
  - [Projects Compatibility](#projects-compatibility)
  - [Package Compatibility](#package-compatibility)
  - [API Compatibility](#api-compatibility)
- [Aggregate NuGet packages details](#aggregate-nuget-packages-details)
- [Top API Migration Challenges](#top-api-migration-challenges)
  - [Technologies and Features](#technologies-and-features)
  - [Most Frequent API Issues](#most-frequent-api-issues)
- [Projects Relationship Graph](#projects-relationship-graph)
- [Project Details](#project-details)

  - [Application\Application.csproj](#applicationapplicationcsproj)
  - [AuthApi\AuthApi.csproj](#authapiauthapicsproj)
  - [Domain\Domain.csproj](#domaindomaincsproj)
  - [Infrastructure.IOC\Infrastructure.IOC.csproj](#infrastructureiocinfrastructureioccsproj)
  - [Infrastructure\Infrastructure.csproj](#infrastructureinfrastructurecsproj)


## Executive Summary

### Highlevel Metrics

| Metric | Count | Status |
| :--- | :---: | :--- |
| Total Projects | 5 | 1 require upgrade |
| Total NuGet Packages | 9 | 3 need upgrade |
| Total Code Files | 48 |  |
| Total Code Files with Incidents | 1 |  |
| Total Lines of Code | 2570 |  |
| Total Number of Issues | 4 |  |
| Estimated LOC to modify | 0+ | at least 0,0% of codebase |

### Projects Compatibility

| Project | Target Framework | Difficulty | Package Issues | API Issues | Est. LOC Impact | Description |
| :--- | :---: | :---: | :---: | :---: | :---: | :--- |
| [Application\Application.csproj](#applicationapplicationcsproj) | net10.0 | ✅ None | 0 | 0 |  | ClassLibrary, Sdk Style = True |
| [AuthApi\AuthApi.csproj](#authapiauthapicsproj) | net8.0 | 🟢 Low | 3 | 0 |  | AspNetCore, Sdk Style = True |
| [Domain\Domain.csproj](#domaindomaincsproj) | net10.0 | ✅ None | 0 | 0 |  | ClassLibrary, Sdk Style = True |
| [Infrastructure.IOC\Infrastructure.IOC.csproj](#infrastructureiocinfrastructureioccsproj) | net10.0 | ✅ None | 0 | 0 |  | ClassLibrary, Sdk Style = True |
| [Infrastructure\Infrastructure.csproj](#infrastructureinfrastructurecsproj) | net10.0 | ✅ None | 0 | 0 |  | ClassLibrary, Sdk Style = True |

### Package Compatibility

| Status | Count | Percentage |
| :--- | :---: | :---: |
| ✅ Compatible | 6 | 66,7% |
| ⚠️ Incompatible | 1 | 11,1% |
| 🔄 Upgrade Recommended | 2 | 22,2% |
| ***Total NuGet Packages*** | ***9*** | ***100%*** |

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 345 |  |
| ***Total APIs Analyzed*** | ***345*** |  |

## Aggregate NuGet packages details

| Package | Current Version | Suggested Version | Projects | Description |
| :--- | :---: | :---: | :--- | :--- |
| AutoMapper | 12.0.1 |  | [Application.csproj](#applicationapplicationcsproj) | ✅Compatible |
| FluentValidation | 11.11.0 |  | [Application.csproj](#applicationapplicationcsproj) | ✅Compatible |
| FluentValidation.AspNetCore | 11.3.0 |  | [AuthApi.csproj](#authapiauthapicsproj) | ⚠️O pacote NuGet foi preterido |
| Microsoft.AspNetCore.OpenApi | 10.0.11 | 10.0.7 | [AuthApi.csproj](#authapiauthapicsproj) | Recomenda-se a atualização do pacote NuGet |
| Microsoft.EntityFrameworkCore | 10.0.11 |  | [Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Microsoft.EntityFrameworkCore.Design | 10.0.11 | 10.0.7 | [AuthApi.csproj](#authapiauthapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | Recomenda-se a atualização do pacote NuGet |
| Microsoft.EntityFrameworkCore.SqlServer | 10.0.11 |  | [Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Microsoft.Extensions.Logging.Abstractions | 10.0.2 |  | [Application.csproj](#applicationapplicationcsproj) | ✅Compatible |
| Swashbuckle.AspNetCore | 6.6.2 |  | [AuthApi.csproj](#authapiauthapicsproj) | ✅Compatible |

## Top API Migration Challenges

### Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |

### Most Frequent API Issues

| API | Count | Percentage | Category |
| :--- | :---: | :---: | :--- |

## Projects Relationship Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart LR
    P1["<b>📦&nbsp;Application.csproj</b><br/><small>net10.0</small>"]
    P2["<b>📦&nbsp;AuthApi.csproj</b><br/><small>net8.0</small>"]
    P3["<b>📦&nbsp;Domain.csproj</b><br/><small>net10.0</small>"]
    P4["<b>📦&nbsp;Infrastructure.IOC.csproj</b><br/><small>net10.0</small>"]
    P5["<b>📦&nbsp;Infrastructure.csproj</b><br/><small>net10.0</small>"]
    P1 --> P3
    P2 --> P4
    P4 --> P3
    P4 --> P5
    P4 --> P1
    P5 --> P3
    P5 --> P1
    click P1 "#applicationapplicationcsproj"
    click P2 "#authapiauthapicsproj"
    click P3 "#domaindomaincsproj"
    click P4 "#infrastructureiocinfrastructureioccsproj"
    click P5 "#infrastructureinfrastructurecsproj"

```

## Project Details

<a id="applicationapplicationcsproj"></a>
### Application\Application.csproj

#### Project Info

- **Current Target Framework:** net10.0✅
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 1
- **Dependants**: 2
- **Number of Files**: 13
- **Lines of Code**: 247
- **Estimated LOC to modify**: 0+ (at least 0,0% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (2)"]
        P4["<b>📦&nbsp;Infrastructure.IOC.csproj</b><br/><small>net10.0</small>"]
        P5["<b>📦&nbsp;Infrastructure.csproj</b><br/><small>net10.0</small>"]
        click P4 "#infrastructureiocinfrastructureioccsproj"
        click P5 "#infrastructureinfrastructurecsproj"
    end
    subgraph current["Application.csproj"]
        MAIN["<b>📦&nbsp;Application.csproj</b><br/><small>net10.0</small>"]
        click MAIN "#applicationapplicationcsproj"
    end
    subgraph downstream["Dependencies (1"]
        P3["<b>📦&nbsp;Domain.csproj</b><br/><small>net10.0</small>"]
        click P3 "#domaindomaincsproj"
    end
    P4 --> MAIN
    P5 --> MAIN
    MAIN --> P3

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 0 |  |
| ***Total APIs Analyzed*** | ***0*** |  |

<a id="authapiauthapicsproj"></a>
### AuthApi\AuthApi.csproj

#### Project Info

- **Current Target Framework:** net8.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** AspNetCore
- **Dependencies**: 1
- **Dependants**: 0
- **Number of Files**: 8
- **Number of Files with Incidents**: 1
- **Lines of Code**: 216
- **Estimated LOC to modify**: 0+ (at least 0,0% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["AuthApi.csproj"]
        MAIN["<b>📦&nbsp;AuthApi.csproj</b><br/><small>net8.0</small>"]
        click MAIN "#authapiauthapicsproj"
    end
    subgraph downstream["Dependencies (1"]
        P4["<b>📦&nbsp;Infrastructure.IOC.csproj</b><br/><small>net10.0</small>"]
        click P4 "#infrastructureiocinfrastructureioccsproj"
    end
    MAIN --> P4

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 345 |  |
| ***Total APIs Analyzed*** | ***345*** |  |

<a id="domaindomaincsproj"></a>
### Domain\Domain.csproj

#### Project Info

- **Current Target Framework:** net10.0✅
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 0
- **Dependants**: 3
- **Number of Files**: 12
- **Lines of Code**: 175
- **Estimated LOC to modify**: 0+ (at least 0,0% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (3)"]
        P1["<b>📦&nbsp;Application.csproj</b><br/><small>net10.0</small>"]
        P4["<b>📦&nbsp;Infrastructure.IOC.csproj</b><br/><small>net10.0</small>"]
        P5["<b>📦&nbsp;Infrastructure.csproj</b><br/><small>net10.0</small>"]
        click P1 "#applicationapplicationcsproj"
        click P4 "#infrastructureiocinfrastructureioccsproj"
        click P5 "#infrastructureinfrastructurecsproj"
    end
    subgraph current["Domain.csproj"]
        MAIN["<b>📦&nbsp;Domain.csproj</b><br/><small>net10.0</small>"]
        click MAIN "#domaindomaincsproj"
    end
    P1 --> MAIN
    P4 --> MAIN
    P5 --> MAIN

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 0 |  |
| ***Total APIs Analyzed*** | ***0*** |  |

<a id="infrastructureiocinfrastructureioccsproj"></a>
### Infrastructure.IOC\Infrastructure.IOC.csproj

#### Project Info

- **Current Target Framework:** net10.0✅
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 3
- **Dependants**: 1
- **Number of Files**: 1
- **Lines of Code**: 28
- **Estimated LOC to modify**: 0+ (at least 0,0% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (1)"]
        P2["<b>📦&nbsp;AuthApi.csproj</b><br/><small>net8.0</small>"]
        click P2 "#authapiauthapicsproj"
    end
    subgraph current["Infrastructure.IOC.csproj"]
        MAIN["<b>📦&nbsp;Infrastructure.IOC.csproj</b><br/><small>net10.0</small>"]
        click MAIN "#infrastructureiocinfrastructureioccsproj"
    end
    subgraph downstream["Dependencies (3"]
        P3["<b>📦&nbsp;Domain.csproj</b><br/><small>net10.0</small>"]
        P5["<b>📦&nbsp;Infrastructure.csproj</b><br/><small>net10.0</small>"]
        P1["<b>📦&nbsp;Application.csproj</b><br/><small>net10.0</small>"]
        click P3 "#domaindomaincsproj"
        click P5 "#infrastructureinfrastructurecsproj"
        click P1 "#applicationapplicationcsproj"
    end
    P2 --> MAIN
    MAIN --> P3
    MAIN --> P5
    MAIN --> P1

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 0 |  |
| ***Total APIs Analyzed*** | ***0*** |  |

<a id="infrastructureinfrastructurecsproj"></a>
### Infrastructure\Infrastructure.csproj

#### Project Info

- **Current Target Framework:** net10.0✅
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 2
- **Dependants**: 1
- **Number of Files**: 16
- **Lines of Code**: 1904
- **Estimated LOC to modify**: 0+ (at least 0,0% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (1)"]
        P4["<b>📦&nbsp;Infrastructure.IOC.csproj</b><br/><small>net10.0</small>"]
        click P4 "#infrastructureiocinfrastructureioccsproj"
    end
    subgraph current["Infrastructure.csproj"]
        MAIN["<b>📦&nbsp;Infrastructure.csproj</b><br/><small>net10.0</small>"]
        click MAIN "#infrastructureinfrastructurecsproj"
    end
    subgraph downstream["Dependencies (2"]
        P3["<b>📦&nbsp;Domain.csproj</b><br/><small>net10.0</small>"]
        P1["<b>📦&nbsp;Application.csproj</b><br/><small>net10.0</small>"]
        click P3 "#domaindomaincsproj"
        click P1 "#applicationapplicationcsproj"
    end
    P4 --> MAIN
    MAIN --> P3
    MAIN --> P1

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 0 |  |
| ***Total APIs Analyzed*** | ***0*** |  |

