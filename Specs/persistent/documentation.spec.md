# Documentation

Everything in this file is a rule. It says which document holds what, and how to write the README and the spec of each project.

## Which document holds what

| Document | For | What it holds |
|----------|-----|---------------|
| `README.md` in the solution folder | Developers | What the application can do, its projects and how they connect. |
| `UserManual.md` in the solution folder | Users | How the application works, page by page: what you see, what you can do, and what happens then. |
| `README.md` of a project | Developers | A short summary: what the project is, its relations to other projects, its settings, and how to use it in code. |
| `Specs/persistent/projects/solution.spec.md` | Claude, and developers who want the details | The rules that count for every project of the solution. |
| `Specs/persistent/projects/<project>.spec.md` | Claude, and developers who want the details | All details: what each part of the project does, how it works, and why it is made that way. |

- There is one `UserManual.md` for the whole application, because a user sees pages, not projects.
- Each project has only one README and one spec file. Its explanation file in `Specs/persistent/projects/explanations/` doesn't count. A folder in a project never has its own README.
- A README never refers to a spec. The spec of a project does refer to its README and to `solution.spec.md`.
- A README never holds a code sample. Whoever wants to see code looks in the code.
- No document mentions what is only half implemented, such as an interface without a class behind it, or a method that throws `NotImplementedException`.

### Where a fact goes

Write each fact in one document only, and only once in that document. What someone needs the fact for decides which document that is:

| The fact | Document |
|----------|----------|
| A user needs it to use the application. | `UserManual.md` |
| A developer needs it to use the project in code. | The README of the project |
| Claude or a developer needs it to change the project. | The spec of the project |
| It is a rule that counts for every project. | `solution.spec.md` |

A fact that fits both a README and a spec goes in the README. The spec refers to that README, and only adds what the README doesn't say, such as the reason and the details.

A fact that two places in one document need gets its own section there, and both places refer to that section.

## The README of a project

Keep it short: it is a summary, and the details are in the spec. Write these parts, in this order:

1. The description, right under the title: what the project is and why it exists, in everyday words, with an example. Someone who has never seen the project understands it. It ends with which projects it knows and which projects use it.
2. `[[_TOC_]]`.
3. "Settings": a table with each setting, its meaning, and what happens without it. Say which ones are in .NET user secrets. A project without settings has no such part.
4. "How to use it": only for the parts that every project can use, when to use each part and the steps.

- Use only names that exist in the code as it is now.
- Leave out how the project works inside and why it is made that way. Those are in its spec.

## The spec of a project

Start with these two lines:

- Read `solution.spec.md` too, for the rules that count for every project.
- Read the README of the project too, for its settings, its relations to other projects and how to use it.

Then write these parts, in this order. `[[_TOC_]]` goes above the first one.

1. "What it does": one or two sentences, then a table with every part of the project.
2. "How it works": for each part, the steps in the order they happen. Name everything that can go wrong, with the notice it pins and what it gives back.
3. "Design choices": each choice with its reason. What the project is or does isn't a choice.
4. "Rules": only what must always be followed in this project.

- Leave out what the README already says, such as the settings and the relations to other projects.
- Read all code of the project before writing, and look up which projects use each part.
- Make it complete together with the README, so Claude never has to analyse the code to understand the project.
- Write only a reason that Marijn gave or that is written down somewhere. When a reason isn't known, ask Marijn.
- Say it when nothing uses a piece of finished code, or when only tests use it.
