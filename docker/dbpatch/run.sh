#!/usr/bin/env bash
set -euo pipefail

ENV_FILE="${1:-.env}"

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
cd "$SCRIPT_DIR"

cleanup() {
  docker compose --env-file "$ENV_FILE" down -v --remove-orphans || true
}
trap cleanup EXIT

docker compose --env-file "$ENV_FILE" up --build --abort-on-container-exit
