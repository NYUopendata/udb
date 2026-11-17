# WI-01 核章總表輸出對照

status: candidate / static-source-evidence；round: WI-01-0013。
來源版本：`c4e35d3ab3cfaecae12217ae552205ccfbdfc170`；來源檔及行錨點的 SHA-256 保存於 [state.json](../state.json) 本輪 `source_evidence`。本輪只讀既有程式，未連 DB、未啟動舊站、未產生或取得正式核章文件。

本文件補足 READY-03 可由 repository 證明的部分，交接 WI-10／19／20 的總表內容。依使用者指示以 legacy UI 作參考；保留能力與已確認規則優先，不能將以下舊字句升格為業務要求。Q06 的正式版面與樣本審查仍未完成。

## 實際輸出鏈

1. 清單頁的「檢核表預覽」呼叫 Preview；「完整下載」另呼叫 Download，要求 ZIP。兩者是不同能力。見[清單頁](../../../../slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatForm/_QaOpenDataStatFormList.cshtml)。
2. Preview 從目前 user key 取得清單後限 First；學校角色先查全校完成狀態，失敗回訊息。校名取首張表第一筆回報，年度及期限使用 Controller 常數。Parameter 未用來選期別。見 [Controller](../../../../slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatFormController.cs)，32–33、178–190 行。
3. [Service](../../../../IP_Web.Service.ReportVerification/QaOpenDataStatFormAuditService.cs) 的 ReadData 依 GROUP_SEQ／REPORT_SEQ 排序；GetProcessingAuditForm 再按 USER_KEY 篩選，回報另限該表冊且 TRX_USER_KEY 等於目前 user key，資料來源取 REPORT_DISPLAY_KEY 對應聯絡資料。
4. [AuditResultViewModel](../../../../IP_Web.Service.ReportVerification/ViewModel/AuditResultViewModel.cs) 只保存 Year／UniversityName／Deadline／ReportList；不在此建立總表版本或校期快照。
5. [Razor 預覽頁](../../../../slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatForm/_QaOpenDataStatFormPreview.cshtml) 產生 HTML。按列印後將 `#qaform` 內容複製到 iframe，載入樣式、以 75% zoom 顯示，500 ms 後呼叫瀏覽器 print，再移除 iframe。這不是伺服器產生 PDF／XLSX；Preview 此鏈沒有使用 `Template/Preview.xlsx` 或 `Temp/Preview1.xlsx`，不能以這兩個檔名當作核章輸出樣本。

## 可直接對照的內容

| 區域／欄位 | 舊來源與顯示規則 | 新系統對照判準 |
|---|---|---|
| 標題 | 校名、Year、「年度大專校院校務資訊公開－學校檢核表」；View 27 行 | 校名及期別必須來自已授權校期，不從某一筆操作者回報推導；M01／M13、AC17。 |
| 回傳期限 | Deadline 加上逾期視同放棄校對的固定文字；View 28 行 | 期限來自作業期程；到期未完成仍為未完成，不能把顯示文字當自動結案規則；M11／M12。 |
| 編號 | 從 1 依列舉順序遞增；View 46、68、81 行 | 可保留順序編號，不能充當表冊資源識別。 |
| 校務資訊公開表冊名稱 | REPORT_NAME；View 69 行 | 對照全校該期負責的完整集合；不是登入者個人清單；M13、AC17。 |
| 資料確認狀態 | AuditResult.Count > 0 為「已檢核」，否則「未檢核」；View 66 行 | 顯示目前有效檢核狀態；不能以歷史列存在或另一操作者不可見判斷；M01／M16。 |
| 問題說明 | 第一筆 AuditResult.Comment；View 73 行 | 保留有效回報的備註及可追溯歷史；有問題也可完成檢核，不能轉成「正確無誤」。 |
| 資料來源 | ReportContact 的 REPORT_SOURCE 去重後逐行顯示；View 75–78 行 | 可參考內容組成；來源與總表版本的對應依 WI-10 契約驗證，不從文字推定資料已正確。 |
| 核章欄 | 承辦人、單位主管、校長三欄；150px 空白簽章列，另有聯絡電話列；View 92–106 行 | 是 legacy 版面參考；不是新增三個系統審批角色或簽核流程。正式尺寸、分頁及簽章位置仍由 Q06 樣本審查。 |
| 浮水印及列印 | 圖片路徑、固定定位／透明度；列印 iframe 與樣式；View 14–21、116–158 行 | 是呈現依賴；本輪未驗證載入、實際分頁、印表機或瀏覽器結果。列印不等於核章上傳完成；M06。 |

## 不直接沿用的語意與失敗邊界

- **固定肯定聲明**：View 86 行無條件顯示全部表冊「數據相符，毋須修正」，不檢查備註；40 行又寫「若屬學校填報錯誤，則不予修正」。兩句都是舊顯示文字，不能覆蓋「有問題仍完成檢核、資料修正另由資料單位處理」的確認。後續總表應忠實呈現檢核結果與備註；本輪不自行核定替代聲明文字。
- **學校類型未賦值**：View 48–62 行用首列 UNIVERSITY_TYPE 決定資料庫名稱；本鏈 Service 的 ReadData 投影（44–63 行）未賦值此欄，GetProcessingAuditForm 也未補值。因此不能以 switch 的分支存在就聲稱舊輸出一定具有正確資料庫名稱。View 86 行的「年10月」亦是固定文字，不是可證明的來源批次。
- **第一筆不是目前有效版**：Service 讀取全部結果後以操作者篩選，沒有明示回報排序，也未在此條件限制 ACTIVE；View 只取第一筆備註。不能將它當作同校最新有效回報的選取規則。
- **空清單與空回報**：Controller／View 多處以 FirstOrDefault 後直接取成員，缺少空清單防護；備註 DisplayFor 的實際空值行為還受 MVC helper 影響。本輪只指出未保護的表達式，不把未執行的例外情境寫成實測失敗。
- **總表與資料包分開**：Download 273–350 行僅對應使用者、學校及 xlsx／zip，回傳 `Download/University/{學校名或AllReports}.{副檔名}` 的既有檔案。受版控的此目錄檔案數為 0，不能推定部署站也沒有檔案；本輪不讀取或建立學校實際資料包。資料包與核章總表的權限／期別／版本分別依 AC13／AC17 驗證。

## 後續驗收交接

沿用既有 AC，不新增必須由使用者裁定的業務範圍：AC17 對照全校十表及跨帳號可見範圍；AC22 對照撤回後舊總表失效；AC06 對照列印後資料或回報版本變動；AC13 對照資料包與校期版本；M15 排除 Second 核章要求。WI-10 與 UI 驗收時，應另核對問題備註不被固定肯定聲明覆蓋，以及列印內容沒有遺漏表冊。

目前沒有受控舊站渲染、實際核章檔／資料包、瀏覽器列印或獨立複核紀錄。此文件只把「版面來源未知」縮小為「來源已定位，執行輸出與正式版面待審」；不能用它將 READY-03、WI-01 或任何 API／UI 案例標為 ACCEPTED。
