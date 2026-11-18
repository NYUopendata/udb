# 核章上傳：實際 HTTP 與程序中斷驗證

本文件補充 [Create HTTP 契約](signature-upload-http.md) 的隔離驗證證據，不新增業務裁定或正式環境放行。

## 入口與環境

- 執行產品 `Program`、授權 filter、Controller、Application、SQL repository 與私有檔案儲存。
- 測試工具啟動獨立 .NET 子程序，以 Kestrel 綁定 `127.0.0.1` 隨機連接埠；客戶端透過真實 TCP／HTTP/1.1 呼叫公開 POST 與進度 GET。
- SQL 使用既有守門機制限定的本機遷移容器；每個案例有獨立合成期別與私有暫存目錄。連線資訊由環境傳入，不放在 argv、事件或提交檔案。
- JWT 以測試 RSA 金鑰簽發；IdentitySession 與角色／學校指派仍是替身，不代表正式 IdentityServer 接合。
- 故障控制只存在於測試工具：存檔裝飾器在第一個實體檔已儲存後等待；MVC result filter 在產品成功提交、尚未輸出回應前等待。測試父程序收到事件後，另查 SQL／檔案事實，再強制終止子程序。

## 三個驗證情境

| 情境 | 中斷／輸入 | 必須觀察到的結果 |
|---|---|---|
| 第一檔已存好 | 兩檔整組上傳，第一個 GUID 檔案存在後強制結束程序 | 原清單已持久化、僅一個檔案、尚未鎖定、無有效核章、進度仍黃；新程序以同一 requestId／內容補齊原清單，原檔案 ID 不變，僅一筆有效提交與完成稽核，轉綠。再次重送不增加效果。 |
| 提交成功但未收到回應 | SQL 已提交、Controller 已取得成功結果，回應序列化前強制結束程序 | 中斷前資料庫已鎖定且只有一筆核章；新程序重送取得原 submission ID、原建立時間與原檔案 ID，其他業務事實不變，進度綠。 |
| 真實 HTTP 容量邊界 | 已知長度超過 6 MiB，及無 Content-Length 的 chunked body 超過 6 MiB；其後送五檔、解碼總量恰為 4,194,394 bytes | 超標得到結構化 413、未建立上傳清單或證據檔、業務事實不變；合規邊界取得成功回應，檔案可按可信大小／雜湊讀回，鎖定且轉綠。 |

兩個中斷案例都必須先觀察明確故障點，並確認原 POST 尚未完成；意外提早回應會直接使案例失敗，不以等待逾時掩蓋原 HTTP 錯誤。程序證據區分刻意中斷、正常退出及失敗清理時的強制終止。

## 提前拒絕的傳輸限制

已知 Content-Length 超標的案例使用 `Expect: 100-continue`，先取得伺服器拒絕結果。最初不採握手、直接持續送完整大 body 的 HttpClient 測試觀察到 `Broken pipe`，無法取得 response；此失敗與原碼均保留。不能據後續通過宣稱所有客戶端、代理或斷線情況都能收到結構化 413。

chunked 案例不採上述握手，確實傳輸無 Content-Length 的 body 並檢驗 413。正式產品的 6 MiB 上限及 legacy 解碼容量規則沒有因測試變更而放寬。

## 證據與未涵蓋範圍

- [本輪機讀證據](../../../external/as-is-candidates/verification/implementation-evidence/WI-11-0010.json) 保存命令、逐案結果、子程序紀錄、資料庫清理與原碼雜湊。
- [測試問題原碼](../../../external/as-is-candidates/verification/implementation-evidence/test-problem-sources/development/WI-11-0010/README.md) 保存靜態發現的選項名稱錯誤、編譯錯誤及傳輸預期問題；都不是產品業務邏輯的有效 RED。
- 本輪只新增驗證與測試工具，產品程式與 v11 schema 未變更；既有單程序故障、撤回競爭及重送測試仍須回歸。
- 程序中斷不等同主機斷電、SQL Server 當機、網路檔案系統耐久性或正式負載驗收。本輪不涵蓋單檔寫入途中、SQL 未提交時強制中斷或任意時點的所有排列。
- 歷史讀取角色／保留期限裁定、正式同等儲存、正式身分接合、獨立複核與業務驗收仍未完成；WI-11 維持 PARTIAL。沒有新增清除歷史、正式發布或自助解鎖。
