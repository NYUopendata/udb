# Session Worklog

**Repository:** `/home/cys/core/projects/udb-teacher`
**Branch:** `refactor/teacher`

## Summary

使用者裁定以整合數據為基準後，教1-5的114來源範圍已完成STAT、技職、整合明細及正式參照快照view驗收；摘要「專科」只在精確STAT `1-5` profile比對時投影到明細「副學士」。不改raw、CLI或正式LEVEL。

## Completed Work

- 候選契約0.0.1分離已核純degree邏輯與未核STATprofile對照。
- 17案真RED由root核准後fill，fullPython278／root獨立17全PASS；raw專科仍unknown空碼，O與空碼保留不同group。
- raw＋技職5964格、SQL777組全27欄及實catalogordinal、8typed CTE通過；五表snapshot不變。
- Root獨立live複驗來源、27欄、8CTE及五表snapshot，判PARTIAL_PASS。
- 完整讀STAT表頭、comment/尾註及legacydefinition/114JSON，未找到明示專科=副學士；35列×68格與49nonzero完整keys一對一證據保存，僅數值候選，未升business等價。
- 新裁定3案有效RED→GREEN；新14352容器重播114整合明細58,098列，STAT32,028格、技職5,964格、view777列27欄通過，與正式view的差異僅ACTIVE未發布狀態。

## Recent Commits

- `a6148f86e docs: 更新教1-4提交與教師表冊交接`
- `14933cc53 test: 完成教1-4年齡衍生報表隔離驗收`
- `4197ba970 docs: 同步教1-3提交紀錄與下一張交接`
- `43f889baf test: 完成教1-3衍生報表逐欄驗收與契約`
- `dad069cce docs: 同步教1-2提交後進度與交接證據`
- `3c7c305ff feat: 完成教1-2教師整合匯入與隔離報表驗收`
- `00bbda94f feat: 遷移學生表冊 CLI 並整合共用查詢、正規化與隔離驗收流程 (#323)`
- `5721e8607 <feat>:(調整css路徑&更新單位)</feat> (#322)`
- `32a9d31da 新增一覽表截圖工具 (#321)`
- `0254b0ee1 <feat>:(更新jason)</feat> (#317)`

## Verification Summary

全Python284 PASS，CLI build 0 error，Unit1311／Functional205／Architecture37 PASS。正式參照快照驗收receipt見`formal-acceptance-2026-10-07.json`；正式資料庫僅SELECT，沒有正式寫入。

## Retained Issues / Follow-up

- 跨年度及其他來源的「專科」名稱仍需逐來源核定；本次只驗114學年度指定三份來源。
- 正式發布與正式資料寫入未執行；前三張的歷史限制仍分別保留。

## Governance Delta

正式參照快照驗收使用新14352容器；舊14347與14351容器保留既有資料。純legacy業務規則和限定STAT比較投影分離，不修改raw mapper。

## Evidence Refs

- `src/cli/docs/teacher/report-migration/teacher-prepared-degree/isolated-partial-acceptance.json`
- `src/cli/docs/teacher/report-migration/teacher-prepared-degree/red-evidence.json`
- `src/cli/docs/teacher/report-migration/teacher-prepared-degree/green-evidence.md`
- `src/cli/docs/teacher/report-migration/teacher-prepared-degree/profile-label-evidence.md`
- `src/cli/docs/teacher/report-migration/teacher-prepared-degree/formal-acceptance-2026-10-07.json`
- `src/cli/docs/teacher/report-migration/teacher-prepared-degree/approved-mapping-red-green-2026-10-07.json`

## File Refs

- `src/cli/docs/contracts/teacher-prepared-degree.contract.yaml`
- `src/cli/docs/teacher/report-migration/inventory.json`

## Command Refs

- `python3 src/cli/tools/acceptance/verify_teacher_prepared_degree.py --help`
- `git diff --check`
