---
name: resume
description: Pick up work saved by /pause from PAUSED.md in the working folder. Use when the user types /resume, or asks to resume, continue or pick up where they left off.
---

# Resume

Rebuild the context of paused work from `PAUSED.md` at the root of the working folder, check it against the folder as it is now, and hand control back to the user.

## Steps

1. Read `PAUSED.md`. If it is missing, say there is no paused work in this folder and stop. If its first line says `Resumed`, say when it was resumed and ask whether to continue from it anyway.
2. Read every file listed under "Read first".
3. Check the recorded state against the folder now. In a git repository compare the branch, HEAD and uncommitted files with "State at pause". Check whether the processes under "Running" still run. List every difference as drift. Skip the git checks outside a repository.
4. Change the first line of `PAUSED.md` to `Status: Resumed YYYY-MM-DD` with today's date. Leave the rest of the file as it is, so the handoff survives another crash.
5. Reply with the goal, the open codes with their original codes and text, any drift, and the next step last. Then wait for the user to say go. Do not start the next step on your own.

Keep using the open codes exactly as `PAUSED.md` gives them, and number new ones after the highest existing one.
