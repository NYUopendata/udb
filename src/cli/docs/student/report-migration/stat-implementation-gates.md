# STAT Implementation Steps and Gate Checklist

Document metadata:
- Version: 0.3.0
- Status: active
- Last updated: 2026-06-03
- Owner: Student report CLI migration
- Scope: `src/cli/docs/student/report-migration`
- Companion checklist: `student-migration-checklist.md`
- Changelog:
  - 0.3.0 / 2026-06-03: Promoted five reusable conditional guardrails from `學12-*`, `學13`, and `學14`; every STAT slice must mark each guard apply/skip with rationale before implementation.
  - 0.2.0 / 2026-05-26: Added the required Python normalization path to the STAT slice execution gates.
  - 0.1.0 / 2026-05-22: Added contract-driven and normalization SOP execution baseline for the first STAT slice.

## Purpose

本文件是統計處 student slice 的執行與自檢基準；`student-migration-checklist.md` 負責列出所有 student 表冊、來源候選、target DDL 與狀態，本文件負責規範我每次執行統計處 slice 時的步驟與 gate。

除了第一張 STAT slice 的 rollout baseline，本文件也收納後續 `學12-*`、`學13`、`學14` 重複暴露的高風險 guardrails。這些 guardrails 不是每張 slice 都必須套用，但 **每張 slice 都必須先判定 `apply` 或 `skip`，並寫下理由**。

## First-rollout Baseline Reference

第一張統計處 rollout baseline 仍是：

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
   - 只處理 **目前 checklist / handoff 確認的單一 STAT slice**。
   - 若你正在重跑第一張 rollout baseline，scope 才是 `SRC-STAT-P3 / 學1-1 -> STAT_STUDENT_STATISTICS`。
   - 不混入其他 STAT slices、其他資料族群或 production write。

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

5. **Conditional guard review**
   - 逐條 review shared SOP 與本文件的 reusable guardrails。
   - 對每條 guard 記錄 `apply` / `skip`、legacy / source / target 依據，以及預計對應的 test 或 acceptance action。
   - 只有在 legacy SSOT、source shape 與 target semantics 都明確證明不適用時，才能標記 `skip`。

6. **Test design and QA gate**
   - 先建立 test design packet。
   - GWT 僅描述 business behavior。
   - AAA 僅描述 observable cases。
   - implementation detail 只能放 technical guard。
   - 未通過 QA 自檢，不開始 implementation。

7. **Red first**
   - 先寫會失敗的測試，至少涵蓋 normalization header flattening、source DTO mapping、business shaping、persistence model schema、JSON output、MSSQL bootstrap / acceptance path。
   - 若新增 analyzer / architecture surface，先補對應 red guard。

8. **Implementation**
   - 實作 Python normalization script / config / mapping。
   - Source workbook 維持唯讀，只產生 normalized workbook、manifest、validation report、batch result。
   - Read-from-XLSX DTO、domain/business model、persistence model 必須分離。
   - DB lookup 走 Dapper QueryService readonly DTO。
   - DB write 只透過 persistence port。
   - dry-run / JSON provider 不得寫 DB。

9. **Green**
   - 跑 unit、functional、integration、analyzer、architecture tests，依 changed surface 選取既有測試。
   - 失敗先修，不降級 gate。

10. **Schema parity**
   - 比對 documented production DDL / ERD、container schema、legacy DataTable、persistence model。
   - 檢查 type、length、nullability、column order、audit 欄位。

11. **Acceptance DB bootstrap**
    - 使用 `src/cli/tools/bootstrap_acceptance_db.py` 從 slice contract render SQL。
    - 不手寫 ad hoc DDL。
    - Bootstrap verification 必須證明 reference tables ready、target table exists、target table import 前為空。

12. **Acceptance**
    - 先跑 raw workbook -> Python normalized workbook。
    - 跑 normalized workbook -> JSON。
    - 跑 normalized workbook -> container MSSQL。
    - 比對 source rows、target rows、ordered values、numeric sums、key / sequence / audit / `ACTIVE` 行為。
    - 記錄 evidence tier 與 source fixture provenance。

13. **Docs, checklist, and commit**
    - 更新 `student-migration-checklist.md`、`worklog.md`、`handoff.md`。
    - 完成一張表冊並通過驗收後 commit。
    - Commit 後才開始下一張統計處表冊。

## Reusable Conditional Guards

| Guard | 何時應套用 | 何時可 skip | 套用後至少要做什麼 |
| --- | --- | --- | --- |
| Materialized header matrix | raw source 有 merged cells、多層 header、title/unit rows，或 normalization 會改變 importer 真正看到的 header matrix。 | source 本來就是穩定單列 flat header，且沒有宣告 materialize 類 transform。 | `sourceHeaders` 必須對齊 preprocessor materialize 後的 header matrix，不得對齊肉眼看到的 merged 空白版型；必要時記錄 row widths / header depth 證據。 |
| Verification-only totals/subtotals | source 含總計 / 小計 / checksum 欄位或列，但 legacy insert 與 target DDL 沒有把它們當 persisted business rows。 | legacy 確實寫 total 欄位，或 target table 的 business grain 本來就包含 total row。 | 保留 totals/subtotals 做 arithmetic verification，但不能額外落 pseudo-row 或假 persistence 欄位。 |
| Same-pipeline derived summary | companion university/system/summary table 是由 detail rows 或 downstream view derive，summary workbook 只提供 verification context。 | companion summary 有獨立 SSOT、獨立 grain，或 PO/contract 明示要獨立 importer。 | summary 必須由 detail rows 在同一 pipeline / acceptance run derive，不得因為看到 summary sheet 就再開一支 importer。 |
| Identifier/text parity guard | 存在 alphanumeric school ids、Unicode 全半形差異、SQL `varchar` ordered parity 風險，或 acceptance 已證明 raw passthrough 會失真。 | raw passthrough 就是 documented legacy 行為，而且不會影響 parity。 | 只在必要欄位沿用 shared normalization，例如 `UniversityCode.FromText` 或明確的 Unicode NFKC；並補 parity-oriented test / acceptance assertion。 |
| Bootstrap run-dir / config precedence | acceptance 依賴 renderer 產生的 local connection override，或 repo root `appsettings*.json` 可能把 CLI 指向錯的 DB。 | 執行環境已明確傳入 isolated override，沒有 config precedence 歧義。 | 從 bootstrap run dir 執行，或顯式帶入 renderer 產生的 local override；generated local config 保持 untracked。 |

## Gate Checklist

### Scope and baseline

- [ ] 已鎖定 checklist / handoff 確認的單一 STAT slice。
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

### Conditional guards

- [ ] Materialized header matrix guard 已判定 `apply` / `skip` 並記錄理由。
- [ ] Verification-only total / subtotal guard 已判定 `apply` / `skip` 並記錄理由。
- [ ] Same-pipeline derived summary guard 已判定 `apply` / `skip` 並記錄理由。
- [ ] Identifier / text parity guard（如 `UniversityCode.FromText`、Unicode normalization）已判定 `apply` / `skip` 並記錄理由。
- [ ] Bootstrap run-dir / config precedence guard 已判定 `apply` / `skip` 並記錄理由。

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
- [ ] Conditional guards 若標記 `apply`，已有對應的 evidence / assertion；若標記 `skip`，理由與 legacy/source/target 依據一致。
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
- 本文件提供統計處 slice 共通的 SOP 順序、contract-first gate、normalization gate、acceptance DB gate 與 closeout gate；`學1-1` 區塊只保留為第一張 rollout baseline 參考。
- 本文件現在也提供後續 STAT slices 可重用的 conditional guards，避免 `/new` session 只靠近期 packet 記憶才能避坑。

開始實作時仍需由實際 reverse analysis 補出的資料：

- `FrmStatStudentStatistics.cs` 的完整欄位 mapping 與 legacy row filtering 細節。
- `STAT_STUDENT_STATISTICS` 在 production-equivalent acceptance DB 下的 `RPT_SEQ` / `SEQ_RPT` parity 行為與 sign-off 定義。
- `SRC-STAT-P3 / 學1-1` 的 checksum、資料列範圍與 numeric sum 欄位。
- Acceptance DB dependency inventory 中 reference seed 的最小必要資料列。
