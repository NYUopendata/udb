#!/usr/bin/env bash
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
KERNAL_DOCS="/home/cys/mnt/e/work/repos/kernal/docs"

cp "${ROOT_DIR}/context/primitive-model-contract-driven-foundation-2026-04-26.md" \
  "${KERNAL_DOCS}/context/primitive-model-contract-driven-foundation-2026-04-26.md"

cp "${ROOT_DIR}/worklog/worklog-2026-04-26-primitive-model-foundation.md" \
  "${KERNAL_DOCS}/worklog/worklog-2026-04-26-primitive-model-foundation.md"

cp "${ROOT_DIR}/handoff-next/handoff-2026-04-26-primitive-model-foundation.md" \
  "${KERNAL_DOCS}/handoff-next/handoff-2026-04-26-primitive-model-foundation.md"

echo "primitive model handoff files copied to kernal/docs"
