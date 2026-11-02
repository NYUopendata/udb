# CLI 輔助工具

## 責任與目錄

- `excel/`：原始 Excel 讀取與正規化，唯一執行入口為 `normalize_excel.py`，使用 `workbook_normalization/` 共用引擎；不依賴驗收工具。
- `acceptance/`：`verify_*_mssql_acceptance.py`、`bootstrap_acceptance_db.py`、`snapshot_student_references.py` 與 `acceptance_db/`。負責獨立比對、驗收資料庫 SQL 建置及正式對照資料的唯讀快照；不依賴正規化實作。
- `render_report_migration.py`：表冊遷移進度投影，不屬於 Excel 前處理或驗收。

驗收工具可以獨立讀取原始 Excel 作為比對依據；目錄分離不代表禁止驗收讀取 Excel。正式匯入仍由 `src/cli/src/IPWeb.AccountingImport.Cli/` 執行。

## Excel 共用引擎

`excel/workbook_normalization/` 是共用的工作簿正規化引擎，不隸屬單一業務領域。公開入口只有 `main`；共用讀取及轉換邏輯只有一份。

`normalize_excel.py` 依 `--config` JSON 的 `schema` 選擇契約，目前支援 `ipweb.accounting.normalization-config.v1`、`ipweb.student.normalization-config.v1` 與 `ipweb.school.normalization-config.v1`，保留各領域產物 schema。未知、缺少或格式錯誤的 schema 必須拒絕，不推測領域、不輸出產物。表冊格式由 JSON mappings 描述；特殊轉換由共用引擎實作並由設定明確啟用。

## 校務設定選擇

18項校務表冊的已核准來源均使用共用入口，平面來源亦須經 JSON mapping。來源原格、缺格與明確空格的追溯依各表契約與 manifest 保留。

校務統一使用 `src/cli/config/school-normalization.headers.json`，含全部39個來源 mapping。

`--mapping-id` 為可選參數，適用所有領域：

- 未指定時依檔名匹配；不同工作表可一起處理，例如校8／校9。
- 同一工作表命中多個 mapping，或同一非空 `exclusiveGroup` 命中多個 mapping，視為歧義；在產出任何檔案前拒絕並列出候選 ID。不得以工作表存在與否或資料值猜選規格。
- 指定時只執行該 ID，仍須通過檔名、工作表與原有格式驗證。未知 ID、檔名不符與重複 ID 明確拒絕。
- `exclusiveGroup` 是可選的宣告式互斥群組；不同工作表若屬於不同來源版本，應以相同群組表達，並非可同時執行的多表 mapping。

| 同名來源 | `--mapping-id` |
| --- | --- |
| 校10技專 A | `school-sird-assistances-technical-a-113-1` |
| 校11技專 non-A | `school-sird-assistances-technical-non-a-113-1` |
| 校16的113高教 | `school-member-of-the-board-relatives-by-blood-hedb-113` |
| 校16的114 mixed | `school-member-of-the-board-relatives-by-blood-mixed-114` |

校11高教來源可自動匹配，也可指定 `school-sird-assistances-higher-non-a-113-1`。未驗年度或來源格式不推定支援。合併設定後須重新產生 manifest，舊收據與 config 雜湊仍代表原驗收版本。

校3的隔離 YEAR overlay 不等同正式 RPT_MST_KEY 相容性驗收；目前狀態與各表限制見[校務清單](../docs/school/report-migration/school-migration-checklist.md)。

舊校務專用 `normalize_*.py`、其專用測試及 `school_sird_assistances_correction_acceptance.py` 已退出現行工具集。歷史證據保留原路徑與雜湊；重現舊流程須使用相應證據的 Git 版本，刪除前完整工具集可追溯至 `6dc52e45825746dda091c4c28c6c060f409deaed`。舊 manifest 不能只替換腳本名稱後交給現行 CLI。校10／11現行驗收入口見[校10](../docs/school/report-migration/sird-assistances-for-student/school10-normalization/README.md)與[校11](../docs/school/report-migration/sird-assistances-for-student/school11-normalization/README.md)。

## 執行入口

Container 建置流程位於 `core/operations/import-acceptance-db/`，不放在這裡。`run.py` 接受本目錄工具產生的 bootstrap 或正式快照產物，啟動全新本機容器、套用 SQL 並驗證，拒絕覆蓋既有環境。

從 repository 根目錄執行：

```sh
python3 src/cli/tools/excel/normalize_excel.py --help
python3 src/cli/tools/excel/normalize_excel.py --source input.xlsx --config src/cli/config/student-normalization.headers.json --out /tmp/normalized
python3 src/cli/tools/acceptance/bootstrap_acceptance_db.py --help
python3 src/cli/tools/acceptance/snapshot_student_references.py --help
python3 src/cli/tools/acceptance/verify_studb_student_mssql_acceptance.py --help
```

所有入口都使用新路徑，不保留舊位置的轉接腳本。歷史驗收收據與日期化紀錄保留當時路徑；重跑時，將會計或學生的 `normalize_*.py` 改為 `tools/excel/normalize_excel.py`，將 `tools/verify_*.py`、`tools/bootstrap_acceptance_db.py`、`tools/snapshot_student_references.py` 改為 `tools/acceptance/` 下同名檔案。

SQL 產生工具不會自行套用 SQL；輸出的正式對照快照可能包含敏感資料，須留在忽略追蹤的本地目錄。目錄調整不構成正式資料重播驗收通過。

## 會計追加式驗收的 IDENTITY 參數

九個追加式驗收器（cash_flows、tuitions_fees_income、balance_sheet、web_address、related_ratio、private_all_incomes、private_current_expenditure、private_capital_expenditure、balance_of_payments）必須明確提供 `--expected-first-rpt-seq` 與 `--expected-rpt-seq-increment`。這是預期本批第一筆 IDENTITY 值與正增量，不從待驗資料反推；既有資料／曾失敗交易可能影響第一筆值。

`--expected-start-now-value` 則是獨立的 `SYS_SEQ` 業務 key 起點。兩者不可混用。例如驗收庫預先定義 IDENTITY(101,3)、SYS_SEQ 從37起：

```sh
python3 src/cli/tools/acceptance/verify_web_address_mssql_acceptance.py \
  --xlsx normalized.xlsx --sheet 財務公告網址 \
  --container owned-acceptance-container --database OWNED_ACCEPTANCE_DB \
  --expected-start-now-value 37 \
  --expected-first-rpt-seq 101 --expected-rpt-seq-increment 3
```

密碼透過 `MSSQL_SA_PASSWORD` 環境變數提供，不放命令列。Python `read_expected_rows` 未傳 identity 參數時，只代表 source/write-plan 的批內順序，不能直接當 SQL identity 證據。FinancialSituation upsert／LOG 驗收不在這九個追加式工具的契約內。

## FinancialSituation 更新與 LOG 驗收

`verify_financial_situation_mssql_acceptance.py` v3 使用正規化 workbook 與匯入前完整 JSON 快照，分開核對新列、主表保留欄及舊值 LOG。快照結構為 `{"main": [...], "log": [...], "sequence": 37}`，每列須包含所有資料庫欄位（含 NULL、TRX_DATE；LOG另含LOG_DATE），整數須為 JSON number。可用此模組的唯讀 `read_state(args)` 取得；呼叫者須在匯入前保存至忽略追蹤的 `.local` 目錄並保留hash。驗收輸出回報快照hash，但hash本身不證明拍攝時序。

```sh
python3 src/cli/tools/acceptance/verify_financial_situation_mssql_acceptance.py \
  --xlsx normalized.xlsx --sheet '114年全部畫面' --before src/cli/.local/before.json \
  --server 127.0.0.1,14344 --database OWNED_ACCEPTANCE_DB \
  --expected-first-rpt-seq 101 --expected-rpt-seq-increment 3 \
  --log-mode identity --expected-first-log-rpt-seq 1001 --expected-log-rpt-seq-increment 7
```

`--log-mode copy` 用於非identity LOG，且不得傳LOG identity參數。identity第一值必須由匯入前設定／metadata確定，不得拿匯入後MIN/MAX回填。先前失败的identity可能留缺號。舊v2的`--mode`、serial推測、隱含container與`--allow-seq-advance`已移除；新版需要pymssql，密碼只讀`MSSQL_SA_PASSWORD`。驗收期間須避免其他匯入並行修改同一DB，以保證完整快照一致。
