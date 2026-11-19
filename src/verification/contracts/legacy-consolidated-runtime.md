# Legacy consolidated 隔離執行模式

`VerificationPersistence:Mode=LegacyConsolidatedSql` 選用沿用既有FORM／FORM_LOG的候選實作；不是正式切換授權。

由容器設定提供：

- `VerificationPersistence__Mode=LegacyConsolidatedSql`
- `VerificationPersistence__ConnectionString`：以secret注入，不寫入程式或版控。
- `VerificationPersistence__ExpectedMachine`：核定隔離SQL容器的MachineName。
- `VerificationPersistence__IdempotencyRetentionSeconds`：明確設定正數，沒有本模式自行猜定的預設保留期限。

現階段沿用LegacyConsolidatedSqlDatabase的嚴格guard：只接受127.0.0.1,14339、VerificationLegacyConsolidated、verification_migration及指定MachineName；拒絕整合登入、附掛檔案、failover與非核定目標。連線設定仍由環境注入，固定目標是隔離授權邊界，不能拿來連正式庫。錯誤模式、非正保留期限或不相容連線在options啟動驗證拒絕；schema升版由獨立工具執行，不在啟動時自動修改資料庫。

目前接線：表冊GET／Close、Create、PATCH顯示順序及建立目錄。公開建構子的建立取號使用既有SEQ_RPT；隔離測試的自有sequence僅由internal建構子注入，不是對外設定或客戶端欄位。

尚未遷移到此模式的階段、清單、學校檢核／進度、批次等repository回不可用，不會誤用IsolatedSql原型schema。核章檔及批次worker既有options驗證仍要求相容IsolatedSql，不能同時啟用在此模式。此清單是暫時未完成範圍，不能當作功能驗收完成。

`Unconfigured`仍為預設。`IsolatedSql`原型行為保留供比對，沒有藉本模式混接原型資料。正式IdentityServer、權限來源及外部服務設定另依原有容器設定，不因選擇持久化模式改為測試登入。

PATCH沿用FORM與FORM_LOG，需先執行legacy-form-update-audit-upgrade.py；只擴充稽核約束，沒有新增表欄。設定更新LOG保留TRX_MODE=Update、CLOSE_REASON=NULL與前後版本；Close仍有關閉原因。更新與Close/Create採相同期程鎖順序，真正變更才遞增serial與寫稽核；不變更的請求仍須通過ETag與不可變關聯檢查。
