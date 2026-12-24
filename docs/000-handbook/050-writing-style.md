---
title: Writing style and comments
type: rules
summary: British English, no em or en dashes, no semicolons in user texts and comments, the capitals of interface text, the spellings an identifier keeps, and when to comment.
audience: [agent, human]
covers: [scripts/DashRule.psm1, scripts/CommentSemicolonRule.psm1, scripts/UserTextSemicolonRule.psm1, scripts/UserTextScriptRule.psm1, scripts/TitleCaseRule.psm1]
last_reviewed: 2026-12-24
status: current
---

# Writing style and comments

These rules apply to documents, code comments, texts that users read, commit messages and pull requests.

## Language

1. **Write British English** (colour, behaviour, organise, dialogue, favourite).
   One variety everywhere keeps the text uniform and the spelling searchable.
2. **An identifier keeps its spelling.**
   A member of a framework, a package, a JSON name, a database name or a style property is spelled as its owner spells it, so a reader can match the code to the original.
   Do not rename an identifier only to satisfy this rule.
3. **A translation follows the rules of its own language,** its punctuation and its dashes included, because its reader expects them.
   The dash check skips the message files of Russian, Ukrainian and Chinese.
   A message file of another language that needs dashes is exempted under `conventions.exempt.dash` in `scripts/checks.json` ([configuration](../500-operations/010-text-checks.md#the-configuration)).
4. **Write short sentences in plain words, and address the reader as "you" where the text tells somebody what to do.**
   Many readers are not native speakers.

## No dashes

Never write an em dash (U+2014) or an en dash (U+2013) in code, comments, documents or texts that users read.
Use a full stop, a colon, a comma or parentheses, and a hyphen with a space on each side in a title (`Logs - Admin`).
Write a range with "to" (`5 to 10 minutes`).
The three characters look alike in most editors, so a search for one misses the others.
Find them with:

```bash
git grep -n -P "[\x{2013}\x{2014}]"
```

## No semicolons in texts and comments

1. **Never write a semicolon in a text that a user reads:** the interface, an exception message, a log message, the message of a diagnostic and the changelog.
2. **Write no semicolon in a comment either,** in any language, in the files of a build and in settings files such as `.editorconfig` and the ignore files.
   The reason that a suppression carries is a comment too.
3. **Split the sentence with a full stop, or join its parts with a comma, a colon or a conjunction.**
   Do not swap the semicolon for a comma where that joins two sentences into one that reads worse.

A semicolon nearly always joins two statements that are easier to read apart.
Code may use one, and so may the code inside a comment (`<c>`, `<code>`, a backtick span), an `<example>` and an entity such as `&lt;`.
A document may use one, but two sentences on two lines are better.
The conventions check reports a semicolon in a comment and in a message of [the files that it reads](../500-operations/010-text-checks.md#the-conventions-check).
The reviewer covers every other message, such as one in an interface file or one that is put together at run time.

## Interface text

These rules apply where the project has a user interface in English.

1. **Short labels use Title Case, and sentences use sentence case,** so a label and a sentence can be told apart.
   A label is the title of a window, page or dialogue, a section header, a button, a link, a navigation item, a column header, the label of a field and an option of a list.
   A sentence is a description, a tooltip, a message, a progress text or a name that only a screen reader reads.
2. **Articles, short conjunctions and short prepositions stay lower case inside a label** (a, an, the, and, or, to, for, in, on, of, with), as in "Check for Updates", so that every label follows one pattern.
3. **Capitals never serve as emphasis,** because a screen reader may spell them out.
   They stay in names and abbreviations.
4. **An ellipsis is the single character `…` directly after the word,** so it never breaks across lines.
5. **The project writes its exceptions into a page of its own,** for example names that copy the wording of another product, because a general page states no fact of a project.

## Comments

1. **A comment says only what the code cannot.**
   Write one for a non-obvious reason, a constraint or a workaround.
   Leave out a comment that repeats the code or a name, and delete it when you change the code around it, because a repeated statement goes stale.
   A documentation comment that the page of the language requires stays.
2. **A comment never records why a step of a plan was taken.**
   That belongs in the commit message or the pull request, because the source outlives the plan.
3. **A suppression says why the finding does not apply, and carries its date.**
   The reviewer judges the reason, and the date says when to look again.
4. **A workaround names what it waits for,** the issue or the version that makes it unnecessary, so that somebody can remove it.
