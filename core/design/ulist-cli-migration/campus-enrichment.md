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

先從學校資料的期間找最大年度，再限定SECOND及學校ACTIVE=Y；該最新年度缺SECOND即回報基準不存在，禁止退回前一年。可明示baseline年度／學期作歷史回放，不影響預設最新年度規則。若同年度學期有多個period key，拒絕模糊基準，不取第一筆。既有校區資料ACTIVE沒有另加過濾，以免把歷史人工維護的值自行排除。

[CampusDeliveryLookup.Apply](../../../src/ulist-cli/src/IPWeb.Ulist.Domain/Campuses/CampusDeliveryLookup.cs)使用來源單位＋校庫學校碼＋校區名稱＋地址精確匹配，唯讀字典建置一次。跨期內部鍵不當成校庫校區識別碼；前導零、地址與名稱不模糊改寫。

- 唯一匹配且舊值Y／N：補值並記下舊學校鍵、校區鍵及原始來源列。
- 逐列無匹配、缺比對欄位、重複基準或無效舊值時，先保留候選診斷；再以學校套用最新規則。
- 本列已有Y／N時保留候選，仍須通過整校唯一Y驗證。其他非有效旗標保留原文追溯，不能當合法值。
- 相同內容的兩筆來源列仍獨立，不能因字典比對而去重。

## 每校一筆Y規則

使用者最後補充「一間學校只有一筆是Y，其它一定是N」。[SchoolMustHaveSingleDeliveryCampus.Apply](../../../src/ulist-cli/src/IPWeb.Ulist.Domain/Campuses/SchoolMustHaveSingleDeliveryCampus.cs)按來源單位＋校庫學校碼分組：唯一確認一筆Y後，其他校區全部N；無Y或多Y時整校列Unresolved，不自選第一筆。推導N仍保留原始lookup問題及確認Y的SourceRowId；不因衍生值而丟棄原始來源列。

I2曾有空大及元培2校5筆無法匹配。依後續指示，Python先清除前後空白，空大已精確匹配Y；元培4列由使用者指定跳過公函自動補值，採`--skip-campus-schools TVEDB:5009`明示範圍，結果記SkippedDataIssue／UserApprovedCampusDataIssue，保留原值與四個來源身份。不猜Y、不刪來源列、不擴張成跳過整校教師或其他匯入資料。

I3來源比對容器結果：149校235列，148校231列精確補值且符合每校一Y其餘N；元培4列已核定跳過，未核定的Unresolved為0。略過學校不計入「已通過唯一Y」校數；比對回ComparedWithSkips，報告明列跳過範圍與原因。

## 可執行邊界

CLI提供import的`--compare-campuses-only`唯讀路徑，讀標準Excel並產出JSON比較清單。這是公函補值與查詢的可執行子流程，這個子流程本身不寫DB；完整import已於I6／I7接通且獨立驗收。它不是第五個業務命令。Python維持公函欄空值／來源原值，不連線查詢、不補值。

[容器驗收說明](../../../docker/ulist-import-mssql/README.md)涵蓋三表實際schema初始化、只讀帳號、最新／指定舊年度及逐筆結果；應以容器與獨立expected證明功能，不把正式資料庫當測試環境。

## I6候選資料的第二次檢查

import validate已接入補值結果及錯誤Excel。校區身分依U24（2026-12-01）為學校＋校區名稱＋地址；整列相同的重複校區才沿用首筆並揭露為AcceptedExistingParent，所有來源列仍各有結果。候選重用與欄位拒絕後，再檢查實際候選恰好一Y，防止來源比對雖通過但候選已丟掉Y。

U24以前沿用原Organization.AddLocation對相同非空「校庫校區唯一識別碼」保留首筆、空ID產獨立身份。全量發現技專5065馬偕學校財團法人馬偕醫護管理專科學校的兩筆校區ID都為0，首筆N／後筆Y，依原碼重用首筆後無Y，兩筆列CampusProjectionDeliveryInvariant。115 second再查114兩次技專表3：該欄全部只有0／1／2，就是校區分類代碼，高科大1025五個本部、聖母5076兩個本部同樣同碼，115 first因此少寫7列；去年人工整合檔沒有這欄，舊程式從未觸發。故改以名稱＋地址為身分，不再把分類代碼當識別碼。元培5009四筆整列相同且比對Unresolved，仍整校拒絕待學校修正；四筆來源均保留原因，即使候選父記錄只保留首筆，也不遺失。

I3的148校比對通過是來源補值機制證據，不是I6投影後校區可全部寫入的證據。I7完整commit已在隔離容器執行；元培四筆skip原因及馬偕兩筆拒絕均保存在來源結果／issue，詳[交易驗收](import-commit.md)。
