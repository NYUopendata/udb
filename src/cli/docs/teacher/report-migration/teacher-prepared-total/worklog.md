# Session Worklog

**Repository:** `/home/cys/core/projects/udb-teacher`
**Branch:** `refactor/teacher`

## Summary

教1-3 已完成獨立衍生報表SOP並本地提交43f889baf45b78cce78ddd4e89fcd9fa45fdf7ef；沿教1-2 raw importer，不新增writer或重匯。教職23項目前2項隔離完成，其餘21項未完成，正式reference未連線，未push。

## Completed Work

- 候選0.0.3移交正式契約1.0與narrative，保留兩個source profiles。
- 九案真正assertion RED及P10 PadLeft回歸RED經root核准後fill；13案GREEN。
- STAT系所279684格、tech2016格、原view280列全25欄及6項SQL關聯characterization PASS。
- target116199列、SYS_SEQ及三reference前後hash不變，viewTOTAL83298反映原兩批。
- Root獨立live readonly全25欄與snapshots核查PASS，final review PASS_WITH_DISCLOSED_LIMITS。

## Recent Commits

- `43f889baf test: 完成教1-3衍生報表逐欄驗收與契約`
- `dad069cce docs: 同步教1-2提交後進度與交接證據`
- `3c7c305ff feat: 完成教1-2教師整合匯入與隔離報表驗收`
- `00bbda94f feat: 遷移學生表冊 CLI 並整合共用查詢、正規化與隔離驗收流程 (#323)`
- `5721e8607 <feat>:(調整css路徑&更新單位)</feat> (#322)`
- `32a9d31da 新增一覽表截圖工具 (#321)`
- `0254b0ee1 <feat>:(更新jason)</feat> (#317)`
- `f1ed183ac 資訊查詢清單表格列高調整 (#320)`
- `f37e256de feat: 完成技專校務評鑑第二週期匯入與正式切換治理 (#316)`
- `ab022d227 feat: 新增校務評鑑 CLI 匯入 (#312)`

## Verification Summary

完整Python240 PASS/runner0；fresh新版CLI build成功0diagnostics；12runtime source SHA不變，沿7bindings而不冒稱fresh Roslyn。16檔scoped stage/cachedcheck PASS，hooksPath unset且無pre-commit。隔離SQL25欄PASS，正式reference/identity/collation NOT_RUN。

## Retained Issues / Follow-up

- 教1-4起21項尚未完成，不能因共源或共用target標DONE。
- 首次CTE rank型別誤植於CREATE前攔截，原attempt及復原traceback保留；只改task fixture。
- 真來源為單期Current唯一lookup，其他關聯為唯讀CTE characterization。
- 前張教1-2歷史10案RED證據缺口與first stdout未留限制仍保留，不被本張覆蓋。

## Governance Delta

每張derived report依契約/QA/真RED/純oracle/全欄SQL/獨立review逐張完成；不另造raw importer。

## Evidence Refs

- `src/cli/docs/teacher/report-migration/teacher-prepared-total/isolated-acceptance.json`
- `src/cli/docs/teacher/report-migration/teacher-prepared-total/red-evidence.json`
- `src/cli/docs/teacher/report-migration/teacher-prepared-total/green-and-regression-evidence.md`
- `plan/reviews/migration-batch-closeout/2026-10-03-teacher-prepared-total-second-agent-review.md`

## File Refs

- `src/cli/docs/contracts/teacher-prepared-total.contract.yaml`
- `src/cli/docs/teacher/report-migration/inventory.json`

## Command Refs

- `python3 src/cli/.local/teacher-prepared-total-acceptance-task.py approved-create-and-verify`
- `git diff --cached --check`
