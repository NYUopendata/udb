# Session Handoff

**Repository:** `/home/cys/core/projects/udb-docs-ulist-cli-migration-plan`
**Branch:** `docs/ulist-cli-migration-plan`

## Current State

W06c2c已完成attempt終態保存與讀回；144項SQL、15項DDL、846項一般測試通過。整體W06與遷移尚未完成。

## Next Recommended Actions

- 接RESULT rowversion彙整：以已保存attempt收據重播分類／逐選項結果，成功結果不可覆寫，AI不寫人工狀態。
- 注入COMMIT期間真實斷線，驗自然鍵與response收據跨新owner對帳；提交不明不准再HTTP。
- W07接固定Python封包、假HTTP與Retry-After／fatal／unknown流程；usage來源及費率公式獨立驗收，並補去識別教師鍵測試。
- W08接CLI五命令與review Excel；按每一明確邊界繼續worklog、handoff與原子提交。

## Guardrails / Decisions to Preserve

- 只Created可派工；任何歷次Succeeded均阻止新增attempt；已在飛行者仍可保存各自證據與費用。
- 終態不可增補或覆寫；Unknown/ArtifactPending修復只填缺值，保留第一次FINISHED_AT及已知錯誤。
- 費用欄位保存不等於真實計價驗收；本層只驗形狀、來源欄位與容量。
- 保留既有41項修改，不推送，不執行正式付費API或用研究backtest取代B04來源。

## Unresolved Blockers

- Windows網站環境、B04正式來源與正式作業設定待確認；離線工作可續作。

## Open Questions

_(none)_

## Evidence Refs

- `core/design/ulist-expertise-ai/evidence/w06c2c-attempt-completion.json`

## File Refs

- `core/design/ulist-expertise-ai/contracts/attempt-ledger.md`
- `src/ulist-cli/src/IPWeb.Ulist.Application/ExpertiseReview/ReviewAttempts.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Infrastructure/ExpertiseReview/SqlReviewAttemptStore.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Infrastructure/ExpertiseReview/SqlReviewAttemptStore.Completion.cs`
- `src/ulist-cli/tests/IPWeb.Ulist.ReviewDatabaseTests/ReviewAttemptCompletionDatabaseTests.cs`

## Command Refs

- `python3 docker/ulist-import-mssql/test-expertise-review-schema.py --output /tmp/ulist-ai-w06c2c-final.json --store-tests --case-tests`
- `dotnet build src/ulist-cli/IPWeb.Ulist.slnx --no-restore -v minimal`
- `dotnet test src/ulist-cli/tests/IPWeb.Ulist.UnitTests --no-build`
