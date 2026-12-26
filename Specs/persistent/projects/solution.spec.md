# The whole solution

Everything in this file is a rule. It holds the rules that count for every project of the solution. What counts for one project is in the spec file of that project.

[[_TOC_]]

## Errors

- Handle every expected error as "Notice board" in `FantasyInformator.Shared/README.md` says. Why: each part deals with its own errors, so no higher part has to figure them out.
- An unexpected error is a bug, so it throws on and shows.

## External calls

- Write an external call as a local function: a small method inside the public method, named after it. The public method only hands it to `ExternalCallHandler`, together with `this`. The local function uses the token it is given, so it can be stopped with that token.
