# 教16 Gate 2 Expected Graph

狀態：Expected，依[鎖定契約](contract-candidate.md)建立；尚非 Observed Graph 或資料驗收結果。

```mermaid
flowchart TD
  O[114 人事室核定平面原件<br/>147 校×24 欄] --> M[normalization-moe.json]
  M --> PY[共用 Python 正規化]
  PY --> A[約定平面 XLSX<br/>報告與 manifest<br/>原列 2–148 對應]
  A --> C[CLI teacher-part-time-not-rehire-reasons import<br/>file + manifest + config + error-output]
  C --> V[Validate<br/>來源與產物 SHA、24 表頭、147 原列、114 年]
  V --> B[ApplyBusinessRules<br/>19 個非負 int32、總計=18 理由和<br/>唯一現行校鍵、來源重鍵]
  B --> S[ShapeTarget<br/>147 校→2646 理由列<br/>reasons 1–18，零值保留]
  S --> D{target}
  D --> J[JSON 預覽<br/>零寫入、既存衝突未查<br/>committable=false]
  D --> P[PrepareWrite<br/>業務鍵同值忽略／異值拒絕<br/>同校碼舊鍵衝突拒絕]
  P --> SQL[隔離 SQL 單一交易<br/>新列 N、既存 Y 保持<br/>rollback/retry]
  V --> E[錯誤 CSV<br/>原列／校碼／欄／原值／原因]
  B --> E
  P --> E
  J --> R[ProjectResult<br/>來源列與18理由命運]
  SQL --> R
  X[1141208 公告<br/>只作版本對照] -.-> O
```

| 節點 | 預期界線 |
| --- | --- |
| Python | 依 JSON mapping 核對原件工作表、24 欄與 147 列；只作結構處理與來源追溯，不改理由或總計 |
| CLI 命令 | 僅接收 normalized XLSX、manifest、config 與明確 `--error-output`；原始檔、缺檔、錯格式拒絕 |
| Validate | 驗四種 SHA、報告成功、原列 2–148 一對一、114 年與精確表頭 |
| ApplyBusinessRules | 19 個數字嚴驗、總計等於 18 理由和、校碼對唯一現行參照；收集多筆問題，有錯零寫入 |
| ShapeTarget | 每校恰 18 筆；`reasons='1'`…`'18'`、零值也保留；固定 MOE、serial_number 1 |
| JSON 預覽 | 僅核來源、校碼、數值及展開；`existingConflictCheck=not_run`、`committable=false`，目標列不得標 ready；正式 114 既有 `0007` 舊鍵衝突已知 |
| PrepareWrite | 只在 `mssql` 交易中執行；同業務鍵同值忽略、異值拒絕；同校碼同年度來源舊鍵有任一既存教16列即整批拒絕，CSV 列 old/current key 與筆數 |
| Commit | 新列 ACTIVE=N；忽略既存列時全欄不變；真 SQL 故障完整 rollback，可重試 |
| ProjectResult | 錯誤 CSV 留本機、清單非空整批零寫入；JSON 預覽不宣稱已寫入 |

Gate 2 RED 涵蓋 CLI 接收／拒絕、來源與 manifest、18 理由與零值、數字與總計、來源重鍵、既存同值／異值、舊校鍵衝突與錯誤 CSV。Gate 4 再以獨立原件 oracle 驗 CLI JSON 與隔離 SQL；正式資料庫仍 SELECT only。
