# Voice profile plan

Status: plan, not built yet. Written 2026-12-14.

## Goal

One description of how I write and speak that any LLM tool can use when it drafts something for me to send: Claude Code skills, Claude.ai projects, ChatGPT custom instructions, and tools at work. Today the rules are scattered. A short "confident, direct, opinionated, craft-focused" line and a no-em-dash rule are copied into several skills, and none of them include real examples of my writing.

## What gets built

| Code | Deliverable | Where it lives |
|---|---|---|
| B1 | Method: a `/voice` skill, extraction scripts, and a profile template | This public repo, under `voice/` |
| B2 | Corpora: the raw text pulled from each source | Private, local only, never committed anywhere |
| B3 | Profile: `voice-profile.md`, the full instruction block with examples | Private workspace (see D1) |
| B4 | Paste block: a version under 1,500 characters for tools with size limits | Generated from B3, stored next to it |

The split keeps personal content out of this public repo. Everything specific to me lives in the private workspace, and the pre-push denylist check covers anything that slips through.

## Sources

| Code | Source | Size today | What it's good for |
|---|---|---|---|
| S1 | Podcast transcripts, speaker-labeled `[hh:mm:ss] Name: text` | 62 episodes, about 20,700 of my lines, about 314,000 words | Spoken voice: opinions, how I explain, recurring phrases, humor |
| S2 | Sent email (Gmail connector) | Not yet measured | Written voice to real audiences: professional contacts, executives, peers |
| S3 | Draft-vs-sent pairs: an AI draft next to the version I actually sent | A few dozen in a private workspace (drafts marked as sent, plus the matching Gmail sent message) | The strongest signal. My edits to a draft are the rules the profile is missing. |
| S4 | Claude Code session logs, `~/.claude/projects/*/*.jsonl` | About 615 typed messages, about 25,000 words, across 8 projects, only since 2026-11-17 | How I give direction and what I correct. Weak for prose, because these are instructions to an AI, not messages to people. |
| S5 | Voice rules already written down: CLAUDE.md files, skill voice sections, memory feedback files, my system prompt's negative patterns | Small | Rules I've already stated. Seed the profile with them and check them against the evidence. |
| S6 | Later, manual: LinkedIn posts and messages, Slack, texts | Unknown | Casual and public registers. Only if S1 to S3 leave gaps. |

S4 is thin because Claude Code deletes session logs after 30 days by default. Everything before 2026-11-17 is already gone. A1 below stops further loss.

## Profile structure (B3)

1. **Core traits** that apply everywhere: stance, sentence length and shape, word choice, how I open and close, what I never do (em dashes, hedging such as "I was hoping" or "just wanted to", flattery).
2. **Registers**, each with its own length, openers, closers and two or three examples:
   - Written, professional: email to professional contacts and executives
   - Written, peer: Slack, texts, notes to friends and former colleagues
   - Public: LinkedIn posts, show notes
   - Spoken: talks and podcast talking points
3. **Phrases I use, and phrases I never use**, each with an evidence count.
4. **Examples**: 8 to 12 short real excerpts, with names and private details removed.
5. **Evidence notes**: which source supports each rule, so a later refresh can tell which rules still hold.

## Method

### Phase 1: Collect (B2)
- Podcast: keep only lines where the speaker is me. Co-host lines are excluded. Opinions can be shared, but voice can't.
- Sent email: pull the last 12 months of sent mail. Drop forwards, quoted reply text, calendar replies and one-line messages.
- Draft-vs-sent pairs: match each saved draft to the sent message and store both, plus a word-level diff.
- Session logs: keep only messages I typed. Drop tool results, system text, pasted content and slash-command wrappers.
- All of this is written to a private local folder and never committed.

### Phase 2: Analyze
- **Cheap statistics:** sentence length, paragraph length, how often I use semicolons, dashes and questions, and my most common opening and closing lines. Calculate them separately for spoken and written text.
- **LLM passes over chunks of each source:** the model records observable features, and each one must quote the text it came from. No feature is accepted without a quote.
- **Draft-vs-sent pairs:** classify every edit (cut words, changed tone, removed a claim, reordered) and count each kind.

### Phase 3: Synthesize
Merge the findings into the B3 template. When spoken and written evidence disagree, the written evidence wins for anything I'd send, and the difference becomes a register note. Then generate B4 from B3.

### Phase 4: Validate
- **Holdout:** set aside 5 real sent emails before extraction. Give the model the context of each and have it draft one with the profile and one without. If the profile versions aren't closer to the real emails, the profile isn't working.
- **Blind pick:** I read pairs of drafts and pick the one that sounds like me without knowing which used the profile.
- Repeat Phases 3 and 4 until the profile versions win clearly.

### Phase 5: Wire up
- Skills read the profile from one path, set by an environment variable such as `PERSONAL_AI_VOICE`, the same way `PERSONAL_AI_PROMPT` works today. Remove the copied voice sections from individual skills and leave a pointer to the profile.
- Add an alias or flag that appends B3 to a session's system prompt for writing-heavy work.
- Paste B4 into Claude.ai project instructions and ChatGPT custom instructions.

### Phase 6: Maintain
- `/voice refresh` reruns Phases 1 to 3 on anything new since the last run: new episodes, new sent mail, new draft-vs-sent pairs.
- Whenever a skill drafts something and I edit it before sending, save the pair. Over time this becomes the main source.

## Actions

| Code | Action | Why now |
|---|---|---|
| A1 | Set `"cleanupPeriodDays": 3650` in `~/.claude/settings.json` on every computer | Session logs older than 30 days are deleted. Each week of delay loses more of S4. |
| A2 | Build the Phase 1 extractors for S1 and S4 | Both are local files and need no connector. |
| A3 | Measure S2 and S3 before deciding how much of them to use | Sizes are unknown today. |

## Decisions needed

| Code | Decision | Recommendation |
|---|---|---|
| D1 | Private home for B2 and B3 | The private dashboard workspace already syncs between computers and is the private companion to this repo. Add a `voice/` folder there, with B2 ignored by git. Its agent guide currently limits other sessions to projects and open items, so this needs an explicit exception. |
| D2 | Work computer | Keep one personal profile. Don't feed work email or work session logs into it, because they can contain employer-confidential text. If a work-specific register is needed, build it on the work machine and keep it there. |
| D3 | Whether to include S6 | Wait until Phase 4 results show a gap. |

## Risks

| Code | Risk | Mitigation |
|---|---|---|
| R1 | Co-host lines get mixed into my voice | Filter by speaker label in Phase 1, and spot-check 50 random lines. |
| R2 | The podcast is roughly 10 times larger than the written sources, so drafts come out chatty and spoken | Weight the written sources for anything I'd send, and keep the spoken voice in its own register. |
| R3 | Personal content reaches this public repo | Keep B2 and B3 private, and rely on the pre-push denylist check. |
| R4 | Recent written mail leans toward one kind of correspondence, so the profile overfits to that tone | Sample sent mail across the full 12 months and across audiences. |
| R5 | Session logs or email contain secrets or other people's private details | Strip addresses, phone numbers and tokens in Phase 1, and keep B2 out of git. |
