# 教12 Gate 2 Expected Graph

狀態：Expected，依 [Gate 1 鎖定契約](contract-candidate.md) 建立；尚非 Observed Graph 或驗收結果。

```mermaid
flowchart TD
  T[技職核定平面原件 11 列] --> MT[JSON mapping T]
  H[高教核定平面原件 12 列] --> MH[JSON mapping H]
  MT --> PY[共用 Python 正規化]
  MH --> PY
  PY --> F[兩份約定平面 XLSX<br/>轉換報告與 SHA manifest<br/>23 原列追溯]
  F --> E[CLI teacher-unqualified-acad-director import<br/>兩份 file + manifest + config]
  E --> V[Validate<br/>來源鎖定、sheet、8 欄、11+12 列]
  V --> B[ApplyBusinessRules<br/>校碼唯一參照、三類主管轉碼<br/>空備註成空字串、來源重鍵拒絕]
  B --> S[ShapeTarget<br/>23 raw、MOE、serial 1、HAVE_DATA Y<br/>新列 ACTIVE N]
  S --> P[PrepareWrite<br/>正式自然鍵、同值忽略／異值拒絕]
  P --> J{target}
  J --> Q[JSON 預覽<br/>零寫入]
  J --> SQL[單一隔離 SQL 交易<br/>只補缺列、rollback/retry]
  Q --> R[ProjectResult<br/>23 原列命運及 issues]
  SQL --> R
```

| 節點 | 預期界線 |
| --- | --- |
| Python | 只做格式核對與列映射；任何來源版本／sheet／表頭不符不得產出有效產物，不處理重匯或備註語意 |
| CLI Validate | 只讀產物、mapping、manifest 與報告；核對兩份已鎖來源 SHA、產物雜湊和原列；不解析原始 Excel |
| ApplyBusinessRules | 任一校碼失效／歧義、未知主管類別、空單位、來源重鍵則整批拒絕；不留首列 |
| PrepareWrite | 同值比較 COMMENT 字面、serial、HAVE_DATA；既存 ACTIVE 與稽核欄不參與比較；異值整批拒絕 |
| Commit | 新列 ACTIVE=N，同值忽略既存全欄不變；真 SQL 故障完整 rollback，既存與 SEQ_RPT 不變 |
| ProjectResult | JSON 不得標成 written；忽略、拒絕、回滾列帶原始八格與原因，23 列命運守恆 |

Gate 2 的 RED 測試須驗來源與格式、空備註、三類轉碼、來源內及跨來源重鍵、非 114／錯校碼／空單位、重匯同值／異值、manifest 原列映射／產物 SHA 與結果追溯。`T12_RED_C01` 只驗 command dispatch；artifact 邊界負責內容驗證。共用 Python 對兩份原件的正規化是前處理證據，既有工具通過不構成 CLI 功能 RED。Gate 4 才用獨立原件 oracle 驗隔離 SQL。
