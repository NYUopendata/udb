# 校級進度 SQL 故障與恢復

WI-07-0016 補強 [校級 Get](school-progress-http.md) 的 SQL 讀取錯誤邊界。只改校級進度 Repository；沒有改寫其他查詢／命令的例外語意，也沒有加入自動重試。

## 分類及取消

同一 SQL 讀取交易中的 SqlException 若包含命令／連線逾時 -2、死結受害者 1205、鎖等待逾時 1222，或 severity >= 20 的重大 SQL 故障，轉為既有 PersistenceUnavailable，由 Application／HTTP 回 503、UNAVAILABLE、PERSISTENCE_UNAVAILABLE。這表示本次無法取得完整可信資料，不表示所有原因都會自行恢復或允許自動重試。

分類依據為 Microsoft 的 [逾時說明](https://learn.microsoft.com/en-us/troubleshoot/sql/database-engine/connect/timeout-expired-error)、[1205](https://learn.microsoft.com/en-us/sql/relational-databases/errors-events/mssqlserver-1205-database-engine-error?view=sql-server-ver17)、[1222](https://learn.microsoft.com/en-us/sql/relational-databases/errors-events/mssqlserver-1222-database-engine-error?view=sql-server-ver17)，以及目前套件 Microsoft.Data.SqlClient 5.2.2 XML 文件中 SqlError.Class 的 severity／連線中止說明；查閱日 2026-11-18。分類不是一般 catch-all，未知 SQL 或程式錯誤仍回既有安全 500。

當請求取消時，保留 OperationCanceledException。若 SqlClient 在取消過程回 SqlException，取消優先，不誤回依賴 503。交易與連線在離開 SQL 區段時處置，不能把部分讀取結果回給客戶端。HTTP 對已取消請求沿用既有不製造成功回應的規則。

SQL catch 僅包住 SQL 取得快照區段，外部核章確認在其外。未預期的 verifier 例外及目標機器識別不符仍為安全 500；不把守衛失敗當作一般逾時重試。外部來源正常的「無法確認」仍由 verifier 回 false，沿用 DataUnavailable。

## 隔離故障測試

測試只用專用 VerificationMigration 的隨機測試期別。另一條已通過目標守衛的 SQL 連線，於交易內用 XLOCK／HOLDLOCK 讀取該期 First 設定，形成確定的讀取阻塞；沒有更改該資料列。finally 必須回滾持鎖交易，再由 fixture 清理自己的資料。

測試連線指定 Command Timeout=1、Connect Timeout=3、Max Pool Size=1，與正常 fixture 連線池區隔。命令時間沿用 [SqlClient CommandTimeout](https://learn.microsoft.com/en-us/dotnet/api/microsoft.data.sqlclient.sqlconnectionstringbuilder.commandtimeout?view=sqlclient-dotnet-standard-5.2) 的配置機制；測試會查證命令實際 timeout 為 1 秒。這些數值僅供故障測試，不是產品設定或 X09 延遲門檻。

| 情境 | 獨立判準 |
|---|---|
| Reader 真實命令逾時 | 依賴不可用例外，不回缺校期或空進度；解鎖後同一 Reader 能讀到原計數 |
| 產品 HTTP 連續兩次逾時 | 每次 503、無計數、no-store、無 SQL／敏感內容；單連線池可供下一次請求使用 |
| 解除阻塞後恢復 | 同一客戶端與主機再次讀到原進度，核章確認只在成功取得完整快照後執行 |
| SQL 被阻塞時取消 | OperationCanceledException，沒有核章確認；解除後可再讀 |
| verifier 未預期例外 | 安全 500，不誤標 SQL 不可用 |
| SQL 目標機器守衛失敗 | 安全 500，不執行進度／核章讀取，不洩漏設定 |

上述合併為 5 項新 SQL 測試。2 項逾時案例先失敗：Reader 洩漏 SqlException，HTTP 回 500；其餘 3 項在 RED 已通過。修正後確認業務資料與 rowversion 不變、沒有新增稽核／冪等紀錄；fault fixture 完整清理。完整結果見 [本輪證據](../../../external/as-is-candidates/verification/implementation-evidence/WI-07-0016.json)。

## 尚未涵蓋

本輪實際觸發的是命令逾時及取消，沒有宣稱已觸發 1205／1222 或 severity >= 20；這些分類依文件實作，故障注入尚待驗證。沒有停止容器、封鎖網路、修改登入帳密、注入正式斷線或正式負載。連線池耗盡的 InvalidOperationException、未列入的 SQL 錯誤仍為安全 500，不能據本輪宣稱所有資料庫不可用情境皆已驗收。

正式 IdentityServer、來源、核章檔案、新鮮度及獨立複核仍未完成。下一步建立全校進度清單，以目前完整學校集合與讀權為基礎，不能從已回報資料推定全部學校。
