# 校14 HTTP檢查與完整資料報表驗收

## 範圍

以契約0.2.0補齊網址檢查及結果Excel。既有114第三次高教74校222網址、技專73校219網址的資料映射與SQL新增語意不變。正式schema／identity／reference仍未驗，本次未連線正式資料庫、未push；校3維持舊程式及CLI_PENDING。

## 行為

正常CLI預設HTTP GET（整請求3秒、最多10並行、至多10跳轉）及新Excel。Rules保留raw URL、typed失敗原因、HTTP status、final URL、UTC與耗時。必填空白列問題，選填空白不列問題；403表示本次請求遭拒，不判定網站不存在。網路失敗仍匯入。

ProjectResult為Effect，在Commit後寫出「問題資料」與「網址檢查明細」。每問題來源列僅一次、全部原欄原值；明細涵蓋每URL的14欄。文字型儲存格避免把公式樣字串變成公式。輸出CreateNew，預檢原件／正規化／manifest／JSON／既存／symlink衝突；晚發生匯出失敗保留已提交結果、exit0及獨立ReportResult失敗，不提示重跑匯入。

## 證據關卡

- Gate A：contract0.2.0、39types／7bindings、ProjectResult Effect先核鎖；proposal繁體校正另留hash，不改歷史B snapshot。
- Gate B：同快照build0／discovery0；39 executed、39行為斷言RED、無skip/abort，root核可後fill。
- Gate C：.NET2960 passed／1既有skip（5獨立TRX），Python496主項+28subtests=524；最終訊息修正後39新測試再次全部通過。真Roslyn39types／7bindings／420calls／0 errors。
- Gate D：新127.0.0.1:14383、IPWEB_SCHOOL14_HTTP_20261006、udb-acceptance-school14-http-20261006。Root先核render SHA，僅00/01/02/03/90一次；未執行04/reset。13欄nonidentity overlay與147合成學校參照明示，unused114/1不代表業務學期。
- Gate E SQL：2JSON、6成功SQL、2late CHECK完整rollback後重試。所有12欄JSON／13欄SQL逐值比對，雙輪保留舊資料；8成功CLI各產生真Excel。final1324列含sentinel／SEQ1324；schema、PK、refs、sourceSHA均保持。
- Gate E HTTP：真localhost→CLI→JSON→Excel，8URL包含200/403/404/redirect/timeout/invalid/optionalblank；兩個原始問題列各兩個問題；另一真CLI於HTTP期間建立既存報告造成晚競態，JSON已提交、匯入success／exit0、Report失敗且KEEP不覆蓋。前後SQL1324列與SEQ1324完全相同。

完整原始log、TRX、commands、source snapshots、HTTP request log、SQL snapshots與Excel見[封存](http-report-evidence/manifest.json)。獨立覆核見[Root紀錄](http-report-root-review.json)。

## 已知限制與驗證器修正

正式庫零存取；外部147校HTTP未跑，僅受控localhost結果能重現。DNS／TLS分類由typed handler測試，並非對外真DNS／TLS故障環境。

第一次HTTP probe把OpenXml明示空字串cell預期成openpyxl None，造成驗證器assert；runtime保留值正確。修正為空字串後在新目錄重跑通過，原attempt保留，未清庫或覆寫既有報告。舊資料fixture改為顯式skip，保留既有全部資料斷言；新增39個RED斷言在GREEN過程未修改。

部署、正式資料匯入、先前delivery及既有問題Excel不在本批範圍。
