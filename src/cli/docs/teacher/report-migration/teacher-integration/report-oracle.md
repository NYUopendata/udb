# 教1-2 報表對照規格

本規格只治理教1-2，不將其他共源衍生表冊標示完成。整合明細只由同一importer寫入；教1-3等後續表冊各自驗derived，不重複建立raw importer。

## PART1 多層欄位

[來源映射及比對證據](source-report-oracle-evidence.json)逐一記錄73欄中的5個識別欄與68個numeric欄。114學年度、147校，共9,996個numeric cells對照；raw專任bucket全部覆蓋，差異0。這只是raw到summary來源關係，不是CLI或DB驗收。

- 校碼以字串PadLeft(4)，保留1R等字母。
- 四層：編制內／外 × 一般教師／專業技術人員及教師／專案教學人員／其他教師 × 職級 × 男女。
- 「專業技術人員及教師」合併raw「專業技術人員」「專業技術教師」；M/F對應男/女。
- 只對來源「專任」取sum(人數)，兼任保留於整合DB但不列教1-2。

## 既有 view 實際消費

DDL authority：`Docs/ERD/HEIP_114_PRODUCTION/views/OPENDATA_STAT_T_UNIVERSITY_REGULAR_TEACHER_STATISTICS_REPORT_VIEW.md` after110分支。

View不維持68個編制／種類明細欄，而跨這些維度彙總為五種職級男女桶：

| View欄 | PART1來源關係 |
| --- | --- |
| D_8_COUNT／D_9_COUNT | 所有教授男／女 |
| D_10_COUNT／D_11_COUNT | 所有副教授男／女（SQL AP） |
| D_12_COUNT／D_13_COUNT | 所有助理教授男／女（SQL Asst Prof） |
| D_14_COUNT／D_15_COUNT | 所有講師男／女（SQL Instructor） |
| D_16_COUNT／D_17_COUNT | 教官、護理教師、護理臨床指導教師、運動教練、助教男／女；view也接受Other，但這份raw無Other職級 |
| D_5_COUNT／D_6_COUNT／D_7_COUNT | 五桶總計／男／女 |
| D_18_COUNT／D_19_COUNT／D_20_COUNT | 前三職級總計／男／女 |
| D_21_COUNT／D_22_COUNT／D_23_COUNT | 前四職級總計／男／女 |

View固定AC.REGULAR='Full'；UNIVERSITY_TYPE!='Air'；JOIN DISTINCT SYS_RPT_MST、SYS_B_UNIVERSITY、OPENDATA_B_SBRD_UNIVERSITY_MTL。Group包含year、semester、學校metadata、ACTIVE與school/group key；非Current使用UNIVERSITY_GROUP_KEY。不得刪除join或改view使測試通過。

## 隔離 SQL 驗收順序

1. Reference只建隔離模擬snapshot，provenance明列，formalReference=NOT_RUN。須先驗join cardinality，不能用人工只建single-key掩蓋正式不確定性。
2. 第一輪append ACTIVE=N後，22欄source-to-DB全比；68個numeric欄按DBdetail重建與PART1全比；既有view的D_5–D_23逐校逐欄與獨立PART1彙總全比。
3. 第二輪不reset、不publish；兩輪相同資料仍ACTIVE=N，view預期兩批加總（首輪×2），不是idempotent。新舊rows數與business keys／identity分開驗證。
4. 既有sentinel不混入本測試year/school/ACTIVE分組，但保存並比對其全部22欄不變。
5. 實際bulk失敗須驗target rows與SYS_SEQ回滾；identity gaps不判失敗。

目前上述SQL步驟全為NOT_RUN；不得因raw 9,996 cells相等就宣稱教1-2 CLI_DONE。
