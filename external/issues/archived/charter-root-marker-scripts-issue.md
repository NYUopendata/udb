# 驗收重現腳本以 CHARTER.md 判定 repo 根目錄，刪除治理文件後失效 Issue

## Metadata

- item_type: `issue`
- status: `resolved`
- priority: `high`
- owner: `尚待確認`
- source: `2026-11-20 commit 74a6b67a0（以 research AGENTS.md 取代原治理文件）後的引用檢查`
- related_artifacts:
  - `src/cli/docs/school/report-migration/**/reproduce/*.py`
  - `src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/*/verify-acceptance.py`
  - `src/cli/tests/python/test_school{10,11,12}_raw_oracle_losslessness.py`
- resolution: 2026-11-20 依使用者決定採「重寫」，根目錄標記改為 `IP_Web.sln`

## Problem

commit `74a6b67a0` 依使用者指示刪除了 `CHARTER.md`。有 25 支 Python 腳本以「往上找到含 `CHARTER.md` 的目錄」作為 repo 根目錄：

- 22 支寫法為 `ROOT=next(p for p in Path(__file__).resolve().parents if (p/"CHARTER.md").exists())`
- 3 支（`stage-role-audit-2026-10-01/studb-{dropout,student,suspension}/verify-acceptance.py`）寫法相同，變數名為 `repo`／`x`

`CHARTER.md` 不存在後，`next()` 找不到符合項，腳本在模組載入時即拋出 `StopIteration`。

## 影響（2026-11-20 實測）

使用 `/home/cys/core/projects/udb/src/cli/.local/python-tests-venv` 執行 `src/cli/tests/python`：

| 版本 | 結果 |
|---|---|
| HEAD `74a6b67a0`（已刪除 CHARTER.md） | 1093 passed，3 errors（收集失敗） |
| 刪除前 `HEAD~1`（以 `git archive` 匯出到暫存目錄執行） | 1101 passed，1 failed |

收集失敗的 3 個測試檔，都會在載入時執行對應腳本：

- `test_school10_raw_oracle_losslessness.py` → `sird-assistances-for-student/school10-normalization/reproduce/run_acceptance.py`
- `test_school11_raw_oracle_losslessness.py` → `sird-assistances-for-student/school11-normalization/reproduce/run_acceptance.py`
- `test_school12_raw_oracle_losslessness.py` → `tuition-and-miscellaneous-fees-exemption/physical-projection/reproduce/run_acceptance.py`

HEAD~1 那 1 個失敗是 `test_bootstrap_acceptance_db.py::...foreign_student_slice_bootstrap_sql_renders_target_schema`。它在 HEAD 的完整 repo 中是通過的，推斷是匯出目錄缺少 repo 環境所致，與本 issue 無關；未進一步查證。

其餘 22 支腳本沒有測試覆蓋，直接執行時同樣會失敗，但這次沒有逐支執行。

## 受影響腳本（25 支）

`src/cli/docs/school/report-migration/`：

- `foreign-language-teacher-and-student/physical-projection/reproduce/{run_acceptance,school15-runner-author}.py`
- `member-of-the-board-relatives-by-blood/physical-projection/reproduce/{run_acceptance,school16-runner-author}.py`
- `sird-assistances-for-student/school10-normalization/reproduce/{database_scope,run_acceptance}.py`
- `sird-assistances-for-student/school11-normalization/reproduce/{apply_reference_seed,check_old_database_unchanged,run_acceptance}.py`
- `sird-director-and-supervisor-list/physical-projection/reproduce/{run_acceptance,school13-runner-author}.py`
- `sird-opendata-website-list/physical-projection/reproduce/{run_acceptance,run_http_probe,school14-http-author,school14-runner-author}.py`
- `stat-accommodation-status/school8-normalization/reproduce/run_acceptance.py`
- `stat-accommodation-status/school9-normalization/reproduce/run_acceptance.py`
- `tuition-and-miscellaneous-fees-exemption/physical-projection/reproduce/{read_baseline,run_acceptance}.py`

`src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/`：

- `{accommodation,assistance,foreign,studb-dropout,studb-student,studb-suspension}/verify-acceptance.py`

## 待決定

1. **刪除**：這些腳本是歷史驗收的重現工具。若不再需要重現，可刪除腳本，並一併處理引用它們的 3 個測試檔，以及其他引用這些路徑的文件。
2. **重寫**：把根目錄判定改成不依賴治理文件的標記，例如 `.git`、`AGENTS.md`，或固定的 `parents[n]`。需注意 `*-author.py` 會產生其他腳本，產出內容裡的標記也要一起改。

決定後要重跑 `src/cli/tests/python` 全套，確認回到刪除前的通過數。

## 暫行狀態

使用者 2026-11-20 指示「暫時不管，但寫 issue 後查」。這段期間 `src/cli/tests/python` 會有 3 個收集錯誤。

## 處置結果（2026-11-20）

使用者決定採「重寫」，並同意以 `IP_Web.sln` 作為根目錄標記。理由：主方案檔固定位於 repo 根目錄；`AGENTS.md` 屬治理文件，可能再更動；`git archive` 匯出的複本沒有 `.git`；固定 `parents[n]` 會因檔案搬移而失效。

- 25 支腳本各改 1 行，把標記 `CHARTER.md` 換成 `IP_Web.sln`。
- `school13/14/15/16` 的 `*-author.py` 寫入產出檔的字串一併改掉，重新產生時不會再寫回 CHARTER.md。
- 驗證：25 支皆語法正確，從各自位置解析出的根目錄都是 repo root。`src/cli/tests/python` 全套 1102 passed，原本 3 個收集錯誤已消除。
