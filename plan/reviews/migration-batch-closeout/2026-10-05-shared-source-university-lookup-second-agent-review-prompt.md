# 共用來源學校查詢提交前 review

請以code review檢查本批，先列嚴重度排序findings與具體路徑行號；無finding請明示並保留風險。

## 摘要

取消新CLI共用lookup的呈現CURRENT資格；保留來源master key、padding／英數、ACTIVE／IS_OLD、DISTINCT key/name唯一候選與各表missing。exact-ID不變，無新executor，研2/3/AcademicExchange dirty排除。Legacy對照見同批mapping-template。

## 精確staged範圍

- `plan/reviews/migration-batch-closeout/2026-10-05-shared-source-university-lookup-mapping-template.md`
- `plan/reviews/migration-batch-closeout/2026-10-05-shared-source-university-lookup-second-agent-review-prompt.md`
- `src/cli/docs/contracts/CHANGELOG.md`
- `src/cli/docs/contracts/narratives/shared-source-university-lookup.md`
- `src/cli/docs/contracts/shared-university-lookup.contract.yaml`
- `src/cli/docs/shared-source-university-lookup/2026-10-05/acceptance.md`
- `src/cli/docs/shared-source-university-lookup/2026-10-05/architecture-comparison.json`
- `src/cli/docs/shared-source-university-lookup/2026-10-05/callers.md`
- `src/cli/docs/shared-source-university-lookup/2026-10-05/closeout-lineage.json`
- `src/cli/docs/shared-source-university-lookup/2026-10-05/commit-closeout.md`
- `src/cli/docs/shared-source-university-lookup/2026-10-05/handoff.md`
- `src/cli/docs/shared-source-university-lookup/2026-10-05/worklog.md`
- `src/cli/src/IPWeb.AccountingImport.Cli/Queries/DapperUniversityQueryService.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/Queries/IUniversityQueryService.cs`
- `src/cli/tests/IPWeb.AccountingImport.IntegrationTests/CurrentUniversityLookupSqlTests.cs`
- `src/cli/tests/IPWeb.AccountingImport.UnitTests/UniversityLookupTests.cs`
- `src/cli/tests/python/test_accounting_current_university_reference.py`
- `src/cli/tests/python/test_current_university_reference.py`
- `src/cli/tests/python/test_source_university_oracle_boundaries.py`
- `src/cli/tools/acceptance/acceptance_db/current_university.py`
- `src/cli/tools/acceptance/research_industry_acceptance.py`
- `src/cli/tools/acceptance/research_intellectual_property_acceptance.py`
- `src/cli/tools/acceptance/verify_cash_flows_mssql_acceptance.py`
- `src/cli/tools/acceptance/verify_stat_accommodation_mssql_acceptance.py`
- `src/cli/tools/acceptance/verify_studb_dropout_mssql_acceptance.py`
- `src/cli/tools/acceptance/verify_studb_student_mssql_acceptance.py`
- `src/cli/tools/acceptance/verify_studb_suspension_mssql_acceptance.py`

## 驗證

- 從staged tree e806dc9042d54b759cf16f20eebdf24b21316b25建立/tmp/source-lookup-staged-ub8AQg；之後只加收尾文件。
- 完整solution build PASS，.NET1681 PASS/0SKIP，Python285 PASS。
- Python首次venv缺openpyxl之collection失敗已保留，重用既有依賴路徑重跑；沒有改產品或引入repo工具PYTHONPATH。
- SQL只使用127.0.0.1,14356之全新IPWEB_SOURCE_LOOKUP_20261005隔離fixture，交易rollback；未接正式DB。
- git diff --cached --check；未設定hooksPath且default pre-commit不存在。
- 詳細log及限制：src/cli/docs/shared-source-university-lookup/2026-10-05/commit-closeout.md。

## 審查重點

1. 原four-character匹配與exact-ID不得互換；保留英數与前導零行為。
2. ACTIVE／IS_OLD及key/name DISTINCT語意，多有效候選不得第一筆fallback。
3. sourceKey不因Closed／Reorganized／缺state被排除或映射；既有各表missing策略不改。
4. runtime取消CURRENT後學生／會計／研1／研4 oracle同步，不以historical證據冒稱新版正式驗收。
5. stage不得帶入Program、slnx、研2/3/AcademicExchange及其他dirty。

## 目前root審查

root已審讀runtime SQL、3.0 contract、隔離integration及學生／會計oracle，未見阻擋提交finding。最終staged文件與快照結果仍由root覆核後commit。正式schema/reference與全報表Excel replay尚未驗證；不push。
