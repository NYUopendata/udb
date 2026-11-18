# WI-12-0003 測試問題原始碼

原檔：`src/verification/tests/IP.Verification.Sql.Tests/PreUploadCheckCommandTests.cs`

保存檔：`PreUploadCheckCommandTests.cs`，為本輪修改前 HEAD 的完整原始碼。SHA-256：`f0813202cd962e5278024f1219facdc7af29d88858b4e9158e10c70214764810`。

新測試首次執行時，測試情境建立 `UnlockGrant` 後，原測試 fixture 清理程序先刪學校與期程，觸發 `FK_UnlockGrant_School` 與 `FK_UnlockGrant_Stage`，使測試失敗。這是測試資料清理缺漏，與產品驗證結果分開判讀。本輪在刪除核章提交與校期之前先刪該測試期別的 grant；保留原始碼以供後續分析錯誤案例特徵。首次失敗的 TRX 位於 `/tmp/verification-wi12-0003-focused/sql.trx`，該路徑是本機驗證產物，不是正式驗收證據。
