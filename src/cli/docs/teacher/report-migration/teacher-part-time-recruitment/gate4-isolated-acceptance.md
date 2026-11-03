# 教15 Gate 4 隔離資料庫驗收

## 範圍與權限

- 核定原件：114 年人事室 `教15.兼任教師聘任情形.xlsx`，`工作表1` 第 2–148 列；SHA-256 `494c45288f94d18e919ddc801a873b5cb84a4be489531276b4ede23b65a5603c`。
- 正式 `HEIP_114_PRODUCTION` 僅以 SELECT 核 schema、索引、學校參照與既存列；正式寫入 0 次。
- 本機 SQL Server `127.0.0.1:14352` 新建七個明列的 `IPWEB_TEACHER15_{MAIN,YBOOT,PARTIAL,DIFF,OLDKEY,FAULT,SOURCE}_20261012` 隔離庫；未使用教16隔離庫。

## Schema 與原件核對

- 七庫均與正式目標 `dbo.SIRD_PART_TIME_TEACHER_RECRUITMENT` 的 12 欄型別、NULL、identity、collation 和索引語意一致；149 筆學校參照逐列一致，含 `0007` 現行與舊鍵。正式 114 年既存 882 筆僅供比對。
- 原件 147 校 × 11 格（含表頭另 11 格）至 JSON 原值 1617 格；6 分類 × 147 校 = 882 筆、7938 個 JSON 目標欄位，獨立 oracle 零差異。
- SQL 首匯 882 筆逐業務鍵與原件分類、人數相等；總人數 49,340，原件 33 個零值保留；`ACTIVE=N`。`rpt_seq` 882 個唯一值、交易欄符合契約。

## 交易情境

- 首匯：0 → 882，成功 882；同值重匯：忽略 882，列快照與 identity 均不變。
- 既存 Y：預植 882 筆，重匯忽略 882，`ACTIVE=Y` 與 identity 均保持。
- 部分補列：預植 441 筆 Y，忽略 441、補 441 筆 N，最後 882 筆逐值相符。
- 異值：預植 1 筆人數差 1，整批拒絕；來源第 2 列欄名、原值與既存值進 CSV，資料與 identity 不變。
- `0007` 舊鍵：預植舊鍵 `0000000A4983` 六筆，整批拒絕；CSV 同列現行鍵 `00001820B2E6`、舊鍵與「6 筆」，資料與 identity 不變。
- 真 SQL 約束故障：`new` 分類被隔離庫 CHECK 拒絕，整批回滾且 0 列；identity `last_value` 由 NULL 進至 5。移除約束後重試成功 882 筆，最後 identity 887。此間隙是 SQL identity 在失敗交易不回復的觀測事實；未將流水號連續當作契約。
- 來源衍生負例：第 2 列空白、小數、負數、超過 int32 與第 3 列錯年同時輸出 5 筆 CSV 問題；重複學校代碼輸出首次列提示；錯誤清單不可寫入時預檢拒絕。三案皆退出碼 2、隔離庫 0 列、identity 不變。

## 可重現證據

- `oracle/bootstrap_gate4.py` 與 `evidence/gate4-bootstrap-summary.json`：新庫建立與正式 SELECT 快照 SHA。
- `oracle/verify_gate4_schema.py` 與 `evidence/gate4-schema-summary.json`：逐庫 schema／參照相等。
- `oracle/replay_gate4.py` 與 `evidence/gate4-replay-summary.json`：八項 SQL／JSON 情境，包含每次執行前後列 SHA、筆數、`ACTIVE`、identity。
- `oracle/negative_gate4.py` 與 `evidence/gate4-negative-summary.json`：三項來源／預檢負例。
- 完整 CLI stdout、stderr 與 CSV 保留在 `/tmp/udb-teacher15-gate4/`，未納入版本控制；摘要均記 SHA-256。`git diff --check` 通過。

Gate 4 供主 agent 審查；此處未進 Gate 5、未 commit、未 push、未 merge、未 deploy。
