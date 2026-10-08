# 教4-1 逐人明細：來源與目標欄位盤點

狀態：`SOURCE_AND_MAPPING_APPROVED`。使用者已核定 114 年兩份第三次原件、目標 `ACTIVE=N`、舊預設與114表頭別名，以及高教聘任情形映射；下表記核定對應。技專 `教4-1` 表頭為第 1 列、資料第 2–30,430 列；高教 `教1` 第 2 列為教4-1標題、第 3 列表頭、資料第 4–51,256 列。高教 XLS 已由共用 Python 可追溯轉檔並產出正規化檔；原件逐值對帳列入本輪 SOP 資料驗收。

| 欄序 | 技專表頭 | 高教表頭 | 已核定目標／用途 |
| ---: | --- | --- | --- |
| 1 | 學年度 | 學年度 | 年度及 `RPT_MST_KEY` 參照 |
| 2 | 學期 | 學期 | 學期及 `RPT_MST_KEY` 參照；`上`／`1` 別名 |
| 3 | 學校代碼(統計處) | 學校代碼(統計處) | `UNIVERSITY_KEY` 參照；原碼留追溯 |
| 4 | 學校名稱 | 學校名稱 | 來源核對及追溯，不覆蓋學校主檔 |
| 5 | 姓名 | 姓名 | `NAME`；原件為遮蔽姓名，不作唯一鍵 |
| 6 | 性別 | 性別 | `GENDER`；技專中文／高教英語 |
| 7 | 國籍/地區代碼 | 國籍/地區代碼 | `NATION`；按目標欄位長度驗證 |
| 8 | 國籍/地區 | 國籍/地區 | 原值留追溯 |
| 9 | 編制內/編制外 | 編制內/外 | `IN_OUT`；同義表頭，值仍依契約轉換 |
| 10 | 專兼任 | 專兼任 | `POSITION`；專任／兼任與 Full／Part |
| 11 | 主聘單位代碼(統計處) | 主聘單位代碼(統計處) | `ISCED_ID`；`HOST_HIRES_ID` 留空、`EXTERNAL_DEPARTMENT_ID` 用舊預設 `N` |
| 12 | 主聘單位 | 主聘單位 | `HOST_HIRES` |
| 13 | 合聘單位代碼(統計處) | 合聘單位代碼(統計處) | `GATHERS_HIRES_ID`；空值保留 |
| 14 | 合聘單位 | 合聘單位 | `GATHERS_HIRES`；空值保留 |
| 15 | 教師分類 | 教師分類 | `TEACHER_KIND` |
| 16 | 借調 | 借調 | `TEMPORARILY`；技專空值 15,665 筆，高教無空值 |
| 17 | 聘書職級 | 聘書職級 | `CONTRACT_RANK` |
| 18 | 每周授課時數 | 每周授課時數 | `CLASS_HOUR DECIMAL(10,2)`；零值保存，非數字拒絕 |
| 19 | 任職狀態 | 任職狀態 | `STATUS`；依舊匯入轉碼 |
| 20 | 資料庫教師識別碼 | 教師聘任情形 | 技專 `EXTERNAL_TEACHER_ID`；高教無教師 ID，用舊預設 `N`，聘任情形寫 `ADJUNT_TEACHER_APPOINTMENT_STATUS` |
| 21 | — | 主聘單位類別 | 高教來源欄位，目標表無直接欄位；保留於來源追溯紀錄 |

技專第三次 30,429 筆的第 20 欄 ID 全非空且唯一。高教第三次 51,253 筆沒有教師 ID，且有 11 組 21 欄值完全相同的兩列；重複原列號分別為 4,935/4,943、5,504/5,522、8,517/8,520、11,104/11,127、21,463/21,464、25,215/25,221、27,752/27,827、43,451/43,484、44,144/44,154、44,745/44,747、51,241/51,256。每列仍須保留獨立原列號，不得以整列值去重或把遮蔽姓名當教師鍵。

目標 `SIRD_TEACHER_STATISTICS` 的既存 ERD 為 45 欄，其中 39 欄 `NOT NULL`。兩原件均缺 `BIRTH_DATE`、`SUBJECT_CLASSIFICATION`、`CONTRACT_ID`、`EDU_RANK`、`HIGHEST_DEGREE`、`ELASTICITY_PAY`、`LANGUAGE_OF_TEACHING`、`QUALIFY`、`IS_BOOK`、`IS_MANAGER`、`ONLY_TEACHING_DCE`、`FIRST_FULL_A`、`HAVE_PERMANENT_JOB`、`IS_NATIVE` 等原始資訊；高教另缺 `EXTERNAL_TEACHER_ID`。使用者已核定依舊 `FrmSirdTeacherStatistics` 對缺欄的 `-`／`N` 預設及稽核欄規則，並對 114 別名明示適配。舊 bulk 路徑使用 `TransactionScopeOption.Suppress`；新 CLI 採已核定的批次拒絕與整批回滾，不沿用此抑制交易行為。

`ACTIVE` 非來源欄。目標 schema 為 `NVARCHAR(1) NOT NULL`，舊匯入逐列寫 `Public.YN.N.ToString()`；本批使用者已核定新匯入目標全部寫 `N`，不代表資料發布或報表可見。

共用 `normalize_excel.py` 依本表 JSON mapping 指定 sheet、表頭、輸出表頭與一對一欄序，產出原列號／雜湊。高教原件 `.xls` 由 LibreOffice 轉為可追溯的中間 XLSX；manifest 與 validation report 記原 XLS SHA、轉檔工具版本、中間檔路徑與 SHA、輸出 SHA 及原列號映射。兩份核定原件已完成前處理功能跑測；原件逐值對帳與隔離資料驗收列入本輪。
