# 共用來源學校查詢同步：分支歷史紀錄

以下分別保留校務、會計與教師分支在 2026-10-05 的同步紀錄。各自的基底、快照、測試數量與未合併敘述屬當時事實，不代表本次整合狀態。

## 校務 worktree 共用來源學校查詢同步

狀態：INCLUDED_IN_THIS_COMMIT；由root最終審查提交，不push。
來源修正：research commit `c3c12e38`；分支基底 `00bbda94f`。未merge研究分支，也未加入研1／4／5程式。

### 設計與等價

取消GetUniversityKey的SBRD CURRENT資格，保留SYS_B_UNIVERSITY來源key、padding／英數、ACTIVE、IS_OLD、DISTINCT key/name與QuerySingleOrDefault。exact-ID和各表missing策略、writer、交易、pipeline都不變。學生／會計oracle同步。這是使用者核准對Legacy CURRENT/FirstOrDefault的刻意修正，不冒稱完全等價；既有Expected圖和歷史驗收紀錄不改。

未追蹤校1 verifier只更新select_source_universities呼叫及說明；其未追蹤test_school_fees_acceptance.py同步保留非CURRENT來源的期望。這兩檔仍不stage、不混入尚未提交校1實作。CHANGELOG及校務其餘dirty內容完整保留。

### 獨立staged快照與驗證

已驗tree `24cee7cfc1fecda970a2b8a9261ed1d11353960b`，git archive至 `/tmp/source-sync-udb-school-co5Vdr`，git init僅提供root locator。本文件為驗證後新增；runtime/test/oracle與快照一致。

- 完整solution build PASS：`/tmp/source-sync-udb-school-build.log`，既有warnings保留，未聲稱zero warning。
- 完整.NET **1549 PASS／0 SKIP**：`/tmp/source-sync-udb-school-dotnet.log`，含unit／functional／integration／analyzer／architecture。
- 完整Python **221 PASS**：`/tmp/source-sync-udb-school-python.log`。
- 含原dirty工作目錄Python **316 PASS**：`/tmp/source-sync-udb-school-worktree-python.log`；不把dirty範圍列入本批交付。
- SQL只明示 `IPWEB_SOURCE_UNIVERSITY_TEST_CONNECTION` → `127.0.0.1,14356 / IPWEB_SOURCE_LOOKUP_20261005`，清除historical env；三分支依序執行相同fixture且交易rollback，沒有reset其他資料庫。
- git diff --cached --check通過。hooksPath未設定，default pre-commit不存在。

### Review prompt與精確staged範圍

請root核對key/name候選、代碼語意、非CURRENT來源、missing策略不變與dirty界線；先列finding，無finding請明示並保留驗證限制。

- `plan/reviews/migration-batch-closeout/2026-10-05-source-lookup-sync.md`
- `src/cli/docs/contracts/narratives/shared-source-university-lookup.md`
- `src/cli/docs/contracts/shared-university-lookup.contract.yaml`
- `src/cli/src/IPWeb.AccountingImport.Cli/Queries/DapperUniversityQueryService.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/Queries/IUniversityQueryService.cs`
- `src/cli/tests/IPWeb.AccountingImport.IntegrationTests/CurrentUniversityLookupSqlTests.cs`
- `src/cli/tests/IPWeb.AccountingImport.UnitTests/UniversityLookupTests.cs`
- `src/cli/tests/python/test_accounting_current_university_reference.py`
- `src/cli/tests/python/test_current_university_reference.py`
- `src/cli/tools/acceptance/acceptance_db/current_university.py`
- `src/cli/tools/acceptance/verify_cash_flows_mssql_acceptance.py`
- `src/cli/tools/acceptance/verify_stat_accommodation_mssql_acceptance.py`
- `src/cli/tools/acceptance/verify_studb_dropout_mssql_acceptance.py`
- `src/cli/tools/acceptance/verify_studb_student_mssql_acceptance.py`
- `src/cli/tools/acceptance/verify_studb_suspension_mssql_acceptance.py`

正式DB未連線、原Excel不修改；今日正式schema/reference及全表冊Excel重播未驗證。不可將本批lookup SQL模擬fixture提升為所有表冊正式驗收。

## 會計 worktree 共用來源學校查詢同步

狀態：INCLUDED_IN_THIS_COMMIT；由root最終審查提交，不push。
來源修正：research commit `c3c12e38`；分支基底 `87bb4e663`。未merge研究分支，也未加入研1／4／5程式。

### 設計與等價

取消GetUniversityKey的SBRD CURRENT資格，保留SYS_B_UNIVERSITY來源key、padding／英數、ACTIVE、IS_OLD、DISTINCT key/name與QuerySingleOrDefault。exact-ID和各表missing策略、writer、交易、pipeline都不變。學生／會計oracle同步。這是使用者核准對Legacy CURRENT/FirstOrDefault的刻意修正，不冒稱完全等價；既有Expected圖和歷史驗收紀錄不改。

FinancialSituation自有SQL同樣移除CURRENT並保留SELECT DISTINCT key/name及歧義拒絕；其receipt欄位excludedCurrent改名excludedSourceMasters，對應長期test同步。新增行為測試先產生4 failed／7 passed（含subtest失敗），再修SQL；/tmp/source-sync-accounting-financial-red.log。其他identity／upsert／小數精度邏輯完全保留。AGENTS與原dirty報表矩陣／學生例外修正未stage。23 SKIP為原會計專用隔離DB測試未設連線；本批lookup14356 SQL確實PASS，未聲稱全部會計SQL通過。

### 獨立staged快照與驗證

已驗tree `c39e2f3ecfafd44a5967925bb936afa878cba015`，git archive至 `/tmp/source-sync-udb-ki1xyH`，git init僅提供root locator。本文件為驗證後新增；runtime/test/oracle與快照一致。

- 完整solution build PASS：`/tmp/source-sync-udb-build.log`，既有warnings保留，未聲稱zero warning。
- 完整.NET **1852 PASS／23 SKIP**：`/tmp/source-sync-udb-dotnet.log`，含unit／functional／integration／analyzer／architecture。
- 完整Python **377 PASS**：`/tmp/source-sync-udb-python.log`。
- 含原dirty工作目錄Python **380 PASS**：`/tmp/source-sync-udb-worktree-python.log`；不把dirty範圍列入本批交付。
- SQL只明示 `IPWEB_SOURCE_UNIVERSITY_TEST_CONNECTION` → `127.0.0.1,14356 / IPWEB_SOURCE_LOOKUP_20261005`，清除historical env；三分支依序執行相同fixture且交易rollback，沒有reset其他資料庫。
- git diff --cached --check通過。hooksPath未設定，default pre-commit不存在。

### Review prompt與精確staged範圍

請root核對key/name候選、代碼語意、非CURRENT來源、missing策略不變與dirty界線；先列finding，無finding請明示並保留驗證限制。

- `plan/reviews/migration-batch-closeout/2026-10-05-source-lookup-sync.md`
- `src/cli/docs/contracts/narratives/shared-source-university-lookup.md`
- `src/cli/docs/contracts/shared-university-lookup.contract.yaml`
- `src/cli/src/IPWeb.AccountingImport.Cli/Queries/DapperUniversityQueryService.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/Queries/IUniversityQueryService.cs`
- `src/cli/tests/IPWeb.AccountingImport.IntegrationTests/CurrentUniversityLookupSqlTests.cs`
- `src/cli/tests/IPWeb.AccountingImport.UnitTests/UniversityLookupTests.cs`
- `src/cli/tests/python/test_accounting_current_university_reference.py`
- `src/cli/tests/python/test_current_university_reference.py`
- `src/cli/tests/python/test_financial_identity_acceptance.py`
- `src/cli/tools/acceptance/acceptance_db/current_university.py`
- `src/cli/tools/acceptance/verify_cash_flows_mssql_acceptance.py`
- `src/cli/tools/acceptance/verify_financial_situation_mssql_acceptance.py`
- `src/cli/tools/acceptance/verify_stat_accommodation_mssql_acceptance.py`
- `src/cli/tools/acceptance/verify_studb_dropout_mssql_acceptance.py`
- `src/cli/tools/acceptance/verify_studb_student_mssql_acceptance.py`
- `src/cli/tools/acceptance/verify_studb_suspension_mssql_acceptance.py`

正式DB未連線、原Excel不修改；今日正式schema/reference及全表冊Excel重播未驗證。不可將本批lookup SQL模擬fixture提升為所有表冊正式驗收。

## 教師 worktree 共用來源學校查詢同步

狀態：INCLUDED_IN_THIS_COMMIT；由root最終審查提交，不push。
來源修正：research commit `c3c12e38`；分支基底 `a6148f86e`。未merge研究分支，也未加入研1／4／5程式。

### 設計與等價

取消GetUniversityKey SQL的SBRD CURRENT資格，仍以SYS_B_UNIVERSITY來源key匯入。保留padding／英數、ACTIVE、IS_OLD、DISTINCT key/name及QuerySingleOrDefault歧義拒絕；exact-ID和各表missing策略不變。學生與會計oracle同步。Legacy FirstOrDefault/CURRENT不是本次等價目標，而是已核准的刻意差異。沒有pipeline節點／接線變更，既有Expected不改；各分支architecture/analyzer tests另行驗證。

教師dirty teacher_integration.py完全未動：該檔為報表數量投影而非學校lookup。既有teacher-prepared-degree、migration紀錄保持未stage；CHANGELOG不移植研究版版本號。

### 獨立staged快照

已驗tree `b09a83b8ca01a6ffd545665465abdee1ee813496`，git archive至 `/tmp/source-sync-udb-teacher-fkEoPz`；git init僅提供root locator。本文件是驗證後新增，runtime/test/oracle不再改動。

- 完整solution build PASS：`/tmp/source-sync-udb-teacher-build.log`，既有nullable等warnings保留。
- .NET **1621 PASS／1 SKIP**：unit1305、functional205、integration65、analyzer9、architecture37。
- SKIP是既有StatTeacherIntegrationPeriodSqlTests的專用連線未設定；本批學校lookup SQL已在14356執行成功，不混稱為全部SQL通過。
- Python **263 PASS**：`/tmp/source-sync-udb-teacher-python-retry.log`；含dirty工作目錄 **280 PASS**：`/tmp/source-sync-udb-teacher-worktree-python-retry.log`。
- Python首輪環境把系統舊jsonschema置前導致Draft202012Validator缺失；移除/usr/lib/python3/dist-packages注入，僅引用既有user第三方openpyxl依賴後重跑，未改產品。首輪log保留。
- SQL只用 `IPWEB_SOURCE_UNIVERSITY_TEST_CONNECTION` → `127.0.0.1,14356 / IPWEB_SOURCE_LOOKUP_20261005`，原historical env清除。與其他分支依序執行，不reset，交易fixture rollback。

### Review prompt與精確範圍

請root核對語意回歸、key/name候選、各表missing不變、dirty保護及驗證限制；先列findings，若無請明示。本批檔案：

- `plan/reviews/migration-batch-closeout/2026-10-05-source-lookup-sync.md`
- `src/cli/docs/contracts/narratives/shared-source-university-lookup.md`
- `src/cli/docs/contracts/shared-university-lookup.contract.yaml`
- `src/cli/src/IPWeb.AccountingImport.Cli/Queries/DapperUniversityQueryService.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/Queries/IUniversityQueryService.cs`
- `src/cli/tests/IPWeb.AccountingImport.IntegrationTests/CurrentUniversityLookupSqlTests.cs`
- `src/cli/tests/IPWeb.AccountingImport.UnitTests/UniversityLookupTests.cs`
- `src/cli/tests/python/test_accounting_current_university_reference.py`
- `src/cli/tests/python/test_current_university_reference.py`
- `src/cli/tools/acceptance/acceptance_db/current_university.py`
- `src/cli/tools/acceptance/verify_cash_flows_mssql_acceptance.py`
- `src/cli/tools/acceptance/verify_stat_accommodation_mssql_acceptance.py`
- `src/cli/tools/acceptance/verify_studb_dropout_mssql_acceptance.py`
- `src/cli/tools/acceptance/verify_studb_student_mssql_acceptance.py`
- `src/cli/tools/acceptance/verify_studb_suspension_mssql_acceptance.py`

提交前執行git diff --cached --check。hooksPath未設定，default pre-commit不存在。原始Excel不修改、正式DB不連線、正式schema/reference與全報表Excel重播未驗證。本次不是教師其他表冊驗收完成證据。
