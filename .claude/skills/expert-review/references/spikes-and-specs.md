# Questions on spikes, numbers and specs

1. **Which "rare" or "under a second" was guessed, and has a spike measured it?** Compare each number in the model with the measured ones in the project's own notes. A limit that is as long as a measured wait leaves nothing over.
2. **Would this spec pass if nothing ran?** One that expects nothing has to say that the message arrived.
3. **Is one rule written in several places, and do the specs tell the versions apart?** Compare the description, the example values, the glossary and the page. Work the example values out by hand: a spec's name can say one thing and its numbers another.
4. **Which examples can't tell two rules apart?** When every example has the same time on both clocks, a wrong rule passes too. Step 4 takes the rules about who comes first.
5. **What later decision will this result be used to set?** If the test did not have that situation in it, the result can't set it.
