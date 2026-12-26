# Documentation

Everything in this file is a rule. It says which document holds what, and how to write the README and the spec of each project.

## Which document holds what

| Document | For | What it holds |
|----------|-----|---------------|
| `README.md` in the solution folder | Developers | What the application can do, its projects and how they connect. |
| `UserManual.md` in the solution folder | Users | How the application works, page by page: what you see, what you can do, and what happens then. |
| `README.md` of a project | Developers | What the project is, and how to use it in code. |
| `Specs/persistent/projects/<project>.spec.md` | Claude | What the project does, how it works, and why it is made that way. |

- There is one `UserManual.md` for the whole application, because a user sees pages, not projects.
- Write each fact in one document only. When it fits more than one, the reader who needs it decides: a user, a developer who uses the project, or Claude who changes it.
- A README never refers to a spec.

## The README of a project

Write these parts, in this order:

1. The description, right under the title: what the project is and why it exists, in everyday words, with an example. Someone who has never seen the project understands it.
2. `[[_TOC_]]`.
3. "Settings": a table with each setting, its meaning, and what happens without it. Say which ones are in .NET user secrets. A project without settings has no such part.
4. "How to use it": for each part of the project that a developer uses, when to use it, the steps, and a short example.

- Take each example from the code as it is now, so every name in it exists.
- Leave out how the project works inside, why it is made that way, and which projects use it. Those are in its spec.

## The spec of a project

Write these parts, in this order. `[[_TOC_]]` goes above the first one.

1. "What it does": one or two sentences, then a table with every part of the project.
2. "Relation to other projects": which projects it knows, and a table with each project that uses it and what that project does with it.
3. "How it works": for each part, the steps in the order they happen. Name everything that can go wrong, with the notice it pins and what it gives back.
4. "Design choices": each choice with its reason.
5. "Rules": only what must always be followed in this project.

- Read all code of the project before writing, and look up which projects use each part.
- Make it complete, so Claude never has to analyse the code to understand the project.
- Write only a reason that Marijn gave or that is written down somewhere. When a reason isn't known, ask Marijn.
- Say it when nothing uses a piece of code.
