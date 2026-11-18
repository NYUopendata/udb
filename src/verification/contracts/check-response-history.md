# 不可變回報歷史查詢

WI-08-0007，依[API 資源與 Get／List 契約](../../../external/as-is-candidates/verification/review/03-api-contract.md)、[核章前回報交易](pre-upload-command-persistence.md)與[原生進度](native-submission-progress.md)。本輪完成 Application 用例與有界 Repository 契約；後續 WI-08-0008 已接合[隔離 SQL Reader](check-response-history-sql.md)，WI-08-0009 另已接合[產品 HTTP／DI](check-response-history-http.md)。

## 資源與責任

`verificationPeriods/{period}/schoolVerifications/{school}/reportChecks/{check}/responses/{response}` 代表一次成功回報；最後一段為正整數、無前導零、最大 Int64 的十進位序號。與既有 `currentResponse` 相同，不另產生可變的歷史 ID。Get 回指定版本，List 列指定表冊歷史。

保留 `name, comment, dataRevision, responseRevision, actor, createTime`。actor 是原始回報的 issuer／subject／舊帳號鍵，查詢者不替換它；原帳號停用不刪除或隱藏歷史。查詢者仍須目前有效授權。空備註、空白及換行原樣保留，不重套目前命令的 200 字限制而截斷舊內容。沒有目前完成狀態、目前資料版本或核章有效性的推導，歷史也不提供修改權。

撤回、資料改版、表冊移出目前適用集合或作業截止，不是刪除歷史的條件。歷史 Reader 不依賴目前適用成員或目前回報指標，也不查原作者的有效帳號。它仍須證明資料屬於指定 First 表冊及同一期設定；Second 不能混入學校歷史。

## 明確讀權

新增內部能力 `ReadCheckResponseHistory`，授權目標是精確的 ReportCheck name，供該表冊歷史 Get／List 使用。這是一項明確表冊能力，不是 name 前綴繼承；同一份有效指派必須同時符合角色、能力與範圍。給單一 response name、其他表冊或萬用字元都不匹配。

School 角色仍需唯一學校對照且與目標一致。資料提供者、作業小組與系統管理者也只有明確指派範圍可讀，角色本身不授權。`ReadReportCheck`、進度或 Respond 權限不自動包含問題內容與作者歷史；正式 adapter 必須明確供應這項能力。

查詢前先驗權，讀取後再次驗權，包括已知不存在。撤權或授權來源故障不洩露結果／存在性；token 不能代替權限。歷史作者無須等於讀取者，同校共享歷史不改寫實際回報人。

## 有界查詢與分頁

使用既有明確分頁與快照時效設定；pageSize=0 使用設定預設、負值拒絕、過大截至設定上限。List 只接受空 filter；不以目前完成或帳號狀態篩選歷史。排序白名單是 `responseRevision`／`responseRevision desc`，預設由新到舊，採數值排序。unsupported query 拒絕，不默默忽略。

Repository 每次最多回 pageSize 筆，不先載入所有歷史。查詢窗包含精確 parent、可選上限、exclusive after、排序與 limit；Get 則指定 exact revision、limit=1。單一交易擷取 parent、First 設定、持久序號、所需歷史頁及觀測時間。現有寫入每次成功 Respond 追加連續序號，Withdraw 不刪歷史、不回退序號，因此可按預期序號確認每頁完整性，不需多讀一筆或計算全部內容。

第一頁固定當時最大回報序號於 token；後續只讀至此上限。翻頁期間新 Respond 不會插入這次清單；重新從第一頁查詢可見新增紀錄。這只保證可信、連續且不可變歷史的版本邊界，不宣稱全系統或正式來源快照。若持久序號倒退、應存在的歷史缺漏／重複／越界，回資料不可判定，不把缺頁說成已結束。

token 沿用既有 AES-GCM codec，內含用途版本、actor 三元識別、parent、正規化排序、期限政策、首批上限、最後序號及固定到期時間。除 pageSize 外查詢語意不得變更，換 actor／parent／排序或到期皆拒絕。後續頁不延長原期限；每頁重驗目前權限。token 不包含問題備註或原作者內容。

## 資料與失敗判準

| 情況 | Application 結果 |
|---|---|
| 有權、已知實體 parent 不存在 | NotFound |
| 已知 parent，持久回報序號為 0 | List 成功空頁；Get 任一正序號為 NotFound |
| Get 序號超過已知最新序號 | NotFound |
| 應存在的歷史列缺漏，或頁面筆數／連續序號不符 | DataUnavailable |
| 同期 First 歸屬未知、跨期／校／表回傳、原作者／資料版本缺失、無效 Unicode、未來回報時間 | DataUnavailable |
| 快照過舊或來自未來 | DataUnavailable |
| 當前無權或查詢中撤權 | Denied，不回資料 |
| 授權／儲存來源已知不可用 | AccessUnavailable／PersistenceUnavailable |
| 取消 | 傳播取消，不轉成功空頁或不存在 |

時間表示保留時區；新鮮度看本次觀測時間，不以歷史 createTime 很舊就拒絕歷史。Repository 契約不含寫入，Application 不遞增版本、建立 receipt、修改 comment 或要求核章。

## 驗證與接續

[本輪證據](../../../external/as-is-candidates/verification/implementation-evidence/WI-08-0007.json)記錄有效 RED、一般回歸、SQL 回歸與限制。新用例驗證使用合成授權及歷史 repository、真實 token codec；SQL 回歸只證明既有功能未退步，不能當新歷史 SQL 入口驗證。

[WI-08-0008 SQL 接合](check-response-history-sql.md)另有真實回報／撤回歷史、分頁、交易競爭及恢復證據；上段測試替身說明保留為 WI-08-0007 的驗證界線。[WI-08-0009 HTTP／DI／OpenAPI](check-response-history-http.md)另記產品入口與真正 SQL 流程證據。正式 IdentityServer／授權 adapter、legacy 歷史對帳、獨立複核與完整業務驗收仍 NOT_RUN；WI-08 保持 PARTIAL。

設計查閱（2026-11-18）：[AIP-122 資源名稱](https://google.aip.dev/122)、[AIP-131 Get](https://google.aip.dev/131)、[AIP-132 List](https://google.aip.dev/132)、[AIP-158 分頁](https://google.aip.dev/158)。歷史能力、排序、版本上限與連續序號為本專案的設計，不是 Google 指定的業務規則；本輪不是全量 AIP 合規驗收。
