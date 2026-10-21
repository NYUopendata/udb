# FinancialSituation 驗收資料庫依賴

固定本機 container `udb-acceptance-accounting-financial`、`127.0.0.1:14341`、`IPWEB_ACCOUNTING_SH01_FINANCIAL_SITUATION`。由共用 `core/operations/import-acceptance-db/run.py` 套用本批 reviewed bootstrap；不連正式資料庫。

- SYS_B_UNIVERSITY、OPENDATA_B_SBRD_UNIVERSITY_MTL：UniversityQueryService／LegacyUniversityKeyResolver實際參照，保留既有ACTIVE／IS_OLD／CURRENT predicate；DDL與rows取既有 `src/cli/.local/student-current-school-20261002/snapshot.json` formal snapshot。source code存在reference與通過current predicate分開檢查。不可reset reference。
- SYS_SEQ：DapperSysSequenceService僅對新school group配SEQ_RPT；snapshot DDL、renderer deterministic起始0。本批replay顯式reset只在每組完整兩輪之前；兩輪之間不reset。比對NOW_VALUE與失敗交易前後完整state。
- ACCOUNTING_FINANCIAL_SITUATION：SqlFinancialSituationPersistence寫入、SqlFinancialSituationQueryService查詢。DDL取 `Docs/ERD/HEIP_114_PRODUCTION/tables/ACCOUNTING_FINANCIAL_SITUATION.md`，初始空表；檢查17欄type/length/nullability/order、來源全欄、三numeric sums、key/serial/date。
- ACCOUNTING_FINANCIAL_SITUATION_LOG：同adapter寫入。DDL取同一ERD log節；初始空表。檢查18欄schema與舊值snapshot；若既有upsert失敗，必須驗證main/log/sequence全部rollback，不能稱成功更新驗收。
- SYS_B_PERIOD、SYS_RPT_MST、SSYS_COMBOBOX_LIST、SYS_SYSTEM_DET：無本slice實際call-site，只作shared baseline readiness；來源相同snapshot，不reset。

Schema為documented ERD，reference為既有formal snapshot；不是本次live capture。原始Excel與normalized artifacts、完整reference rows、bootstrap SQL、connection設定、before DLL皆留 `.local`，不提交。snapshot SQL hash只證明檔案一致性，不是獨立payload來源證明。

Source oracle直接讀CLI消費的三份normalized XLSX，Tier A。驗證器讀varchar欄位時轉為nvarchar，避免pymssql對資料庫Big5字元編碼的錯誤解讀；不修改資料庫值或runtime欄位。
