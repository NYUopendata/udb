# 教8 來源盤點（11410 第三次雙來源 raw 已核定；異常處理待核定）

## 來源候選與版本差異

來源根目錄為 `/home/cys/external/plan-work/匯入資料`。目前只唯讀檢查 `11410/資訊公開/{技專,高教}/{第一次,第二次,第三次}/教職類/` 中的單表；資料列均為 **113 學年度**。以下 SHA-256 為原始 Excel 檔案雜湊，單表均有八欄：`學年度`、`學期`、`學校代碼`、`學校名稱`、`專兼任`、`是否具有專業證照`、`輔導人員數`、`就業輔導人員數`。

| 單位 | 版次 | 單表檔名 | sheet | 資料列 | SHA-256 |
| --- | --- | --- | --- | ---: | --- |
| 技專 | 第一次 | `113技專專、兼任輔導人員數.xlsx` | 工作表1 | 584 | `e7c46aee217f6ff736f2223fe984191074bfb1a0f6cb64610685900b3dbea440` |
| 技專 | 第二次 | 同名 | 工作表2 | 584 | `707d44fbb1d57c55ed2825d49223389743046608cf9390997ce096d0faa5f02e` |
| 技專 | 第三次 | 同名 | 工作表1 | 584 | `b5e84d776b92e1a3d877d494daec9e0e5ea493ece8adc37b486f36ff8b2306f6` |
| 高教 | 第一次 | `113-高教專、兼任輔導人員數1.xlsx` | 工作表1 | 450 | `7069a43707e2cffa28f35ce37f0a7ed17114132ceed754d0c34ef6f2d8e3c416` |
| 高教 | 第二次 | `113-高教專、兼任輔導人員數.xlsx` | 工作表2 | 450 | `b18b0caf22dd4a7b84f9b82622b7c9df523202fa95c10b0b4faa5eec223eb8a5` |
| 高教 | 第三次 | 同名 | 工作表2 | 450 | `eee6aa1b04d2bc9e6cb583115d932fd094b819fb945f37c62a7b212d36988ae8` |

兩單位的第二次與第三次，按八欄字面值逐列比較均為零差異；檔案雜湊仍不同。第一次至第二次有實質修正：技專第 26、27 列（學校 `0043`，上學期，專任）就業輔導人員數分別由 `3→0`、`0→3`；高教第一次第 444 列 `1R08`／2 學期／Full／Y／0／1 消失，第二次增加第 336 列 `1003`／2 學期／Part／N／0／2，且同校 Part／Y 原第 336 列的就業輔導人員數由 `7→9`（第二次第 337 列）。使用者已核定本批取 `11410` **第三次技專＋高教兩份單表**、資料為 **113 學年度**；第一次與第二次只作差異佐證。

第三次技專工作表 585×8，584 筆資料分屬 73 校、上下學期各 292 列；每校每學期有 `專任/兼任 × 是/否` 四列。高教工作表 451×8，450 筆資料分屬 73 校，學期 1 有 223 列、學期 2 有 227 列；每校每學期有 1 至 4 列，不可自行補齊缺少組合。兩來源學校代碼不交叉，自然鍵 `(學年度,學期,學校代碼,專兼任,是否具有專業證照)` 在各原件內無重複；八欄均無空值。兩人數欄皆為非負整數，零值保留；技專兩欄合計為 2,141／954，高教為 3,522／2,039。技專的學期／專兼任／證照字面是 `上/下`、`專任/兼任`、`是/否`，人數是文字型儲存；高教則用 `1/2`、`Full/Part`、`Y/N`，人數為數字型儲存。共用 Python 已將高教 900 個數字格轉為文字格，但逐格字面零差；詳見[前處理證據](preprocessing-evidence.json)與[已鎖契約](contract-candidate.md)。

inventory 所列第三個高教司 profile 是**教10** 來源的隱藏工作表（`增加獎勵(112/113)`），與教8無關，不列入教8候選。合併的 `教職類` 原表候選也不是上述單表；若擴大來源，須另行核定與盤點。

## 既有匯入與目標 schema

既有 [`FrmSirdEmployMentCounselor`](../../../../../../ImportExcel/OpenData/Teacher/FrmSirdEmployMentCounselor.cs) 只讀第一個 sheet，依八欄表頭建立 row；[`EmploymentCounselorAppService`](../../../../../../ImportExcel/OpenDataInputModel/Teacher/SirdEmpoymentCounselor/Service/EmploymentCounselorAppService.cs) 寫入 `SIRD_EMPLOYMENT_COUNSELOR`。舊值物件將 `上/下→1/2`、`專任/兼任→Full/Part`、`是/否→Y/N`；檔名含技專／高教時資料來源為 `TVEDB`／`HEDB`。舊程式設 `HAVE_DATA=Y`、`ACTIVE=N`、`TRX_USER_KEY=Robot`、兩個 serial key 為 1。舊 `Count.FromString` 對無法解析的文字會得到 0；負數驗證只輸出訊息，服務仍加入列；重複列檢查亦只輸出訊息。這些既有行為不能代替本次異常值與重匯政策的核定。

以 `ImportExcel/App.config` 的 `HEIP_Conn` **唯讀**查正式 `HEIP_114_PRODUCTION` 的 `sys.columns`、`sys.indexes`、`sys.index_columns`、`sys.default_constraints`、`sys.foreign_keys`、`sys.check_constraints`、`sys.triggers`、`SYS_RPT_MST` 與 `SYS_B_UNIVERSITY`；未輸出憑證、未寫入正式庫。目標 `dbo.SIRD_EMPLOYMENT_COUNSELOR` 有 15 欄，`RPT_SEQ int NOT NULL IDENTITY` 為 clustered PK；唯一非叢集索引 `UK_SIRD_EMPLOYMENT_COUNSELOR` 的鍵序為 `(DATA_SOURCE,RPT_MST_KEY,UNIVERSITY_KEY,SERVICE_KIND,HAVE_LICENSE)`。`COUNSELOR`、`EMPLOYMENT_COUNSELOR` 為 nullable int，其餘 13 欄不可為 NULL；無 default、FK、check 或 trigger。正式 113 年期間主檔有學期 1、2 鍵，也有本次未用的學期 0 鍵。

來源兩單位各 73 個學校代碼，在正式 `SYS_B_UNIVERSITY` 以 `ACTIVE=Y` 且 `IS_OLD!='Y'` 過濾後均有唯一對應，無缺校或有效多候選。未過濾時技專 `1036`、高教 `0007` 各有一筆歷史重複，故不可任取第一筆。既有衍生 [`OPENDATA_SIRD_EMPLOYMENT_COUNSELOR_REPORT_VIEW`](../../../../../../Docs/ERD/HEIP_114_PRODUCTION/views/OPENDATA_SIRD_EMPLOYMENT_COUNSELOR_REPORT_VIEW.md) 只計算 `HAVE_LICENSE='Y'` 的 raw 列，並依 Full／Part 對輔導人員與就業輔導人員各聚合為報表欄位；**本批已核定只做兩來源 raw 匯入，view 等價驗收另案**。

## 已核定政策及設計入口

使用者已核定同鍵忽略、不更新既存值、部分既存只補缺列；CLI JSON process result 逐來源列保留原列號、原值、狀態與「錯誤原因」，無效專兼任／證照／人數逐列拒絕，其餘有效列繼續匯入。高教未提供的專兼任×證照組合不補列。兩來源單交易及前置故障處理等主 agent 已審查的設計見[契約](contract-candidate.md)。
