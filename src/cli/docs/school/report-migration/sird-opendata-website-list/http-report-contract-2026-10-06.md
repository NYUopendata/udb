# 校14 網址檢查與結果報表契約

權威：`school-sird-opendata-website-list.contract.yaml` 0.3.0（HTTP／報表語意沿用原核准0.2.0；輸入改為共用Python固定10欄與原報告projection）。取代 0.1.0 的 HTTP/report deferred 範圍；既有 SQL 語意及正式 schema 未核對限制不變。

正常 CLI 匯入預設對全部網址檢查並產生雙工作表。`--report-output` 指定新檔；省略時採正規化檔同目錄 `<stem>.url-report.xlsx`。`--skip-url-checks` 是明示離線模式，仍產生全網址 `NotEvaluated` 明細，不聲稱網址可達。JSON preview 不寫資料庫，但預設仍有 HTTP 與新報表檔副作用。

ApplyBusinessRules 注入 checker；ProjectResult 改 Effect 注入 exporter。Ruled → Shaped → WritePlan → CommitResult 保留 ReportContext（原始 Source 與全部 checks）。Outcome 追加獨立 ReportResult。既有 SQL plan row 十二欄及實體十三欄不變。新專屬 options 不修改共享 ImportRequest。

HTTP GET 只等待 response headers；跟隨至多十次重新導向，整個請求 15 秒 timeout，上限十個並行；請求帶誠實 User-Agent `IPWeb-ReportImport-UrlChecker/1.0`。Timeout 與一般 ConnectionError 預設重試一次（RetryCount 上限 3），DNS／TLS／HTTP 回應不重試；原因記錄嘗試次數。（0.3.1，2026-11-09：1151103 匯入 124 筆失敗經重測僅 8 筆真正連不上；誤報主因為未帶 User-Agent 遭網站回 302/403/500、三秒逾時過短。）只接受 absolute HTTP/HTTPS，不修補網址。輸出依來源列/實體欄順序，原始 URL 與 trim 後 request URL 分開。typed 錯誤才能分類 DNS/TLS；無證據一般 ConnectionError。必填空白列問題，選填 PURCHASE2 空白列 OptionalBlank 不算問題。

問題資料保留全部原始欄位和值、每原始列只出現一次，再追加列號、問題數及摘要；網址檢查明細含所有成功/失敗/空白/略過記錄與原因、狀態碼、最終網址、UTC 時間、耗時。公式樣文字用 literal text cell。沒有問題仍保留兩個工作表及表頭。

ReadSource 預檢報表路徑：不得覆蓋原件、正規化檔、manifest、JSON 或任何既存檔，不接受 symlink 祖先。ProjectResult 再以 CreateNew 寫出；晚發生的報表錯誤保留已提交 Persistence，Success 仍表示匯入成功，ReportResult 明示失敗與不可重跑匯入。CLI exit 0，summary 同時顯示兩種狀態。

驗收採受控 localhost（含 redirect、403、404、timeout、connection）與 injected typed DNS/TLS；實際147校外網不執行。保留既有全列 SQL／JSON 比對、重複新增及 rollback 證據，新增 report full-cell 與 source SHA 不變驗證。正式資料庫零存取。
