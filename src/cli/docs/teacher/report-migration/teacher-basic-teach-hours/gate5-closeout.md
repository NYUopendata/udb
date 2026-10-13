# 教19 Gate 5 收尾檢查

狀態：Gate 4 只在本機 SQL 隔離資料庫驗收；正式庫 SELECT only、寫入 0。此紀錄準備 scoped staging 供主 agent 審查，尚未 commit、推送或部署。

## 驗證

在 `/home/cys/core/projects/udb-teacher` 執行：

```text
dotnet build src/cli/IPWeb.AccountingImport.slnx -c Release --no-restore -v quiet
dotnet test src/cli/tests/IPWeb.AccountingImport.UnitTests/IPWeb.AccountingImport.UnitTests.csproj -c Release --no-build --logger 'trx;LogFileName=teacher19-gate5-full-unit.trx' -v quiet
dotnet test src/cli/tests/IPWeb.AccountingImport.ArchitectureTests/IPWeb.AccountingImport.ArchitectureTests.csproj -c Release --no-build --logger 'trx;LogFileName=teacher19-gate5-architecture.trx' -v quiet
```

依序執行皆 exit 0：Release solution build 64 warnings、0 errors；完整單元測試 1,809/1,809；架構測試 37/37。原始 stdout/stderr 合流 log 為 [build](evidence/gate5-build.log)、[unit](evidence/gate5-full-unit.log)、[architecture](evidence/gate5-architecture.log)；[完整單元 TRX gzip](evidence/teacher19-gate5-full-unit.trx.gz)與[架構 TRX](evidence/teacher19-gate5-architecture.trx)可重核。既有 Gate 3 教19 46/46 測試及隔離 Gate 4 oracle 另見[交接](handoff.md)。

工作樹檢查 `git diff --check`，暫存後另以 `git diff --cached --check` 檢查。Git `core.hooksPath` 未設定，實際共用 Git 目錄無 `hooks/pre-commit`；因此沒有可執行的 pre-commit hook。提交範圍限 `Program.cs` 的教19 dispatch、教19命令／契約／持久層、教19測試與專屬文件／證據，以及 `inventory.json` 和 `teacher-migration-checklist.md` 的教19條目。來源 Excel、其他 worktree、正式資料庫未修改。

Gate 4 首次 4,736 計數產物遭同名覆寫，原檔未留存；歷史重建與 v2 9,472 重播詳見[驗收紀錄](gate4-isolated-replay-record.md)，不得省略此證據限制。
