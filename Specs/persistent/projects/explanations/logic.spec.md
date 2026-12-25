# Explaining FantasyInformator.Logic to Marijn

Explanations of this code that worked. Read this only when Marijn asks for an explanation, after `general.spec.md`. How the code works is in `../logic.spec.md`.

## What a proxy is

An object that takes the calls meant for another object, then passes them on. The real object sits inside it.

In Marijn's words: "it takes the normal registration and wraps it. The wrapper will call the object." To add: the real object is still made, but you get the wrapper.

## The nameless method that makes a proxy

- `(a, b, c) => …` looks like a tuple to Marijn. It is a method without a name: its inputs are before the arrow, what it returns is after it. Marijn: "a nameless method with 3 inputs", "a delegate".
- `Func<IServiceProvider, Type, object, object>` has four types for three inputs: the last one is what the method returns.
- Compare with a button click, `(sender, e) => Save()`: `WrapInProxies` is the button, `serviceProvider` is `sender`, and `MethodLockProxy.CreateProxy` is `Save`.

## Why one of them has `_`

- `_` always means: "a value arrives here and I don't want it". Only where it comes from differs. With `_ = Save()` it comes from `Save`, as its return value. With `(_, e) => Save()` it comes from the button, as an input.
- `LimitedCallProxy` needs a second object, the database service, and `serviceProvider` is how we get it. `MethodLockProxy` needs no other object, so there is nothing to get.

## What `WrapInProxies` does

- We indicate one project, not one service. The list holds the registrations of all projects mixed together, so the loop checks each one. For Logic it finds `IStartupLogic`, `IOwnerLogic`, `IPlayerLogic` and `ISeasonLogic`. It skips `INflService`, which is in the Sleeper project.
- `continue` means "skip this one, go to the next", not "stop".
- `Describe` makes the new registration. `services[index] =` writes it over the old one.
- `descriptor` is the old registration, not the object.
