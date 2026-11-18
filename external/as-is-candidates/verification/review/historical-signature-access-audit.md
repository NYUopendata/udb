# WI-11 歷史核章附件讀取與保留盤點

日期：2026-11-19。此盤點只記錄可查證的現況及已確認規格；不把舊站作法視為新系統權限或保存政策。

| 主題 | 可查證的證據 | 遷移邊界 |
|---|---|---|
| 舊站核章檔 | `QaOpendataStatAuditSignatureController.FileUpload` 以期別、學校類別與校名組成主機路徑，逐檔 `SaveAs`，再由 `AddNewFile` 寫入 `SYS_B_FILE` 的 `DATA_KEY`、檔名、路徑與大小。 | 實體路徑不可作新 API 的資源名稱；歷史讀取需對應提交輪次、檔案識別與摘要。 |
| 舊站清單 | `QaOpenDataStatAuditSignatureEdit.cshtml` 嵌入 `SysFile.Index`；`_SysFileList.cshtml` 顯示檔名及刪除操作，沒有顯示下載操作。`SysFileController` 的直接程式碼有刪除流程，未提供核章專用下載動作。 | 這只證明本條後台路徑的實作；不能據此推定所有使用者不需要下載，也不能推定任何角色的歷史讀取權。 |
| 舊表結構 | `schema/inventory.md` 所列 `SYS_B_FILE` 以 `DATA_KEY` 關聯，含 `FILE_PATH`、`FILE_NAME`、`FILE_SIZE`；未列核章提交輪次、要求版本或內容摘要。 | 新系統不得僅以舊 `HAVE_FILE`／`DATA_KEY` 判定目前有效組或歷史檔案可讀。 |
| 已確認刪除 | `decisions-signature-replacement.md` 確認單檔刪除內容，只保留摘要與刪除紀錄；重傳保留舊提交為可追溯歷史。 | 被刪內容不得從歷史下載入口取回；未明確刪除的歷史內容另受保留政策約束。 |
| 新系統現況 | `SignatureSubmissionsController` 目前僅實作 POST；`03-api-contract.md` 列有 List、Get 與 DownloadSignatureSubmission 候選路徑。 | 尚無對外歷史附件讀取入口；下載角色與學校範圍、未刪內容保留期限仍需業務裁定，正式儲存邊界仍待實測。 |

本輪可獨立修正 POST 重播的 `state`：原請求回原提交識別與摘要，但須用當前校期證據指標判定 `CURRENT`／`SUPERSEDED`。這不授予任何新的歷史檔案讀取權。

後續 WI-11-0018 新增未註冊於 API 的內部讀取邊界：以提交紀錄、不可變上傳清單與核章證據交叉驗證摘要；檔案 bytes 需符合大小及 SHA-256；已有單檔刪除紀錄時，即使實體清理仍待執行也不可交付內容。讀取角色、跨校範圍、保留期限與正式儲存驗收仍不由此邊界推定。
