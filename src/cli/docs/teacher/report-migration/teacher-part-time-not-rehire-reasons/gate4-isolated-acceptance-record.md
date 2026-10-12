# 教16 Gate 4 隔離驗收紀錄

## 範圍與權限

- 核定來源：114 年獨立平面檔 `教16.兼任教師不予再聘理由.xlsx`，SHA-256 `b7ff9ca17cad678b7268f5c42666fe54524cad7a7972960cfc9a536ae05cf8b9`；原件只讀。
- 正式庫 `HEIP_114_PRODUCTION` 僅用 SELECT 取得 schema、校碼參照及 114 MOE 既存快照；正式寫入 0。實際 INSERT 與故障注入只作用於本機 `127.0.0.1:14352` 七個新建 `IPWEB_TEACHER16_*_20261012` allowlist 庫。
- 這是隔離驗收。正式庫目前 0007 舊鍵 `0000000A4983` 有 18 筆，現行鍵為 `00001820B2E6`；依核定守衛，對正式庫執行新 CLI 將整批拒絕，正式資料更正另案。

## Schema 與原件對帳

- 正式表 11 欄；七個隔離庫的欄位型別、長度、NULL、identity、collation 與唯一鍵結構逐項相等；索引只容許名稱不同。正式參照共 149 列，隔離庫逐列相等。見 `evidence/gate4-schema-summary.json`。
- 原件 147 校 × 24 欄與公告對應欄 3,528 格零差（Gate 1）；獨立原件 oracle 直接讀 Excel，不依賴 normalization mapping 或 CLI，核原件→CLI JSON 2,646 展開列、21,168 個 target 欄值，零差；JSON `existingConflictCheck=not_run`、`committable=false`。再核 JSON/原件→隔離 SQL 2,646 個業務鍵及對應人數、技術欄位，理由人數總和 9,480，零差。見 `evidence/gate4-replay-summary.json`。

## 隔離 SQL 情境

| 情境 | 結果 |
| --- | --- |
| 空庫首匯、同值重匯 | 先寫入 2,646 列，再忽略 2,646 列；資料快照相等 |
| 全數既存 `ACTIVE=Y` | 忽略 2,646 列，`Y` 仍為 2,646 |
| 既存半數 | 忽略 1,323、補寫 1,323；既存 `Y` 保留，新列 `N` |
| 既存同鍵異值 | 出具 CSV，整批拒絕；前後資料 SHA 相等 |
| 0007 舊鍵預置 | 18 列舊鍵預置，CSV 含舊鍵、現行鍵、既存 18 筆；整批拒絕，資料快照相等 |
| SQL CHECK 故障與重試 | 故障時 CSV 記錄交易錯誤且 0 列留下；移除故障後重試寫入 2,646 列 |

- 來源衍生測資：同檔 5 個欄值/總計問題均輸出 UTF-8 CSV；來源重鍵、總計不等另測；各案資料庫前後 SHA 相等。`--error-output` 指向目錄時於匯入前拒絕，資料庫仍為空。見 `evidence/gate4-negative-summary.json`。衍生測資與完整 CLI JSON 留在 `/tmp/udb-teacher16-gate4`，未納入 Git。

## Gate 3 後必要補丁複核

- 初次 Gate 3 放行後，CLI 加入錯誤清單輸出預檢：進入匯入器／交易前先寫空 CSV；若後續有驗證或交易錯誤，覆寫為完整問題清單。此變更另以單元測試與 Gate 4 實際不可寫路徑、後續錯誤清單覆寫及零寫入驗證。
- 補丁後 build exit 0；targeted 41/41，TRX SHA-256 `8e33733dc86c029fd6796a87ea8911de06aeb74bcf05454892bc1094b1d74e02`；full unit 1622/1622，`0eb31e3bf04eed429085aeb7e00b0e0590ab228b0af9a33cb6962dee5f53367d`；architecture 37/37，`27a4c01354b0d779d7c840052b1c270b5dd7f728e3ac9b78a1ffc37a5329d23e`。Gate 3 真 CLI 預覽 SHA-256 `d0c9ebecf26539c70a4624e08500cbb09f851353ae8d66f0cb1d3d3c19bf085b`，重跑後未變。見 `evidence/gate3-run-summary.json`。

## 證據

- `oracle/bootstrap_gate4.py`、`oracle/verify_gate4_schema.py`、`oracle/replay_gate4.py`、`oracle/negative_gate4.py`。
- `evidence/gate4-schema-summary.json` SHA-256 `664e9280dcb46270cadaf0bbcb460a36e38a0b846d6d925f574978e4df6e9b89`。
- `evidence/gate4-replay-summary.json` SHA-256 `f071472bd3c08d0fd380699fef549fa01c132bce22868aef10ad55e51f742ee1`。
- `evidence/gate4-negative-summary.json` SHA-256 `64abf277b8973a184cdb1e2ecc898fa99641e2fbfd0774e7938766985bed4aeb`。

Gate 4 完成，待主 agent 審查；尚未進 Gate 5、commit、push 或正式資料更正。

## Gate 4 identity 複核補充

後置唯讀 identity 與錯誤 CSV 逐格審查見 `gate4-identity-review-supplement.md`、`evidence/gate4-identity-supplement.json`。原始 Gate 4 未記 identity 的歷史前後值，補充文件明示此證據限制。
