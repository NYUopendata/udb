# Legacy consolidated 隔離執行模式

`VerificationPersistence:Mode=LegacyConsolidatedSql` 選用沿用既有FORM／FORM_LOG的候選實作；不是正式切換授權。

由容器設定提供：

- `VerificationPersistence__Mode=LegacyConsolidatedSql`
- `VerificationPersistence__ConnectionString`：以secret注入，不寫入程式或版控。
- `VerificationPersistence__ExpectedMachine`：核定隔離SQL容器的MachineName。
- `VerificationPersistence__IdempotencyRetentionSeconds`：明確設定正數，沒有本模式自行猜定的預設保留期限。

現階段沿用LegacyConsolidatedSqlDatabase的嚴格guard：只接受127.0.0.1,14339、VerificationLegacyConsolidated、verification_migration及指定MachineName；拒絕整合登入、附掛檔案、failover與非核定目標。連線設定仍由環境注入，固定目標是隔離授權邊界，不能拿來連正式庫。錯誤模式、非正保留期限或不相容連線在options啟動驗證拒絕；schema升版由獨立工具執行，不在啟動時自動修改資料庫。

目前接線：表冊GET／Close、Create、PATCH顯示順序、建立目錄及學校檢核GET。公開建構子的建立取號使用既有SEQ_RPT；隔離測試的自有sequence僅由internal建構子注入，不是對外設定或客戶端欄位。

## 單一持久化路徑（2026-11-24 起）

使用者要求不要雙入口。`VerificationPersistence:Mode` 只接受 `Unconfigured`（預設）與 `LegacyConsolidatedSql`；原型 `IsolatedSql` 入口已自API移除，設定此值會在啟動驗證拒絕。尚未遷移到舊表路徑的期程、清單、學校檢核寫入、進度、核章、解鎖、催辦、批次等能力，在API上一律回不可用（fail closed），不會寫入任何資料。此清單是暫時未完成範圍，不能當作功能驗收完成。

原型 `verification` schema 的 Infrastructure 程式與其直接SQL測試暫時保留，僅作搬移時的行為參考，沒有任何API入口；每個能力搬到舊表路徑時，在同一輪刪除對應原型程式、表與測試。其他契約文件中描述 IsolatedSql 的段落屬原型歷史紀錄，以本節為準。正式IdentityServer、權限來源及外部服務設定另依原有容器設定，不因選擇持久化模式改為測試登入。

PATCH沿用FORM與FORM_LOG，需先執行legacy-form-update-audit-upgrade.py；只擴充稽核約束，沒有新增表欄。設定更新LOG保留TRX_MODE=Update、CLOSE_REASON=NULL與前後版本；Close仍有關閉原因。更新與Close/Create採相同期程鎖順序，真正變更才遞增serial與寫稽核；不變更的請求仍須通過ETag與不可變關聯檢查。
