# STAT Implementation Steps and Gate Checklist

Document metadata:
- Version: 0.2.0
- Status: active
- Last updated: 2026-05-26
- Owner: Student report CLI migration
- Scope: `src/cli/docs/student/report-migration`
- Companion checklist: `student-migration-checklist.md`
- Changelog:
  - 0.2.0 / 2026-05-26: Added the required Python normalization path to the STAT slice execution gates.
  - 0.1.0 / 2026-05-22: Added contract-driven and normalization SOP execution baseline for the first STAT slice.

## Purpose

本文件是統計處 student slice 的執行與自檢基準；`student-migration-checklist.md` 負責列出所有 student 表冊、來源候選、target DDL 與狀態，本文件負責規範我每次執行統計處 slice 時的步驟與 gate。

第一個統計處 slice 固定為：

| Field | Value |
| --- | --- |
| Source ID | `SRC-STAT-P3` |
| Source workbook | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/統計處/TO平台PART3_114學年公開指標資料_(學生類及其他).xlsx` |
| Source sheet | `學1-1` |
| Legacy entry | `ImportExcel/OpenData/Student/FrmStatStudentStatistics.cs` |
| Target table | `STAT_STUDENT_STATISTICS` |
| Target DDL | `Docs/ERD/HEIP_114_PRODUCTION/tables/STAT_STUDENT_STATISTICS.md` |
| Scope rule | 完成此 slice 並 commit 前，不開始下一張統計處表冊。 |

## Implementation Steps

1. **Scope lock**
   - 只處理 `SRC-STAT-P3 / 學1-1 -> STAT_STUDENT_STATISTICS`。
   - 不處理 `學3-*`、`學12-*`、`學13`、`學14` 或非統計處來源。
   - 不連 production，不寫真實 DB。

2. **Baseline**
   - 檢查 worktree，辨識既有未提交變更，不混入非本 slice 變更。
   - 讀 `CHARTER.md`、`PRINCIPLES.md`、`src/cli/docs/shared-workbook-normalization/migration-sop.md`、本文件、`student-migration-checklist.md`、legacy form、ERD DDL。
   - 跑相關 solution / tests 作 failure baseline，記錄既有失敗與本 slice 無關項。

3. **Legacy reverse analysis**
   - 反查 `FrmStatStudentStatistics.cs` 匯入流程。
   - 確認 source header row、row skip、欄位 mapping、`UNIVERSITY_KEY`、`RPT_MST_KEY`、`DATA_SOURCE`、`ACTIVE`、`HAVE_DATA`、audit 欄位與 key/sequence 行為。
   - 確認 legacy DataTable / insert 欄位順序與 target DDL。
   - 建立 root cause matrix：每個缺口都要對應一個 contract action 與一個 test action。

4. **Contract-first**
   - 在 implementation 前新增或更新 STAT student slice contract YAML。
   - 新增或更新 matching narrative Markdown。
   - 更新 `src/cli/docs/contracts/CHANGELOG.md`。
   - Contract 必須宣告 source workbook path、sheet、checksum/provenance、normalization header policy、filename policy、data-row transform policy、target DDL path、acceptance DB dependency inventory、bootstrap/reset/verify policy、evidence tier。

5. **Test design and QA gate**
   - 先建立 test design packet。
   - GWT 僅描述 business behavior。
   - AAA 僅描述 observable cases。
   - implementation detail 只能放 technical guard。
   - 未通過 QA 自檢，不開始 implementation。

6. **Red first**
   - 先寫會失敗的測試，至少涵蓋 normalization header flattening、source DTO mapping、business shaping、persistence model schema、JSON output、MSSQL bootstrap / acceptance path。
   - 若新增 analyzer / architecture surface，先補對應 red guard。

7. **Implementation**
   - 實作 Python normalization script / config / mapping。
   - Source workbook 維持唯讀，只產生 normalized workbook、manifest、validation report、batch result。
   - Read-from-XLSX DTO、domain/business model、persistence model 必須分離。
   - DB lookup 走 Dapper QueryService readonly DTO。
   - DB write 只透過 persistence port。
   - dry-run / JSON provider 不得寫 DB。

8. **Green**
   - 跑 unit、functional、integration、analyzer、architecture tests，依 changed surface 選取既有測試。
   - 失敗先修，不降級 gate。

9. **Schema parity**
   - 比對 documented production DDL / ERD、container schema、legacy DataTable、persistence model。
   - 檢查 type、length、nullability、column order、audit 欄位。

10. **Acceptance DB bootstrap**
    - 使用 `src/cli/tools/bootstrap_acceptance_db.py` 從 slice contract render SQL。
    - 不手寫 ad hoc DDL。
    - Bootstrap verification 必須證明 reference tables ready、target table exists、target table import 前為空。

11. **Acceptance**
    - 先跑 raw workbook -> Python normalized workbook。
    - 跑 normalized workbook -> JSON。
    - 跑 normalized workbook -> container MSSQL。
    - 比對 source rows、target rows、ordered values、numeric sums、key / sequence / audit / `ACTIVE` 行為。
    - 記錄 evidence tier 與 source fixture provenance。

12. **Docs, checklist, and commit**
    - 更新 `student-migration-checklist.md`、`worklog.md`、`handoff.md`。
    - 完成一張表冊並通過驗收後 commit。
    - Commit 後才開始下一張統計處表冊。

## Gate Checklist

### Scope and baseline

- [ ] 已鎖定單一 slice：`SRC-STAT-P3 / 學1-1 -> STAT_STUDENT_STATISTICS`。
- [ ] 已確認不處理 production write。
- [ ] 已檢查 worktree 並隔離非本 slice 變更。
- [ ] 已跑 failure baseline。
- [ ] 已讀 SOP、checklist、legacy form、ERD DDL。

### Legacy and contract

- [ ] 已完成 legacy reverse analysis。
- [ ] 已建立 root cause matrix。
- [ ] Contract YAML 已先於 implementation 更新。
- [ ] Narrative 已同步。
- [ ] `contracts/CHANGELOG.md` 已同步。
- [ ] Source workbook checksum / provenance 已記錄。
- [ ] Normalization header policy 已 contract 宣告。
- [ ] Filename policy 已 contract 宣告。
- [ ] Data-row transform policy 已 contract 宣告。
- [ ] Acceptance DB dependency inventory 已 contract 宣告。
- [ ] Evidence tier 已 contract 宣告。

### Test-first and implementation

- [ ] Test design packet 已完成。
- [ ] QA 自檢已通過。
- [ ] Red tests 已先失敗。
- [ ] Python normalization script / config 已實作。
- [ ] DTO / domain / persistence model 未重用。
- [ ] Source workbook 未被修改。
- [ ] Dry-run / JSON path 不會寫 DB。
- [ ] DB lookup 使用 readonly DTO。
- [ ] DB write 只透過 persistence port。

### Verification and acceptance

- [ ] Green tests 已通過。
- [ ] Python normalization batch result 已通過。
- [ ] Normalized workbook manifest / checksum 已記錄。
- [ ] Schema parity 已通過。
- [ ] Bootstrap SQL 由 renderer 產生。
- [ ] Bootstrap verification 已通過。
- [ ] Target table import 前為空。
- [ ] JSON acceptance 已通過。
- [ ] MSSQL container acceptance 已通過。
- [ ] Acceptance 比對 row count、ordered values、numeric sums。
- [ ] Acceptance 比對 key / sequence / audit / `ACTIVE` 行為。
- [ ] Evidence tier 與 provenance 已寫入文件。

### Closeout

- [ ] `student-migration-checklist.md` 已更新該 slice 狀態。
- [ ] `worklog.md` 已更新 evidence summary。
- [ ] `handoff.md` 已更新剩餘 gate / next slice。
- [ ] 本 slice 已 commit。
- [ ] Commit 完成後才開始下一張統計處表冊。

## Sufficiency Review

本文件與 `student-migration-checklist.md` 合併後，足以驅動我理解與執行目前任務：

- `student-migration-checklist.md` 提供整體 student 表冊 inventory、統計處來源候選、legacy entry、target DDL、CLI 狀態。
- 本文件提供第一張統計處 slice 的固定範圍、SOP 順序、contract-first gate、normalization gate、acceptance DB gate 與 closeout gate。

開始實作時仍需由實際 reverse analysis 補出的資料：

- `FrmStatStudentStatistics.cs` 的完整欄位 mapping 與 legacy row filtering 細節。
- `STAT_STUDENT_STATISTICS` 在 production-equivalent acceptance DB 下的 `RPT_SEQ` / `SEQ_RPT` parity 行為與 sign-off 定義。
- `SRC-STAT-P3 / 學1-1` 的 checksum、資料列範圍與 numeric sum 欄位。
- Acceptance DB dependency inventory 中 reference seed 的最小必要資料列。
