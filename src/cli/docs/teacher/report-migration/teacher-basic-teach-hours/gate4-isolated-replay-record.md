# 教19 Gate 4 隔離 SQL 驗收紀錄

狀態：**已完成隔離驗收，待主 agent 審查**。正式資料庫全程 SELECT only，正式寫入數 0；未 commit、未推送、未發布。隔離資料庫未清除或重建。環境見[環境標識](evidence/gate4-environment.json)：正式 catalog `HEIP_114_PRODUCTION`，隔離端為既有本機 SQL container `udb-acceptance-teacher12-20261012` 的 `127.0.0.1:14352`；連線憑證只在子程序環境傳遞，不存證據。

## 來源、schema 與逐值 oracle

[bootstrap 程式](oracle/bootstrap_gate4.py)先以正式庫唯讀查目標 11 欄、`hours decimal(10,2)`、identity、唯一業務鍵、兩個期間、149 校碼的 151 筆相關參照及既存 1,176 列。七個 allowlist 新資料庫皆由正式 schema 和既存列建立；每份 [bootstrap 回條](evidence/gate4-bootstrap-main.json)有相同正式既存 SHA-256 `f06d88dd90dc8979e431fff29c3cac1c7cf0a6305a52f44f3df96682ff899b83`，保留原 `rpt_seq`、ACTIVE 與稽核欄。七庫建成後再唯讀查 [schema/index 鍵完全相符](evidence/gate4-schema-parity.json)。同目錄 `gate4-bootstrap-{partial,diff,oldkey,incomplete,doublekey,fault}.json` 為其餘回條。

[獨立原件 oracle](oracle/verify_gate4_oracle.py)直接用 openpyxl 讀核定技職司原始 `教19` 第 6–152 列及教育部第二次 `工作表2` 第 2–150 列，不匯入 JSON mapping 或共用 normalizer。逐原列對 Python 平面，再走真公開 CLI `--target json` 逐欄對原列、四職級及期間／現行校鍵：[逐格證據](evidence/gate4-original-flat-json-oracle.json)顯示技職 147×10＝1,470 原格、588 筆 JSON 目標 ×8 欄＝4,704 欄；教育部 149×8＝1,192 原格、596 筆 JSON 目標 ×8 欄＝4,768 欄，差異均 0，預覽寫入 0。

隔離 MAIN 先後真執行兩來源 `--target mssql`，原始 [命令與本機 log 雜湊](evidence/gate4-main-import-commands.json)留存；技職 `written=4, ignored=584`，教育部 `written=4, ignored=592`。按原始 Excel 各列四值獨立比對 [隔離 SQL v2 的 1,184 筆、9,472 個欄位判定](evidence/gate4-main-sql-oracle-v2.json)：差異 0；正式既存 1,176 筆整列 SHA 與原 snapshot 相同，含 ACTIVE、稽核與 identity。八個判定依序為 `serial_number`、`period_key`、`data_source`、參照校碼、`class`、`hours`、`active`、`university_key`；`0007` 舊鍵的最後一欄依核定政策要求保留舊值，其餘既存與新增列要求現行校鍵。新列恰為 TVEDB `1148`、MOE `1R04` 各四職級，均 `ACTIVE=N`；MOE `0007` 八筆舊鍵的公開 CLI 狀態為 `ignored_legacy_key`，原 identity、ACTIVE=Y 及稽核保持。各來源及補缺／故障重試的逐值 [事後核對](evidence/gate4-scenario-postconditions.json)均差異 0。

原 SQL oracle 首次只累計每列四個明示欄，得 4,736；追加期間、來源、參照校碼、校鍵／ACTIVE 判定後，改為每列八項。第一次產物曾被覆寫，現存 [`gate4-main-sql-oracle.json`](evidence/gate4-main-sql-oracle.json) 是覆寫後 9,472 版本，不能當作原始 4,736 檔的留存。[4,736 檔](evidence/gate4-main-sql-oracle-v1-reconstructed.json)明示為依相同靜態結果重建的歷史副本，非原始執行檔；[覆寫後副本](evidence/gate4-main-sql-oracle-9472-prereview.json)也保留。主審指定的新檔名 [v2 唯讀重播](evidence/gate4-main-sql-oracle-v2.json)以當前腳本 SHA `b7b4c24534e27633ba2db6551eb4b4035e08f136dfd247cff32f8d0bcc068041` 執行，輸出 SHA `bcd65e68bcc936ac65a673a27fe8c6b7b91eea385f2df4793b180a8a22fa8efd`。此審查修正沒有清庫或寫正式庫。

## 重匯、拒絕、回滾與重試

[九個隔離情境](evidence/gate4-cases.json)由 [replay_gate4_cases.py](oracle/replay_gate4_cases.py)執行；每案記錄原命令、退出碼、stdout/stderr/問題 CSV SHA、前後列數及完整列快照雜湊。本機原始 log 與完整逐列 JSON 保留於 `/tmp/udb-teacher19-gate4/`，未將逐校值或憑證寫進 Git 證據。錯誤 CSV 的來源列皆驗有完整 MOE 八欄原列；SQL 系統錯誤是零來源列問題。

| 情境 | 結果 |
| --- | --- |
| MAIN 兩來源同值重匯 | 技職忽略 588、教育部忽略 596，寫入 0；整列快照及 identity 計數器不變 |
| 完整校期群組缺失 | 隔離 PARTIAL 移除一組四職級；教育部補入該組及 `1R04`，寫入 8、忽略 588；596 筆 MOE 值逐筆吻合原件 |
| 既存異值／現行鍵缺一職級 | 各整批 exit 2，資料列快照不變 |
| `0007` 舊鍵異值／舊鍵與現行鍵並存 | 各整批 exit 2，資料列快照不變 |
| 真 SQL 約束故障 | 新 `Lecturer` 插入觸發隔離表 CHECK，exit 2；原 1,176 筆完整列快照不變，無部分新增 |
| 解除故障後重試 | 寫入 `1R04` 四列、忽略 592；MOE 596 筆值逐筆吻合原件 |

SQL Server identity 計數器在失敗 bulk insert 時由 `8120` 前進至 `8124`，但交易回滾後表中 1,176 筆與既存 `rpt_seq` 完全不變；重試新增列使用後續 identity，屬資料庫 identity 的正常非交易性行為。拒絕情境沒有清庫重跑或更改來源值。正式匯入、view 驗收與發布仍不在 Gate 4 範圍。

[產物來源核對](evidence/gate4-artifact-provenance.json)列 19 個 Gate 4 證據檔的 SHA 與執行命令，回查 13 次公開 CLI 原始 stdout/stderr/CSV 的本機檔雜湊全部吻合。[可重播環境與七庫 schema v2](evidence/gate4-environment-schema-v2.json)使用獨立腳本唯讀重查，取代早期 inline 檢查輸出的敘述權威；早期檔仍保留為歷史。
