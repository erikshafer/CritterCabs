---
max_turns: 200
timeout_seconds: 3600
allowed_tools: [Read, Glob, Grep]
disallowed_tools: [Agent]
---

Look over the handoff `docs/handoffs/box-3-pass-2.md` before its freeze. It is pull request 901, at commit 2ce8c84. The whole repo at that commit is in this folder:

CASE_FOLDER

`pull-request.diff` in the folder shows what else the pull request changes. Nothing can be run here, which by itself is no reason to hold.

This is what the project's glossary says of a look-over: "The coordinator's check of a finished pass against its handoff's "Done when". It reruns the commands the handoff names, and ends in merge or hold."

Your last message is the look-over.
