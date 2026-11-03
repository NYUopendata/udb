# 教14 Gate 2 Expected Graph

狀態：Expected，依 [鎖定契約](contract-candidate.md) 建立；尚非 Observed Graph 或資料驗收結果。

```mermaid
flowchart TD
  O[114 人事室核定平面原件<br/>100 校×9 欄] --> M[normalization-moe.json]
  M --> PY[共用 Python 正規化]
  PY --> A[約定平面 XLSX<br/>報告與 manifest<br/>原件 2–101 列對映]
  A --> C[CLI teacher-working-after-retirement import<br/>file + manifest + config]
  C --> V[Validate<br/>四種 SHA、100 原列、9 欄、114 年]
  V --> B[ApplyBusinessRules<br/>校碼參照、四個非負整數<br/>小計=三分項、來源重鍵]
  B --> S[ShapeTarget<br/>100 校→300 職位列<br/>regular/vocational/research]
  S --> P[PrepareWrite<br/>五欄業務鍵<br/>同值忽略、異值拒絕]
  P --> D{target}
  D --> J[JSON 預覽<br/>零寫入]
  D --> SQL[隔離 SQL 單一交易<br/>新增 N、既存 Y 保持<br/>rollback/retry]
  J --> R[ProjectResult<br/>原列與三職位命運]
  SQL --> R
  X[1141208 整包<br/>只作版本對照] -.-> O
```

| 節點 | 預期界線 |
| --- | --- |
| Python | 依 JSON mapping 核對工作表、9 欄與 100 列；只做結構處理與追溯，不改計數業務值 |
| CLI 命令 | 只接受 normalized XLSX＋manifest＋config；原始檔、缺檔、來源 SHA 或列映射不符即拒絕 |
| Validate | 驗四種 SHA、報告成功、第 2–101 列一對一、114 年及精確表頭 |
| ApplyBusinessRules | 校鍵須現行唯一；小計及三分項皆非負整數；小計等於分項和；錯誤保留原列／欄位 |
| ShapeTarget | 每來源列恰三筆，零值也保留；固定 MOE、serial_number 1、regular/vocational/research |
| PrepareWrite | 依 `(serial_number,year,data_source,university_key,position)`；來源重列或既存異值整批拒絕，同值忽略 |
| Commit | 新列 ACTIVE=N，忽略時既存全欄不變；真 SQL 故障完整 rollback 與保留既存下 retry |
| ProjectResult | JSON 預覽不得標成已寫入，來源與三職位列結果可追溯 |

Gate 2 RED 測試須涵蓋命令接收／拒絕、來源與 manifest、三職位與零值、計數錯誤／小計不符、來源重鍵、既存同值／異值及原列追溯。Gate 4 再以獨立原件 oracle 驗 CLI JSON 與隔離 SQL。
