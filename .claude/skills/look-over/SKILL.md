---
name: look-over
description: Looks a handoff over before its freeze, or a pass before its merge, in a thread that had no part in the work. Carries the work out as written, tries what its trial didn't, and keeps one verdict in the repo, also when it finds nothing. Use when the pull request of a handoff, a pass or a spike's pass is about to merge.
argument-hint: <folder> <what is looked over> <commit> <pull request>
disable-model-invocation: true
---

# look-over

Look this over: $ARGUMENTS

You had no part in this work. Its author has read it many times and run it on a good day, so what is left are the faults that a reader who trusts it doesn't see. Some work merges on your verdict without Erik, the owner. Two mistakes cost most, then: saying that something was tried when it wasn't, and holding sound work to look careful.

Take the folder, the subject, the commit and the pull request's number from the request. Without a folder, it is the repo you stand in. If the request narrows what you may do, such as mend nothing or commit nothing, that wins over the steps below.

## 1. Start

- **Write down the commit,** and look at that one to the end. If the branch needs `main`, merge it in first, and write down the commit after that.
- **Read the handoff or the diff first,** and only then the pull request's text and the report's account of it. A reason that is read first gets believed instead of tested.
- **For a handoff,** read all of it, its appendices and patches too, and the files that it changes. **For a pass,** read its whole diff, then its handoff, then its report.

## 2. Carry it out as written

Work in a second checkout outside the repo, such as `git worktree add <folder> <commit>`, so that the branch stays as it is. Remove it at the end.

- **A handoff:** place its code from the handoff's own text, with its own commands, and not from a copy that somebody hands you. A pass gets nothing but that text.
- **`handoff-lint`:** follow [its page](../handoff-lint/SKILL.md), which in the repo is `.claude/skills/handoff-lint/SKILL.md`. A draft is checked by itself, a pass with `--base` and `--against`.
- **Every check under "Done when" gets its own row,** by its number, none left out and none lumped together: "Run: " with what it gave, or "Not run: " with why. For a pass, rerun what stands under its report's Verified, and compare the output with what the report shows. A check that can't exist yet, such as a pass's report while you look at its handoff, is "Not run", and that is no fault.

"Run" means that you ran it in this look-over and saw the result. Something that the handoff, the report or CI says was run is not. Write that as what it is: "Not run: the report shows 414 green". A total needs a command that printed it. What you work out from several runs is Inferred.

## 3. Hold every claim against a source

A handoff argues for itself in sentences, and a pass and later handoffs build on them. Go through the text once, only for its claims, and collect:

- every number, and every "always", "never", "only", "at once", "no change" and "the code handles it";
- every rule that the text says a spec or a test holds;
- every message, command and call that the work adds or changes.

**A sentence that names several things is several claims.** Take each by itself, since a false one hides best among true ones. Then:

- **A claim about the code** needs the line that does it. Open the file and follow the case from its start to its end: what reads this value, when, and what happens when it isn't there? Code that throws doesn't handle a case, unless whoever waits gets to know.
- **A claim that a spec holds a rule** needs that spec, by its name. Think of the simplest code that breaks only this rule, and work the spec's example through it, value by value. If its expected answer still comes out, the spec doesn't hold the rule.
- **A message that comes twice** needs the field or the check by which the second one is known for a repeat. Follow it from its sender: is it sent again after a lost answer, a retry or a restart, and with the same id? Then see whether the text tells its sender to keep every field that the check looks at, such as a time. Where it doesn't say, follow the repeat that does harm, and not the one that today's code sends.
- **A claim about a package** needs a run, its documentation or its source.
- **Two places that say the same thing,** such as a sentence, a table and the code, have to agree.
- **Pages that the change makes out of date** are part of it. Search the repo for the old name, number or rule.

**Write the list out in a message of its own, before you grade:** one line for each claim, with its source, and whether it holds. A claim that is only thought about gets skipped, and nobody sees it. Put a tool call into that same message, such as the first read of the verdict's form, since a message without one ends the look-over. The list is for your own check. The verdict keeps only what came of it.

## 4. For a pass: compare it with its handoff by hand

`handoff-lint --against` sees only the files in the handoff's hash list. So look in the diff yourself for:

- a changed file that is not in that list, and each line in it that the handoff doesn't give. A test that asserts less than before is one;
- a spike's files, since its handoff has no such list;
- a deviation that the report doesn't name.

Then read each fault that you find in the pass's code in its handoff too. When both have it, the pass did as it was told, and it is still a fault.

## 5. Try what the trial didn't

The form has a fixed list of eight tries, and each gets its row, so that none is left out in silence. The row says "Run: " with what happened, "Read: " with the line or the spec that settles it, or "Not tried: " with why. When something can be run, run what this work touches. Reading settles the rest.

- **Stops found the gravest faults here.** With PostgreSQL killed for 3 to 10 seconds, up to 23 of 60 rides were forgotten. With one copy of Fleet frozen for 85 seconds, a driver's yes was lost. Every spec was green each time.
- **Stop things while work is under way,** with many rides or cabs at once and not with one, and stop them more than once, for some seconds and for over a minute. Then count: how many went in, how many came to an end, and what stands in the dead letters. One that is missing is the find.
- **Ask what each failure leaves behind.** When this step fails or its save is lost, what makes the next step come? If the answer is a message in memory, a retry that gives up, or nothing, somebody waits for ever.
- **Break each new rule once.** Put several wrong changes, each to a rule of its own, into one copy, and run the suite once. A rule whose break lets everything stay green has no spec. When a batch turns the suite red, only a rule whose own spec failed by name was caught. Put the others in again one at a time, or call them Not tried. Take the changes out again.
- **A spike or a change to texts** has little to try, and its rows say so in a few words.

Stop only what you started, and leave no process and no container behind.

## 6. Grade

| Word | When |
|---|---|
| **Fix first** | Someone who follows this does the wrong thing, or the company loses, repeats or hides something, or the text says that something holds which doesn't. You can name who is hurt, and give one concrete case |
| **Goes along** | True, but nothing goes wrong when this merges. An open item with a trigger is enough |

Someone who is asked for faults will always find some, so test each find before you keep it:

- **Defend the text as its author would.** Look for the line, the spec, the ruling or the open item that already handles it. If the defence holds, drop the find. A ruling settles it only if it accepts this very harm.
- **Play the case to its end.** Somebody follows the text, or the case comes up: what do they do next, and what have they lost when it is over? A ride that waits for ever, a driver who loses a place, a thing recorded twice or a wrong record is harm. One call too many that changes nothing, or a sentence that is a little too wide and leads to the same act, is not, and goes along.
- **A false claim that hides harm is Fix first,** also when the text means well: that the code handles a case, that a message can come twice, that a spec holds a rule. For the last, the harm is the next change, which breaks the rule while everything stays green. Say what that change is, and who pays.
- **Style, wording and order are not finds.** Neither is something that the text names itself and leaves for later with a trigger.
- **One change, one find.** Two faults that need two changes are two finds, or one of them gets lost.

The verdict follows. **Merge** when nothing is left under Fix first: that is a good result, and no failed look-over. **Hold** when something is.

## 7. After a find

- **A text you mend yourself,** in a commit of its own, and name it under Mended, with who the fault would have hurt. It then leaves Fix first.
- **After a mend to a handoff,** run `handoff-lint` on it again, and each check that the mend touches. If a card for its freeze is already open, tell Erik there what you mended, before you merge on his answer.
- **You never mend code, a spec or a contract by yourself,** nor anything that waits for Erik under "Who says yes" in `AGENTS.md`, such as a rule or a skill's words. The code in a handoff counts as code. The find stays under Fix first, the verdict is Hold, and Erik gets one card with the smallest change.
- **Once he has said yes and it is mended,** a second look-over, by a new thread, reads the mend and what it touches.

## 8. Write the verdict

Copy the form in [assets/verdict-template.md](assets/verdict-template.md): every heading, label and row in its order, and no other heading. [scripts/may-merge.cs](scripts/may-merge.cs) reads it, so the fixed words have to stand as they are. An empty section says "None."

- **The conditions** are those of "Who says yes" in `AGENTS.md`, in their order: five rows for a pass, and four for a handoff. One that you couldn't see hold is a No.
- **A handoff's second condition,** its run on Erik's PC, isn't met by your own run elsewhere. It is a Yes only when the handoff names the commit that ran and what came out, and nothing in it has changed since but sentences under its Context. The row names that commit, in backticks, and the script compares the two.
- **Its fourth** is a No when a mend, yours or an earlier look-over's of the same handoff, changes what the pass does, checks or decides, also when it is one to a text.
- **"Merges on"** has one of the form's three wordings, and nothing after it. On a Merge it is "this verdict" only when every condition says Yes, and otherwise "Erik's yes, since" with the condition that doesn't hold. On a Hold it is the third.
- **Each label of a find is one line,** and so is each line under Goes along, with its evidence and its trigger. The evidence starts with one word and a full stop, as in "Evidence: Inferred. The line in `Cab.cs:66` lets it through." *Read:* a line, a spec or a source shows it. *Run:* you ran something that shows it. *Inferred:* you worked it out, and it could be wrong.
- **At most 1,200 words,** counted over the whole file, tables, labels and links too. Verdicts run longer than they feel. So write to this budget, which comes to about 850, and count with `wc -w` where you can:

  | Part | Budget |
  |---|---|
  | A row of any table | 12 words. Where nothing can be run, "Not run: nothing can be run here" or "Not run: no pass yet" is the whole answer |
  | A find under Fix first | 80 words over its three labels. None is left out for room |
  | A line under Goes along | 30 words. Three at most, those that matter most |
  | Not checked | Four lines of 12 words, on what a reader might take for checked. The tables have said the rest |

It is kept as `docs/look-overs/<pull request>.md`, and a second look-over's as `<pull request>-2.md`. Check it, until this exits 0:

```sh
dotnet run .claude/skills/look-over/scripts/may-merge.cs -- --form docs/look-overs/<pull request>.md
```

It is the last commit on the pull request's own branch. After the commit you looked at, that branch may gain only this file, the mends to texts that it names, and new lines in `docs/open-items.md` for what goes along.

**Where nothing can be run or written,** your last message is the verdict and nothing else. It starts at the title, with no fence around it. No row and no evidence in it says "Run".

## 9. Then the merge

Once CI is green on the last commit, run this at the repo root:

```sh
dotnet run .claude/skills/look-over/scripts/may-merge.cs -- <pull request>
```

| Exit code | Then |
|---|---|
| 0 | A program sees nothing in the way. Merge on the verdict only when every condition holds too |
| 1 | Ask Erik, in a card that names the pull request |
| 2 | It doesn't merge. The lines say why |

The script can't see CI, whether a box is open, what a deviation means, what a handoff decides, whether its run on Erik's PC went well, or whether the card for the freeze named a rule, a skill or a pin that the handoff changes. You check those. So a 0 is not enough by itself. A handoff that changes such a thing waits for Erik, and the card for its freeze has to name it.

Squash, and say in the commit's message that it merged on the look-over's verdict, or on Erik's yes, and what the look-over mended.

**When a handoff freezes on your verdict alone,** tell Erik in the thread at once: the pull request, what it builds, each decision in it, what you mended, and how to undo it.
