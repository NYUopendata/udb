# 學生 CLI 與 master 整併

## 範圍

- 學生分支基準：`294fabc5dce0162a8dee8bdc1a8c8198dfdccb89`。
- master 基準：`5721e860781df84e69cd148a3e68ab864658c24d`，含 9 筆學生分支未納入的提交。
- 整併只涉及版本與程式相容性，不執行正式資料庫匯入、發布、修正或回填。

## 衝突與處置

| 項目 | 原因 | 整併結果 |
| --- | --- | --- |
| `Program.cs` | 雙方在同一命令派送位置新增不同領域命令 | 同時保留學生、生師比、會計與校務評鑑，共 38 個命令；增加完整註冊檢查 |
| 契約 `CHANGELOG.md` | 分支各自遞增文件版本，歷史編號重疊 | 保留雙方條目，標示 master 原分支版本，更新總索引為 1.104.0 |
| 校務評鑑 verifier | master 新增工具仍位於舊 `tools/` 根目錄，Git 不會判成文字衝突 | 搬到 `tools/acceptance/`，修正 repo root、測試及現行操作說明；歷史 receipts 不改寫 |
| `IUniversityQueryService` | master 新增精確 ID 查詢，原註解仍描述會計舊規則 | 保留兩個具不同契約的查詢入口，修正註解與共用契約範圍，增加邊界回歸檢查 |

## 查詢邊界

- 學生／會計／生師比：`GetUniversityKey` 使用啟用、非舊校、CURRENT 與多候選拒絕規則。
- 校務評鑑：保留主線核准的 `GetUniversityKeyByNormalizedId` 精確 ID、啟用、非舊校、單一候選規則，不在本次整併追加 CURRENT view 條件。
- 兩者均由同一 `UniversityQueryService` 提供。統一 service 不表示已核准把不同業務契約強制改為同一條 SQL。

## 驗證與限制

- CLI Debug build：成功，0 diagnostics。
- .NET solution：1,549 passed，0 failed，0 skipped，包含本機 SQL 查詢案例。
- CLI Python：219 passed；建庫 operation：14 passed。
- Git 文字衝突已解決；歷史 Excel 重播與非現行學校相容性仍未完成。
- 校務評鑑既有 production 證據保留其原始時間與權威，本次本地測試不構成重新執行或重新核准。
