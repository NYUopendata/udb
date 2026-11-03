# 教17 Gate 4 本機隔離 SQL 驗收

狀態：**Gate 4 主 agent 審查通過；Gate 5 收尾另見[交接](handoff.md)**。正式 `HEIP_114_PRODUCTION` 只執行 schema、期間、學校參照 SELECT，正式寫入 0。隔離 SQL 位於本機 `127.0.0.1:14352`，容器 `udb-acceptance-teacher12-20261012`，限六個 `IPWEB_TEACHER17_*_20261012` 新建 allowlist 資料庫。隔離驗收不代表正式資料已匯入。

## 來源與 schema

核定 11410 人事室獨立平面原件 SHA-256 `797f3eb2b172044d58103fb6ddaaaed8e54e3eb69b67fef5ecf22c80b9ef0149`，驗收後未變；Python 正規化平面 SHA-256 `57cbcc5ce3a24919e343d61c73db4c445b66647c42413257932f0919ba41e565`。獨立 oracle 直接讀原件，與 Python 平面第 2–201 列九欄共 **1,800 格零差**；與真 CLI JSON 的原始欄 **1,800 格**、目標欄 **1,800 格**零差。113 下／114 上各 100 列；唯一「部分完成」為 `partially_finished`。JSON 預覽 `written=0`、`committable=false`。

[schema 比對](evidence/gate4-schema-comparison.json)以正式 `sys.columns`、唯一鍵欄序、兩個期間及 101 筆學校參照快照，逐一核對六個隔離庫：目標表 12 欄與正式型別、長度、nullable、identity、collation 相同，唯一鍵欄序相同；現行校鍵 100 個，另含來源校碼 1036 的舊校鍵。正式期間鍵為 `113/下=00001F02B421`、`114/上=00002090C5F2`。隔離庫的 index 名稱因命名空間不同而不同，鍵欄與唯一性相同。

## 真 CLI 與 SQL 情境

[逐案機器紀錄](evidence/gate4-replay-summary.json)記錄各案的資料列雜湊、ACTIVE 計數、identity、CLI exit／totals、問題 CSV 固定七欄和本機檔案位置；完整逐列 JSON 與 CSV 僅在 `/tmp/udb-teacher17-gate4/`，不提交逐校原值。

| 情境 | 驗收結果 |
| --- | --- |
| 首匯 | 空庫寫入 200；逐來源列比對期間、來源、現行校鍵、三欄業務值、`ACTIVE=N` 與稽核欄；identity 唯一 |
| 同值重匯 | 200 筆 ignored、0 寫入；全表雜湊與 identity 不變 |
| 既存 Y | 預置 200 筆 `ACTIVE=Y`；200 ignored，稽核欄、雜湊與 identity 全不變 |
| 部分補列 | 預置 100 筆 Y；忽略 100、補入 100 筆 N；最終 200 筆逐值相同 |
| 三欄既存異值 | 來源原列 2–4 各造成「是否調整／支給數額／協議狀態」一筆衝突；exit 2、三筆 CSV 含原列、欄位、原值、衝突鍵、既存值；既存 3 筆不變。第一案也證實正式唯一鍵含 adjustment 時仍按較窄業務鍵拒絕異旗標 |
| 舊校鍵 | 校碼 1036 舊鍵 `0000000D0E24` 的兩期既存與現行鍵衝突；exit 2、原列 88–89 兩筆 CSV，既存不變 |
| manifest、來源重鍵、錯枚舉 | 各 exit 2、各一筆七欄 CSV；來源重鍵指出原列 3，錯枚舉指出原列 2；目標庫 200 筆不變 |
| 缺參照且同列錯枚舉 | 暫時移除隔離庫校碼 1001 的現行參照，原列 2 同時設錯旗標；真 CLI 一次列出「學校代碼」及「是否調整」兩欄問題，exit 2；資料列不變，參照隨後恢復並再次通過 schema 比對 |
| 真 SQL 約束故障 | 預置一筆 Y，再加本地 CHECK 限制使 bulk insert 失敗；exit 2、問題 CSV；原有一筆完整不變，無任何半批新增 |
| 故障後重試 | 移除本地 CHECK 後，忽略預置的一筆 Y、寫入其餘 199 筆；最終 200 筆逐值相同 |

約束故障前 `rpt_seq` identity `last_value=1`，失敗回滾後資料仍為同一筆、`last_value=2`；identity 配號不隨交易回滾。成功重試後 `last_value=201`，200 筆 `rpt_seq` 均唯一。這是本地 SQL Server 實測，不把 identity 連續性列為契約。

## 命令與界限

可重現的 [bootstrap](oracle/bootstrap_gate4.py)、[逐案 replay](oracle/replay_gate4.py)與[schema 比對](oracle/verify_gate4_schema.py)均寫明 allowlist；[命令與摘要](evidence/gate4-run-summary.json)記錄退出碼與來源／平面雜湊。Replay 每案透過真公開 `teacher-academic-research-adjustment import --target json|mssql` 路徑執行，僅子程序環境變數傳本機隔離庫連線資訊，證據不儲存憑證。所有問題 CSV 有固定七欄；無法歸屬原始列的 manifest／SQL 錯誤允許原列空白。

本次隔離驗收未執行正式資料寫入、正式重匯或部署。Gate 5 收尾經主 agent 放行，結果另見交接與清單。

Gate 4 檢查時發現並修正兩項公開路徑缺口：Importer 原本遇參照缺失即提早拒絕，現在會先合併同列可判定的業務格問題；一般例外問題欄名原本合寫 `database/source/manifest`，現在依階段寫 `source`、`manifest` 或 `database`。真 CLI 的 manifest 與 SQL 故障 CSV 已驗分類；受影響套件重新執行，Release solution build exit 0、0 error，教17 targeted **52/52**、全部 unit **1,713/1,713**、architecture **37/37**。命令、TRX SHA 與退出碼見[執行摘要](evidence/gate4-run-summary.json)。
