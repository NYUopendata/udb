# 回報歷史 SQL 讀取

WI-08-0008，接合[歷史 Get／List 應用層](check-response-history.md)與 schema v8；沒有 schema 升版或正式資料庫存取。本輪尚未接合歷史 HTTP／DI。

## 查詢與一致性

`SqlCheckResponseReadRepository` 只透過 `IsolatedSqlDatabase` 開啟專用容器。canonical First 表冊 name、正數 limit、Get 精確正序號及 List 上限／exclusive after 組合在連線前驗證；錯誤查詢不藉 DB 例外判定輸入合法性。取消也先於開啟連線。

同一 Serializable 唯讀交易依現有回報／Close 順序讀 First 期程、First 設定、SchoolVerification、ReportCheck 的歷史序號，再讀該頁歷史及 SQL UTC 觀測時間。期程讀取用於維持鎖定順序，作業開放／截止不決定歷史可讀性。設定提供同一期 First 表冊歸屬；缺 First 設定保留未知供 Application 拒絕，不回成功空頁。

歷史查詢同時限制 period、school、check。Get 加精確 revision；List 加首批 upper revision、exclusive after 及數值正／逆序。SQL `TOP(@limit)` 直接限制回傳列數，不把整份歷史載入記憶體。查詢使用型別化參數；只有固定的比較運算及排序 SQL 片段由內部查詢模式選取。

回傳原始 comment、dataRevision、issuer／subject／舊帳號鍵及 RecordedAtUtc；資源 name 使用不受文化設定影響的 Int64 十進位序號。沒有目前 response 指標、目前適用集合或作者帳號 ACTIVE 的 JOIN／篩選，也不把查詢者寫成作者。資料變更、撤回、移除適用表冊、截止、管理 Close 或已核章後，歷史仍可由有權者查詢。

Application 在讀後重驗精確歷史能力，再確認同一期 First 歸屬、快照時效及預期連續序號。持久序號倒退、應存在的歷史缺漏或不合法時間不會被當成不存在或已讀完。連續序號前提只適用本候選持久模型；legacy 歷史匯入仍需 WI-17 對帳，不能用此 Reader 自動補猜舊序號。

## 失敗與恢復

已知實體 parent 缺少才回 null；已知 parent 無回報回空陣列及序號 0。Get 超出已知歷史序號由 Application 回 NotFound。資料存在但 First 歸屬未知仍回完整內部快照，由 Application 回 DataUnavailable。

SQL timeout、deadlock、lock-timeout 或連線級故障轉持久來源不可用，不內部重試。SqlClient 在取消時回 SQL 例外則保留取消語意；交易及連線都會釋放。目標 guard 不符及其他程式／完整性錯誤不包成 NotFound 或空頁。重試由呼叫者發起並重新驗權。

## 證據與界線

[本輪證據](../../../external/as-is-candidates/verification/implementation-evidence/WI-08-0008.json)包含：

- 真正回報／撤回交易產生兩個版本及不同操作者，歷史讀取保留原備註、時間及資料版本，且所有 scoped DB facts 讀前後一致。
- 正／逆序分頁、12 筆既有紀錄中途追加第 13 筆；續頁保留原上限，新 Get 可見新增版本。
- 同表不同校／期與同校其他表冊隔離；空集合、parent 缺少、未來序號、Second-only 設定、缺漏歷史與未來時間分別處理。
- 在真正 Respond 交易寫入後、audit 提交前暫停，歷史 Reader 等待；交易提交讀到完整新序號／歷史，交易取消回滾讀到原版本。測試觀察使用 READUNCOMMITTED，產品 Reader 使用 Serializable。
- 查詢被鎖住時撤權，包含不存在的 check，均不洩露結果。連續兩次 SQL 逾時及取消後，同一 Reader 可恢復且原資料不變。
- Int64 最大序號與超過目前輸入上限的舊 Unicode 備註保留；非法內部查詢在 guard 前拒絕，正確查詢遇錯誤 machine 仍失敗。

授權來源與操作者為合成資料；沒有存取現行帳號表，也不宣稱已驗證正式帳號停用流程。測試證明此歷史查詢不依賴原帳號有效性，讀取者仍須有效授權。真實 IdentityServer／授權 adapter、歷史 HTTP／DI／OpenAPI、legacy 歷史對帳、獨立複核與整體業務驗收尚未完成；WI-08 保持 PARTIAL。
