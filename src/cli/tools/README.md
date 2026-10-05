# CLI 輔助工具

## 責任與目錄

- `excel/`：原始 Excel 讀取與正規化。`normalize_excel.py` 共用引擎與校1-2專屬 byte-copy adapter `normalize_moe_tuition_fee_standard.py`、校2 `normalize_compulsory_course_credits.py`、校3 `normalize_graduate_credit_structure.py`、校4 `normalize_moe_lecture_info.py`；不依賴驗收工具。
- `acceptance/`：`verify_*_mssql_acceptance.py`、`bootstrap_acceptance_db.py`、`snapshot_student_references.py` 與 `acceptance_db/`。負責獨立比對、驗收資料庫 SQL 建置及正式對照資料的唯讀快照；不依賴正規化實作。
- `render_report_migration.py`：表冊遷移進度投影，不屬於 Excel 前處理或驗收。

驗收工具可以獨立讀取原始 Excel 作為比對依據；目錄分離不代表禁止驗收讀取 Excel。正式匯入仍由 `src/cli/src/IPWeb.AccountingImport.Cli/` 執行。

## Excel 共用引擎

`excel/workbook_normalization/` 是共用的工作簿正規化引擎，不隸屬單一業務領域。公開入口只有 `main`；共用讀取及轉換邏輯只有一份。

`normalize_excel.py` 依 `--config` JSON 的 `schema` 選擇契約，目前支援 `ipweb.accounting.normalization-config.v1` 與 `ipweb.student.normalization-config.v1`，保留兩者既有產物 schema。未知、缺少或格式錯誤的 schema 必須拒絕，不推測領域、不輸出產物。表冊格式由 JSON mappings 描述；特殊轉換由共用引擎實作並由設定明確啟用。

## 校1-2 實體儲存格保真

平面來源直接使用 `python3 src/cli/tools/excel/normalize_moe_tuition_fee_standard.py source.xlsx output.xlsx manifest.json`。此 adapter 不經矩陣補空，保留技專來源缺席與實體空白儲存格的差異；output/manifest 必須是新路徑，原件唯讀。匯入時由專屬 CLI 核對 byte-copy 與雙 SHA。

校2使用 `python3 src/cli/tools/excel/normalize_compulsory_course_credits.py source.xlsx output.xlsx manifest.json`，維持相同實體儲存格保真方式；來源契約與欄位規則見 `../docs/contracts/school-compulsory-course-credits.contract.yaml`。

校3使用 `python3 src/cli/tools/excel/normalize_graduate_credit_structure.py source.xlsx output.xlsx manifest.json`，契約為 `../docs/contracts/school-graduate-credit-structure.contract.yaml`；隔離YEAR overlay不等同正式schema。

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
