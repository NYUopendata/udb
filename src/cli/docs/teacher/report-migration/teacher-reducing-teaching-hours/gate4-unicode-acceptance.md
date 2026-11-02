# 教21-1 Gate 4 Unicode 隔離驗收

狀態：**114_UNICODE_ISOLATED_RAW_PASS_FORMAL_SCHEMA_PENDING**；主 agent 已審查本機 Unicode 隔離驗收並獨立核對 14 個情境的證據 SHA，未見失配。正式 `HEIP_114_PRODUCTION` schema 仍為 `varchar(150)`，正式 raw 未寫入、DDL 未執行。使用者裁定來源系名逐字保留，故先前 `varchar` 隔離庫的 48 筆字形差保留為[未通過證據](gate4-blocked-status.md)，不與本次新建 `nvarchar(150)` 隔離庫混為同一驗收。

## 來源、schema 與獨立 oracle

核定原件 SHA、4,208/7,404 原列與全部八原因來源欄由 [獨立原件 oracle](oracle/verify_original.py) 直接讀 Excel；識別及文字欄精確相等，只在時數與技職小計允許 `≤10^-12` 的浮點表示差，逐格證據 `/tmp/udb-teacher21-gate3/gate4-oracle.json`。TVEDB 33,664 原因列／36,128.20 時，MOE 59,232 原因列／64,084.39 時。

[新隔離庫 bootstrap](oracle/bootstrap_gate4.py)只從正式庫 SELECT metadata、兩筆有效期間及 151 筆學校參照，在本機 `127.0.0.1:14352` 新建 `IPWEB_TEACHER21_U*_20261013` allowlist 庫。正式與 UMAIN 均為 14 欄、相同八欄唯一鍵、`rpt_seq IDENTITY`、`hours decimal(10,2)`；唯一刻意差異為 `department_name varchar(150)`→`nvarchar(150)`，`sys.columns.max_length=300`。完整 metadata `/tmp/udb-teacher21-gate3/gate4-unicode-schema-comparison.json`。正式全表以 Unicode 投影後的唯一鍵 collision groups 為 0；本次完整來源 92,896 列實際建立 Unicode 唯一索引並寫入成功，沒有來源鍵碰撞。正式 view 依賴及輸出型別變動另見[正式 schema 草案](formal-unicode-schema-plan.md)。

公開 CLI 在 SQL transaction 寫入前驗 `department_name nvarchar(150)`；舊 `varchar` MAIN 庫的真 CLI 命令 exit 2 並拒絕，原有 92,896 筆全表 SHA 前後不變。此是追加設計變更，測試與 RED/GREEN 見[設計紀錄](gate4-unicode-design-change.md)。所有 SQL runner 先驗 host `127.0.0.1,14352` 與 allowlist catalog；正式庫只作 SELECT。首輪舊 `varchar` 庫的兩次匯入在 runner 加入 guard 前執行，其時間順序保留於[舊庫紀錄](gate4-blocked-status.md)。

[獨立 SQL oracle](oracle/verify_sql.py)從原件直接生成 92,896 個逐原因預期鍵與值，比對隔離 SQL 的全部八欄唯一鍵、Unicode 系名碼點、時數、ACTIVE、稽核欄和 identity 唯一性。UMAIN 92,896/92,896 逐鍵逐值通過，總時數 100,212.59；原先六列相容字在 SQL 讀回保持原碼點，證據 `/tmp/udb-teacher21-gate3/gate4-unicode-main-sql-oracle.json`。舊 MAIN `varchar` 庫保留原狀。

## 真公開 CLI 與持續既存資料回放

完整逐案 stdout、問題 CSV、exit、隔離 catalog、表列數、時數、SHA 由 [replay runner](oracle/replay_gate4.py) 保存於 `/tmp/udb-teacher21-gate3/gate4-*.{json,csv}`，彙總 `/tmp/udb-teacher21-gate3/gate4-unicode-summary.json`。下表的 `written/ignored` 均為 raw 原因列數，非來源列數。

| 隔離庫／情境 | 真 CLI 與 SQL 結果 |
| --- | --- |
| UMAIN 首匯兩來源 | TVEDB `written=33,664`；MOE `written=59,232`；合計 92,896，`ACTIVE=N`，原件 oracle 全通過。 |
| UMAIN 同值重匯 | TVEDB `ignored=33,664`、MOE `ignored=59,232`、`written=0`；全表含 identity/ACTIVE/audit SHA 前後完全相同。 |
| UOLD 舊校鍵 | 預置 TVEDB 原列 1050 的舊校鍵完整 8 筆 `ACTIVE=Y`；CLI `ignored=8, written=33,656`，SQL oracle 33,664/33,664 通過，舊鍵與八筆 Y 保留。 |
| UPARTIAL 部分既存 | 預置 MOE 原列 2 完整 8 筆 Y；CLI `ignored=8, written=59,224`；SQL oracle 59,232/59,232 通過，8 Y/59,224 N。 |
| UDIFF 異值 | 預置一筆時數異值的完整八原因組；CLI exit 2，CSV 含來源原列、衝突鍵與既存八值；既存 8 筆的完整 SHA 不變。 |
| UINCOMP 缺原因 | 預置僅 7 原因；CLI exit 2、0 寫入，7 筆完整 SHA 不變。 |
| UDUAL 舊/現行雙鍵 | 預置兩組共 16 原因；CLI exit 2、0 寫入，16 筆完整 SHA 不變。 |
| UFAULT 真 SQL 故障 | 預置 8 筆 Y，加入本地 CHECK 後執行完整 MOE 匯入；BulkCopy 觸發約束錯誤，CLI exit 2，資料仍 8 筆且完整 SHA 不變。移除 CHECK 後保留原 8 筆重試：`ignored=8, written=59,224`；SQL oracle 59,232/59,232 通過。 |
| UTRANS 正式既存字形轉型試驗 | 從正式庫唯讀複製六組 48 筆完整既存列至全新 Unicode 隔離庫，保留 identity/ACTIVE/稽核/校鍵；以核定原件逐鍵只修正系名字形，48 筆其餘欄位 SHA 不變。之後兩來源真 CLI 合計 `ignored=48, written=92,848`；SQL oracle 92,896/92,896 通過，48 筆原 identity/ACTIVE/audit 仍保留。 |

UTRANS 展示正式 schema **僅改型別仍不足**：六組 48 筆既存 `varchar` 名稱需要精確來源校對後修復，否則可能新增另一組原字形資料。正式唯讀六組逐原因對比均與來源同值，見 `/tmp/udb-teacher21-gate3/gate4-unicode-formal-six-values.json`；隔離修復與保留證據 `/tmp/udb-teacher21-gate3/gate4-unicode-transition-{copy,repair,historical-preserved,sql-oracle}.json`。正式資料未修正。

## 測試與正式界限

追加 Unicode 變更 RED 為 1 個預期 assertion fail，GREEN 4/4；最後教21 targeted 單元 25/25、Python 2/2、CLI 架構 37/37，完整 log/TRX 在 `/tmp/udb-teacher21-gate3/` 與本地 TestResults；命令、SHA 收錄於彙總及設計紀錄。最後一次正式 SELECT 與 Gate 1 前快照的 113/2、114/1 × MOE/TVEDB 四組 ACTIVE=Y 列數完全一致：30,464／17,520／28,760／16,104，證據 `/tmp/udb-teacher21-gate3/gate4-formal-final-select.json`。

本結果只代表**本機 Unicode 隔離 SQL** 的教21-1 raw 資料驗收。正式 raw 的 `varchar` schema、兩個 view 的輸出型別、既存 48 筆原字形修復、正式 DDL/匯入/部署均未完成；正式變更須另案核准，見[可審查草案](formal-unicode-schema-plan.md)。教21-2 是同源衍生 view，沒有獨立 raw 匯入；本輪尚未驗它的正式輸出。
