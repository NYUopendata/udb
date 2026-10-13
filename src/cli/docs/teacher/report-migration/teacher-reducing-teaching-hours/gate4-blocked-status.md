# 教21-1 Gate 4 舊 varchar 隔離庫差異紀錄

狀態：本紀錄保存原 `varchar` 隔離庫的**未通過結果**。使用者已裁定必須保存所有原字；後續另以全新 `nvarchar(150)` 隔離庫驗收，不覆蓋本紀錄或舊庫。正式庫只執行 SELECT；隔離 SQL 位於本機 `127.0.0.1:14352` 的 `IPWEB_TEACHER21_*_20261013` allowlist 資料庫。

## 已完成的獨立核對

直接用 `openpyxl` 唯讀核定原件、不匯入受驗 mapping/前處理程式的 [oracle](oracle/verify_original.py)，逐來源列核對 Python 平面與 CLI JSON。識別和文字欄逐格完全相等；只允許時數與技職小計的 Excel 數字表示差 `≤10^-12`，每一允差格詳列於 `/tmp/udb-teacher21-gate3/gate4-oracle.json`。TVEDB 4,208 原列／33,664 八原因列、總時數 36,128.20；MOE 7,404 原列／59,232 八原因列、總時數 64,084.39。原件讀值與原 XML 數字文本的表示差分別 66、104 格，MOE 原因格浮點殘差 92 格，識別及文字欄差 0。

[bootstrap](oracle/bootstrap_gate4.py)在正式 `HEIP_114_PRODUCTION` 僅 SELECT schema、正式唯一鍵、期間與學校參照，建立五個全新的本機隔離庫；每庫目標表 14 欄、identity `rpt_seq`、`hours decimal(10,2)`、八欄唯一鍵，複製 2 筆有效期間與 151 筆學校參照（149 個來源現行校碼，另含舊校鍵）。機器紀錄 `/tmp/udb-teacher21-gate3/gate4-bootstrap.json`。

MAIN 隔離庫的真公開 CLI 首匯 TVEDB 33,664、MOE 59,232，合計 92,896 筆，`ACTIVE=N`、總時數 100,212.59；逐次摘要 `/tmp/udb-teacher21-gate3/gate4-main-{tvedb,moe}-first.summary.json`，完整 CLI JSON 留 `/tmp/udb-teacher21-gate3/gate4-main-{tvedb,moe}-first.json`。這兩次首匯在 [replay runner](oracle/replay_gate4.py)加入 `guard_dsn` 前已於明確隔離庫連線執行；guard 是**首匯後**補上的，不能回溯宣稱首匯前已有程式檢查。補後正例允許 `Server=127.0.0.1,14352;Database=IPWEB_TEACHER21_MAIN_20261013`，反例拒絕 production host 及 `HEIP_114_PRODUCTION` catalog；三案機器紀錄 `/tmp/udb-teacher21-gate3/gate4-guard-check.json`。密碼只在子程序環境變數，紀錄未保存。

正式同表 113/2、114/1 的 MOE/TVEDB 四組 `ACTIVE=Y` 列數，Gate 1 前快照與本次 SELECT 後快照均分別為 30,464／17,520／28,760／16,104，未變；後快照在 `/tmp/udb-teacher21-gate3/gate4-formal-after-select.json`。這是 scoped row count 證據，不取代正式寫入稽核。

## 隔離 SQL 字形差異

[直接原件到 SQL 的 oracle](oracle/verify_sql.py)在第一個來源鍵差停下；唯讀 [差異盤點](/tmp/udb-teacher21-gate3/gate4-sql-name-differences.json)比對全部 92,896 筆鍵：92,848 筆鍵完全一致，48 筆（6 原列×8 原因）只有 `department_name` 字形不同，沒有未配對列。具體來源列：

| 來源及原列 | 原件／平面／CLI 系名 | 隔離 SQL 讀值 |
| --- | --- | --- |
| TVEDB 1172、1173、3275、3276 | `半導體材料與製程學士學位學程` | `半導體材料與製程學士學位學程` |
| MOE 1669、5413 | `理工學院大數據科學國際學士班` | `理工學院大數據科學國際學士班` |

涉及 `料→料`、`理→理`、`數→數`。來源字元與 SQL 讀回字元的 code point、每原因列鍵在差異盤點完整保存。使用者再次裁定「字都是保持原字」，不接受這些字形轉換，也不隔離六列作為預設方案。此舊庫的同值重匯、舊鍵、異值、部分新增、真 SQL 故障 rollback 與 retry 均**未驗收**，既存首匯資料保留；後續情境改在全新 Unicode 隔離庫完成。

## 唯讀型別影響查核

碼點為 `料 U+F9BE → 料 U+6599`、`理 U+F9E4 → 理 U+7406`、`數 U+F969 → 數 U+6578`。隔離 SQL 唯讀運算顯示 `NCHAR(63934)` 的 `nvarchar` 位元組 `0xBEF9`，轉為本表 `varchar` 後位元組 `0xAEC6`，再讀回 Unicode 成 `0x9965`（`料`）；相同 `料` 的 `varchar` 位元組亦為 `0xAEC6`。所以差異發生在 `varchar` 編碼轉換，而非本地 `pymssql` 呈現。`Chinese_Taiwan_Stroke_CI_AS` 下兩個 `nvarchar` 值比較不相等；改為 Unicode 欄位可保字形，但正式表 schema/唯一鍵及下游 view 輸出型別須另行評估與核准，現階段未執行 DDL。

正式 `OPENDATA_T_SIRD_REDUCE_TEACHING_HOURS_REPORT_VIEW` 直接將 raw `DEPARTMENT_NAME AS ISCED_NAME` 輸出並參與彙整；目前 ERD 顯示 `ISCED_NAME varchar(150)`。若 raw 改 `nvarchar(150)`，該 view 輸出 metadata 與下游契約可能跟著變動；校級 `OPENDATA_T_SIRD_UNIVERSITY_REDUCE_TEACHING_HOURS_REPORT_VIEW` 不輸出系名，但同源讀 raw。若決議隔離六筆來源列，八原因共 48 筆及其總時數會從 raw/view 扣除，必須明示批次部分接受與隔離列追溯政策；目前未計算或執行此候選方案。
