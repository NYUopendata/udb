# 教21-1 Gate 1 來源及契約盤點

日期：2026-10-13。工作目錄 `/home/cys/core/projects/udb-teacher21`，分支 `migration/teacher21`。本文件是唯讀盤點，**來源粒度與重匯政策尚待裁定，契約未鎖定**。來源根目錄為 `/home/cys/external/plan-work/匯入資料/`；下列檔案均未修改。112、113 年度不在這次 11410 候選驗收範圍。

## 身分及舊程式

清單第 24 項是「教21-1.專任教師減授授課時數情形-以『系(所)』統計」。舊匯入表單 `FrmRegularTeacherReducingTeachingHours` 先以學校代碼查詢現行學校，查無即跳過整列；`CreateRegularTeacherReducingTeachingHoursCommandHandler` 將每列八個原因固定展開；`BatchInsertRegularTeacherReducingTeachingHoursCommandHandler` 寫入 `sird_regular_teacher_reducing_teaching_hours`，每來源列產生八筆，零值也寫入。`Reason` 使用 `decimal.Parse`，空字串會失敗。`AcademicDepartment` 遇空系碼改為 `N/A`；`Period` 將上下學期轉為 1/2；`ContractRank` 轉成英文代碼；寫入 `ACTIVE=N`、`TRX_USER_KEY=Robot`、`TRX_USER_SERIAL_KEY=1`。舊 handler 沒有可見的刪除或更新既存列，重匯不可據此推定為覆蓋。

Repo 內 HEIP 114 schema 快照：`dbo.SIRD_REGULAR_TEACHER_REDUCING_TEACHING_HOURS`，`rpt_seq` 主鍵，`hours DECIMAL(10,2) NOT NULL`，`department_name VARCHAR(150) NOT NULL`，`isced_id VARCHAR(12) NOT NULL`，其餘欄位及長度見 `Docs/ERD/HEIP_114_PRODUCTION/tables/sird_regular_teacher_reducing_teaching_hours.md`。教21-1 的系所 view 與教21-2 的校級 view 均讀同一 raw 表；教21-2 沒有獨立 raw 匯入。

`FrmImportBaseForm.Initial` 從完整檔名／路徑推斷 `data_source`：包含「教育部」為 `MOE`、包含「高教」為 `HEDB`、包含「技專」為 `TVEDB`，後符合的規則會覆蓋前者；皆未命中則回退 `MOE`。因此技職**平面檔**含「技專」會推得 `TVEDB`，技職**原始多層檔**路徑含「教育部」但檔名不含「技專」，若直接交給舊入口會推得 `MOE`，且舊入口只取第一工作表及第一列表頭，無法依教21-1 多層表頭匯入。新契約須明定來源代碼，不應以檔名推斷。舊 `UniversityQueryService.Find(id,true)` 要求參照 `ACTIVE=Y`、`IS_OLD=false`、MTL `UNIVERSITY_STATE=CURRENT`；教21 表單查不到就跳過。舊 `PeriodQueryService` 從 `SYS_B_PERIOD` 尋找期間鍵；正式 raw/view 則以 `SYS_RPT_MST` 的 key 連接。兩表的鍵是否相容未驗，不能直接複製舊查詢表。

## 正式庫唯讀查核

[查核程式](oracle/gate1_formal_readonly.py)僅從 `ImportExcel/App.config` 的 `HEIP_Conn` 在程序內取設定，以 `SELECT`／`sys.*` 查 `HEIP_114_PRODUCTION`，結束時 rollback；沒有正式寫入。去識別的[查核結果](formal-readonly-evidence.json)保留 schema、聚合及來源校碼參照結果，不含密碼或逐筆時數。

- 目標 14 欄全部 `NOT NULL`；`rpt_seq int IDENTITY` 為 clustered PK；唯一索引依序為 `(serial_number, period_key, data_source, university_key, isced_id, department_name, class, reasons)`。`hours decimal(10,2)`，無 default、FK 或 check。靜態 ERD 檔未標出 identity 和自然鍵唯一索引，驗收建表須以正式唯讀 metadata 為準。
- `SYS_RPT_MST` 的 113/2、114/1 各一筆 `ACTIVE=Y`，此時鍵為 `00001F02B421` 與 `00002090C5F2`，實作須查參照而非硬編快照鍵。11410 候選的 149 個來源校碼各有唯一 `ACTIVE=Y, IS_OLD=N` 現行 `SYS_B_UNIVERSITY`；`0007` 與 `1036` 另有舊鍵。
- 這兩期正式既存：`MOE` 113/2 有 30,464 列、114/1 有 28,760 列；`TVEDB` 各有 17,520 與 16,104 列，全部 `ACTIVE=Y`。`MOE` 分別有 80、248 筆連到 `IS_OLD=Y` 的學校鍵；兩期 `TVEDB` 無舊鍵列。正式既存 `class` 值為 `Prof`、`Associate Prof`、`Assistant Prof`、小寫 `lecturer`；每種原因 1–8 均有列。上述筆數尚未與來源逐列八原因核對，不可據此宣稱全部同值。
- 舊 `ContractRank` 將「講師」轉 `Instructor`，但正式既存使用小寫 `lecturer`，教21-1／21-2 view 條件也以 `class='lecturer'` 取講師。新契約須明定講師寫入值，否則匯入成功仍可能不進 view。這是已發現的舊邏輯與現存資料差異，不能將舊映射直接視作等價。

教19 的 CLI 提供可參考的 `ValidateReferences → ReadExisting → BulkInsert → Commit` 交易形態：交易內以 `UPDLOCK,HOLDLOCK` 查期間、現行學校與既存列，錯誤時不 commit；`SqlAccountingDbContext` 在處置時 rollback。教21 的唯一鍵包含系碼、系名、職級及原因，且高教具名版同鍵多列；需按教21 契約設計鍵與重匯分類，不能直接複製教19 的四職級分組規則。

## 11410 候選比較

| 來源（`11410/資訊公開/教育部/` 以下） | SHA-256 | 資料列 | 113下／114上 | 特徵 |
| --- | --- | ---: | ---: | --- |
| `技職司/原始資料/(1階)教19~教21(技職悅音)-回填.xlsx`／`教21-1` | `5376ca612cad4c5a2ae0aad86fccfc9c683303c152f2dfffbd4fb90d9e23b1ec` | 4,208 | 2,195／2,013 | 第 1–7 列為標題、雙層表頭及提示，第 8 列起資料，18 欄含「小計」；尾列為來源說明 |
| `技職司/教21.技專-專任教師減授授課時數情形-以「系(所)」統計.xlsx`／`工作表1` | `fda41f8918b07e346e7893557265dc2f7258067eaf6279cd01ae5eb639d6aeab` | 4,208 | 2,195／2,013 | 17 欄平面版；與原始版逐鍵逐八原因完全相同；僅供版本對照，避免重複匯入 |
| `第一次/教21-1.專任教師減授授課時數情形-以「系(所)」統計.xlsx`／`工作表2` | `8f776260cb4244ad1bbd3ab6699eabaf47abc9d7361d7800c94c1dc28d5ad832` | 7,403 | 3,808／3,595 | 每個七欄鍵唯一；馬偕校碼為 `1195` |
| `第二次/2.xlsx`／`Sheet1` | `fe51bae69b850832f1e7c19c1825c530aba3d5e56b7da3fb6b32473f7b380fd4` | 7,404 | 3,809／3,595 | 七欄鍵唯一，聚合粒度；馬偕校碼改為 `1085` |
| `第二次/教21-1.專任教師減授授課時數情形-以「系(所)」統計.xlsx`／`工作表1` | `0c0056d31dfa143b796dd4b795a4ad35e34894e33d5d6b61c5a52e981780d224` | 19,870 | 10,357／9,513 | 同 7,404 個七欄鍵，多筆來源粒度，見下文 |

七欄鍵為學年度、學期、學校代碼、學校名稱、學系代碼、學系名稱、聘書職級。五份表冊資料列的這七欄及八個原因皆無空值；技職來源的原因值至多二位小數。高教 `2.xlsx` 有浮點表示痕跡，例如 `4.699999999999999`，目標 `DECIMAL(10,2)` 的精度政策要明定。

第一次具名版到第二次 `2.xlsx`：24 個馬偕鍵由 `1195` 更改為 `1085`，新增國立中山大學「國際金融研究學院」助理教授一列（第二次第 1088 列，課程安排因素 3 小時），另有六個共同鍵僅發生浮點字串表示差異（例如 4.359999999999999 對 4.36）。因此第一次不能當第二次的同值替代。

兩個第二次檔案有相同的 7,404 個七欄鍵；具名版 19,870 列中 12,466 列是鍵的額外出現次數。把具名版按七欄鍵逐原因加總，八原因於二位小數下與 `2.xlsx` 全部相等；若要求來源字串精確相等，91 個鍵有浮點殘差，例如 `9.280000000000001` 對 `9.28`。這兩版的來源列粒度不同。若逐列八原因匯入，具名版會保留其多列粒度；若匯入 `2.xlsx`，每系所職級只有一列。兩者不得未經裁定就擇一宣稱等價，尤其 `serial_number`、目標筆數與失敗列追溯會不同。

## 待裁定及後續契約

1. 高教第二次採 `2.xlsx` 聚合版（7,404 列）還是具名版（19,870 列）作教21-1 raw 來源？若採具名版，是否允許於 CLI 按七欄鍵聚合；若不聚合，須接受不同的 raw 列數與同鍵多列。
2. 第二次 `2.xlsx` 的 91 個浮點殘差按二位小數處理是否核准？`DECIMAL(10,2)` 的超精度、超界及負數應定義拒絕或轉換規則。
3. 學校查無、空系碼、空原因、未知職級／期間如何處理？舊程式行為如上，但是否延續跳過整列須明定並留下完整原列隔離紀錄。
4. 重匯同一資料年度、來源及既存列時，採新增、更新、忽略、拒絕哪一種政策？舊批次匯入未提供安全的重匯答案。
5. 新 `class` 的講師代碼採正式既存與 view 的小寫 `lecturer`，或另有核准的相容修訂？舊 `Instructor` 不能直接推定為正確值。

裁定後契約應明定：各來源 JSON mapping（技職雙層表頭及高教平面表也必須經共用 Python）、平面 15 欄標準格式、原件列號／SHA 及隔離理由、CLI 八原因展開、學校與期間參照、SQL 交易與重匯、獨立原件 oracle，以及來源列→八筆 raw／核准聚合／隔離的逐列驗收。Gate 2 RED、實作、隔離 SQL 驗收及正式寫入均尚未開始。
