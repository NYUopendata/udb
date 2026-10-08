# 教11 Gate 2 Expected Graph

狀態：**Expected，尚未填充實作**。依 [Gate 1 鎖定契約](contract-candidate.md) 描述預期路徑；本圖不是 Observed Graph 或資料驗收結果。

```mermaid
flowchart TD
  T[技職司主檔 219 列] --> MT[JSON mapping T]
  H[高教司主檔 222 列] --> MH[JSON mapping H]
  C[高教司修正檔 6 列] --> MC[JSON mapping C]
  MT --> PY[共用 Python<br/>只核結構與攤平]
  MH --> PY
  MC --> PY
  PY --> F[三份平面 XLSX<br/>轉換報告與 SHA manifest<br/>447 原列完整追溯]
  F --> E[公開 CLI teacher-nonregular-count import<br/>三份 file + manifest + config]
  E --> V[Validate<br/>SHA、sheet、13 欄、列範圍]
  V --> B[ApplyBusinessRules<br/>1125 覆蓋、1085 新增、1195 排除<br/>數值與類別驗證]
  B --> S[ShapeTarget<br/>441 raw、MOE、三類代碼<br/>比率二位 AwayFromZero]
  S --> P[PrepareWrite<br/>來源主檔唯一 key、同源碰撞<br/>既存同鍵同值／異值]
  P --> J{target}
  J --> Q[JSON preview<br/>零寫入]
  J --> SQL[單一 SQL 交易<br/>同值忽略、缺鍵新增<br/>失敗 rollback/retry]
  Q --> R[ProjectResult<br/>447 原列命運及 issues]
  SQL --> R
```

| 節點 | 預期失敗界線 |
| --- | --- |
| Python | 任一核定來源 sheet、表頭、範圍或結構不符即不產有效該來源產物；不執行 1195 排除或修正覆蓋 |
| CLI Validate | 缺任一份平面產物、manifest、mapping，來源 SHA 或產物／欄序不符時整批拒絕，零寫入 |
| ApplyBusinessRules | 三份共 447 原列；3 個 1125 舊列 `superseded`、3 個 1195 列 `excluded` 並完整保留原列；其餘 441 列形成候選。未核定修正鍵、未知類別、無效數值整批拒絕 |
| PrepareWrite | 來源主檔缺失／歧義、自然鍵碰撞或同鍵異值整批拒絕；現有 `ACTIVE=Y` 的同值列可忽略且不改其欄位 |
| Commit | 僅缺鍵寫入、`SEQ_RPT` 與 insert 同交易；真 SQL 失敗完整回滾、既存及業務序號不變 |
| ProjectResult | JSON 預覽不得標已寫入；被覆蓋、排除、忽略、拒絕與回滾列帶來源、原列、13 格及原因；原列命運守恆 |

`TeacherNonRegularCountCommandTests.T11_RED_C*` 驗公開 CLI 入口接收三份約定產物並在錯格式時不呼叫 importer。`TeacherNonRegularCountContractTests.T11_RED_*` 對照來源鎖定／錯格式拒絕、修正與排除、比率、重匯同值／異值及 issues。`test_teacher_nonregular_count_normalization.py` 驗既有共用 normalizer 對三份 mapping 的原列保存，屬回歸控制而非新功能 RED。Gate 4 才以獨立原件 oracle 驗隔離 SQL。
