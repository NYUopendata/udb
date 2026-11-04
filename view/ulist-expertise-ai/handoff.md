# Session Handoff

**Repository:** `/home/cys/core/projects/udb-docs-ulist-cli-migration-plan`
**Branch:** `docs/ulist-cli-migration-plan`

## Current State

W01/W02完成，W05可開始有效RED與Domain實作；AC01尚未證明.NET等價。

## Next Recommended Actions

- 依凍結Python製作合成資料與獨立固定回應oracle；先RED再移植字數、多選及predicate規則。
- 固定SQL契約並以隔離容器驗證三表與選定nullable欄，不修改正式資料。

## Guardrails / Decisions to Preserve

- 保留41個既有修改；只選擇本案檔案stage。
- 正式來源未明不做B04 commit；不可用backtest取代。
- 保持既有人工流程、暫緩項不擴大。

## Unresolved Blockers

- B04正式成果manifest待定位；Windows網站驗收及正式作業設定待確認，離線工作可繼續。

## Open Questions

_(none)_

## Evidence Refs

- `core/design/ulist-expertise-ai/evidence/w02-oracle.json`

## File Refs

- `core/design/ulist-expertise-ai/contracts/offline-equivalence.md`
- `src/ulist-cli/tests/ExpertiseReviewOracle/generate.py`
- `src/ulist-cli/tests/ExpertiseReviewOracle/replay.json`

## Command Refs

- `python3 src/ulist-cli/tests/ExpertiseReviewOracle/generate.py --baseline /home/cys/core/projects/udb-spike-decision-api --output /tmp/ulist-ai-oracle-repeat.json`
- `cmp src/ulist-cli/tests/ExpertiseReviewOracle/replay.json /tmp/ulist-ai-oracle-repeat.json`
