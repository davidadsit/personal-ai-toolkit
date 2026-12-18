#!/usr/bin/env zsh
set -eu

folder="$(jq -r '.cwd // empty')"
paused="${folder:-$PWD}/PAUSED.md"

[[ -f "$paused" ]] || exit 0

status_line="$(head -n 1 "$paused")"
[[ "$status_line" == "Status: Paused"* ]] || exit 0

title="$(grep -m 1 '^# ' "$paused" | sed 's/^# //')"
paused_on="${status_line#Status: Paused }"
announcement="Paused work in PAUSED.md: ${title} (paused ${paused_on}). Type /resume to pick it up."

jq -n --arg announcement "$announcement" '{
  systemMessage: $announcement,
  hookSpecificOutput: {hookEventName: "SessionStart", additionalContext: $announcement}
}'
