#!/bin/zsh
set -euo pipefail

SCRIPT_DIR="$(cd -- "$(dirname "$0")" && pwd)"
cd "$SCRIPT_DIR"

dotnet run --project StudentStatisticsGui

echo
echo "Press Enter to exit..."
read -r
