using FantasyInformator.State.Behaviors;
using TimeWarp.Mediator;
using TimeWarp.State;

[assembly: MediatorAssembly]
[assembly: MediatorScope(typeof(ClientPipeline))]
[assembly: MediatorBehavior(typeof(TraceBehavior<,>), Scope = typeof(ClientPipeline))]

// Runs inside TraceBehavior, so its notice gets the action's trace, and outside StateLockBehavior, so pinning the notice
// doesn't wait for the lock of the failing action's state.
[assembly: MediatorBehavior(typeof(UncaughtExceptionBehavior<,>), order: 50, Scope = typeof(ClientPipeline))]
[assembly: MediatorBehavior(typeof(StateLockBehavior<,>), order: 250, Scope = typeof(ClientPipeline))]
[assembly: MediatorBehavior(typeof(SpinnerBehavior<,>), order: 500, Scope = typeof(ClientPipeline))]
