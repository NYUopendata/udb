# 教14 Gate4 隔離 SQL 重播紀錄

狀態：待主 agent 審查；未進 Gate5。

## 權限與環境

- 正式 `HEIP_114_PRODUCTION` 僅執行 `SELECT` 讀取 schema、索引、現行校鍵與 114 年既存教14摘要；正式寫入 0。
- SQL 寫入只在 `127.0.0.1:14352` 本機容器新建的五個 `IPWEB_TEACHER14_*_20261012` allowlist 隔離庫。每庫以正式欄位 metadata 建 11 欄表、identity PK 與相同五欄 unique business key，並載入核定原件 100 校的參照。`gate4-schema-summary.json` 逐庫比較正式與隔離 schema 11 欄及 PK/unique 結構，差異 0。
- 首次重播的七案執行成功，寫摘要時因 `pymssql` 將 identity metadata 回傳為 bytes 而序列化失敗；修正摘要轉型後，刪除並重建**本次專用**五庫，再完整重播並產生下述最終證據。

## 原件至隔離 SQL

- 再驗核定原件 SHA `bc5b6389e6fdc025fc1ae8ad8b37d70a80593b6a71d1e305ad94f1a7319903bb` → Python 平面檔 100 列、900 個資料格，差異 0；manifest、報告及原列映射均核對。
- 真 CLI JSON preview 對獨立原件 oracle，100 原列／900 格、300 目標列／2400 格逐格差異 0；`MOE`，regular/vocational/research 各 100 列，合計 427/76/1。
- 本機首匯前 0 列、後 300 列，300 筆 `ACTIVE=N`；300 筆重匯同值忽略，count、全列雜湊及 identity 不變。隔離庫預置 300 筆 `ACTIVE=Y` 再重匯，同值忽略且全列保持。預置 150 筆 `Y` 後補入 150 筆 `N`。300 列逐業務鍵對原件 oracle 比對成功。
- 預置 1 筆既存異值：CLI exit 2、整批拒絕，前後 count/hash/identity 不變。
- 真 SQL `CHECK` 故障：CLI exit 2、`rolled_back=300`、前後 count 0 且全列 hash 不變；identity 由空值至 3，反映 SQL Server 已耗號但資料回滾。移除本地故障約束後重試，寫入 300 列，identity 至 303。
- 四個完整 300 列隔離庫再次核對全列 11 欄 schema、唯一 `rpt_seq`、五欄業務鍵與 count、`ACTIVE`、`trx_user=Robot`、`trx_user_serial_key=1`、`trx_date` 精確 `yyyy/MM/dd HH:mm:ss` 格式，合計 regular 427、vocational 76、research 1；共 1200 列，差異 0。
- 由核定平面檔衍生的合成負例逐一進公開 CLI：來源重鍵、空白、非整數、負數、int32 溢位、小計不符六案均 exit 2；重鍵指出原列 2、3，其餘指出原列 2 與對應欄名（職技人員、教師、研究人員或小計），隔離庫前後 300 列的 count/hash/identity 不變。摘要只記診斷列號與欄名，不收完整原列。這六份修改過的平面檔僅供拒絕測試，不主張為核定原件或獨立來源比對。

## 審查索引

- 可重播程式：`oracle/bootstrap_gate4.py`、`oracle/replay_gate4.py`、`oracle/negative_gate4.py`、`oracle/verify_gate4_schema.py`、`oracle/verify_gate4_state.py`。
- 正式與隔離 schema 比對：`evidence/gate4-schema-summary.json`，SHA-256 `8b0638cce01147cd5d4a083a27a0b26ea94c6d4e0f8d827a78dfcdd8b0fc2774`；五個 `evidence/gate4-bootstrap-*.json` 留建庫 metadata 與空庫初態。
- 原件→Python 再驗：`evidence/gate4-original-flat-recheck.json`，SHA-256 `eb6b0d9bb84cd9143679fcaed76ab3f468eded2488826cb2a274234b3a5cb03b`。
- 七案前後 count/hash/identity、CLI exit/status/總數及 stdout SHA：`evidence/gate4-replay-summary.json`，SHA-256 `e035b007df0159498f735323b04940958d917573d5fc4a011deacf511e4fcdb9`。
- 六個合成拒絕案前後 count/hash/identity、診斷列號/欄名與 stdout SHA：`evidence/gate4-negative-summary.json`，SHA-256 `782d39f85574632b14d40f0ef9ed63556f122c1cb397d806a6185f30d7e8239e`。
- SQL 逐列 11 欄核查：`evidence/gate4-state-summary.json`，SHA-256 `f7a2ad84fe94e68d0b0d9c9c30c8b18563b10c2ef070f37156fa0b31aa18038c`。
- 完整 CLI stdout 與合成 XLSX 保留於本機 `/tmp/udb-teacher14-gate4/`；受版控證據只收摘要及雜湊，不收完整 raw、資料庫憑證或 TRX。
