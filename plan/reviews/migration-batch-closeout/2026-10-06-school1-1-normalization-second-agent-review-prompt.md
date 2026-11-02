# 校1-1 固定正規化入口批次覆核

請以 code review 角度核對行為回歸、legacy 差異、stage 邊界及證據完整性。尚未 stage／commit；root 依下列精確範圍最後提交。

- 共用校務 JSON mapping 全部產生 config provenance，其他領域 generic 輸出不變；校17 projection 回歸通過。
- CLI 限兩個已核准114來源的固定表頭與manifest/config/path/sheet/列完整性，不接受原表相容格式。
- 獨立原件 oracle 及 root 第二份原件腳本逐欄比對 JSON／隔離SQL；3019來源列全對帳，兩輪/真rollback/retry通過。
- 歷史RED缺口保留；本次24有效RED＋schema依賴修復的remediation RED如實分列。

Legacy：`ImportExcel/OpenData/School/FrmSirdSchoolFeesChargesStandards.cs`。業務Rules、查表、NBSP/CP950、追加政策與SQL writer未更動；刻意差異為新版入口僅接受Python正規化產物，原表表頭排序與空白終止不再是CLI相容承諾。

驗證：solution build0；.NET2999PASS/1既有skip；Python538PASS/28subtests；fresh Roslyn三project無編譯錯誤、七binding正確；`git diff --check`0。`git diff --cached --check`與hook由root stage後執行，未冒稱已通過。

證據：`src/cli/docs/school/report-migration/school1-1-normalization/` 的 summary、architecture-review、evidence-archive 與 reproduce；root原件/RED審查已在同review目錄。正式metadata/reference未驗、正式資料庫零存取、無部署或push。

精確檔案範圍：

- `plan/reviews/migration-batch-closeout/2026-10-06-school1-1-normalization-red-review.json`
- `plan/reviews/migration-batch-closeout/2026-10-06-school1-1-original-data-review.json`
- `plan/reviews/migration-batch-closeout/2026-10-06-school1-1-schema-remediation-review.json`
- `src/cli/docs/contracts/narratives/school-fees-charges-standards.md`
- `src/cli/docs/contracts/schemas/school-normalized-sheet-manifest.schema.json`
- `src/cli/docs/contracts/school-fees-charges-standards.contract.yaml`
- `src/cli/docs/school/report-migration/handoff.md`
- `src/cli/docs/school/report-migration/python-layer-inventory-2026-10-06.md`
- `src/cli/docs/school/report-migration/school-migration-checklist.md`
- `src/cli/docs/school/report-migration/school-migration-checklist.yaml`
- `src/cli/docs/school/report-migration/school1-1-normalization/README.md`
- `src/cli/docs/school/report-migration/school1-1-normalization/acceptance-summary.json`
- `src/cli/docs/school/report-migration/school1-1-normalization/architecture-review.json`
- `src/cli/docs/school/report-migration/school1-1-normalization/evidence-archive.json`
- `src/cli/docs/school/report-migration/school1-1-normalization/reproduce/root_original_review.py`
- `src/cli/docs/school/report-migration/school1-1-normalization/reproduce/run_acceptance.py`
- `src/cli/docs/school/report-migration/school1-1-normalization/reproduce/verify_architecture.py`
- `src/cli/docs/school/report-migration/worklog.md`
- `src/cli/docs/shared-workbook-normalization/migration-sop.md`
- `src/cli/src/IPWeb.AccountingImport.Cli/School/SchoolFeesWorksheetReader.cs`
- `src/cli/tests/IPWeb.AccountingImport.FunctionalTests/SchoolFeesImporterTests.cs`
- `src/cli/tests/IPWeb.AccountingImport.FunctionalTests/SchoolFeesNormalizedBoundaryTests.cs`
- `src/cli/tests/python/test_school11_generic_provenance.py`
- `src/cli/tests/python/test_school_fees_acceptance.py`
- `src/cli/tools/acceptance/verify_school_fees_mssql_acceptance.py`
- `src/cli/tools/excel/workbook_normalization/_artifacts.py`
- `src/cli/tools/excel/workbook_normalization/orchestrator.py`

先依嚴重度列 findings／路徑行號；沒有 findings 也請明列限制。
