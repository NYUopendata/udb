# 核章歷史附件讀取 HTTP

WI-11-0022；依[歷史檔讀權與保留裁定](../../../external/as-is-candidates/verification/review/decisions-signature-replacement.md)接合內部歷史讀取埠。第一階段核章檔由目前授權的原校學校、作業小組及系統管理者讀取；資料提供者沒有此能力。未刪除歷史檔永久保留，直到另訂清理規則。

歷史探索與下載使用同一項 `ReadSignatureAttachment` 精確校期能力：

- `GET /v1/verificationPeriods/{period}/schoolVerifications/{school}/signatureSubmissions`：接受 `pageSize` 與不透明 `pageToken`，依不可變提交版本由舊到新列出。預設／上限使用容器提供的 `VerificationLists` 設定，單頁至多 200 筆。token 綁定操作者、精確學校與頁大小，含固定上界與期限；新提交不混入已開始的分頁。每頁讀取後重新驗權。
- `GET /v1/verificationPeriods/{period}/schoolVerifications/{school}/signatureSubmissions/{submission}`：取得單筆歷史 metadata、附件識別、刪除摘要與當下的目前證據指標狀態；讀取後重新驗權。`isCurrentPointer` 只表示當下資料庫指標，不保證所有檔案仍可讀或學校進度完成。
- `GET /v1/verificationPeriods/{period}/schoolVerifications/{school}/signatureSubmissions/{submission}/attachments/{attachment}`：取得未刪的實際內容，不接受 query。提交與附件識別使用伺服器產生的 32 字元 UUID；錯誤形式回 400。

先由 IdentityServer 驗證與上述能力授權，再讀資料庫與檔案；學校角色另須唯一學校歸屬與路徑相同。沒有授權時不讀取歷史資料。

內部讀取埠核對提交、核章證據、不可變 manifest 與刪除紀錄；以可信檔案識別、大小與 SHA-256 讀取實體內容，讀取後再核對刪除事實。成功回 200 `application/octet-stream`，以服務端附件識別產生安全下載檔名；使用者宣告的檔名與 MIME 不直接決定 HTTP 內容型別或磁碟路徑。所有回應 `no-store`，不在 JSON 中回傳 bytes。已刪除內容與不存在資源皆回 404，缺檔回 503，完整性不符回 500；未配置儲存回 503。正式同等儲存與 IdentityServer 實際授權來源仍需接合。

公開歷史清單、單筆 metadata 與內容下載均已接上隔離 API。token 是分頁位置，不授權讀取；過期、異操作者或異學校不可沿用。單頁內各筆 `isCurrentPointer` 於各自讀取時觀察，不能當成全頁同一時間的進度快照。正式 IdentityServer 權限來源、正式儲存、跨程序競爭與業務驗收仍缺；隔離 SQL、私有本機檔案及 TestServer 的代表情境只證明所列行為。
