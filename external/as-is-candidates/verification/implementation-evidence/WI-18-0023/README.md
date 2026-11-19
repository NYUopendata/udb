# WI-18-0023：核章上傳服務的 CSR 職責整理

起始提交 `5ef0a7a6466bebf843466e310f53ae9a10a95864` 的完整原始碼保存在 [`SignatureUploadService.before.cs.txt`](SignatureUploadService.before.cs.txt)，SHA-256 `f37a895ac27af2cb58653b864b53e68ccdc4260289eeece8461d299b369a2a4e`；它與 `git show HEAD:src/verification/src/IP.Verification.Application/SignatureUploadService.cs` 的內容相同。快照不可覆寫。

新版 CSR 指出 `UploadAsync` 內兩個以 lambda 建立檔案副本／摘要的 CSR001，以及 private static `Matches` 的 CSR003。`Matches` 原先用 `All`、`Distinct`、`SequenceEqual` 處理可變的保留檔清單。現在以明確索引逐檔複製位元組與建立摘要；已保留上傳紀錄的驗證仍要求格式版本、範圍、操作者、UTC 時間、檔數、非空 ID、ID 唯一及檔案 metadata 按原順序相等。方法維持 private static，沒有藉改變可見度或停用規則迴避診斷。

使用 WI-18-0022 固定的新候選組件掃描 `IP.Verification.Application`，本檔 CSR001／CSR003 均為 0；其他應用程式檔仍有 CSR 診斷，掃描退出碼 1，**整體 analyzer gate 未通過**。對本機隔離 SQL `VerificationMigration` 執行核章上傳代表情境，覆蓋重送、第二檔故障與重試、最終稽核故障、預檢拒絕、撤回、同請求並行、取消恢復及呼叫後原始位元組異動，無失敗。一般 API 方案回歸亦無失敗。測試數量只記錄範圍，不能推論品質；此輪沒有新增排列組合測試。

[`verification-logs.tar.gz`](verification-logs.tar.gz) 保存 CSR 中間／最終掃描及兩個測試入口的原始輸出。SQL 限本機隔離容器；未寫入現行資料庫。未獲正式 IdentityServer／X09 驗收與獨立複核，未 push。
