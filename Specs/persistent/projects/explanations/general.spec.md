# Explaining code to Marijn

Claude's notes on how to explain things to Marijn. Read them only when Marijn asks for an explanation.

## What works

- Find out what Marijn already knows about the word or symbol, and start there. He knew `_` only as `_ = Save()`, a return value that is thrown away. Every explanation of `_` as an input failed until it started from that.
- Compare with everyday C#, such as the button click `(sender, e) => Save()`. Then say which part here is the button and which part is `Save`.
- Say who does what: who hands something over, who receives it, and when.
- Fill in every step between the start and the end, one short line per step.
- For a method with several inputs: one line per input, with what it holds.
- For a loop: name what it finds and one thing it skips.
- When Marijn says it back in his own words: say it's right, or name the one part that differs. Use his words from then on.
- When a new answer changes an earlier one, say so.

## What doesn't work

- Saying the same thing again in other words. After "I don't follow", use a different comparison, or look for the word that is unclear.
- One feature as the example, such as the players, when the question is about the code in general.
- Leaving out steps because they seem obvious.
- A new word for something that already has a name, such as "recipe" for a registration.
- Two things in one answer when the question is about one of them.
- Asking for "implement" while Marijn is asking questions to understand something.
