#!/usr/bin/env bash
set -euo pipefail

PROJECT_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
UNITY_BIN_DEFAULT="/Applications/Unity/Hub/Editor/6000.4.0f1/Unity.app/Contents/MacOS/Unity"
UNITY_BIN="${UNITY_PATH:-$UNITY_BIN_DEFAULT}"
LOCKFILE="$PROJECT_ROOT/Temp/UnityLockfile"

if [[ ! -x "$UNITY_BIN" ]]; then
  echo "Unity binary not found: $UNITY_BIN"
  echo "Set UNITY_PATH to your Unity executable, e.g.:"
  echo "UNITY_PATH=\"/Applications/Unity/Hub/Editor/6000.4.0f1/Unity.app/Contents/MacOS/Unity\" scripts/unity-compile-check.sh"
  exit 1
fi

if [[ -f "$LOCKFILE" ]]; then
  echo "Unity project is already open in Editor (found Temp/UnityLockfile)."
  echo "Batch compile check is skipped to avoid Unity multi-instance lock."
  exit 0
fi

echo "Running Unity compile check..."
"$UNITY_BIN" \
  -batchmode \
  -nographics \
  -quit \
  -projectPath "$PROJECT_ROOT" \
  -logFile -

echo "Unity compile check finished."
