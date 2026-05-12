# .NET 10 Upgrade - Scenario Instructions

## Strategy
**Selected**: All-At-Once  
**Rationale**: 1 project needs framework upgrade (AuthApi.csproj net8.0→net10.0), 4 projects already on net10.0, no API breaking changes, clear package version path. Low-risk, straightforward upgrade.

### Execution Constraints
- Single atomic upgrade — all projects updated together
- Validate full solution build after framework and package updates
- No phased rollout or tier-based ordering required
- Success criteria: solution builds with 0 errors, all tests pass

## Preferences
- **Flow Mode**: Automatic
- **Commit Strategy**: After Each Task
- **Pace**: Standard

## Decisions
- Strategy selected: All-At-Once (2024-01-15, based on assessment analysis)

## Custom Instructions
<!-- Task-specific overrides go here if needed -->
