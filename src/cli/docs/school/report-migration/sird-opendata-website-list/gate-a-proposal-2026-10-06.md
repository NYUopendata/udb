# 校14 Gate A 提案：學校課程、採購及校務資訊公開網址

狀態：待 root 核可；尚未契約鎖定、stub 或實作。CLI 擬為 `sird-opendata-website-list`，slice `SirdOpenDataWebsiteList`，沿既有七角色 / ApplyEffect 分段，不變更 shared runtime。

## 來源與 grain

- 唯讀第三次原件：高教 `114-高教校14.學校課程、採購及校務資訊公開網址.xlsx` 74 列 → 222 筆；技專同名別 73 列 → 219 筆。均工作表1、學年度114、無學期，union 147 校。
- 六欄為學年度、學校代碼、學校名稱、課程資訊公開網址、採購案件公告網址、學校資訊公開網址；URL 三欄以實體欄順序展開 COURSE、PURCHASE、IR。不是 period master grain，不推學期。
- 純文字 @ 資料882格、標題12格；NPOI 2.7.0 zh-TW 真 Formatter 與 openpyxl 全894格逐格相等，numeric/formula/merged均0。URL 全非空，最長161字元，低於NVARCHAR250。
- 完整原路徑/SHA、第一次/第二次和所有問題檔均記於 source-facts-2026-10-06.json。前兩次及既有「問題..xlsx」非本輪輸入；兩原件分開 whole-workbook transaction，不合併或去重。
- Normalizer 僅驗結構、bytecopy並留manifest；DataSource 用 original **basename** 判高教→HEDB、技專→TVEDB、統計處→STAT，独立if最後符合者優先；父目錄及normalized暫存名不參與。檔名專任/兼任只影響未用Regular，與資料無關。

## Legacy authority 與保留行為

`ImportExcel/OpenData/School/FrmSirdOpenDataWebSiteList.cs`、`ImportExcel/OpenDataInputModel/School/SirdOpenDataWebsiteList.cs`、`ImportExcel/Public.cs`、`ImportExcel/UlistInputModel/Validations/UrlValidation.cs`；schema `Docs/ERD/HEIP_114_PRODUCTION/tables/SIRD_OPENDATA_WEBSITE_LIST.md`。

- first physical sheet、Trim文字、第一個全空列停止。學校代碼 PadLeft4 後呼叫 Public lookup；SQL RIGHT('00'+CAST(UNIVERSITY_ID AS VARCHAR),4) 比對，無 ACTIVE/OLD/CURRENT 篩選；首列 key.Trim，查無回空字串。參數化等價查詢，不沿校13 current query 或 shared v3。
- 展開依 source 實體 cell 順序。六欄正式 profile 支援；可選唯一「採購案件公告網址2」加為七欄 profile，對應 PURCHASE2，保原所在位置；正式驗收只涵蓋已存在六欄。必要欄缺漏/重複或資料列缺實體cell明確拒絕，不猜 URL 類別。
- COURSE/PURCHASE/IR 空字串補「-」並出非阻擋 blank diagnostic；PURCHASE2 空值原樣保留。不得正規化 URL、補scheme、去重、測失敗刪除、trim URL內部字元。
- Year 保 legacy int DataColumn 嚴格轉換範圍（signed Int32；不新增positive year限制），所有 rows 結構通過後先完成整本逐列 lookup／URL整理，再依輸出順序作數值轉換；保持 legacy 先讀完整本才進 Execute 的 lookup-before-year 次序，完整計畫後才分配 keys/寫入。
- SQL13欄：RPT_SEQ、OPENDATA_WEBSITE_KEY、OPENDATA_WEBSITE_SERIAL_KEY、YEAR、DATA_SOURCE、UNIVERSITY_KEY、CATEGORY、WEB_ADDRESS、HAVE_DATA、ACTIVE、TRX_DATE、TRX_USER_KEY、TRX_USER_SERIAL_KEY。JSON12計畫欄不含TRX_DATE。固定serial1/Y/N/Robot/1，TRX_DATE **每個展開輸出row呼叫一次clock**，不是每workbook一次。

## 網路診斷／問題報表明示範圍決策

Legacy 對每個原URL（補'-'之前）排HTTP GET，timeout3秒、concurrency10、batch10，將失敗以學校代碼聚合，再在原件旁 FileMode.Create 寫「問題..xlsx」（projection未含PURCHASE2欄但errors可能含其URL），然後照常Execute。HTTP可達性不阻擋資料；檔案I/O異常仍可能阻止舊流程。

提請核可：本張 migration scope 為資料匯入，**外部HTTP可達性與旁路問題xlsx產製 deferred**，明確不宣稱已執行、不回報假成功、不改寫既有問題檔或原件目錄。CLI outcome 顯示穩定 nonblocking `URL_ACCESSIBILITY_NOT_EVALUATED` 診斷，讓未執行旁路可見；blank補值診斷仍保留。此為明示功能範圍差異，既有問題檔僅inventory，不以其歷史結果當當前網路事實。若日後補旁路，另立契約/RED且輸出需explicit path。

## SQL 技術差異／readiness

ERD13欄、4int+9nvarchar、全部NOT NULL、單RPT_SEQ PK，identity正式設定未查。核准後採新隔離庫 **nonidentity overlay**，以全域hexkey−1配置RPT_SEQ；明示不同於legacy DataTable每批AutoIncrement0起算，不宣稱正式identity等價。NVARCHAR metadata長度以bytes驗證，不套CP950。

同校13 key readiness：既有12位hex、合法1..2147483648、RptSeq=decode−1，NOW不得落後既有decoded keys；current負數/容量不足拒絕，long容量計算保留terminal key與int allocator原有溢位停止契約。正式table shape/PK/nonidentity與所有欄位先驗。SEQ配置與bulk同workbook transaction，失敗整批rollback，這是legacy allocator/bulk非同交易的明示修正。輸入固定完整profile使各row category數相同，等於legacy count*max分配量，不支持ragged造成多配key。

## 後續 gates

B 鎖contract/Expected後stub編譯、有效assertion RED：basename/父目錄、URL順序/optional2/空值、unfiltered首列trim/查無、strict year、逐rowclock、JSON12/SQL13、nvarchar bytes/PK/identity/key/NOW/capacity、lookup與結構失敗優先序、whole-workbook transaction、旁路明示未執行。新slice無historical remediation。

C focused/full suite與真Roslyn對locked Expected。D root先核rendermanifest；新loopback容器／新DB，147syntheticrefs明示，既有資料庫不reset。E 兩原件→normalized bytecopy→JSON12→SQL13逐欄、category/year計數、逐rowclock呼叫與SQL時間窗、雙輪不清庫、每profile late CHECK rollback/retry、schema/refs/sentinel前後不變，root獨立oracle。正式schema/reference與HTTP可達性仍未驗。
