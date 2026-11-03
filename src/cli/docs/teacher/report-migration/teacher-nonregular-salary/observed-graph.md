# 教10 Gate 3 Observed Graph

狀態：**JSON 預覽 GREEN；SQL 寫入尚未隔離驗收**。對照 [Expected Graph](expected-graph.md) 與 [Gate 1 契約](contract-candidate.md)。本圖只記已實際執行的路徑；SQL 節點雖已實作，仍待後續隔離庫寫入、重匯、rollback/retry 與逐格 oracle。

```mermaid
flowchart TD
  TV[TVEDB 核定原件<br/>SHA e192…8e8]
  HE[HEDB 核定修訂原件<br/>SHA bee5…43bf]
  MAP[兩份來源專用 JSON mapping<br/>三層 merged header 精確比對]
  PY[共用 Python normalization<br/>技職宣告略過第 5–6 列]
  ART[平面 XLSX + manifest + validation report<br/>技職 119 列／高教 148 列]
  CLI[公開 teacher-nonregular-salary import<br/>檔案/hash/原件格/列號驗證]
  BIZ[四職級形狀與學校來源主檔解析<br/>技職逐格 0→無；高教原字 無]
  JSON[--target json：兩來源各 exit 0<br/>476 + 592 ready，issues 0]
  REF[本機隔離庫 206 校來源主檔複本<br/>前後狀態相同]
  SQL[--target mssql 已接交易／序號／bulk insert<br/>尚未執行隔離 SQL 驗收]
  TV --> MAP
  HE --> MAP
  MAP --> PY --> ART --> CLI --> BIZ --> JSON
  REF --> BIZ
  BIZ -.待 Gate 4.-> SQL
```

## 觀測事實

- 原件保持核定 SHA；Python 在兩來源各產生一份平面 XLSX、manifest、validation report。技職 manifest 的原件列範圍 `7–125`、119 列，`skippedRows` 記第 5／6 列原值及原因；高教範圍 `5–152`、148 列且不宣告 skip。兩份平面資料 checksum 與原件資料 checksum 相等，CLI 再核對原件格、平面格、來源／mapping／報告／平面檔雜湊。
- Gate 2 mapping 的三層表頭候選把合併儲存格的展開值留空；第一次真原件執行回 `HeaderRowNotFound`。Gate 3 依核定原件 OpenXML 第 2–4 列的**實際展開值**修正兩份 `sourceHeaders`；原件 SHA、欄序、來源與數值語意不變。Gate 2 RED 快照保持原樣。
- 公開 CLI JSON 預覽用 `IPWEB_TEACHER_CLASS_HOUR_20261008` 本機隔離庫的 206 校來源主檔複本。TVEDB exit 0，119 原列／476 ready；HEDB exit 0，148 原列／592 ready；兩者 `issues=0`、stderr 空。技職 JSON `businessTransformations` 有 390 個逐格 0→`無` 紀錄，保留原件列號、職級、欄位及原值。隔離庫在兩次預覽前後均為 206 校、1 筆序號列、無教10目標表；無資料庫寫入。
- C# 單元 29/29、Python 教10 3/3、教9未宣告 skip 回歸 6/6、architecture 37/37 通過。正式庫只使用 Gate 1 已留存的**唯讀** schema／參照／raw 證據；本 Gate 未對正式庫寫入或重查。

## 尚未驗證

`--target mssql` 的一來源一交易、實際表結構寫入、既存欄值差異、0007 新 key 8 筆、完整重匯、部分既存、異常來源批與逐列錯誤、SQL 故障 rollback/retry，以及 1068 筆目標欄逐格獨立 oracle，均待隔離庫驗收。JSON 預覽的 `ready` 計數不等同 SQL 已寫入筆數。
