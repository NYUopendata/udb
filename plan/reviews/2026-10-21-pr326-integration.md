# PR #326 本機整合與 schema 防護驗證

## 比對基準與狀態

- PR：<https://github.com/NYUopendata/udb/pull/326>。
- 研究分支 HEAD：`f81f46aa6c58d982b62514b65ec89e98eda143b2`。
- 整合的 master：`8e8e0ecc3873b22b0506b14b48523b2a0703e5e6`；包含會計 PR #325 及 crawler PR #319。
- 工作樹：`/home/cys/core/projects/udb-research`；開始整合前沒有未提交變更。
- 首次修正完成時快照：本機衝突已解決，merge 尚未提交；當時未 push、未合併 GitHub PR、未變更 review thread 狀態。後續提交與遠端狀態以 Git／GitHub 為準。

## 衝突處理

共7個檔案、8個衝突區塊。相對路徑以 `src/cli/` 為起點：

- `docs/contracts/CHANGELOG.md`：保留會計版本與研究分支原始版本紀錄，研究紀錄另標示分支來源，整合版為1.116.0。
- `docs/contracts/narratives/shared-source-university-lookup.md`：保留研究入口、缺校策略與 BDD 說明，加入 master 已核准的 snapshot oracle 比較規則。
- `docs/contracts/shared-university-lookup.contract.yaml`：保留 master 的大小寫、頭尾空白、NULL／空字串及原始快照保留規則。
- `docs/shared-workbook-normalization/migration-sop.changelog.md`：保留研究 SOP 2.0.0 與 master 的 identity 修正1.20.0。
- `tests/python/test_accounting_current_university_reference.py`：保留 master 對財務驗收器介面的修正及獨立候選測試。
- `tests/python/test_current_university_reference.py`：保留 master 的全部正規化、歧義、資格與快照邊界案例。
- `tools/acceptance/acceptance_db/current_university.py`：保留 master 的比較正規化與原始 key 大小寫輸出規則。

## 研四寫入前防護

`SqlIntellectualPropertyPersistence` 在配置 SEQ_RPT 前核對16欄名稱、順序、型別、長度、precision／scale、nullability、identity、code page及 computed 狀態。金額接受同義的 numeric(20,2)／decimal(20,2)，不符回報 TargetSchemaMismatch。未變更七階段接線、Expected Graph、業務數值轉換或正式資料。

## 驗證

- 新增單元測試有效 RED：舊實作13項失敗、4項通過；失敗為 schema 漂移未被拒絕。
- 修正後針對性單元測試：17項通過。
- `dotnet build src/cli/IPWeb.AccountingImport.slnx --no-restore --verbosity quiet`：0 errors，23 warnings。
- `dotnet test src/cli/IPWeb.AccountingImport.slnx --no-build --no-restore --verbosity quiet`：2260項通過、30項條件式略過、0失敗；包含架構與 analyzer 測試。
- 新增 SQL 整合測試獨立執行：10項通過。驗證兩輪匯入保存1.25小數、資料庫 identity 與業務 key 獨立；scale、precision、nullability、欄長、型別、code page及欄數漂移皆保留既存資料與序號。
- SQL 使用既有 SQL Server 2022 image 啟動一次性容器，只綁定127.0.0.1隨機連接埠。各案例透過 LocalSqlDatabase 建立並刪除其 GUID 資料庫，容器已移除。未連線正式資料庫。
- Python 使用 `/tmp/udb-pr326-venv`：`python -m pytest src/cli/tests/python core/operations/import-acceptance-db/tests -q`，621項及57個子案例通過。
- `git diff --check`、`git diff --cached --check` 通過，unmerged index entries為0。

本輪驗證限程式整合與指定 schema 保護；沒有重跑歷史全部 Excel／正式參照快照驗收，也不宣稱部署或正式匯入完成。
