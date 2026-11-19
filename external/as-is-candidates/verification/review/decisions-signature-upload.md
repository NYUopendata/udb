# Q05 核章上傳限制確認

> 2026-11-19 更新：本文的檔數／容量／格式仍有效；「上傳立即鎖定、不得刪檔」已由[核章重傳與刪除裁定](decisions-signature-replacement.md)取代。

日期：2026-11-18；輪次：WI-11-0001。使用者對「允許的檔案格式、每檔大小上限、整組大小上限及檔數上限」回覆：

> 舊有程式有，去查看，跟舊有的一樣

以下依原始碼回填此項裁定，取代 Q05 的 4 MiB／PDF 限定候選提案。保持先前「依合理設計遷移」原則：沿用限制值，不複製總量漏算、部分落地即成功等缺陷。

## 已確認限制與來源

| 項目 | 遷移規則 | Legacy 證據 |
|---|---|---|
| 檔數 | 每次完整核章組最多 5 檔 | [Controller](../../../../slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpendataStatAuditSignatureController.cs) 第 87–88 行；[Edit 畫面](../../../../slnOpenInfo/Areas/Backend/Views/Verification/QaOpendataStatAuditSignature/QaOpenDataStatAuditSignatureEdit.cshtml) 第 86 行 |
| 每檔容量 | 不超過 4,194,394 bytes，包含等於上限 | Controller 第 32、89–90 行 |
| 整組容量 | 全部檔案的實際 bytes 合計不超過 4,194,394 bytes，包含等於上限 | Edit 第 86 行聲明總量；Controller 第 91–92 行使用同一常數但漏算本次檔案 |
| 格式 | 不新增副檔名或 MIME 格式白名單，不改成只收 PDF／影像 | Controller 的 FileUpload 第 63–124 行無格式檢查；Edit 第 69 行的檔案輸入沒有 accept；[ViewModel](../../../../IP_Web.Service.ReportVerification/ViewModel/QaOpendataStatAuditSignatureViewModel.cs) 的 FILE／Files 無格式屬性 |

舊畫面寫「4MB」，但常數是 **4,194,394**，比 4 MiB（4,194,304）多 90 bytes。本次保留程式的精確常數，不自行修成 4 MiB。容量指檔案內容本身；不含 multipart 邊界、JSON／base64 或其他傳輸開銷，HTTP 請求上限需另行計算。

上述為 repository 靜態程式事實，不代表正式站台實測。所查 `slnOpenInfo/Web.config` 未找到明列的 maxRequestLength／maxAllowedContentLength／fileExtensions／requestFiltering；不能由此推定 IIS 繼承設定或正式部署允許的實際請求大小。

## 修正缺陷與保留邊界

- 舊總量檢查只看已存檔案，未加當前檔案，因此可能越過上限；新服務先計算本次完整組的全部內容，超出即拒絕。
- 舊檔數只比較是否等於 5；新服務拒絕完整組超過 5 檔，不以逐檔成功累加到一半再失敗。
- 沒有檔案或有空檔不能構成核章證據，拒絕為不完整輸入。這是證據完整性修正；舊 Controller 沒有相應檢查，不能描述為 legacy 已實現。
- 不限定格式不表示內容可信。附件作不透明 bytes 保存；原檔名只作顯示，不作磁碟路徑、可執行資源或網頁內容。後續讀取須驗權並以附件交付，不因使用者提供的 MIME 就直接在站內執行／呈現。
- 一次提交完整組，全部保存及 metadata 一致才算完成。歷史組不累加進新組的 5 檔／容量限制；截止前可刪除目前組內單檔，缺任一必要檔即未完成。暫存清理與目前組刪除分別稽核。
- Legacy 同名拒絕、檔名處理仍是後續提交契約的來源依據；本輪大小驗證不取代檔名、身分、全校完成、快照版本及保存校驗。

## 本輪實作與尚缺條件

[SignatureUploadLimits](../../../../src/verification/src/IP.Verification.Application/SignatureUploadLimits.cs) 只驗證完整檔案組的內容長度與數量，不依賴前端宣告大小。呼叫端必須限制接收／解碼容量，並將同一份已驗內容交給後續保存；本輪沒有提供 HTTP 上傳入口或儲存實作，也沒有宣稱資料安全掃描完成。

Q05 的格式／容量／檔數子問題已解除，不再要求使用者重答。歷史保留與讀權於[後續裁定](decisions-signature-replacement.md)確認：未刪內容永久保存直到另訂規則，原校學校、作業小組、系統管理者可讀。K03 傳輸接合已有隔離實作，X05 正式同等儲存實測、容量與備援、公開歷史清單、獨立複核仍待後續輪次。WI-11 仍為 PARTIAL，AC03／AC09／AC23 及正式業務驗收均未通過。
