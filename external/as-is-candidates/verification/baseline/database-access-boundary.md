# 現行資料庫存取邊界

使用者裁定：「目前資料庫禁止寫入，只能唯讀查詢」。適用於本資訊公開表冊檢核遷移，持續有效；機讀授權紀錄見 [state.json](../state.json) 的 `authorization.current_database_access`。

- 現行資料庫僅允許唯讀查詢，包括 schema／索引／約束／View／trigger／procedure／job 的 metadata，以及資料筆數、狀態分布、重複鍵、孤兒與關聯完整性的查詢。查詢定義不代表執行該 procedure 或 job。
- 禁止 INSERT、UPDATE、DELETE、MERGE、資料修正、DDL、索引／權限變更，以及執行會寫入或副作用不明的 procedure／job。
- 不得以「最後 rollback」為由在現行資料庫執行寫入測試；不得透過 legacy Controller／Service、API、匯入或遷移工具間接寫入。
- 新增、更新、刪除、故障注入與回退驗證，僅能使用已確認與現行環境隔離、另行授權的 SQL Server container 測試庫。既有容器模擬授權不授權修改現行資料庫。
- 現行資料庫的唯讀查詢已獲允許；具體環境／資料庫識別與連線設定尚待確認，不從名稱相似或舊設定自行選定。尚未執行任何本次 DB 查詢。

本裁定更新了先前阻擋紀錄中「唯讀授權待確認」的部分；[歷史阻擋紀錄](blocked-audit.json)保留原樣。現行來源識別、當期表冊／部署清冊與獨立複核仍未齊，不把存取授權當作已完成現行 DB 比對或 WI-01 驗收。

恢復時先核對本邊界及目標識別，再執行唯讀擷取；已分析的 31 個物件作為比對起點，不重新開始分析。
