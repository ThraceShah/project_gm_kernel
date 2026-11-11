#!/bin/sh
# gm-private-env-setup.sh — Orca repo setup hook entry for project_gm_kernel.
#
# Generic and public: contains no private content and no credentials. It only
# delegates to the per-machine gm-private-env tool (schema/runtime prepare +
# check), so every new worktree gets its private dependencies deterministically
# before the agent starts working. On any problem it prints
# "ENV_NOT_READY: <reason>" and exits non-zero so the Orca wait-for-setup gate
# keeps the agent from running heavy tests against a broken environment.
#
# Deviation from the repo "no absolute paths" rule (intentional, documented in
# docs/gm-private-env-setup.md): the tool lives outside the repository, so its
# location is discovered via GM_PRIVATE_ENV_TOOL or a $HOME-based default.
set -u

wt="$(git rev-parse --show-toplevel 2>/dev/null || pwd)"
tool="${GM_PRIVATE_ENV_TOOL:-$HOME/code/orca-worker/workspace/gm-private-worktree-env/gm-private-env.sh}"

if [ ! -f "$tool" ]; then
  echo "ENV_NOT_READY: gm-private-env tool not found at: $tool (install the gm-private-worktree-env package or set GM_PRIVATE_ENV_TOOL)" >&2
  exit 3
fi
if ! command -v bash >/dev/null 2>&1; then
  echo "ENV_NOT_READY: bash is required by gm-private-env but was not found in PATH" >&2
  exit 3
fi

profile="${GM_PRIVATE_ENV_PROFILE:-}"
if [ -n "$profile" ]; then
  exec bash "$tool" ensure --worktree "$wt" --profile "$profile"
else
  exec bash "$tool" ensure --worktree "$wt"
fi
