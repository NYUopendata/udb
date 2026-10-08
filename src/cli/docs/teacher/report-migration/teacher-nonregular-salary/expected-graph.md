# 教10 Gate 2 Expected Graph

狀態：**Expected／RED**。此圖描述核定契約與預期責任，尚非實作或驗收結果。依據 [Gate 1 契約](contract-candidate.md)；節點的輸入、輸出與失敗界線由測試先行鎖定。

```mermaid
flowchart TD
  TV[TVEDB 114 整包 SHA e192…8e8<br/>教10，119 原列 7–125]
  HE[HEDB 114 修訂整包 SHA bee5…43bf<br/>★教10-給校庫 修正，148 原列 5–152]
  MT[TVEDB JSON mapping<br/>表頭後宣告略過 2 說明列]
  MH[HEDB JSON mapping<br/>表頭後不略過]
  PY[共用 Python ReadSource<br/>精確 sheet/表頭，原格及來源列號]
  FLAT[平面 XLSX + 轉換報告 + manifest<br/>TVEDB 原 0 / HEDB 原 無 保留]
  ENTRY[公開 CLI 入口<br/>teacher-nonregular-salary import<br/>--file --manifest --config --target]
  V[CLI Validate<br/>來源與產物 SHA、mapping、sheet、欄、列範圍]
  B[ApplyBusinessRules<br/>分類與數值驗證、來源粒度錯誤]
  S[ShapeTarget<br/>四職級／正式代碼／TVEDB 逐格 0→無]
  P[PrepareWrite<br/>現行來源主檔 key、同源碰撞]
  J{target}
  PRE[JSON preview<br/>無 SQL 寫入]
  SQL[Commit<br/>每來源獨立 invocation 與 SQL transaction]
  RES[ProjectResult<br/>摘要 + 原件列分組 issues]
  TV --> MT --> PY
  HE --> MH --> PY
  PY --> FLAT --> ENTRY --> V --> B --> S --> P --> J
  J --> PRE --> RES
  J --> SQL --> RES
```

## 節點契約

| 節點 | 必須保留或檢查 | 輸出／失敗 |
| --- | --- | --- |
| `ReadSource` | 各 mapping 的原件 SHA、檔名、精確 sheet、三層表頭、14 欄；TVEDB 僅因宣告略過第 5–6 列，高教零略過 | 平面 14 欄、來源列號映射、被略過原列及原因、原值、來源與產物 hash；核定原件不改寫 |
| 公開 `import` 入口 | 必備 `--file <normalized.xlsx>`、`--manifest <manifest.json>`、`--config <mapping.json>`、`--target json\|mssql`；命令以參數轉交 importer；副檔名錯誤、缺 manifest 或 manifest 非 JSON 於資料庫使用前拒絕 | 成功預覽輸出 process JSON、exit 0；格式錯誤非零 exit 且不呼叫 importer |
| `Validate` | TVEDB 起列 7／119 原列、HEDB 起列 5／148 原列；config ID、表頭、範圍、manifest／平面／報告雜湊 | 結構錯誤拒絕單一來源批，零寫入、非零 exit |
| `ApplyBusinessRules` | `專案教學人員`、`專業技術人員`、`專業技術教師`；數字比率已是百分點 | 必填空白、負值、非數字或非法比率 `無` 整來源批拒絕；未知類別只跳原列並列 issues |
| `ShapeTarget` | 一原列四職級 `PROF/AP/Asst Prof/INSTRUCTOR`；`Project/Technical/TechnicalTeacher`；TVEDB 0 每格轉 `無`，HEDB 原字 `無` 留存；數值金額千分位、比率 2 位 AwayFromZero 去尾零 | `YEAR=114`、`DATA_SOURCE=TVEDB/HEDB`、`OFFICIAL_POST=Out` 及固定 raw 欄；保留原值追溯 |
| `PrepareWrite` | 來源主檔現行唯一學校 key；唯一鍵 `(YEAR, DATA_SOURCE, UNIVERSITY_KEY, OFFICIAL_POST, TEACHER_KIND, CONTRACT_RANK)` | 查無／歧義學校只跳原列；`0007` 舊 key 8 筆不抵銷新 key 8 筆 |
| `Commit` | 一來源一 invocation／一 transaction；同鍵忽略，差異回報，只補缺職級；新 key 用 `SEQ_RPT` 配號 | SQL 故障完整 rollback、非零 exit；另一來源已提交交易不受影響；可 retry |
| `ProjectResult` | `totals` 分原列與職級計數；`issues` 以原件列號分組，保留原 14 格、四職級狀態與原因 | 忽略、驗證失敗、回滾列進 issues；正常新增只計摘要；既存原值不更新 |

## RED 測試對應

Python `test_teacher_nonregular_salary_normalization.py` 先驗通用宣告略過、原列追溯、未宣告略過的既有行為。C# `TeacherNonRegularSalaryCommandTests` 的 `T10_RED_C*` 驗公開入口轉交與錯誤格式拒絕；`TeacherNonRegularSalaryContractTests` 的 `T10_RED_*` 驗核定來源、四職級／分類、兩種 `無` 語意、百分點表示、來源批拒絕與逐原列拒絕、重匯差異、0007 key、issues 和 rollback。異常列均為**合成測資**；兩份核定原件的逐格 oracle 與隔離 SQL 驗收屬後續 Gate。
