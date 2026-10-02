# Session Worklog

**Repository:** `/home/cys/core/projects/udb`
**Branch:** `refactor/accounting`

## Summary

SH01-RelatedRatio 財1-5：Rules保留來源粒度、Shape展開四類比率，修正SQL重複匯入PK碰撞及DataTable schema。完整SOP契約三輪、red、架構審查、真實來源驗收已執行；待最終closeout review與本地commit。

## Completed Work

- 原始115來源重新定位與共用normalization，檔案未改
- Rules/Shape分工及SQL安全配號、schema約束
- 獨立架構審查與QA前兩輪通過
- 隔離container兩輪來源逐值驗收與完整資料/配號rollback

## Recent Commits

- `a01e3800a fix: 修正會計查詢階段的 Effect 宣告`
- `00bbda94f feat: 遷移學生表冊 CLI 並整合共用查詢、正規化與隔離驗收流程 (#323)`
- `5721e8607 <feat>:(調整css路徑&更新單位)</feat> (#322)`
- `32a9d31da 新增一覽表截圖工具 (#321)`
- `0254b0ee1 <feat>:(更新jason)</feat> (#317)`
- `f1ed183ac 資訊查詢清單表格列高調整 (#320)`
- `f37e256de feat: 完成技專校務評鑑第二週期匯入與正式切換治理 (#316)`
- `ab022d227 feat: 新增校務評鑑 CLI 匯入 (#312)`
- `e9326f370 [codex] 初始化治理 scaffold (#310)`
- `df5332186 <feat>:(評1-3統計說明更新)</feat> (#313)`

## Verification Summary

.NET 1637 passed、0 failed、1 skipped（舊學生formal lookup，未設連線）；本批2個真實SQL rollback測試均通過。Python 224 passed。Build成功。Roslyn 0 semantic errors與7 binding不變。真實46來源列兩輪各184列，終值368列/SEQ368；12欄逐值與numeric sums一致，TRX_DATE另驗。JSON只排除artifactPath後完全相同。

## Retained Issues / Follow-up

- SH01剩餘四importer仍須逐一完整SOP
- HP01、QL01、MT01、DOC01未完成
- 共享allocator既有unchecked Int32溢位另批處理；owner shared_cli_infrastructure_maintainer，需獨立contract與真實SQL邊界red
- 原有學生/報表文件未提交變更不屬本批；未push

## Governance Delta

import及persistence contract 2.0.0，trace與SQL RPT_SEQ為明示差異；same-source replay取代EF01的metadata-only豁免。正式oracle非零配號及五位decimal同步修正並red-first。

## Evidence Refs

- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/related-ratio/acceptance-facts.json`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/related-ratio/architecture-facts.json`

## File Refs

- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/audit-board.yaml`
- `plan/reviews/migration-batch-closeout/2026-10-02-related-ratio-sop-preflight.md`

## Command Refs

- `test.py run --repo . --type dotnet --project src/cli/IPWeb.AccountingImport.slnx`
- `test.py run --repo . --type pytest --project src/cli/tests/python`
- `python3 plan/reviews/migration-batch-closeout/2026-10-02-related-ratio-replay.py --phase after --reset`
