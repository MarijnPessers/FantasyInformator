# Updating TimeWarp.State to a non-beta version

## Why

- State uses `TimeWarp.State` 12.0.0-beta.8 (`FantasyInformator.State/FantasyInformator.State.csproj`).
- That version asks for `Microsoft.AspNetCore.Components.Web` 10.0.12, which brings `Microsoft.Extensions.Validation` 10.0.12.
- `FantasyInformator.Tests` warns NU1903: that package has a known high severity vulnerability (https://github.com/advisories/GHSA-rqwp-67g9-2w53).

## Items

- See whether a non-beta version of `TimeWarp.State` exists, and which `Microsoft.AspNetCore.Components.Web` version it asks for.
- When it does: update `TimeWarp.State` (and `TimeWarp.Mediator.Generators` when needed), following `Specs/persistent/timewarp-state.spec.md`.
- Check that the `Microsoft.Extensions.Validation` version it brings is not in the advisory.
