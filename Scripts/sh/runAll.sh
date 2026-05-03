#!/usr/bin/env sh
set -eu

SCRIPT_DIR=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
PROJECT_DIR=$(CDPATH= cd -- "$SCRIPT_DIR/../.." && pwd)
PROJECT_FILE="$PROJECT_DIR/LibraryManager.csproj"

cd "$PROJECT_DIR"

dotnet run --project "$PROJECT_FILE"
