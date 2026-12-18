#!/usr/bin/env zsh
set -eu

toolkit="${PERSONAL_AI_TOOLKIT:-$HOME/code/personal-ai-toolkit}"
skills_home="$HOME/.claude/skills"

mkdir -p "$skills_home"

for skill in "$toolkit"/skills/*(/); do
  name="${skill:t}"
  target="$skills_home/$name"

  if [[ -L "$target" && "$(readlink "$target")" == "$skill" ]]; then
    echo "already linked: $name"
    continue
  fi

  if [[ -e "$target" || -L "$target" ]]; then
    echo "skipped $name: $target exists and is not a link to $skill" >&2
    continue
  fi

  ln -s "$skill" "$target"
  echo "linked: $name"
done
