# 網址可達性檢查

I31依使用者「網址可達性，所有的url都需要被檢驗」新增。`import --mode validate`與`--mode commit`都會檢查標準套件中每筆來源的所有網址欄位，不需新增參數。校區專用比較子流程不是完整匯入，不執行網址檢查。

## 結果與範圍

| 標準表 | 欄位 | 正常資料目標 |
|---|---|---|
| 學校 | 學校網址 | SYS_B_UNIVERSITY |
| 行政單位 | 網址 | SYS_B_UNIT |
| 學系 | 學系網址 | SYS_B_DEPARTMENT |

目前標準契約只有上述三個網址欄位；測試將全部含「網址」的標題與清單對帳，新增欄位不得無聲漏查。涵蓋所有標準資料列，即使該列稍後因關聯、欄位或容量問題被拒絕，仍保留網址結果。原始檔中無法轉成標準列的表示錯誤仍列前處理拒絕，不宣稱已連線檢查其無法表示的儲存格。Email及敘述文字不當作網址欄位。

每個欄位都在`import-result.xlsx`的`UrlChecks`有一列：來源列識別碼、來源座標、欄名、原始網址、檢查網址、結果、HTTP狀態碼、最終網址、錯誤類型及UTC時間。`import-result.json`同步保存UrlInspection與Completed／NotRun標記。沒有執行檢查的測試用純候選產物明示NotRun；完整CLI沒有略過網址的選項。

## 明示判斷

- 只連線HTTP／HTTPS，不接受FTP、file等協定或內嵌帳密。學校沒有協定前綴時，沿用原校網址的http前綴規則後檢查；其他欄位缺有效協定列InvalidUrl，不自行改寫來源。
- 空白、`無`、`-`與整格NULL明示NotProvided，不發送請求、不算Accessible，也不額外新增URL可達性品質錯誤；其他原有必填／格式問題仍照常回報。
- GET以ResponseHeadersRead取得回應，不讀取整份網頁內容。2xx為Accessible；401、403、404、429、5xx等保留實際HTTP碼並列HttpError，不把存取限制解釋為網站不存在。
- 明確跟隨301／302／303／307／308，最多5次；每個網址包含所有重新導向共用10秒上限，超時列Timeout。未提供或不合法的重新導向列InvalidRedirect，超次數列RedirectLimit。
- DNS、TLS或其他連線失敗列ConnectionError，保留HttpRequestError分類。正常驗證憑證，不關閉驗證，不使用應用程式資料庫帳密；不保存Cookie。
- 建立連線時驗證DNS回傳的全部IP；本機、私有、鏈路本地、共用、保留與特殊用途位址均阻擋，IPv4映射IPv6亦同。任何不允許的位址使該目的地回報DestinationBlocked；不將它誤列為HTTP失敗或已確認不可達。
- 直接連到驗證過的IP，不再交由其他元件重新解析主機名稱。每個新連線及重新導向的新目的地均套用同一政策；TLS主機名稱與憑證驗證保留。正式HTTP傳輸不使用環境代理，避免代理端重新解析繞過目的IP限制。
- 非公開目的地政策採保守範圍，包含IPv4特殊用途、IPv6非全球單播及轉換／文件網段；允許公開位址不代表網站內容可信。
- 片段識別符不影響HTTP請求，去除片段後按正規URL精確共用本批結果；路徑大小寫與query仍區分。最多8個同時請求，不做無限制重試；每個來源欄位仍各有結果，與教師資料去重無關。

可達性是該時間點的HTTP觀察，不能證明網頁內容正確、沒有登入頁或軟性404。NotProvided與InvalidUrl不能被計入已成功連線。

## 架構與匯入處置

`HttpWebsiteAddress`為不可變參考型別；`UrlMustBeReachable.Apply`（UL-R23）是純規則；`IUrlAccessibilityProbe`隔離網路；`HttpUrlAccessibilityProbe`實作HTTP；`InspectImportUrls`批次取得觀察，`PrepareImportService`於寫入交易開始前完成全部檢查，不新增逐列DB存取。

可達性失敗保留為品質問題，進入Issues與ULIST_IMPORT_ISSUE。存在正常目標列者另寫入SBR_IMPORT_ERROR（ERROR_WEBSITE），學校錯誤DATA_KEY空、行政／學系對應實際目標鍵。來源被拒絕或重用父資料而沒有自身目標者仍保留來源問題，不虛造資料鍵或孤兒錯誤。

網路結果、Excel、JSON與原有七檔封存共同保存；同批重送或補發報告先讀收據，不再次連線，不因網站現在變好就改寫既有報告。要重新取得網站現況，執行新的validate至新目錄；修改後提交沿用既有修訂批規則。

## 驗證與限制

### validate結果在首次commit的有限期重用

首次commit可明示validate結果目錄，預設有效期60分鐘，允許1～1440分鐘；validate本身總是取得新觀察。重用須同時符合完整套件與manifest識別、年度／學期／來源批次、規則版本、網址處理與投影版本、結果完整性及全部來源網址欄位覆蓋。每筆檢查時間不得在未來，也不得超過有效期；相同網址各來源的觀察必須一致。

符合時保留成功與失敗觀察及其原始時間。缺檔、損壞、舊格式、過期或不符時改為新檢查，並記錄重用決策與原因。只能重用本機受信任的validate結果；完整性hash用於偵測內容異動，不提供簽章認證。

重用不包含資料庫字典、公函基準或候選資料，這些仍在首次commit重新取得與驗證。所有規則仍依觀察結果執行，來源處置、交易與ACTIVE=N不變。已提交同批重送維持先查收據，無須保留validate目錄，也不重新連線。

新增R20～R22：全部欄位覆蓋、重複網址共用、拒絕來源仍保留、協定／sentinel、併發與取消、實際本機HTTP狀態／重新導向／逾時／連線失敗、只讀標頭、容器存庫、Excel及真正CLI重送。

一般測試382項、全新容器測試81項通過，Release build／publish零警告零錯誤。HTTP測試只用本機受控端點；CLI合成網址經本機測試代理終止，沒有轉送至外部網站。正式DB未存取。完整驗收工具新增來源→UrlChecks→Issues對帳；舊碼品質比對將UL-R23另驗target數量，保留原品質逐值比較，不拿變動的外部網站狀態當舊碼答案。

本批未對149校真實網站作全量連線，也未重跑13份原始來源的完整四命令驗收；不得宣稱所有真實網站目前可達。詳[I31證據](evidence/implementation-url-accessibility-i31.json)。

PR #332補上預設本機阻擋、IPv4別名／映射、DNS私有及混合結果、DNS重綁定與重新導向的測試。隔離CLI測試須明示`ULIST_CONTAINER_HTTP_TEST_PROXY`，僅允許loopback SQL Server的`UlistSchemaAcceptance`資料庫及loopback HTTP代理，且只能請求`.test`合成網址。一般`HTTP_PROXY`等環境變數不會啟用這個例外；正式來源無法透過Excel開啟例外。
