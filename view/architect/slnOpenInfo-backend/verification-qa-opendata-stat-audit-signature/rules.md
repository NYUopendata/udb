# Verification Qa Opendata Stat Audit Signature Rules

## 業務邏輯

- `BeforeAddorUpdate` 會先執行 `CheckFinishStatus()`；大學端若檢核尚未完成，會直接回結果而不是繼續表單。
- `FileUpload()` 逐檔檢查限制、建立目錄、`SaveAs` 檔案，再呼叫 `AddNewFile()` 更新主表與檔案表。
- `AddNewFile()` 會同時更新 `QaOpendataStatAuditSignatureViewModel` 與新增 `SysFileViewModel`。

## 禁止

- 不可跳過 `CheckFinishStatus` 直接替大學端上傳簽章檔。
- 不可把實體檔案保存和 `SYS_B_FILE` 記錄建立拆開處理；這裡要求兩者同步。

## 條件

- `IQaOpendataStatAuditSignatureService`、`IQaOpenDataCurrentStatusService`、`IUniversityMtlService`、`ISysFileService` 必須可注入。
- 伺服器需能寫入 `~/Uploads` 目錄。

*最後更新：2026-07-09*
