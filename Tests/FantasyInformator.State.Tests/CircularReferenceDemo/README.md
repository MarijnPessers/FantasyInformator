# Circular reference demo

Two states whose handlers send an action to each other in one chain: `AState`, then `BState`, then `AState` again. A chain like that hangs. This folder is an example of that cycle.

## What it does

`StateLockBehavior` locks a state while one of its actions runs. A handler that waits for an action on another state keeps its own lock meanwhile.

1. `AState.CallBAction` locks `AState`. `CallBHandler` sends `BState.CallAAction` and waits for it.
2. `BState.CallAAction` locks `BState`. `CallAHandler` sends `AState.StubAction` and waits for it.
3. `AState.StubAction` needs the lock of `AState`, which step 1 still holds while it waits for step 2. Nothing moves. `StubHandler` does nothing.

With the demo switched on, the build fails: `StateCycleAnalyzer` reports error `FIS0001` on the `Send` in `CallBHandler` and on the `Send` in `CallAHandler`. TWS0002 (TimeWarp's warning for a `Send` inside a handler) shows on both too.

## How to switch it on

The files in this folder are left out of the build. To include them, build with the property `CircularDemo` set to `true`:

```
dotnet build Tests/FantasyInformator.State.Tests -p:CircularDemo=true
```

In Visual Studio, set `<CircularDemo>false</CircularDemo>` in the first `PropertyGroup` of `FantasyInformator.State.Tests.csproj` to `true`, and back to `false` when you are done.
