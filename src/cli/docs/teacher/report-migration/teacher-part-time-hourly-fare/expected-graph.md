# 教13 Gate 2 Expected Graph

狀態：Expected；依 [Gate 1 鎖定契約](contract-candidate.md) 建立。尚非 Observed Graph 或資料驗收結果。

```mermaid
flowchart TD
  T[技職司後續平面原件 114 列] --> MT[JSON mapping TVEDB]
  H[高教司後續平面原件 84 列] --> MH[JSON mapping HEDB]
  MT --> PY[共用 Python 正規化]
  MH --> PY
  PY --> F[兩份約定平面 XLSX<br/>轉換報告與 manifest<br/>198 原列一對一追溯]
  F --> E[CLI teacher-part-time-hourly-fare import<br/>兩份 file + manifest + config]
  E --> V[Validate<br/>來源與四種 SHA、198 原列映射<br/>11 欄、114 上學期]
  V --> B[ApplyBusinessRules<br/>期間與校碼參照、日夜/旗標/日期<br/>錯薪額與來源重鍵整批拒絕]
  B --> S[ShapeTarget<br/>198 列展開 792 職級列<br/>HEDB/TVEDB、HAVE_DATA Y]
  S --> P[PrepareWrite<br/>五欄業務鍵<br/>同值忽略、異值整批拒絕]
  P --> J{target}
  J --> Q[JSON 預覽<br/>零寫入]
  J --> SQL[單一隔離 SQL 交易<br/>新列 ACTIVE N、rollback/retry]
  Q --> R[ProjectResult<br/>198 原列及 792 職級列命運]
  SQL --> R
```

| 節點 | 預期界線 |
| --- | --- |
| Python | 對兩份原件以 mapping 明定工作表、表頭及資料範圍，只作結構保留與列映射；不變更日期、旗標或薪額語意 |
| CLI Validate | 核對來源、mapping、平面產物、轉換報告 SHA，198 原列一對一映射；不重新解析原始 Excel |
| ApplyBusinessRules | 參照歧義／失效、錯日期、空白／非整數薪額與來源業務鍵重複均整批拒絕；保留原列與欄位資訊 |
| ShapeTarget | 一來源列固定四職級；日期依字面月日位數轉民國；技職 `-` 保留，高教「是／否」轉 Y/N |
| PrepareWrite | 依 `(PeriodKey, DataSource, UniversityKey, Timings, Rank)` 查既存；旗標／日期／薪額同值忽略，異值整批拒絕；ACTIVE 不參與比較 |
| Commit | 新列 ACTIVE=N、既存全欄不變；真 SQL 故障完整 rollback 與保留既存下 retry |
| ProjectResult | JSON 只預覽不得標為 written；逐來源列、職級列、錯誤列可追溯，來源列命運守恆 |

Gate 2 RED 行為測試應涵蓋兩份來源與 manifest、四職級展開、日夜與旗標、日期格式和超長、薪額錯誤、來源重鍵、既存同值／異值及原列追溯。命令邊界另測兩份 normalized XLSX＋manifest＋config 可送進 import delegate，以及原始 `.xls`、缺 manifest、缺一來源在呼叫 delegate 前明確拒絕。共用 Python 前處理通過屬正規化證據，不代替 CLI Behavior RED。Gate 4 再用獨立原件 oracle 驗 CLI JSON 與隔離 SQL。
