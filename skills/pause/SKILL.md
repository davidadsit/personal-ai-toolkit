---
name: pause
description: Save the current work to PAUSED.md in the working folder so it can be picked up after /clear, a restart or a reboot. Use when the user types /pause, or says they are stopping, pausing, suspending or stashing the work for later.
---

# Pause

Write a handoff that lets a fresh session with no memory of this conversation pick up the work. It goes in `PAUSED.md` at the root of the working folder. The folder holds one paused piece of work at a time, and each pause overwrites the file.

## Steps

1. If `PAUSED.md` exists and its first line is `Status: Paused ...`, stop. Tell the user it holds work that was never resumed, give its goal and paused date, and ask whether to overwrite it. Continue only if they say yes. If the first line says `Resumed`, overwrite it without asking.
2. If the folder is a git repository, run `git status --short`, `git branch --show-current` and `git log -1 --oneline`. Skip this step otherwise.
3. Write `PAUSED.md` with the template below, from what this conversation established. Be specific. A reader who never saw the conversation must be able to act on it.
4. List any background work this session started that is still running (shells, agents, monitors, scheduled wakeups). Ask whether to stop each one. Stop only the ones the user agrees to.
5. Reply with the file's path and the next step, in two lines.

Do not commit, stash, push or revert anything.

## Template

```markdown
Status: Paused YYYY-MM-DD

# <Short name of the work>

## Goal

<One or two sentences: what done looks like.>

## Read first

<Paths to the durable sources: the plan file, ADRs, todo lists, docs, memory files. Point to them, don't copy them.>

## Open codes

<Every reference code still open (D1, Q3, F12, A4...) with its full text and any answer given so far. Write "None" if there are none.>

## Done

<What is finished, with commit SHAs where there are any.>

## State at pause

- Folder: <absolute path>
- Branch and HEAD: <branch, short SHA and subject, or "not a git repository">
- Uncommitted files: <list from git status, never PAUSED.md itself, and whether they belong to this work>
- Running: <background processes left running, or "nothing">
- Half done: <anything partly applied that must be finished or undone first>

## Next step

<The exact next action, specific enough to start without asking.>

## Learned

<Gotchas, dead ends already tried, and facts found the hard way that are not written anywhere else. Write "Nothing" if there is nothing.>
```
