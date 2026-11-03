# Session Worklog

**Repository:** `/home/cys/core/projects/udb-teacher`
**Branch:** `refactor/teacher`

## Summary

教1-4依SOP完成並本地提交14933cc53b9c2f1a37c57e1ea14303c62e668d17；純age分類委派教1-3，不新增writer/重匯。23教師表冊已3張隔離完成，其餘20張未完成；正式reference未驗，未push。

## Completed Work

- 候選0.0.2移交正式契約1.0與narrative，保留STAT/技職兩來源profile。
- 原20案與追加2欄case共21真RED經root審後fill，21與全Python261 GREEN。
- STAT80036cells、tech13916cells、原view1929組全27欄及7SQL relation cases PASS。
- sys.columns實27欄序別PASS，五表before/after/live hashes不變；既有兩批TOTAL83298。
- Root獨立21tests、三source、live27欄、catalog7CTE/五表snapshot全PASS，final review PASS_WITH_DISCLOSED_LIMITS。

## Recent Commits

- `14933cc53 test: 完成教1-4年齡衍生報表隔離驗收`
- `4197ba970 docs: 同步教1-3提交紀錄與下一張交接`
- `43f889baf test: 完成教1-3衍生報表逐欄驗收與契約`
- `dad069cce docs: 同步教1-2提交後進度與交接證據`
- `3c7c305ff feat: 完成教1-2教師整合匯入與隔離報表驗收`
- `00bbda94f feat: 遷移學生表冊 CLI 並整合共用查詢、正規化與隔離驗收流程 (#323)`
- `5721e8607 <feat>:(調整css路徑&更新單位)</feat> (#322)`
- `32a9d31da 新增一覽表截圖工具 (#321)`
- `0254b0ee1 <feat>:(更新jason)</feat> (#317)`
- `f1ed183ac 資訊查詢清單表格列高調整 (#320)`

## Verification Summary

Python261 runner0、本slice21全PASS；fresh CLI build0diagnostics。12runtime sourcesSHA不變/沿7bindings，不冒稱新scan。17檔scopedstage cachedcheck PASS，無active precommit。正式reference/identity/collation NOT_RUN。

## Retained Issues / Follow-up

- 教1-5起20張未完成，仍逐表SOP。
- 真來源單期Current唯一lookup，其餘關聯是typed/collated原SQL CTE characterization。
- 前張教1-2歷史RED缺口與first stdout未留限制仍保留，本張不予覆寫。

## Governance Delta

每張derived report依契約/QA/真RED/純oracle/全欄SQL/獨立review逐張完成；不另造raw importer。

## Evidence Refs

- `src/cli/docs/teacher/report-migration/teacher-prepared-age/isolated-acceptance.json`
- `src/cli/docs/teacher/report-migration/teacher-prepared-age/red-evidence.json`
- `src/cli/docs/teacher/report-migration/teacher-prepared-age/short-row-red-evidence.md`
- `src/cli/docs/teacher/report-migration/teacher-prepared-age/green-evidence.md`
- `plan/reviews/migration-batch-closeout/2026-10-03-teacher-prepared-age-second-agent-review.md`

## File Refs

- `src/cli/docs/contracts/teacher-prepared-age.contract.yaml`
- `src/cli/docs/teacher/report-migration/inventory.json`

## Command Refs

- `python3 src/cli/.local/teacher-prepared-age-acceptance-task.py approved-create-and-verify`
- `git diff --cached --check`
