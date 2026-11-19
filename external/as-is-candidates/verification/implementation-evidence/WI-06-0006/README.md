# WI-06-0006：舊 RESULT 與有效回報的隔離結構

## 原始證據與設計邊界

- legacy 的 `QaOpenDataStatFormController.Commit` 逐筆寫 `QA_OPENDATA_STAT_AUDIT_RESULT`，`ERROR_ID=已檢核`、學校鍵與舊 FORM 應用鍵；`QaOpenDataStatAuditResultController` 另有新增／修改／刪除入口。這是舊行為，不能用 RESULT 列數直接推導新版完成數。
- [2026-11-17 唯讀 snapshot](../../read-only/snapshot.json) 的 RESULT 表有約 69,230 列，`UNIVERSITY_KEY` 可空；2,208 列該鍵為 NULL，另有 10 筆有效結果找不到對應 FORM。這些來源異常維持未映射，不能由操作者或目前表冊反推學校或期別。舊 `COMMENT` 是 `nvarchar(200)`；已確認的新回報契約保存完整備註，不可靜默截短。
- 本輪只在可寫容器 `VerificationLegacyEnhanced` 套用[第三版 DDL](../../local-db/legacy-enhanced-003.sql)及[第四版歸屬約束](../../local-db/legacy-enhanced-004.sql)。原 RESULT 欄位、PK、來源 UK 未改；加一個支援精確指標的索引。`SchoolBinding` 連結新校期名稱與舊學校列，`CheckCurrent` 是唯一目前有效指標，`ResponseHistory` 保存不可變事件、資料版本、完整備註及操作者。舊 RESULT 保留每次回報列，完成與撤回不刪除舊結果歷史。

## 同交易順序提案

1. 已綁定 period／FORM／school 且來源版本、授權、期程、etag 均通過時，在同一交易中產生一筆舊 RESULT，寫入 `已檢核`、原 FORM 鍵與非空學校鍵。舊 key 須由可信序號來源安全配置；本輪合成 key **不是**正式配置實作。
2. 增加 `ResponseHistory(RESPONDED)`，保留完整備註及新資料版本；第四版 trigger 即時拒絕缺學校、跨校、跨 FORM、非已檢核或非有效舊列。`CheckCurrent` 指向該歷史與舊結果；FK 限定它與同校同表冊及 `ACTIVE=Y` 的確切舊列一致。
3. 撤回時先追加 `ResponseHistory(WITHDRAWN)`，再清除目前指標、改 PENDING，最後把原 RESULT 設為 `ACTIVE=N`；舊列與完整回報仍可追溯。核章要求版本與稽核帳本必須加入**同一實際 API 交易**，本輪尚未做到。

舊欄位容不下長備註時，合成情境讓 `COMMENT=NULL`，完整原文存新歷史表，沒有截短；這會影響仍讀舊欄位的舊站畫面，須在單一寫入權威與切換對帳中解決，不能宣稱舊畫面等價。

## 隔離實測（2026-11-19）

| 驗證 | 結果與範圍 |
| --- | --- |
| `legacy-enhanced.py extend`／`verify-extension`／重複 `extend` | v3、v4 各自以交易升版，四版帳本與腳本 hash 對上；最新 schema hash `07a13ae6…72447`，重跑 `ALREADY_APPLIED` |
| [`legacy-result-scenarios.py`](../../local-db/legacy-result-scenarios.py) | PASS：新 check 連舊 RESULT／完整長備註；撤回後 PENDING、舊列 `ACTIVE=N`、兩筆事件留存；跨校及缺學校鍵在寫歷史時拒絕；所有合成列 rollback |
| `legacy-enhanced.py verify-bindings` | PASS：前輪 period／FORM 映射在 v4 後仍可使用 |
| 正式 API Repository／現行資料、核章版本及實際稽核 | NOT_RUN；本輪 SQL 情境不能替代 |

第三版最初在同一 SQL batch 內新增欄位並立即引用，SQL Server 編譯時回報缺欄位；分開 batch 後，既有不可改指 trigger 擋住回填。已改為在同一升版交易中短暫停用該 trigger、從確切舊 FORM 列回填並重新啟用，失敗 rollback；最後 v3／v4 及前輪映射均通過。這兩次失敗未變更版本帳本或留下部分 DDL。

## 尚缺條件

目前只有結構及 rollback 合成情境，**沒有**實際 API 寫入、持久化成功後重啟、併發／冪等、來源異動、核章失效、批次部分成功、帶現行資料升版或獨立複核。舊 RESULT `ACTIVE` 與新指標需由同一寫入交易維持；若舊站同時改寫，資料權威與對帳仍未確定。SIGNATURE、NOTIFY、FILE 增強及正式部署位置未處理。現行資料庫保持唯讀，WI-06 維持 PARTIAL。
