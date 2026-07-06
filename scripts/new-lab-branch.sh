#!/usr/bin/env bash
set -euo pipefail

if [[ $# -ne 1 ]]; then
  echo "Usage: ./scripts/new-lab-branch.sh 01"
  exit 1
fi

lab="$1"
git switch main
git status --short
if [[ -n "$(git status --porcelain)" ]]; then
  echo "Working tree is not clean. Commit or stash changes first."
  exit 1
fi

git switch -c "practice/lab-${lab}"
echo "Created practice/lab-${lab}. Open labs/${lab}-*/LAB.md and start your timer."
