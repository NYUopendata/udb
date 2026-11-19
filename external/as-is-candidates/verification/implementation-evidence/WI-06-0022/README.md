# 隔離API角色與歷史追加限制

新VerificationLegacyConsolidated原只有管理建置連線。現以既有verification_migration測試登入建立專屬資料庫使用者，加入VERIFICATION_API角色；不授db_owner。FORM及狀態主表可修改，FORM_LOG/RESULT_LOG/SIGNATURE_LOG只允許讀取和追加，明確拒絕更新/刪除。FILE_LOG可追加及更新CONTENT_STORAGE_KEY、CONTENT_DELETED_AT_UTC兩個清理欄，不能改摘要或刪歷史。角色沒有建表權限。參考資料只授讀；後續建立期程使用既有期別，不授共享期別表寫入。

套用前後核對固定庫版本與schema；權限在單一交易設定，以EXECUTE AS USER讀取有效權限確認預期矩陣，再提交。檢查結果見checks.json：FORM UPDATE=1、RESULT_LOG INSERT=1、RESULT_LOG UPDATE=0、SIGNATURE_LOG DELETE=0、清理時間UPDATE=1、摘要UPDATE=0、CREATE TABLE=0。這是有效權限查詢及讀取驗證，不是完整服務實際DML或.NET登入驗收。

不把此本地角色稱為正式最小權限驗收。尚須用.NET新連線守衛驗真正登入，逐個Repository交易查漏授/過授，並確認舊作業不以更高權限清除LOG。來源舊歷史本身不因此補齊。新C#守衛未建立，本輪先補其服務帳號前置；WI-06保持PARTIAL，現行庫未寫入。
