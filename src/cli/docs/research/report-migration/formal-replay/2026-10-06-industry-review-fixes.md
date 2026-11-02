# 研1 PR #326 查證與修正

日期：2026-10-06。修正前基準：`95c06b49c251f8d2529ac6b5832046ef85676efb`。本文件為本次實測紀錄與待 PR 審核的文件修訂，不代表正式部署或重新核准全部研究類契約。

## 正式環境查證

正式資料庫只執行兩個 SELECT（DB_NAME 與 sys.columns／sys.types／sys.identity_columns），結束後 rollback 並關閉連線；沒有匯入、配號、DDL 或其他寫入。

[完整 metadata](2026-10-06-industry-schema.json) 記錄 `HEIP_114_PRODUCTION.dbo.SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT` 共 15 欄，RPT_SEQ 為 IDENTITY(1,1)，NT 為 decimal(12,0)，varchar 欄位為 CP950，僅 REPRESENTATIVE_UNIT 可 NULL。快照 SHA256：`2f527865f1b3fb6f4530980497cb9e37236727b0132f74f28a91bb5158c83cae`。紀錄不含連線憑證或主機資訊。

Review 所稱「正式 identity 尚未核實」已被 [2026-10-05 正式快照隔離驗收](2026-10-05-acceptance.md) 與本次查證補足；目前正式 schema 不會直接儲存 client placeholder。但 runtime 缺少驗證仍成立，不能以單次查證取代每次寫入前防護。

## 修正範圍

- SQL adapter 在 SEQ_RPT 配號前核對 15 欄順序、名稱、型別、長度、precision／scale、nullable、identity、computed 與 codepage；不符回報 TargetSchemaMismatch，停止配號及 bulk。
- PrepareWrite 的 RPT_SEQ 固定為 0；DB identity 不從列索引或業務序號推算。同步更新離線驗收 oracle。
- JSON PreparedRowCount 保留列數，CommittedRowCount 固定 0，HasDatabaseSideEffects 維持 false。
- 研1 lookup 文件對齊 shared.university_lookup 3.0 的來源 master／active／non-old；歷史模擬 fixture 紀錄保留並標註範圍。

此為可回退的 two-way 修補；沒有正式資料形狀、schema、部署或來源檔變更。研6／研7共用錯誤訊息的 review 不在本次研1修正範圍。

## Red → Green

先修訂既有契約與測試計畫，再完成測試並執行 red，最後填入 production code。

| 驗證 | Red | Green |
| --- | --- | --- |
| 研1 .NET 單元／功能 | 16 failed／48 passed | 64 passed |
| 研1 Python oracle | 2 failed／23 passed | 25 passed |
| 隔離 SQL Server | 2 failed／2 passed | 4 passed，無 skip |
| CLI solution build | — | 成功，0 errors |
| CLI solution 全測試 | — | 1,933 passed／5 skipped／0 failed |

全測試的 5 個 skip 包含 4 個需要明示隔離連線的新增 SQL 案例，已另外執行全部通過；剩下 1 個為既有 CurrentUniversityLookupSqlTests，未在本次執行。

13 種 metadata 漂移單元案例確認沒有配號、bulk 或 commit。隔離 SQL 案例證明非 identity 與 decimal precision 漂移會拒絕且 SYS_SEQ／target 不變；IDENTITY(101,3) 可在兩輪成功匯入獨立產生技術序號；晚期 CHECK 失敗保留既有資料並回滾配號，移除測試 CHECK 後重試成功，允許 identity 缺號。

SQL 測試開啟連線前要求 `127.0.0.1,14363` 與指定既有驗收設定，每個案例自行建立並清理 GUID 命名的測試資料庫，不改既有驗收資料庫。完整測試使用正式 runtime 的 SqlAccountingDbContext／DapperSysSequenceService／BulkCopy。

重現入口：

```text
dotnet build src/cli/IPWeb.AccountingImport.slnx --no-restore
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-build
python -m pytest src/cli/tests/python/test_research_industry_acceptance.py -q
# 明示 IPWEB_RESEARCH1_TEST_CONNECTION 為指定 loopback 驗收連線後：
dotnet test src/cli/tests/IPWeb.AccountingImport.IntegrationTests --no-build --filter FullyQualifiedName~IndustryResearchSchemaSqlTests
```

本機執行收據：`/tmp/udb-pr326-{red-dotnet,red-sql,green-dotnet,green-sql,build,full-test}.log`；Python 使用獨立 `/tmp/udb-pr326-pyenv`，25 項通過。本次沒有重新執行全部正式來源 Excel replay；既有 2026-10-05 證據保留其當時程式基準與範圍。

## 治理對齊

已審閱 repo AGENTS.md、CHARTER.md、PRINCIPLES.md、Implementation-principle.md 與相關既有契約，採最小範圍、先測試後實作，保留正式資料唯讀邊界。本 worktree 缺少 `.venv/bin/python`／AAGP source runtime、CONSTRAINTS.md 與 `治理/state.json`，指定 governance status 無法執行，沒有宣稱該 gate 通過或補造治理 state。文件修訂仍待 PR 審核；沒有治理核心修改。
