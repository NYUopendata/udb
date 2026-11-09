# 教20-1／教21-1當期補匯驗收

2026-11-04，工作目錄 `/home/cys/core/projects/udb`，分支 `master`。依使用者最新直接寫入及 NULL 轉空裁定，已完成當期高教兩表正式補匯；未修改資料庫 schema，未 commit、發布或驗證衍生 view。

| 表別 | 原始列 | CLI 群數 | 正式新增 | ReportVerification |
| --- | ---: | ---: | ---: | ---: |
| 教20-1／HE-T07 | 20,052 | 8,623 | 34,492 | 4／4 |
| 教21-1／HE-T08 | 19,963 | 7,490 | 59,920 | 9／9 |

原件為 `115【校庫】教職類.xls`，SHA256 `740d2081dd18d03f284713c3db93b72a199b072df358965a25d810c07f42ce66`，年期為114/2、115/1。使用 xlrd 直接從原件建立獨立預期值，逐格核對 Python 投影、共用正規化產物、CLI JSON 與全部來源列群對照。Python 未預先聚合或排除；CLI 負責業務處理。

教20-1原12102列職級 NULL 轉空，依四職級範圍排除，完整原列已輸出。教21-1原12997列系碼 NULL 依使用者指示存空，未補 Legacy 的 N/A；完整警告原列已輸出。兩個教21-1系名由 SQL varchar 轉字，影響16目標列；來源原字、SQL儲存字形分別留存，不宣稱逐碼完全相等。

有效 RED 包含原始3個行為缺口、空系碼1個新增缺口，以及真實隔離 SQL 發現的跨業務鍵轉字誤攔；修正後106項單元、152項架構測試通過，Release建置成功。SQL字形比較按完整群鍵處理，寫入仍傳來源字串。

隔離庫 `UDB_Teacher2021_Direct_20261104` 使用正式目標欄位、定序、identity及unique索引快照；參照表為必要欄位與真實參照列。每表保留既存資料，實際 CHECK 失敗後完整回滾，移除驗收專用 CHECK 後重試成功，再重匯0新增，identity及稽核欄未變。沒有清庫重跑；失敗時既有診斷仍輸出。

正式庫 `HEIP_114_PRODUCTION` 新增94,412筆，逐業務欄與 SQL儲存語意預期值一致；兩表原有203,656與325,520筆均含稽核欄保持不變。新增資料 ACTIVE=N。實際執行既有 `teacher_20.filed`、`teacher_21.moe_filed`，以CTE限定當批來源及年期，13項合計一致。

完整原件及含個資證據留在核准的本機 plan-work：`/home/cys/external/plan-work/匯入資料/11511/1103高教/教20-1教21-1直接寫入修正/`。入口為 `完成摘要.json`、`程式驗證/root-final-review.json`、`隔離SQL/summary.json`、`正式匯入/summary.json`、`ReportVerification/summary.json`。本機交付報告更新後待網路同步；SMB TCP445回報 No route to host，未宣稱新版已送達網路硬碟。

本次不代表11410歷史來源重新驗收、舊字形資料修復或教20-2／教21-2完整 view 驗收完成。以[最新契約](teacher-direct-storage-20261104.md)及本紀錄判讀當期狀態，舊 Unicode 限制記錄保留為歷史。
