# 教13 Gate 4 Observed Graph

狀態：隔離 SQL 驗收已執行，待主 agent 審查；事實與限制見 [驗收紀錄](gate4-acceptance-record.md)。

```mermaid
flowchart TD
  A[114 兩司原件 198 列] --> O[獨立原件 oracle: 2,178 原格、792 目標列]
  A --> P[兩份 JSON mapping + 共用 Python]
  P --> F[normalized XLSX + manifest + report]
  F --> C[CLI 匯入命令]
  O --> V[逐原列與逐欄比較]
  C --> J[JSON 792 ready、零寫入]
  J --> V
  C --> S[隔離 SQL 五個專屬資料庫]
  S --> V
  S --> R[首匯/重匯/補列/異值/重鍵/故障回滾重試]
  R --> E[前後列數、全列 SHA、ACTIVE、SEQ_RPT]
```

Expected 的 `PrepareWrite` 在 SQL 交易內查既存自然鍵；本次以五個獨立隔離庫分別驗首匯重匯、部分補列、異值拒絕、既存重鍵拒絕與實際 SQL constraint 故障。JSON 預覽只顯示 `ready`，不把它解讀成既存比對結果。完整對帳與參照子集模擬限制見 [Gate 4 驗收紀錄](gate4-acceptance-record.md)。
