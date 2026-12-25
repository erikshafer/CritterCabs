# Questions on an Event Model

1. **After a caller hears "accepted", what do they do next?** Does that still work when the message was ignored afterwards, and how would they find out?
2. **What must a person hold in their hand to undo this?** An id, a number, a terminal? Which view shows it to them? If none does, they can't undo it.
3. **What is the simplest code that passes every spec, and what harm can it still do?** Write that code in your head: a constant, a field that is never read, the wrong one of two times. The harm it can do is a rule that no spec holds. Step 4 takes the rules about who comes first, so ask it here about all the others.
4. **What does each event take away from someone?** A turn, a wait, a job, a choice. Follow each way that a thing can end, one by one, and ask whether the person who loses out is the one who caused it.
5. **What can never happen again after this?** Look for "once", "at most", "never" and "left out", and find the ordinary day on which that is wrong.
6. **Who is waiting while this goes on,** what do they see, and when are they told that it failed?
