# 共用來源學校查詢同步：分支歷史紀錄

以下分別保留校務與會計分支在 2026-10-05 的同步紀錄。各自的基底、快照、測試數量與未合併敘述屬當時事實，不代表本次整合狀態。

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
