# 教10 Gate 4 Observed Graph

狀態：**本機隔離 SQL 驗收完成，待主 agent 審查**。Gate 3 的 [Observed Graph](observed-graph.md) 保留當時只完成 JSON 預覽的歷史狀態；本圖記錄後續實際執行的 SQL 路徑。案例、逐欄 oracle 與原始證據見 [Gate 4 驗收紀錄](gate4-acceptance-record.md)及[證據索引](gate4-evidence.json)。正式庫零寫入。

```mermaid
flowchart TD
  SRC[TVEDB 119 原列與 HEDB 148 原列<br/>兩份核定整包 SHA 維持不變]
  MAP[來源 mapping 與通用 Python<br/>平面 XLSX、manifest、原件列號]
  CLI[公開 teacher-nonregular-salary import<br/>來源、雜湊、sheet、表頭驗證]
  REF[本機正式 schema 與 206 校參照複本]
  BIZ[來源主檔解析與四職級形狀<br/>TVEDB 逐格 0→無；HEDB 保留無]
  JSON[--target json --preview-rows<br/>獨立原件 oracle 逐欄 PASS]
  SQL[--target mssql<br/>每來源一個 SQL transaction]
  FIRST[首匯 TVEDB 476 + HEDB 592<br/>獨立 SQL oracle 逐欄 PASS]
  DUP[全重匯忽略；部分既存補缺<br/>0007 新 key 八筆]
  ERR[數值批拒絕；類別與參照逐列跳過<br/>歧義校參照逐列跳過]
  TX[SQL 故障 rollback/retry<br/>HEDB 已提交後 TVEDB 故障仍保留]
  SRC --> MAP --> CLI --> BIZ
  REF --> BIZ
  BIZ --> JSON
  BIZ --> SQL
  SQL --> FIRST
  SQL --> DUP
  SQL --> ERR
  SQL --> TX
```

結構篡改的三個公開 CLI 案例（來源 SHA、來源 sheet、平面表頭）均在寫入前拒絕；隔離 raw、來源參照與序號 digest 不變。預設 JSON 僅輸出摘要與問題列；含金額的逐列預覽只留本機 `.local`，索引只記 SHA。
