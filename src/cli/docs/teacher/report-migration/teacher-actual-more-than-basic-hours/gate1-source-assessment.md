# 教20-1 Gate 1 來源與目標評估（待裁定）

本紀錄只涵蓋 11410 教20-1 的契約候選。2026-10-13 以唯讀原件及 `HEIP_114_PRODUCTION` 的 `SELECT`／`sys.*` 查詢取得事實；查詢後 rollback、關閉連線，正式資料寫入 0。可重播的[唯讀查驗腳本](oracle/gate1_readonly.py)及去識別化的[機器證據](formal-readonly-evidence.json)保留 schema、索引、來源雜湊與比較摘要。11210、11310 與教20-2 仍屬其他遷移範圍。原件留在 `/home/cys/external/plan-work/匯入資料`，本文不收錄逐列資料或憑證。

## 11410 候選來源

以下路徑皆相對於 `11410/資訊公開/教育部/`；雜湊為原檔 SHA-256。

- 技職司原始 `技職司/原始資料/(1階)教19~教21(技職悅音)-回填.xlsx`／`教20-1`，`5376ca612cad4c5a2ae0aad86fccfc9c683303c152f2dfffbd4fb90d9e23b1ec`。多層表頭；原件第 4–7 列是人工放在資料區開頭的年期／`□教授`、`□副教授`、`□助理教授`、`□講師` 模板示意，學校碼、系碼及四原因皆空，並非資料。真正資料固定為第 8–5463 列連續 5,456 筆，其中 113 下 2,707、114 上 2,749；第 5464–5474 列是空列與統計說明。唯讀腳本鎖定此邊界，對第 8–5463 列每列驗年期、必要欄、職級與四個非負整數；任一異常整批失敗，不靠篩選靜默漏列。
- 技職司平面 `技職司/教20.專任教師實際授課時數大於規定職級之基本授課時數情形.xlsx`／`工作表1`，`3363bf81638c194b9e774cb51eafb23bb051a2ef2fb6ae4fd348d9d0e543b38d`。5,456 筆、13 欄；原始表 5,456 個資料列與此表依序逐格相同，13 欄各 0 差。其來源地位及使用原始表進行正規化，仍須核定。
- 教育部第一次具名表 `第一次/教20-1.專任教師實際授課時數大於規定職級之基本授課時數情形-以「系(所)」統計.xlsx`／`工作表1`，`d3a7be3208279c2efabab9bb4f43df720c3a1afea22337d80c76ec8b405df87d`。20,497 筆個別列、11 欄。
- 教育部第二次具名表 `第二次/教20-1.專任教師實際授課時數大於規定職級之基本授課時數情形-以「系(所)」統計.xlsx`／`工作表3`，`5517c7a6696078f843f024e55e5b5916a2f24bc3b358ac73b2d509094d5b81e5`。20,497 筆、11 欄；與第一次具名表依序逐格相同，11 欄各 0 差。兩份雖資料等值，檔案與工作表版本仍不同。
- 教育部第一次與第二次各有 `1.xlsx`／`Sheet1`，SHA-256 分別 `32ed40fc44a93f85a9e58de4a0759bac71e2c5c6cd732984d31338e821382749`、`a1cf595cb17aebfac99257fd175804265f03a730f0a14a3a90bcfdd041a2551e`。兩版 8,749 筆彙整列逐格相同；以具名來源七欄鍵（年、期、校碼、校名、系碼、系名、職級）把四原因「是」逐項計數，8,749 鍵 × 四原因與 `1.xlsx` 全等，差異 0；原因總數依序 2,110／17,909／5,107／0。`1.xlsx` 可作獨立對照候選，不以其替代 20,497 原列的來源追溯。

教育部具名來源的原因儲存型態只有「是」或空白，四欄非空數依序 2,110／17,909／5,107／0；多個個別列可屬同一系所職級。候選業務轉換為逐「是」計 1、空白計 0，再按七欄鍵加總成 8,749 群、每群四原因，共 34,996 目標列。是否授權此缺值語意及聚合鍵，見 [決策紀錄](decision-record.md)。技職司是 5,456 個已計數來源列，含四個「助教」列；若全納入，展開為 21,824 目標列。

## 舊匯入與正式目標

- 舊入口 `ImportExcel/OpenData/Teacher/FrmRegularTeacherTeachingHoursGreaterThanRules.cs`：讀入 `CreateRegularTeacherTeachingHoursGreaterThanRulesCommand`，查學校、年期、職級與系所，過濾非四職級；`Reason.cs` 對四原因使用 `decimal.Parse`；`BatchInsertRegularTeacherTeachingHoursGreaterThanRulesCommand.cs` 每來源列展成四原因、`serial_number=1`、`ACTIVE=N`，DataTable 欄位叫 `hours` 且型別 decimal。舊 `ContractRank.cs` 將講師映為 `Instructor`。
- 助教舊路徑可由三段原始程式核查：`ImportExcel/OpenDataInputModel/Shared/ContractRank.cs` 的 `TransferToId` 把「助教」辨為 `Teaching Assistant`；`ImportExcel/OpenDataInputModel/Teacher/SirdRegularTeacherTeachingHoursGreaterThanRules/Entity/RegularTeacherTeachingHoursGreaterThanRules.cs` 的 `IsCollectionScope()` 只列教授、副教授、助理教授、講師；`.../Command/CreateRegularTeacherTeachingHoursGreaterThanRulesCommand.cs` 在範圍外回傳 `null`，入口 `FrmRegularTeacherTeachingHoursGreaterThanRules.cs` 只把非 null 列加入報告。因此助教四來源列不會進舊 bulk insert。此既有行為是裁定依據，尚未自動成為新 CLI 的排除授權。
- 正式目標 `dbo.sird_regular_teacher_teaching_hours_greater_then_rules` 並無 `hours`：實際欄位為 `count int NOT NULL`，另有 `rpt_seq int IDENTITY` PK、`serial_number int`、`period_key/data_source/university_key/isced_id varchar(12)`、`department_name varchar(150)`、`class varchar(30)`、`reasons varchar(2)`、`active varchar(1)`、`trx_date varchar(19)`、`trx_user varchar(12)`、`trx_user_serial_key int`，全欄非空。唯一鍵為 `(serial_number,period_key,data_source,university_key,isced_id,department_name,class,reasons)`；無 default、FK、check。`Docs/ERD/HEIP_114_PRODUCTION/tables/sird_regular_teacher_teaching_hours_greater_then_rules.md` 靜態快照同樣記載 `count int`；正式 schema 為本次實查，優先於舊程式 DataTable。
- 正式 `113/2` period key `00001F02B421`、`114/1` key `00002090C5F2`。這兩期既存 `MOE` 34,996 列（8,749 群 × 4）、`TVEDB` 21,796 列（5,449 群 × 4），均 `ACTIVE=Y`、`serial_number=1`。正式 `class` 使用 `Prof`、`Associate Prof`、`Assistant Prof`、`Lecturer`；`Teaching Assistant` 不在這兩期既存列。`OPENDATA_T_SIRD_ACTUAL_TEACHING_MORE_THAN_BASIC_TEACH_HOURS_REPORT_VIEW` 以 `SUM(COUNT)` 依原因彙整，排除 `Teaching Assistant`。view 對帳屬衍生報表驗收，不能以 raw 對帳代替。
- 既存 `MOE` 校碼 `0007` 有 408 原始列使用 `IS_OLD=Y` 舊校鍵；重匯須以校碼及歷史鍵查重，不得只以現行鍵的唯一索引判定可新增。

## 原件與正式既存差異

比較使用年、期、來源、校碼、系碼、系名、職級、原因；`varchar` 中文由資料庫連線的 CP950 bytes 還原後比較。原件值未改寫，以下均為唯讀對照。

- 技職司 5,456 群對正式 5,449 群：原件嚴格全鍵相同 5,440 群，四原因計數全部一致；來源獨有 16 群、正式獨有 9 群。九對系名表示差異中，七群是來源尾隨空白（兩個系名位置：一群與六群），兩群是 `料` 與 `料` 字形差異；其餘鍵與四值一致。使用者已核准系名**只去頭尾空白**，不改字形或文字；來源七列／七群受 trim 影響，教育部來源無頭尾空白系名。trim 後仍有兩個字形不同的來源群，依正式嚴格自然鍵會形成八筆新原因列，可能讓衍生 view 對同一邏輯系所出現兩組表示；隔離 SQL 驗收須量測此效果，不得擅自把 `料` 轉成 `料`。
- 技職司來源另外七列不在正式既存：四列助教（兩校、兩期；四原因合計 0／5／0／2，展開會有 16 列），三列校碼 `1148` 大漢技術學院、系碼原文 `退場學校`（113 下；四原因合計 0／4／0／0，展開會有 12 列）。正式 `SYS_B_UNIVERSITY` 的 `1148` 為現行啟用參照，故「正式沒有」不足以推出應排除。源列包括同一系碼、不同系名，若只用系碼聚合會錯合。
- 教育部 8,749 群對正式 8,749 群：嚴格全鍵相同 8,736 群，四原因計數全同；來源 13 群獨有校碼 `1195`，正式 13 群獨有 `1085`，其餘系碼、系名、職級與四值逐項相同。差異全在 113 下，共涉及原件 63 個個別列、四原因合計 0／63／63／0，展開 52 個目標列。兩碼均有不同且 `ACTIVE=Y, IS_OLD=N` 的正式學校參照。114 上來源已用 `1085`。教19 第二次來源 113 下也用 `1085`，但只構成跨報表旁證，不授權教20-1 改碼。
- 對 13 群，現有證據未找到「1195 必須改寫為 1085」的獨立官方**代碼對照**。馬偕醫學大學校方的[更名公告](https://www.mmc.edu.tw/xmdoc/cont?sid=0P078322720607769676&xsmsid=0O268676950752036440)可確認 114 學年度起更名，卻不指定教20-1 的 113 下應使用 1085；校方[114 上學生數表](https://academic.mmu.edu.tw/images/1141%E5%AD%B8%E7%94%9F%E4%BA%BA%E6%95%B8%E7%B5%B1%E8%A8%88%E8%A1%A8%28%E7%B6%B2%E9%A0%81%E7%94%A8%29.pdf)仍標 `1195`。因此不能由更名或正式既存值自動推定改碼。

## 邊界

本 Gate 1 只確立候選與差異。未建立 JSON mapping、前處理、Behavior RED、CLI、隔離 SQL 驗收或正式匯入。`inventory.json` 與 migration 看板未更新。下一關須先依 [決策紀錄](decision-record.md)完成會改變值或列命運的裁定。
