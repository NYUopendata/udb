# Session Handoff

**Repository:** `/home/cys/core/projects/udb-docs-ulist-cli-migration-plan`
**Branch:** `docs/ulist-cli-migration-plan`

## Current State

W06c2a檔案收據完成；W06仍缺SQL attempt、恢復與執行器。協調鎖75項SQL為上一邊界證據，本次846項一般測試通過。

## Next Recommended Actions

- W06c2b將request收據語意驗證接入SQL attempt；lease加入OwnerId且沿同一session短交易寫入，鎖順序RUN→RESULT→ATTEMPT。
- Started自然鍵重送只讀回，只有確定新建才能HTTP；成功job不重送，Unknown新attempt須原因與可能重複費用確認。
- Finish先驗response收據、保存未知usage/cost為NULL；提交不明按自然鍵對帳，失鎖不另開連線補寫。
- 完成SQL隔離RED與驗收後接W07假HTTP及W08 CLI；繼續逐邊界worklog/handoff/atomic commit。

## Guardrails / Decisions to Preserve

- 保留既有41項修改，只stage本任務檔案。
- 收據檔案層不代表AC07/AC15完整驗收；不得把Windows或正式部署列通過。
- 原始回應不進Git，正式artifact存取與保存期限不得猜定。
- 不以研究backtest取代B04正式manifest；不執行正式付費API。

## Unresolved Blockers

- B04正式manifest、Windows網站環境與正式模型／批次／預算／artifact尚待確認；不阻擋離線實作。

## Open Questions

_(none)_

## Evidence Refs

- `core/design/ulist-expertise-ai/evidence/w06c2a-artifacts.json`

## File Refs

- `core/design/ulist-expertise-ai/contracts/attempt-ledger.md`
- `src/ulist-cli/src/IPWeb.Ulist.Application/ExpertiseReview/ReviewAttempts.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Infrastructure/ExpertiseReview/ReviewArtifactStore.cs`
- `src/ulist-cli/tests/IPWeb.Ulist.UnitTests/ReviewArtifactStoreTests.cs`

## Command Refs

- `dotnet build src/ulist-cli/IPWeb.Ulist.slnx --no-restore -v minimal`
- `dotnet test src/ulist-cli/tests/IPWeb.Ulist.UnitTests --no-build`
