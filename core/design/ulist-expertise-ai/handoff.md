# Session Handoff

**Repository:** `/home/cys/core/projects/udb-docs-ulist-cli-migration-plan`
**Branch:** `docs/ulist-cli-migration-plan`

## Current State

W06d RESULT彙整儲存完成；166項SQL、15項DDL、846項一般測試通過。尚無正式HTTP解析器／執行器，不能把合成projection儲存當作封包等價驗收。

## Next Recommended Actions

- 驗COMMIT期間真實斷線：prepare、Started、Finish與RESULT均須透過自然鍵／收據對帳；失鎖後新owner接手但不能盲目重送HTTP。
- W07實作固定Python封包解析與API adapters，以同一回應重建Classification／RemarkResult，再接IReviewResultStore；補14個wire oracle案例及教師鍵遮蔽。
- 接執行器的有限重試、Retry-After、fatal停派工、unknown確認、費用來源與RUN狀態；成功job／export零HTTP以實際派工測試驗收。
- W08 CLI五命令與Excel，後續網站新關聯及B04按原計畫續作；每邊界更新worklog/handoff並原子提交。

## Guardrails / Decisions to Preserve

- projection來源一律綁同RUN/RESULT/stage/option及已完成attempt、response hash；不能直接將外部任意JSON作產品解析結果。
- MODEL_RESULT_JSON目前為版本1 ReviewResultProjection；FINAL_CODES_JSON與OPTION_REMARKS_JSON是Domain衍生投影，讀回重驗。
- 成功job不可覆寫／移除；相同快照冪等可接受舊rowversion，有變更則必須版本相符。
- 保留41項既有修改，不推送，不做正式付費API或以backtest取代B04正式成果。

## Unresolved Blockers

- Windows網站環境、正式B04 manifest與正式模型／批次／預算／artifact設定尚待到位；離線工作可續作。

## Open Questions

_(none)_

## Evidence Refs

- `core/design/ulist-expertise-ai/evidence/w06d-result-projection.json`

## File Refs

- `core/design/ulist-expertise-ai/contracts/result-projection.md`
- `src/ulist-cli/src/IPWeb.Ulist.Application/ExpertiseReview/ReviewResultProjection.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Infrastructure/ExpertiseReview/SqlReviewResultStore.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Infrastructure/ExpertiseReview/SqlReviewRunLeaseProvider.cs`
- `src/ulist-cli/tests/IPWeb.Ulist.ReviewDatabaseTests/ReviewResultProjectionDatabaseTests.cs`

## Command Refs

- `python3 docker/ulist-import-mssql/test-expertise-review-schema.py --output /tmp/ulist-ai-w06d-final.json --store-tests --case-tests`
- `dotnet build src/ulist-cli/IPWeb.Ulist.slnx --no-restore -v minimal`
- `dotnet test src/ulist-cli/tests/IPWeb.Ulist.UnitTests --no-build`
