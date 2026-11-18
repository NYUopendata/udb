# WI-11-0010 開發期測試工具問題原碼

- 原碼：`SignatureUploadHarness.before-options-fix.cs`
- SHA-256：`ded1bf09f8609da8e7229da28a1ace92c0cf5baeb8f693d776b7f223bd5b19ab`
- 來源：本輪未提交的新測試工具，父提交 `19a1a0dbd7cea786d64c0ceb4c34a206932a0e69`。
- 發現方式：執行前靜態對照既有 Options，不是假造測試失敗紀錄。
- 問題：批次執行 Mode 寫成不存在的 Disabled（應 Unconfigured）；進度期限欄位寫成 MaxSnapshotAgeSeconds（應 MaximumSnapshotAgeSeconds）。兩者會使啟動設定驗證失敗，無法進入預定恢復情境。
- 修正：改用既有設定契約；沒有修改產品選項或降低驗證。此檔留在編譯樹外供後續特徵分析。

## 編譯期集合型別錯誤

- 原碼：`PreUploadCheckCommandTests.SignatureUploadProcess.before-count-fix.cs`；SHA-256：`4fd163d6040411d234f602c7db7bc936c4a5cd2c84fab35671c2c8f935b63647`。
- `PreparedSignatureUpload.Files` 是 IReadOnlyList，測試卻用陣列的 Length；改用 Count。
- `dotnet build src/verification/Verification.Sql.slnx --nologo` 退出 1，CS1061，0 warning、1 error；本次尚未執行任何案例，不屬有效行為 RED。

## 真實 HTTP 提前拒絕與客戶端送件競爭

- 原碼：`PreUploadCheckCommandTests.SignatureUploadProcess.before-continue-fix.cs`；SHA-256：`0fdbd44e8ff095aea965003101eaafea84db7359699f1c865ab8a635f93dcd76`。
- 第一輪 focused：兩個中斷恢復案例通過；容量案例在 SendAsync 以 HttpRequestException / Broken pipe 失敗，尚未執行狀態碼斷言。來源 `/tmp/verification-wi11-0010-focused/sql.trx`，詳細紀錄見本輪 evidence JSON。
- 已知 Content-Length 超標可以在 body 未送完前被拒絕；HttpClient 尚在送件時連線關閉，不能假定它必然交回 HTTP response。調整已知長度案例採 Expect: 100-continue；chunked 案例仍不採此握手。此修正不代表非握手客戶端一定可取得結構化 413，該限制保留。沒有放寬產品 body 上限，沒有將例外當成 413 通過。
