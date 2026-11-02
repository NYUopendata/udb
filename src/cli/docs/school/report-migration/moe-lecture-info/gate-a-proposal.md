# 校4 契約審查草案

狀態：待 root Gate A；未建立 runtime/stub、未連接或建立資料庫。

範圍為 [source-facts.json](source-facts.json) 指定四個11410第二階段平面原件。高教選0128修正版：113/2 共336列、114/1 共337列；技專第二階段：113/2 共513列、114/1 共490列。每個檔案實際只有一個報期，不從檔名推定年份。僅讀第一工作表；合併標頭原版或其他worksheet不在本輪。

來源版本的比對：教育部技職114/1早期平面檔486列、首列課程62；本輪第二階段114/1為490列、首列課程70，因此不能以舊版替代。高教採明示0128修正版所在目錄，四個原件SHA、worksheet、完整header、每period筆數、數值合計與physical cell統計列於facts。四檔皆12欄、無缺格、無空白格、無formula、無merge；所有numeric cell為General整數。NPOI 2.7 zh-TW全numeric cell顯示與整數文字核對共8406格無差異（/tmp/udb-school4-evidence/npoi-display.json），三個課程count不套用校3 decimal/G15限制。

Legacy authority：`ImportExcel/OpenData/School/FrmMoeLectureInfo.cs`、`ImportExcel/Public.cs`、`ImportExcel/Specifications/InactiveSchoolSpecification.cs`、`ImportExcel/Queries/UniversityQueryService.cs`。`Initial()`依完整檔案路徑逐條判斷data source，順序高教、技專、統計處、會計處、教育部；不是worksheet。學校代碼Trim後直接lookup，不補零。

實際學制原件含「五專(日間)」「五專(日間部)」，legacy只轉換「五專」，因此以上中文原樣保留，不能改成5。課程、科目、學制其餘映射及default passthrough見[契約](../../../contracts/school-moe-lecture-info.contract.yaml)。三個count int.Parse，非decimal；存在空字串不等於缺格0。校4沒有AREA_ID。

去重僅看已接受清單的UniversityKey/SystemId/SubjectType/CourseType，不包含year/semester；順序是duplicate判斷後才current filter。被current filter排除者不進dedup。所有目標使用第一筆接受資料的報期；混period仍保留這項legacy行為並診斷，不能自行分組。四個指定原件各自單period，因此本輪不受混報期語意影響。

`InactiveSchoolSpecification`雖註解提State，實作是Find(id)非空；其Find實際authority為active SYS_B_UNIVERSITY左連OPENDATA_B_SBRD_UNIVERSITY_MTL，exact ID、State上轉並Trim等於CURRENT、IsOld=false。新增此slice的唯讀query，與shared v3 key lookup分開。shared v3 key lookup比legacy Public增加active/nonold與ambiguous拒絕，本輪須明示核准沿用，不能假稱完全一致。不改其他表query。

歷史ERD（2026-02-12）為17欄，皆NOT NULL，varchar+int，複合PK(RPT_SEQ,LECTURE_INFO_KEY)。沒有identity或collation現行權威。擬採RPT_SEQ DB identity的離線overlay及Chinese_Taiwan_Stroke_CI_AS（CP950）支援上述legacy中文SYSTEM_ID；不把varchar改nvarchar。最長五專(日間部)為12 CP950 bytes，正好符合SYSTEM_ID varchar(12)。正式schema/reference未知，不宣稱正式等價。runtime會先guard完整schema/PK/identity/collation。

其餘待核差異：SEQ與bulk同transaction、ReadSource materialize查詢及逐列clock、來源結構與空批次錯誤fail closed。原件只byte-copy與雙SHA manifest，original path決定來源。JSON不寫DB與SEQ，SQL重跑append。

Expected Graph由契約先建為draft，七stage使用既有executor；Validate/Rules/Shape/Prepare/ProjectResult為pure，ReadSource/Commit為effect。鎖定核准後才建可編譯stub及有效assertion RED。

驗收D另送明確全新school4 container/database/unused loopback port、synthetic refs與schema計畫；本輪四profiles各有JSON、兩輪no-reset、獨立SQL constraint rollback/retry，總17欄及三count合計由原件獨立oracle核對。
