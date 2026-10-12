# 教15 Gate 3 實作與架構驗證

狀態：**Gate 3 執行完成，待主 agent 審查；尚未進 Gate 4**。來源契約見[鎖定契約](contract-candidate.md)，設計與程式路徑見[Expected Graph](expected-graph.md)／[Observed Graph](observed-graph.md)。正式 `HEIP_114_PRODUCTION` 只有校參照 SELECT，零寫入。

CLI 新增 `teacher-part-time-recruitment` dispatch、命令、邊界、importer 與 SQL 寫入階段。輸入只接受核定 mapping 的 normalized XLSX／manifest／report；核對來源 SHA、平面與報告雜湊、11 欄表頭及來源第 2–148 列。六個數值欄嚴驗非負 SQL int32；校碼查唯一現行參照，六欄展開 `situation=fired/rehired/new × major_job=Y/N`。來源／參照／業務錯誤輸出本機 UTF-8 CSV，欄位 `source_row,university_id,column_name,raw_value,reason`，整批拒絕。SQL 寫入模型依正式目標 12 欄，省略 identity，明確寫 `trx_user`；交易中先查同校碼舊鍵，再比對既存鍵，最後 bulk insert 新增列。

## 真 CLI JSON 預覽與獨立原件對帳

真 CLI `--target json` 在提供 `HEIP_Conn` 的 subprocess environment 後 exit **0**，由正式資料庫只查現行學校參照，產出 **147 原列→882 目標列**、written 0。預覽明示 `existingConflictCheck=not_run`、`committable=false`，`0007` 目標為現行鍵 `00001820B2E6`；正式既存六筆舊鍵會使實際 SQL 寫入整批拒絕，預覽不得視為可提交。首次未提供連線設定時 CLI exit 2、回報缺少 `ConnectionStrings:Opendata`，未讀寫資料；補上只在 subprocess 傳入的設定後成功。完整逐校預覽留在本機忽略的 `evidence/gate3-preview.stdout.json`，命令、exit、stderr 與[連線說明](evidence/gate3-preview-connection-note.txt)保留。

[獨立原件 oracle](oracle/verify_gate3_preview.py)直接讀核定 Excel 與正式校參照 SELECT，不載入 mapping、共用 Python 或受驗 CLI；逐列核對原件 **1,617 格**及目標 **882×9＝7,938 欄位值**，差異 **0**。六組合計為 `fired:Y=7727`、`fired:N=1753`、`rehired:Y=21723`、`rehired:N=9110`、`new:Y=7030`、`new:N=1997`。詳[機器摘要](evidence/gate3-preview-summary.json)。本關未將資料寫入 SQL。

## Build、測試與界線

| 項目 | 結果 |
| --- | --- |
| [Release solution build](evidence/gate3-solution-build.command.json) | exit 0、0 compiler error、51 warning |
| [教15 定向測試](evidence/gate3-targeted.command.json) | **39／39 PASS**，含來源、CSV、SQL 寫入階段及教15診斷單元驗證 |
| [全量 unit](evidence/gate3-unit.command.json) | **1,661／1,661 PASS** |
| [架構測試](evidence/gate3-architecture.command.json) | **37／37 PASS** |

每項完整 stdout／stderr、exit 和本機忽略的 TRX 在同名 `evidence/gate3-*` 檔案。以上 unit 的交易替身只證實控制流程；完整 schema 對照、真 SQL rollback、重匯、0007 衝突及 retry 仍須 Gate 4 本機隔離庫驗收。未做正式匯入、衍生 view 或發布。

主 agent 首輪審查指出非 `import` 動作的診斷殘留「teacher 16」；已改為「teacher 15」，新增定向測試並重跑上表四項驗證，結果為表中最終值。Gate 2 RED 歷史證據保持原狀。各 TRX 雜湊與最終計數見[機器摘要](evidence/gate3-run-summary.json)。
