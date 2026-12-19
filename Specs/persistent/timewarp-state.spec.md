# TimeWarp.State

How TimeWarp.State and its mediator, TimeWarp.Mediator, work, and how we use them. A fact without "Verified" is unverified; ❌ marks what is still unknown.

## Version

- We use `TimeWarp.State` 12.0.0-beta.8. 11.x depends on MediatR, which is banned; 12 uses TimeWarp.Mediator instead.
- Every project that references the package does so with `ExcludeAssets="contentFiles"`. The package holds `contentFiles/any/net10.0/tsconfig.json`, which NuGet otherwise links into the project, so it shows in Solution Explorer. Verified 16 Nov 2026: the file is in the package folder and showed in the IDE.
- 12.0.0-beta.8 depends on `TimeWarp.Mediator.Contracts` 14.0.0-beta.1, `AnyClone` 1.1.6, `JetBrains.Annotations`, `Microsoft.AspNetCore.Components.Web` 10.0.12, `Microsoft.CodeAnalysis.CSharp` 4.14.0, `Microsoft.Extensions.Logging.Abstractions` 10.0.12 and `TypeSupport` 1.2.0. Verified in a referencing project's `obj/project.assets.json`.
- The package holds `lib/net10.0/TimeWarp.State.dll`, the analyzers `timewarp-state-analyzer.dll` and `timewarp-state-source-generator.dll`, and `build`, `buildTransitive` and `buildMultiTargeting` copies of `TimeWarp.State.props`. Verified in `project.assets.json`.
- The only change in beta.8 (PR #615): "allow-list JavaScript-dispatchable actions".
- An earlier session noted 12.0.0-beta.17 (6 Nov 2026) as the newest beta and said it targets `net11.0` only. Not rechecked.

## Where to look

- Source: https://github.com/TimeWarpEngineering/timewarp-state/tree/v12.0.0-beta.8, called "the State tag" below. Always read this tag: `master` differs from it. For example, `UseReduxDevTools` was removed in 12.0.0-beta.11, and 12.0.0-beta.16 moved to TimeWarp.Mediator 15.0.0-beta.1, which isn't a drop-in for 14.0.
- README: https://www.nuget.org/packages/TimeWarp.State/12.0.0-beta.8. `README.md` at the State tag gives a 404.
- The docs site (https://timewarpengineering.github.io/timewarp-state/) is out of date: it still describes MediatR and .NET 8.
- TimeWarp's own examples at the State tag: `samples/00-state-action-handler/server/sample-00-server/` (`program.cs`, `mediator-scope.cs`, `global-usings.cs`, `.csproj`) and `tests/timewarp-state-tests/`.
- TimeWarp.Mediator facts come from its tag `v14.0.0-beta.1` (the version in use) or `v14.0.0`, named at each fact. Not read yet: `documentation/m2-named-pipelines.md` and `migration.md` in the Mediator repository.

## Registering

Source, unless stated otherwise: the sample's `program.cs`, `mediator-scope.cs` and `.csproj`, `source/timewarp-state/timewarp-state.csproj`, `source/timewarp-state/assembly-marker.cs`, `source/timewarp-state/extensions/service-collection-extensions.add-timewarp-state.cs` and `tests/test-app/test-app-server/` at the State tag.

- `AddTimeWarpState` registers nothing mediator-related; its code says so. Verified 15 Nov 2026: `AddTimeWarpState` alone leaves `TimeWarp.Mediator.ISender` unregistered ("No service for type 'TimeWarp.Mediator.ISender' has been registered.").
- The TimeWarp.State package doesn't reference the mediator's source generator, so the project that starts the app (the host) does:
  - It references `TimeWarp.Mediator.Generators` 14.0.0-beta.1 with `PrivateAssets="all"`. The generator writes `AddGeneratedMediator()`, `AddGeneratedMediator<TScope>()` and a `Mediator` class into the host assembly.
  - The generated DI methods are in the namespace `Microsoft.Extensions.DependencyInjection`. Source: a comment in `test-app-server.csproj`.
  - It registers the mediator before TimeWarp.State:

    ```csharp
    builder.Services.AddGeneratedMediator<ClientPipeline>();
    builder.Services.AddTimeWarpState();
    ```

  - It holds `[assembly: MediatorScope(typeof(ClientPipeline))]`. Without it, a client `Send` gives the analyzer error TWM004.
- Every generated type is `internal`, so only the project that references the generator can call `AddGeneratedMediator<TScope>()`; a project that references that project can't. Source: `source/timewarp-mediator-generators/mediator-emitter.cs` and `documentation/m1-generated-mediator.md` at the Mediator tag `v14.0.0`, read 25 Nov 2026.
- Only one generated mediator may exist in a compile graph. TimeWarp's test app uses `AddServerPipelineMediator()` for its second one, to avoid CS0121.
- The documented layout: the host references `TimeWarp.Mediator.Generators` and calls `AddGeneratedMediator<TScope>()`; a library that holds handlers references only Contracts and Analyzers and holds `[assembly: MediatorAssembly]`. Source: `documentation/generated-vs-legacy.md` at the Mediator tag `v14.0.0`.
- ❌ Not stated in the docs read: whether the generator works in a library that isn't the host, whether it only works for an `Exe`, and what happens when two projects of one graph reference it (the docs only say the internal types avoid CS0436). `message-graph-builder.cs` and `membership.cs` at `v14.0.0` gave a 404.
- `AddTimeWarpState(x => x.Assemblies = [...])` exists in beta.8. Verified: a test class compiles with it. In 11.0.3 it was needed, because by default only the calling assembly was scanned. ❌ Not known: whether beta.8 still needs it.
- The store depends on `ISender<ClientPipeline>`. TimeWarp's `store-get-or-add-tests.cs` registers a stand-in for it.

### How we register

- A test project that sends actions references the generator, holds `MediatorScope.cs`, calls `AddGeneratedMediator<ClientPipeline>()` before `AddTimeWarpState`, and sends through `ISender<ClientPipeline>`.
- The project that holds the states and handlers holds `MediatorAssembly.cs` with `[assembly: MediatorAssembly]` and `[assembly: MediatorScope(typeof(ClientPipeline))]`, so the generator finds its handlers and puts them in the client pipeline.

## Pipelines

- `ClientPipeline` (`public sealed class ClientPipeline;`) and `ServerPipeline` are marker types in the namespace `TimeWarp.State`. Verified in `source/timewarp-state/pipelines/` at the State tag.
- `client-pipeline.cs` says that server handlers never run the client pipeline's behaviors.

## States, actions and handlers

Verified: code written like this compiles. How we write them is a rule. Source: Marijn's code, 15 Nov 2026.

- A state is a `public sealed partial class OrderState : State<OrderState>`, with its data as properties with a `private set`, and `public override void Initialize()`.
- An action is a `record` that implements `IAction`, nested in its state class: `public record AddOrderAction(Order Order) : IAction;`.
- A handler derives from `ActionHandler<TAction>` directly: `public class AddOrderHandler(IStore store) : ActionHandler<AddOrderAction>`. It reads its state through a private property, `store.GetState<OrderState>()`, and overrides `public override ValueTask Handle(AddOrderAction request, CancellationToken cancellationToken)`.
- `IStore.GetState<T>()` reads a state outside a component.
- Files:
  - `Store/` holds the states, one file per state: `Store/OrderState.cs`.
  - `Store/<state name without "State">/` holds one file per action and its handler, named after the handler: `Store/Order/AddOrderHandler.cs`. The file holds `public partial class OrderState { ... }` with the action and the handler nested inside.
  - Every file in `Store/` and its subfolders uses the namespace `<Project>.Store`, because the parts of a partial class must share one namespace. `.editorconfig` turns IDE0130 (namespace must match folder) off.
  - Abstract base classes go in `Abstractions/`, namespace `<Project>.Abstractions`.
  - Behaviors go in `Behaviors/`, namespace `<Project>.Behaviors`: `Behaviors/TraceBehavior.cs`.
- `ActionHandler<TAction>` is in TimeWarp.Mediator.Contracts, namespace `TimeWarp.Mediator`. Source: `source/timewarp-mediator-contracts/i-action-handler.cs` at the Mediator tag `v14.0.0-beta.1`:

  ```csharp
  public interface IActionHandler<in TAction> : IRequestHandler<TAction>
      where TAction : IAction
  {
      new ValueTask Handle(TAction request, CancellationToken cancellationToken);
  }

  public abstract class ActionHandler<TAction> : IActionHandler<TAction>
      where TAction : IAction
  {
      public abstract ValueTask Handle(TAction request, CancellationToken cancellationToken);

      Task IRequestHandler<TAction>.Handle(TAction request, CancellationToken cancellationToken)
      {
          return Handle(request, cancellationToken).AsTask();
      }
  }
  ```

- TimeWarp.State adds `StateActionHandler<TAction>` (namespace `TimeWarp.State`, `source/timewarp-state/base/state-action-handler.cs`), which derives from `ActionHandler<TAction>`. TimeWarp's sample handlers derive from it; ours don't.
- TimeWarp.State adds no global `using TimeWarp.State;`. Verified 15 Nov 2026: `ClientPipeline` gave CS0246 in a file without that `using`. TimeWarp's own test and sample projects put `global using TimeWarp.Mediator;` and `global using TimeWarp.State;` in a `global-usings.cs`.

## How the generator finds handlers

Source: `source/timewarp-mediator-analyzers/membership.cs`, `message-graph-builder.cs`, `source/timewarp-mediator-contracts/mediator-assembly-attribute.cs`, `mediator-assemblies-attribute.cs` and `source/timewarp-mediator-generators/build-transitive/timewarp-mediator-generators.props`, at the Mediator tag `v14.0.0-beta.1` (commit `40a9841`).

- The generator only looks for handlers in member assemblies. It ignores an assembly that isn't a member without any error, so sending one of its actions throws `NoHandlerException`. Verified 15 Nov 2026: "No handler registered for request type '<Namespace>.<State>+<Action>'."
- A project is a member when one of these holds:
  - It references `TimeWarp.Mediator.Generators` (the package's props set `TimeWarpMediatorAssembly=true`).
  - It holds `[assembly: MediatorAssembly]`.
  - The host lists it with `[assembly: MediatorAssemblies(typeof(SomeTypeInIt))]`.
- Both attributes are in the namespace `TimeWarp.Mediator`. Referencing only TimeWarp.State (and so Contracts) isn't enough.
- TimeWarp.State itself is a member: its `assembly-marker.cs` holds `[assembly: MediatorAssembly]`, `[assembly: MediatorScope(typeof(ClientPipeline))]` and four `[assembly: MediatorBehavior(...)]` lines.
- A handler must be a concrete, non-generic class that isn't private or protected (`internal` is fine). The generator reads all of its interfaces, including those of its base classes, so an abstract base class of our own in between is fine.
- A handler's scope (pipeline) comes only from the handler's and the action's own types and their own assembly; the host's `MediatorScope` doesn't apply to handlers in another project. ❌ Not known: whether a handler without a scope can be reached through `ISender<ClientPipeline>`.

## Behaviors (steps around every action)

- The interface, namespace `TimeWarp.Mediator`: `IPipelineBehavior<in TRequest, TResponse> where TRequest : notnull`, with `Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)`. `next` is `public delegate Task<TResponse> RequestHandlerDelegate<TResponse>(CancellationToken t = default);`. Source: `source/timewarp-mediator-contracts/i-pipeline-behavior.cs` at the Mediator tag `v14.0.0-beta.1`. `master` has a different, `ValueTask`-based signature.
- TimeWarp's behaviors, which ours follow, are declared like `sealed class TelemetryBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull, IAction`.
- An action's response is `TimeWarp.Mediator.Unit`, with `Unit.Value` and `Unit.Task` (a finished `Task<Unit>`). Source: `source/timewarp-mediator-contracts/unit.cs` at the Mediator tag `v14.0.0-beta.1`.
- A behavior is switched on with an attribute, never by registering it in DI by hand: `[assembly: MediatorBehavior(typeof(ReduxDevToolsBehavior<,>), order: 100, Scope = typeof(ClientPipeline))]`.
  - `MediatorBehaviorAttribute(Type behaviorType, int order = 0)` has a settable `Type? Scope`. A lower order wraps the rest (runs first); on equal order, the first attribute is outermost. A behavior without `Scope` runs only on the unscoped pipeline, never on a scoped one. Source: `source/timewarp-mediator-contracts/mediator-behavior-attribute.cs` at the Mediator tag `v14.0.0-beta.1`.
  - The host's generated `AddGeneratedMediator<TScope>()` registers every behavior of that scope as scoped, and the mediator gets each one with `GetRequiredService`, so a behavior gets its services through its constructor. `AddTimeWarpState` registers no behaviors. Source: `mediator-emitter.cs` (`EmitHandlerRegistrations`, `EmitDispatchMethods`) at the Mediator tag `v14.0.0-beta.1`, and `service-collection-extensions.add-timewarp-state.cs` at the State tag.
  - TimeWarp's own packages, at the State tag, each keep their `[assembly: ...]` lines in `assembly-marker.cs` at the project root. `TimeWarp.State.Telemetry` switches its `TelemetryBehavior` on itself (`[assembly: MediatorAssembly]`, `[assembly: MediatorScope(typeof(ClientPipeline))]` and `[assembly: MediatorBehavior(typeof(TelemetryBehavior<,>), order: 350, Scope = typeof(ClientPipeline))]`). `TimeWarp.State.Plus` leaves its behaviors off; the host declares the ones it wants, such as in `tests/test-app/test-app-client/mediator-behaviors.cs`: `[assembly: MediatorBehavior(typeof(PersistentStatePostProcessor<,>), order: 520, Scope = typeof(ClientPipeline))]`.
- We declare our behaviors in `MediatorAssembly.cs` of the project that holds them, with `Scope = typeof(ClientPipeline)`.
- From the generator's code (`message-graph-builder.cs`, `mediator-emitter.cs` at the Mediator tag `v14.0.0-beta.1`), not tested:
  - Behaviors are read from every member assembly and apply to every request in the graph with the same scope, also to handlers in the assembly that declares them.
  - An `IAction` gets `Unit` as its response, so a behavior `IPipelineBehavior<TRequest, TResponse>` (or one with `where TRequest : IAction`) wraps actions too.
  - The `Aot` profile drops all behaviors.
- The behaviors around an action, by order:
  - 50 `UncaughtExceptionBehavior`, ours: pins a Critical notice for an exception nothing caught
  - 100 `ReduxDevToolsBehavior`, in TimeWarp.State
  - 250 `StateLockBehavior`, ours
  - 300 `StateTransactionBehavior`, in TimeWarp.State
  - 350 `TelemetryBehavior`, in the opt-in package `TimeWarp.State.Telemetry`, which we don't use
  - 400 `RenderSubscriptionsPostProcessor`, in TimeWarp.State (see Blazor)
- ❌ Not known: the fourth `MediatorBehavior` line in TimeWarp.State's `assembly-marker.cs`, and the order of our `TraceBehavior`.

## Copying and locking states

- `StateTransactionBehavior` (order 300) copies the state before each action and puts the original back when the handler throws. In order: it gets the current state from the store, clones it, calls `Store.SetState(clone)` before the `try`, runs the handler, and on an exception calls `Store.SetState(original)`. It takes no lock. `TimeWarpStateOptions.UseStateTransactionBehavior` (`bool`, default `true`) switches it off; it then goes straight to `next`, without copying. Source: `source/timewarp-state/extensions/timewarp-state-options.cs` and `source/timewarp-state/features/pipeline/state-transaction-behavior.cs` at the State tag, read 27 Nov 2026.
- The copy is made with AnyClone 1.1.6. AnyClone keeps a `static` `Dictionary` (`_memberUpdaterCache` in `CloneProvider.cs`) without a lock, filled the first time it copies an `init`-only field. Two copies at once can break it: "Operations that change non-concurrent collections must have exclusive access". Verified 16 Nov 2026 in tests running in parallel. Source: AnyClone `master`; GitHub has no tag for 1.1.6.
- So our state tests and the app switch `UseStateTransactionBehavior` off. A handler that throws halfway leaves its changes in the state.
- Nothing in TimeWarp.State runs one action at a time. `Store` locks only while it creates or removes a state (`StateInitializationLocks`); `SetState` writes `PreviousStates` and `States` without a lock. So two actions on the same state that run at the same time on different threads can lose a change: each clones the same old state, and the last `SetState` wins. Source: `source/timewarp-state/store/store.cs` at the State tag, read 27 Nov 2026.
- `IStore.GetSemaphore(Type stateType)` returns a `SemaphoreSlim(1, 1)` per state class (`null` when the state doesn't exist yet); `RemoveState` disposes it. No caller that waits on it was found in `store.cs`, `i-store.cs`, `state-transaction-behavior.cs` or `base/state-action-handler.cs`. Not checked: the rest of the repository (GitHub code search needs a sign-in).
- Our `StateLockBehavior` (order 250, so before `StateTransactionBehavior`) holds the semaphore of the state the action is nested in while the action runs, and releases it in a `finally`. A second action on the same state waits. So a handler never sends an action to its own state: it would wait forever.
- What TimeWarp says itself, from GitHub (read 2 Dec 2026; the pages aren't in the State tag, they are on `master` and newer):
  - PR #631 (StevenTCramer, merged 10 Oct 2026): "Actions are not serialized, and the behavior does not take a blocking wait." "Per-state serialization is deferred because a lock around `Handle` deadlocks a re-entrant wait on the same state." "`GetSemaphore` is unchanged." "Not in scope: deleting `IStore.GetSemaphore` and per-state serialization." So TimeWarp knows about the lost change, left it open on purpose, and the deadlock is the same one our `StateLockBehavior` has. https://github.com/TimeWarpEngineering/timewarp-state/pull/631
  - The same PR changes `StateTransactionBehavior`: it puts the original back after a failure only when the store still holds the clone that action made, so a failing action no longer throws away a concurrent action's committed clone. Not in beta.8; which release has it is ❌ not known.
  - PR #603 (merged 21 Sep 2026): a per-type lock makes the first `GetState` and `GetSemaphore` for a state class safe; `RemoveState` takes the same lock; a losing `SemaphoreSlim` is disposed. https://github.com/TimeWarpEngineering/timewarp-state/pull/603
  - PR #617 and #626 (merged Oct 2026) replace AnyClone with a non-blocking clone and then with generated clones. So the AnyClone cache problem above is gone on `master`. Not in beta.8. https://github.com/TimeWarpEngineering/timewarp-state/pull/626
  - Issue #616 (open): blocking `SemaphoreSlim.Wait` in AnyClone's type cache throws on single-threaded Blazor WASM (.NET 11). Our `StateLockBehavior` waits on a semaphore too; whether it uses the blocking `Wait` is ❌ not checked. https://github.com/TimeWarpEngineering/timewarp-state/issues/616
  - Issue #412 (open, unanswered): "Failed to set field value" and "non-concurrent access to dictionary" on v10.0.0, with a request for thread-safety guidance. https://github.com/TimeWarpEngineering/timewarp-state/issues/412
  - Discussion #327 (2023, no replies): "We should implement this test confirm it causes a failure and if so fix it by adding locking to make it thread safe." PR #331 (2023) added a thread-safety test that failed, then skipped it. https://github.com/TimeWarpEngineering/timewarp-state/discussions/327
  - ❌ Not found: a web search for the topic gave nothing outside the GitHub repository (no blog, forum or Stack Overflow post). The diffs of #631 and #603 and the closed discussions weren't read.

## Analyzers

Source: `source/timewarp-state-analyzer/` at the State tag, read 22 Nov 2026.

- TWS0001 (Error, `timewarp-state-action-analyzer.cs`): every non-abstract class, record or struct that implements `TimeWarp.Mediator.IAction` must be nested, at any depth, in a type that implements `TimeWarp.State.IState`. Neither `State<T>` nor `partial` is required. Only generated code is skipped; test assemblies, private types and attributes get no exemption. Verified 22 Nov 2026: a record nested in a test class gave TWS0001.
- `StateInheritanceAnalyzer`: an error when a class derives from `State<T>` with a `T` other than itself; a warning when such a class isn't `sealed` or `abstract`.
- `StateReadOnlyPublicPropertiesAnalyzer`: an error on a public property of a state whose setter isn't private.
- `StateImplementationAnalyzer` (TWS001): a class that derives directly from `State<T>` needs a parameterless constructor or `ICloneable`.
- TWS0002 (Warning, `handler-must-not-send-action-analyzer.cs`): "Action handler '{0}' sends action '{1}'. Handlers must not dispatch actions; publish a notification or sequence the action from the caller." Read 2 Dec 2026, at the State tag; `master` has the same logic. Source: https://raw.githubusercontent.com/TimeWarpEngineering/timewarp-state/v12.0.0-beta.8/source/timewarp-state-analyzer/handler-must-not-send-action-analyzer.cs
  - A handler is a class that derives from `StateActionHandler<>` or `ActionHandler<>` (also through our own base classes) or implements `IActionHandler<>`.
  - It flags a `Send` on `ISender`, `ISender<T>` or `IMediator` with an `IAction` argument, and a call to a state's entry method that has a nested `{MethodName}ActionSet`. It doesn't look at `await`, so awaited and not awaited calls both count. `Publish` isn't flagged.
  - `[AllowActionSend]` on the handler or method skips it; TWS0003 (Info) then reports the exemption. Generated code isn't analyzed.
  - The reason, in the analyzer's description: "A State is an isolated feature boundary. Its action handlers do their own work and may publish a notification; they never send an action. Orchestration lives outside the state." So TimeWarp's own answer to "a handler that triggers several loads" is that the caller (a page or component) sends them. Source: `source/timewarp-state-analyzer/readme.md` and `documentation/topics/analyzers.md` at the State tag.
  - It checks handler classes only, so our `SpinnerBehavior` and `NoticeBoard` (not handlers) aren't flagged.
  - We turn it off in `.editorconfig` (4 Dec 2026): our handlers may send actions, and our own `StateCycleAnalyzer` (error `FIS0001`) stops circular sends. Source: Marijn.
- TWS0004–TWS0008 (`CatalogActionAnalyzer` and others): not read.

## Tracing

- Core TimeWarp.State and TimeWarp.Mediator create no `Activity`, as far as checked (folder lists and READMEs only, not every file).
- `TimeWarp.State.Telemetry` (at the State tag) makes each action a span, named after the action's nested type name, tagged with the action type and marked `Ok` or `Error`. Its `ActivitySource` is named `"TimeWarp.State"` (`TimeWarpStateTelemetry.ActivitySourceName`); setup from its README: `tracing.AddSource(TimeWarpStateTelemetry.ActivitySourceName);`. It only starts a span when something listens (`ActivitySource.HasListeners()`). Not checked: whether it's on NuGet for 12.0.0-beta.8.
- We don't use it: our own `TraceBehavior` creates the activity directly, so there is one even when nothing listens.
- ❌ Not known: whether the Blazor connection already has a running `Activity`.

## Blazor

- An earlier session said the Blazor parts are in a separate package, `TimeWarp.State.Blazor`, and that a Blazor host calls `AddTimeWarpStateBlazor()` besides `AddTimeWarpState()`. Not rechecked at beta.8; the component base class and the render post-processor below are in TimeWarp.State itself.
- The store is registered as scoped: `serviceCollection.TryAddScoped<IStore, Store>();`. In Blazor Server a scope lives as long as one circuit (an ASP.NET Core fact, not checked in TimeWarp), so each user session has its own store and states. Data loaded in a scope made at app start never reaches the store of a circuit. Source: `service-collection-extensions.add-timewarp-state.cs` at the State tag, read 25 Nov 2026.
- A state class is registered as transient (`TryAddTransient(type)`, in `EnsureStates`). `Store.GetState(Type)` keeps one instance per state class in its own `ConcurrentDictionary`, creates it with `ServiceProvider.GetRequiredService(stateType)` (so a state class can use constructor injection), sets `Sender` and calls `Initialize()`. Source: `source/timewarp-state/store/store.cs` at the State tag, read 25 Nov 2026.
- The component base class is `TimeWarpStateComponent` (namespace `TimeWarp.State`). It gets `IStore`, `Subscriptions` and `ISender<ClientPipeline>` through `[Inject]` properties. `GetState<TState>()` subscribes the component to that state and returns it; `GetState<TState>(false)` doesn't subscribe. Verified: it's in `TimeWarp.State.dll` 12.0.0-beta.8. Source: `source/timewarp-state/components/timewarp-state-component.cs` at the State tag, read 26 Nov 2026.
- `RenderSubscriptionsPostProcessor` (order 400), switched on by TimeWarp.State's `assembly-marker.cs`, re-renders the components subscribed to the action's state after each action. An action with `[SuppressRender]` skips that. Source: `source/timewarp-state/features/render-subscriptions/render-subscriptions-post-processor.cs` and `assembly-marker.cs` at the State tag, read 26 Nov 2026.

## Other packages and features

- `TimeWarp.State.Plus`: extras such as action tracking. Not opened.
- Action catalog (beta.8 README): opt-in. The source generator writes a registry per assembly, registered with `builder.Services.AddActionCatalog(typeof(AssemblyMarker).Assembly);`.

## Redux DevTools

Source: `source/timewarp-state/features/redux-dev-tools/` (`requests/commit/commit-handler.cs`, `redux-dev-tools-interop.cs`, `redux-dev-tools-behavior.cs`), `extensions/service-collection-extensions.use-redux-dev-tools.cs`, `extensions/timewarp-state-options.cs`, `extensions/service-collection-extensions.add-timewarp-state.cs` and `store/store.redux-dev-tools.cs` at the State tag, read 26 Nov 2026.

- `CommitHandler` (namespace `TimeWarp.Features.ReduxDevTools`) is a handler in TimeWarp.State. Its constructor needs `ILogger<CommitHandler>`, `IReduxDevToolsStore` and `ReduxDevToolsInterop`, none optional. `ReduxDevToolsInterop` needs `IReduxDevToolsStore`, `ReduxDevToolsOptions` and `IJSRuntime`.
- `ReduxDevToolsBehavior` takes those services as optional and goes straight to `next` when they're missing.
- `AddTimeWarpState` doesn't register them, and `TimeWarpStateOptions` has no switch for them. `UseReduxDevTools` does: `public static TimeWarpStateOptions UseReduxDevTools(this TimeWarpStateOptions timeWarpStateOptions, Action<ReduxDevToolsOptions>? reduxDevToolsOptionsAction = null)`, in `ServiceCollectionExtensions`, namespace `TimeWarp.State`. It registers `ReduxDevToolsInterop` (scoped), `IReduxDevToolsStore` as the registered `IStore` (scoped) and `ReduxDevToolsOptions` (singleton), and allow-lists the DevTools Start and Commit messages for JavaScript.
- `Store` implements `IReduxDevToolsStore` (`internal partial class Store : IReduxDevToolsStore`).
- Verified 26 Nov 2026: a host started in Development stops at `builder.Build()` with "Unable to resolve service for type 'TimeWarp.State.IReduxDevToolsStore' while attempting to activate 'TimeWarp.Features.ReduxDevTools.CommitHandler'". So `AddGeneratedMediator<ClientPipeline>()` registers TimeWarp.State's own `CommitHandler` (scoped), and the start-up check of all services fails on it.
- What `ReduxDevToolsBehavior` does after each action whose handler didn't throw (read 3 Dec 2026, same files):
  - `Store.GetSerializableState()` builds a `Dictionary<string, object>` of every state in the store. It holds the state objects themselves, without copying them or turning them into JSON.
  - `ReduxDevToolsInterop.DispatchAsync` sends that dictionary to JavaScript (`reduxDevTools.ReduxDevToolsDispatch`) only when its `IsEnabled` is `true`. Blazor's JavaScript interop then turns the whole store into JSON.
  - `IsEnabled` is set in `InitAsync()` from the JavaScript function `ReduxDevToolsFactory`.
- When DevTools is connected (read 3 Dec 2026, `wwwroot/typescript/timewarp.state.lib.module.ts`, `wwwroot/typescript/redux-dev-tools.ts` and `features/components/ReduxDevTools.razor` at the State tag):
  - Only the component `<ReduxDevTools />` (namespace `TimeWarp.Features.Developer`) calls `InitAsync()`, in its `OnAfterRenderAsync`. Without that component on a page, `IsEnabled` stays `false`.
  - `ReduxDevToolsFactory` returns `true` only when the Redux DevTools browser extension is installed and its `connect()` succeeds (`this.IsEnabled = !!this.DevTools;`).
  - The JavaScript is loaded by Blazor itself, as a JavaScript initializer (`timewarp.state.lib.module.js`); the page needs no script tag. Not verified in an app.
  - Verified 3 Dec 2026: our code doesn't use `<ReduxDevTools />`, so DevTools is never connected.
- ❌ Not known: whether the generator can leave `CommitHandler` out.
