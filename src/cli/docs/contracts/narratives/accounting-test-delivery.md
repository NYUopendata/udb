# Accounting test delivery

Version: 1.0.0. Status: implemented.

長期 SQL 回歸測試只接受明示 local master 連線。每個案例使用自己建立的唯一資料庫，依 documented HEIP ERD 建 schema，自己建立需要的既有資料与 SYS_SEQ；不得依賴先前任務已重播的 Excel、指定埠或指定驗收庫。只有成功建立並確認擁有的資料庫可以清除。SQL 沒有 opt-in 時明示 skip；連線、schema 或清理失敗不能轉為 skip。

四個報表的第二列 materialization 失敗與最後一筆 key 碰撞保留原語意；碰撞前仍須真實配置序號，錯誤須為 SQL PK collision，失敗後全欄資料與序號完全不變。財務日期以自有既有列逐字驗證，再以新連線證明交易回滾。混合寫入成功須真正 commit，再以新連線比對所有主表／LOG 欄位與 sequence；第二次更新失敗須證明第一次更新已發生且最終全部回滾。

可重用來源 oracle 位於驗收工具模組，僅依賴 workbook reader 與數值／文字解析；接收明示 lookup，沒有 SQL、subprocess、環境設定或任務路徑依賴。回歸測試和任務 replay 都引用該模組，不能由長期測試反向 import 任務腳本。來源解讀、順序、空值、展列和數值規則不因搬移而改變。

本契約治理測試交付，不新增 importer、SQL predicate 或來源政策。完整會計來源驗收另以每個已遷移表冊的現行 contract 及真實來源 evidence 判定，不能以 fixture 測試替代。
