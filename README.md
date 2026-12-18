# Personal AI toolkit

How I work with Claude Code day to day: the system prompts I give every session, the shell aliases that load them, and a personal dashboard that every session reports into.

## What's here

| Folder | What it is |
|---|---|
| [prompts/](prompts) | `system_prompt.md` sets how Claude communicates with me. `system_prompt_for_coding.md` adds coding rules: test-driven development, simple design, tidy-first commits and ADRs. |
| [shell/](shell) | Zsh aliases: `c` starts a session with the communication prompt, and `cc` adds the coding prompt. `install-skills.zsh` links the toolkit's skills into Claude Code. `announce-paused-work.zsh` is a session-start hook that names paused work and offers `/resume`. |
| [skills/](skills) | Claude Code skills. `/pause` saves the current work to `PAUSED.md` in the working folder, and `/resume` picks it up after `/clear`, a restart or a reboot. |
| [personal-dashboard/](personal-dashboard) | A local page with a kanban board built from plain-text project files, today's meetings, the emails that need me, and open items. Claude Code fills it from Google Calendar and Gmail, and sessions in other folders add their projects and questions to it. |

## Set up

1. Clone into `~/code/personal-ai-toolkit`, or anywhere else and set `PERSONAL_AI_TOOLKIT` to that path.
2. Add `source ~/code/personal-ai-toolkit/shell/aliases.zsh` to `~/.zshrc`. To add instructions of your own, such as where your private dashboard workspace lives, put them in a file and set `PERSONAL_AI_PROMPT` to its path before that line. The aliases append it after the toolkit prompts.
3. Edit the prompts to fit how you work. They're written for me, so change anything that doesn't fit you.
4. Run `shell/install-skills.zsh` to link each folder in `skills/` into `~/.claude/skills`. Run it again after adding a skill. It never replaces a skill that is not its own link.
5. Add `PAUSED.md` to your global git ignore file (`~/.config/git/ignore` unless `core.excludesFile` names another), so a paused handoff is never committed.
6. Add `shell/announce-paused-work.zsh` to `~/.claude/settings.json` as a `SessionStart` hook with the matcher `startup|clear`, so a new session tells you when its folder holds paused work. It needs `jq`.
7. For the dashboard, follow [personal-dashboard/README.md](personal-dashboard/README.md). It needs the .NET 10 SDK, `jq`, `curl`, and Claude Code with the Google Calendar and Gmail connectors.

## Keep personal data out of a public fork

If you publish your own copy, turn on the pre-push check. It blocks a push when any line it adds contains a personal term, and it reads those terms from your private dashboard workspace, so the list itself never becomes public:

```
git config core.hooksPath .githooks
git config personal-ai.private-workspace ~/code/my-dashboard
```

The terms are the `keyPeople` list in that workspace's `dashboard.json`, every line of its `public-denylist.txt` except `#` comments, and your git email. Matching is whole words, in any case.

## License

MIT. See [LICENSE](LICENSE).
