# 程式碼優先與已確認的六項決定

2026-11-02使用者明確要求：「文件是參考，以程式碼為第一優先使用」。本頁取代P4以格式文件直接覆蓋程式規則的建議；原始格式檔保留作欄位及說明參考。

## 依據順序

1. 使用者本次明確指定的功能與調整。
2. 對應執行路徑的legacy程式碼與其SQL條件；區分匯入、錯誤輸出、查詢產製及比較，不將不同階段混成單一規則。
3. plan-work操作SQL作交叉驗證；不能把特定年度／來源的腳本擴張成全系統規則。
4. Excel／Word說明文件作參考。與程式不同時列差異，不自動新增必填、排除或驗證。

程式的格式解碼、SQL參數化、原子交易、錯誤可追溯性依本案要求改善；涉及接受／拒絕、納入／排除、比較結果的行為變更必須有使用者指定或保留為明示提案。標註bug不等於已授權更改業務結果。

## 遷移優先序：先邏輯與功能等價

使用者於QA審查後指定「先以等價邏輯與功能為主」。第一階段以相同來源資料、期間、字典及初始狀態，得到相同業務結果為目標；原先已明確指定的調整保留，逐項列為等價比對的例外，不恢復已取消的教師去重或人工QC流程。

- **要比相同的部分**：欄位轉換、父子關聯、各路選入／排除條件、候選與WRONG資料、業務錯誤內容及重複次數、專長差異組合、教師查詢投影、書冊內容與有業務意義的排序。
- **允許改變實作方式**：WinForms改CLI、兩來源轉成單列表頭、具名Apply、共用class primitive、獨立建置、參數化SQL與已確認的交易／重送保護。這些改造不構成任意改變業務判斷的理由。
- **既有明確例外**：first／second／third參數化、每筆教師來源列獨立、不建立跨期人員主檔、代理取本列姓名、35中文字當量、六碼郵遞區號、指定上一期公開baseline，以及已確認的錯誤處置／重匯範圍。測試須標明是哪一項使用者決定造成新舊差異，不能冒稱完全相同。
- **延後的改善**：推測性業務修正、新必填／新排除、NULL比較修正、統一三路字典行為、改變錯誤數量或書冊排序。先保留程式結果，將改善分開記錄；不能只因看起來像bug就順便更改。

每批先選一段完整功能，固定legacy輸入與expected，再抽出規則／primitive、實作新入口並比對。驗收同時檢查資料列及重複基數、欄位、關聯與錯誤；不只比筆數。生成鍵／時間用明示RowMap與欄位對照驗證，不能直接忽略關聯有效性。

能在隔離環境執行舊路徑時保留舊結果作比較；不能執行時，先用逐條程式查核及獨立手寫案例建立判準，清楚標示尚非舊程式執行證據。新舊不同時先定位到來源路徑；若非已確認例外，先修新實作，不改expected迎合結果。

legacy吞例外、部分寫入或不安全SQL不作必須複製的工程行為；改用已要求的結構化錯誤、參數化與交易。遇到舊程式失敗而沒有完整結果時，保留失敗證據並只限制該情境的等價結論，不能自行猜測成功結果。

QA缺口由對應工作項目補齊；不等待全部未來命令規格完善才開始已明確的功能，也不把技術查證轉成請使用者重新決定業務規則。

## 使用者已決定

| 項目 | 已確認行為 |
|---|---|
| 錯誤匯入 | 結構錯誤整批拒絕；身份／關聯錯誤拒絕該列；可保存的品質問題保留候選資料及錯誤結果。DB仍為單一交易 |
| 重匯 | 同內容同批重跑不重複寫；修正版建立新BatchId，明示替換範圍並保留舊批次及人工紀錄 |
| 版本 | section為first／second／third，對應legacy IMPORT_TYPE的FIRST／SECOND／THIRD；與BatchId分開 |
| 教師 | 每個來源列獨立，包含同名、同ID、同單位及完全相同內容的不同來源列；不去重、不建立跨期人員主檔 |
| 差異命令 | 只負責選取比較差異及匯入結果，不做人工複核、停用重啟、既有QC狀態生命週期管理 |
| 選資料 | 直接指定年度、來源與section，例如section=third；同section有修訂批時指定BatchId或明確已選定版本，不用最大序號／最新時間猜 |
| 代理 | 勾選代理表示本列教師姓名就是代理人姓名；不能因另一個代理人姓名欄空白就拒絕。該舊欄保留原值追溯，DB代理姓名投影取本列姓名 |
| 專長長度 | 上限35個中文字當量；英文每字0.5，中文及標點每字1，不四捨五入、不截字。70個英文字母=35；69英文字母加1個標點=35.5，超限 |
| 網址可達性 | I31核定所有網址必須檢驗：學校／行政／學系網址全部納入；含被拒來源，相同URL共用觀察，失敗列品質問題並封存結果，重送不重查。詳[網址檢查](url-accessibility.md) |
| 校本部 | I30使用者明確要求新版有效檢查。每校可匯入校區至少一筆「本部／校本部」（分類0）；缺少時每校一筆「無校本部」品質問題。允許多筆校本部，與公函發送地獨立；不沿用Where集合與null比較的失效判斷 |
| 郵遞區號 | 六位數字文字，保留前導零，不把舊5碼補0成6碼 |
| 原始資料清洗 | Python先去除文字資料前後Unicode空白、保留中間空白，再將整格文字NULL（忽略大小寫）改成`-`，保留原始值與替換紀錄。數值欄也輸出文字缺值標記，仍由CLI依數值規則判斷，不自動補0或放寬必填 |
| 公函發送地 | CLI的QueryService一次讀取最新年度＋SECOND校區清單，最新年度缺SECOND不退回前一年，記憶體比對；每校恰好一筆Y，其餘N。無Y或多Y列整校問題；元培TVEDB:5009的4筆校區已獲准跳過自動補值並保留原因，其他資料不跟著跳過；Python不處理此補值 |
| 資料庫界線 | 正式庫僅唯讀取得schema與基準資料；所有CREATE、寫入與資料庫功能驗收限定獨立Docker容器 |

上述NULL清洗是使用者新增的明確調整。空儲存格不自動填`-`，包含NULL的正常文字不作子字串替換，SQL NULL比較規則也不改。具體前處理契約見[轉換器說明](../../../tools/ulist-normalize/README.md)。

英文字母以A–Z／a–z識別；其他未特別指定的字元暫以每個Unicode scalar計1，原文保留，這是待測例固定的技術預設，不冒稱來自legacy的加權算法。數值與字元長度驗證分開，35當量不取代DB容量檢查。

## 教師查詢與差異流程：查核結果

- [FrmTeacherQuery.cs](../../../ImportExcel/Ulist/FrmTeacherQuery.cs) `ProcessSummary`／`Import`：目前固定114／Second，從系、院、行政教師三路組合後寫入`SYS_RPT_TEACHER_QUERY`；不做前期比較。內部enum只有First／Second，新CLI依使用者要求補third。
- [FrmRptUlistTeacherExpertiseDifferent.cs](../../../ImportExcel/Ulist/FrmRptUlistTeacherExpertiseDifferent.cs) `ProcessSummary`：直接讀`SYS_B_TEACHER`與UNI／COL／DEP關聯（實際表名為SYS_B_UNI_TEA等）；**沒有讀SYS_RPT_TEACHER_QUERY，也沒有呼叫FrmTeacherQuery**。
- 其正常路徑固定本期114 FIRST、候選學校ACTIVE=N，對照113 SECOND、學校ACTIVE=Y。行政比對欄位為學校統計碼＋姓名；院／系再加單位名稱。這些是此次比較的join條件，並非跨期人員身份合併。
- `SqlExecute`將選中的差異寫入`QC_TEACHER_EXPERTISE`，HIS_EXPERTISE保存前期值，初始CHECK_STATUS=N／ACTIVE=Y。
- WRONG路徑另用`SYS_B_TEACHER_WRONG`，有日期硬編碼，歷史卻固定114 First且用SYS_RPT_MST。新版依使用者指定的「上一期公開」統一baseline範圍，保留錯誤教師來源標記，不照抄日期及錯誤期間。
- [公開View封存定義](../../../Docs/ERD/IP_114_PRODUCTION/views/ULIST_TEACHER_QUERY_REPORT_VIEW.md) 確實讀Teacher Query，但固定114、SECOND、ACTIVE=Y；它證明公開讀取路徑，不證明差異Form以它為前置。
- [QcPublishedController.cs](../../../slnOpenInfo/Areas/Backend/Controllers/Verification/QcPublishedController.cs) `AjaxCheck`是QUERY→TEMP及CHECK_STATUS更新，未見前期專長比較。此人工流程不遷移至CLI。

結論：在已查的程式、repo SQL／View定義及plan-work SQL中，未找到「Teacher Query先產製，再由差異Form比較」的呼叫依賴。依程式優先，新CLI保留兩個獨立命令，**不新增create-material-view→expertise-diff強制依賴**。實際人工作業可以先產製查詢資料，但不能把該順序宣稱為已驗證的程式前置條件。未連線正式庫，未檢查未封存的DB排程。

### 比較的精確語意

不做長期人員配對或去重；每個本期來源列按legacy三路join與前期公開資料作資料比較。多筆命中保留每個比較組合及兩側列鍵，不取第一筆，也不把多筆自動轉成「待確認身份」而漏掉差異。SQL意外多學制展開與真實多筆來源須分開：前者按原來源列追蹤防止額外複製，後者全部保留。

沿用legacy篩選式 `A.EXPERTISE != B.EXPERTISE OR B.EXPERTISE IS NULL` 的可觀察結果：

| 本期 | 前期 | legacy是否選入 |
|---|---|---|
| 非NULL相同 | 非NULL相同 | 否 |
| 非NULL不同 | 非NULL不同 | 是 |
| 任意值 | 無匹配／NULL | 是 |
| NULL | 非NULL | 否，SQL三值邏輯造成漏選風險 |

最後一列記為相容性風險；不能僅以「更正確」就改成新規則。新版報表可以揭露SkippedByLegacyNullPredicate，但未經確認不新增QC。舊碼普通／WRONG排除既有QC的不同條件列歷史觀察；依使用者第4點，不擴成新CLI的人工狀態決策。只保留同一次操作receipt防止重送的技術保護。

## 不分系與修業年限0：確實有程式依據，但階段不同

1. [FrmRptQueryImport.cs](../../../ImportExcel/Ulist/FrmRptQueryImport.cs) 1481–1501：當`edu.Stop == "Y"`，一般年限、最高年限為0都產生錯誤，且重複檢查。後面的`Comment.Contains("不分")`只包住最後一個「學分0」檢查，未豁免年限，也被前面的學分檢查先產錯。
2. [UlistErrorQueries.cs](../../../ImportExcel/Queries/ErrorExport/UlistErrorQueries.cs) `GetEduSystemInfoError` 426–434：輸出錯誤時要求學制Additional、系名及Comment都不含「不分系」。任一欄含「不分系」，該列就不出現在此錯誤清單；沒有只限技專，參數決定來源。
3. plan-work的`表7、學制資料.sql`第一段只針對技專，還要求Comment空白、系名不含不分系；不能拿這一段代替C#通用查詢。

所以「不分系0年限不列在對外錯誤清單」有程式依據；「匯入時0年限完全不產issue」則不符合現碼。新版拆為ImportDurationValidation與DurationErrorReportEligibility兩個具名規則：匯入保留issue，輸出額外記LegacyReportExcluded及原因，不能把例外列無聲丟掉。是否代理、35當量及六碼郵遞區號依使用者本輪明確指定調整；0年限維持上述已查到的程式語意，不將記憶描述視為已批准改寫。

另須測SQL NULL語意：三個`NOT LIKE`欄位有NULL時可能使該錯誤列也不被選中；保留該觀察並揭露原因，不自動認定NULL等於合法不分系。

## 撤回的P4規格推論

- 不以格式B10／B11把所有院系都改為無條件主管必填；恢復FrmRptQueryImport的招生／類別／旗標條件。
- 不單憑格式新增12位主管、唯一校本部、技專離職／校外教學／系所類別排除。先核對對應執行程式是否存在；未找到即只列文件差異。
- 不以格式Null=N直接把缺人員ID列拒絕。舊模型允許缺值產內部身份，新版每列獨立產內部鍵並保留外部ID空值，不虛造外部ID。
- 不把35字、6碼郵遞區號、代理姓名稱作legacy既有驗證；它們是使用者明確的新規則。
- 不因格式附錄就認定DB字典、年度清單或資料表限制已證實。
