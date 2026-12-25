# FantasyInformator.Logic

The decisions and rules of this project. Everything in this file is a rule.

- Every method called by State has `[RunParallel(true)]` or `[RunParallel(false)]`. It says whether the method may run while it is already running. With `false`, a second run waits until the first one ends.
