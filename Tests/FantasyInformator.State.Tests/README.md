# FantasyInformator.State.Tests

Tests for `FantasyInformator.State`: its states, handlers, behaviors and extensions.

## Circular reference demo

`CircularReferenceDemo/` holds two states that send an action to each other in one chain, which hangs and fails the build. It is left out of the build unless you switch it on. See [CircularReferenceDemo/README.md](CircularReferenceDemo/README.md) for what it shows and how to switch it on.
