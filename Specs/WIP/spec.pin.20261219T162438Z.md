# Pinned: uncaught exceptions

- ✅ Blazor's error bar (`#blazor-error-ui` in `FantasyInformator.App/Components/Layout/MainLayout.razor`) looks like our Error page.
- ✅ It says that a front-end error happened, and that the server log (the terminal window, through Serilog) holds the details.
- ✅ It shows the circuit ID, which `MainLayout` renders in beforehand (`Circuit.Id`, through a `CircuitHandler`). Blazor logs an uncaught exception as "Unhandled exception in circuit '{CircuitId}'.", so searching the log for that ID finds the exception and its call stack.
- A TimeWarp behavior in State, like `TraceBehavior`, catches every uncaught exception of an action and pins a Critical notice, so our Error page shows it.
