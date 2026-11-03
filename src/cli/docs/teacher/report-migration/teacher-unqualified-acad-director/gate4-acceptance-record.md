# 教12 Gate 4 隔離 SQL 驗收

狀態：隔離重播通過，待主 agent 審查。[最終機器證據](evidence/gate4-evidence.json)、[重播程式](../../../../tools/acceptance/verify_teacher_unqualified_acad_director_mssql_acceptance.py)、`evidence/gate4-final-run.log`／`.exit`、`evidence/gate4-final-hashes.txt` 保留。初次重播的 `gate4-initial-evidence.json`／`gate4-initial-run.log`／`.exit`／`gate4-initial-hashes.txt` 亦保留；最終重播增加既存全欄與 CHECK 故障原因斷言，並覆寫 `gate4-evidence.json`。正式 `HEIP_114_PRODUCTION` 僅 SELECT，寫入 0；本紀錄不表示正式匯入。

獨立 openpyxl oracle 直接讀兩份核定平面原件，對共用 Python normalized XLSX 比對 23 資料列與表頭共 200 格，0 差。CLI `--target json` 對 23 原列的八格、原列號與目標校鍵、單位、備註逐列相符，0 寫入。來源 SHA 與鎖定契約一致。

正式唯讀快照與 5 個專屬隔離庫的目標表逐欄比對：14 欄、主鍵加唯一鍵共 6 個索引欄位、`Chinese_Taiwan_Stroke_CI_AS` 定序相符。隔離參照表承載本批 14 個正式來源主檔校碼／校鍵快照；每碼唯一。正式 114 `MOE` 既存 23 列僅作對照，未複製為首匯基準。

| 情境 | 隔離結果 |
| --- | --- |
| 全新首匯 | 23 written、`SEQ_RPT` 0→23；獨立 oracle 核對 23 列的正式自然鍵、12 項欄值與固定欄共 276 項，業務鍵 23 個各為唯一 12 位十六進位字串 |
| 保留既存重匯 | 23 ignored、0 written；全表 digest 與 `SEQ_RPT` 前後相同 |
| 部分既存 | 2 列原有 `ACTIVE=Y` 依自然鍵比較匯入前後完整 14 欄（含 identity、業務鍵與稽核欄），逐欄不變；補 21 列 `ACTIVE=N`；`SEQ_RPT` 2→23；全 23 列再核對 oracle |
| 空備註異值 | 一筆隔離既存 `COMMENT=NULL` 對本批 `''`，整批 23 rejected、0 written；全表 digest 與序號不變 |
| 非空備註異值 | 一筆隔離既存非空 COMMENT 改為其他文字，整批 23 rejected、0 written；全表 digest 與序號不變 |
| 真 SQL 故障／重試 | 隔離目標表加入拒絕 114 新列的 `CK_T12_FAIL`，23 列 rolled_back、0 written；結果原因含 SQL Server 回報的該 CHECK 約束名稱，全表與 `SEQ_RPT` 不變；移除 CHECK 後 retry 23 written、序號 0→23，獨立 oracle 再核對 |

SQL `UNIT_NAME varchar(200)` 以 `CONVERT(varbinary(200), UNIT_NAME)` 讀回、嚴格 Big5 解碼，再與原件字面及重新編碼 bytes 比對；23 列最大 24 bytes，未發生字元替換。`COMMENT nvarchar(200)` 字面核對：13 個真空白均為 `''`，10 個非空文字逐字相符。首匯、部分既存與故障後重試皆完成上述 SQL 值核對。正式庫技職 11 列原有 `COMMENT=NULL` 的差異仍保留為正式唯讀事實。

隔離 SQL Server 容器為 `udb-acceptance-teacher12-20261012`，五個資料庫名稱與 schema 快照見機器證據。正式來源主檔與目標表快照只透過 SELECT 取得；驗收腳本不對正式連線執行 DDL、DML 或 commit。
