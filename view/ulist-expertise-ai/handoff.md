# Session Handoff

**Repository:** `/home/cys/core/projects/udb-docs-ulist-cli-migration-plan`
**Branch:** `docs/ulist-cli-migration-plan`

## Current State

W06c2b Started與重試准入完成；105項SQL、15項DDL、846項一般測試通過。W06還缺Finish、彙整與完整恢復，W07/W08尚待串接。

## Next Recommended Actions

- 實作W06c2c Finish：先驗response收據與RUN/job/request hash，保存status、provider request ID、耗時、usage、成本／幣別／價格版本，未知保持NULL。
- 終態重送冪等且成功不可覆寫；Unknown/ArtifactPending以可驗收據修復，已知欄位不接受矛盾值。
- 延用原session短交易，注入COMMIT斷線測自然鍵對帳，不把提交不明當成可再次HTTP。
- 接RESULT rowversion彙整，再完成W07固定封包/假HTTP/Retry-After與W08 CLI；每個邊界依舊記錄並提交。

## Guardrails / Decisions to Preserve

- 只Created可派工，送HTTP前仍須查核lease；AlreadyRecorded與JobComplete不允許新增呼叫。
- 目前重試測試使用SQL注入前態，不可視為Finish或完整AC06/07/15通過。
- 保留41個既有修改，只stage本案檔案；不推送。
- B04不得使用backtest取代正式manifest，正式付費呼叫與部署須滿足D18。

## Unresolved Blockers

- B04正式成果來源、Windows網站驗收與正式作業設定尚待到位；離線工作可續作。

## Open Questions

_(none)_

## Evidence Refs

- `core/design/ulist-expertise-ai/evidence/w06c2b-attempt-start.json`

## File Refs

- `core/design/ulist-expertise-ai/contracts/attempt-ledger.md`
- `src/ulist-cli/src/IPWeb.Ulist.Application/ExpertiseReview/ReviewAttempts.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Application/ExpertiseReview/ReviewRunLease.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Infrastructure/ExpertiseReview/SqlReviewRunLeaseProvider.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Infrastructure/ExpertiseReview/SqlReviewAttemptStore.cs`
- `src/ulist-cli/tests/IPWeb.Ulist.ReviewDatabaseTests/ReviewAttemptStartDatabaseTests.cs`

## Command Refs

- `python3 docker/ulist-import-mssql/test-expertise-review-schema.py --output /tmp/ulist-ai-w06c2b-verified.json --store-tests --case-tests`
- `dotnet build src/ulist-cli/IPWeb.Ulist.slnx --no-restore -v minimal`
- `dotnet test src/ulist-cli/tests/IPWeb.Ulist.UnitTests --no-build`
