# 校區公函發送地補值

使用者已確認人工補的欄位是「公函發送地」，不是「校區分類」。舊程式接收資料時已有值，因此找不到人工比對邏輯不代表不需要遷移。

最新分工：**Python只清洗與標準化；CLI透過QueryService一次讀取完整基準清單，在記憶體內比對與補值。** 正式資料庫只允許唯讀取得schema與基準，所有建庫、寫入及功能驗收只能在隔離容器進行。

## 欄位與基準

- [AddAreaCommand](../../../ImportExcel/Ulist/Contracts/AddAreaCommand.cs)的LetterDeliveredTo，經Location.IsDelivered寫入[FrmRptQueryImport](../../../ImportExcel/Ulist/FrmRptQueryImport.cs)的SYS_B_UNIVERSITY_AREA.COL_OF_LEETER；值為Y／N。
- 校區分類另由[AreaType](../../../ImportExcel/UlistInputModel/Domain/AreaType.cs)轉為UNIVERSITY_TYPE；不能以「校本部」推算公函發送地。113第二次整理檔的本部筆數與公函Y筆數不同，已唯讀確認。
- 按使用者指定使用slnOpenInfo/Web.config的IP_Conn。唯讀查詢確認IP_114_PRODUCTION最新年度114、學期1；SECOND公開149校，THIRD存在但未公開。舊113 SECOND有151校，不能將先前為原始114測試查到的113當最新版本。
- 最新公開校區清單匯出231列。匯出只提供來源資料，不以正式庫執行驗收；詳細資料與連線憑證不加入Git。

## 查詢與比對

[SqlCampusQueryService](../../../src/ulist-cli/src/IPWeb.Ulist.Infrastructure/SqlCampusQueryService.cs)以一個連線、一個參數化SELECT載入清單；沒有逐校或逐列DB查詢。關聯為SYS_B_UNIVERSITY.UNIVERSITY_KEY = SYS_B_UNIVERSITY_AREA.UNIVERSITY_KEY，期間經RPT_MST_KEY關聯SYS_B_PERIOD。

固定SECOND及學校ACTIVE=Y，預設選最新公開年度／學期；可明示baseline年度／學期重現歷史結果。若同年度學期有多個period key，拒絕模糊基準，不取第一筆。新年度只有未公開資料時不覆蓋目前公開基準。既有校區資料ACTIVE沒有另加過濾，以免把歷史人工維護的值自行排除。

[CampusDeliveryLookup.Apply](../../../src/ulist-cli/src/IPWeb.Ulist.Domain/Campuses/CampusDeliveryLookup.cs)使用來源單位＋校庫學校碼＋校區名稱＋地址精確匹配，唯讀字典建置一次。跨期內部鍵不當成校庫校區識別碼；前導零、地址與名稱不模糊改寫。

- 唯一匹配且舊值Y／N：補值並記下舊學校鍵、校區鍵及原始來源列。
- 逐列無匹配、缺比對欄位、重複基準或無效舊值時，先保留候選診斷；再以學校套用最新規則。
- 本列已有Y／N時保留候選，仍須通過整校唯一Y驗證。其他非有效旗標保留原文追溯，不能當合法值。
- 相同內容的兩筆來源列仍獨立，不能因字典比對而去重。

## 每校一筆Y規則

使用者最後補充「一間學校只有一筆是Y，其它一定是N」。[SchoolMustHaveSingleDeliveryCampus.Apply](../../../src/ulist-cli/src/IPWeb.Ulist.Domain/Campuses/SchoolMustHaveSingleDeliveryCampus.cs)按來源單位＋校庫學校碼分組：唯一確認一筆Y後，其他校區全部N；無Y或多Y時整校列Unresolved，不自選第一筆。推導N仍保留原始lookup問題及確認Y的SourceRowId；不因衍生值而丟棄原始來源列。

最終容器回放149校235列：147校符合唯一Y；226列精確補值、4列依同校唯一Y衍生N；2校5列仍無法確認。兩校為國立空中大學（1列；地址尾端全形空白與基準不同）、元培醫事科技大學（4列；地址行政區文字與基準不同，且本次4列校區名稱／地址相同）。目前未偷偷移除空白、改地址、去重或指定其中一列Y。這些是待處理資料／比對政策，不能把已知原因當成已修正。

## 可執行邊界

CLI提供import的`--compare-campuses-only`唯讀路徑，讀標準Excel並產出JSON比較清單。這是公函補值與查詢的可執行子流程，尚未接通完整匯入、DB寫入及最終錯誤Excel；不是第五個業務命令。Python維持公函欄空值／來源原值，不連線查詢、不補值。

[容器驗收說明](../../../docker/ulist-import-mssql/README.md)涵蓋三表實際schema初始化、只讀帳號、最新／指定舊年度及逐筆結果；應以容器與獨立expected證明功能，不把正式資料庫當測試環境。
