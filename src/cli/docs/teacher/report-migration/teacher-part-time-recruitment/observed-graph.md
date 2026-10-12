# 教15 Observed Graph

狀態：2026-10-12 Gate 3 實作觀察，待主 agent 審查。對照[Expected Graph](expected-graph.md)。

```mermaid
flowchart LR
    A[114 人事室核定原件] --> B[normalization-moe.json]
    B --> C[共用 normalize_excel.py]
    C --> D[normalized XLSX + report + manifest]
    D --> E[TeacherPartTimeRecruitmentCommand]
    E --> F[ContractBoundary + Importer]
    F --> G[DapperUniversityQueryService: 現行校鍵]
    G --> H[六種 situation/major_job 目標列]
    H --> I[JSON preview: conflict not_run, committable false]
    H --> J[SqlPersistence: 舊鍵守衛→既存比對→新增/commit]
    F --> K[問題 CSV + 整批拒絕]
    J --> K
```

| Expected 節點 | Observed 對照 |
| --- | --- |
| 核定原件→共用正規化 | Gate 2 原件 147×11 格零差，manifest 與報告來源列及雜湊核對 |
| CLI 契約 | 僅接受 normalized XLSX、manifest、mapping 與 `--error-output`；SHA、列界線、表頭及報告逐項驗證 |
| 驗證與展開 | 六欄非負 int32、來源重鍵、唯一現行校鍵；每校六筆，保留零 |
| JSON | 147 校→882 筆，`existingConflictCheck=not_run`、`committable=false`、`written=0`；正式庫校參照 SELECT only |
| SQL | `SqlTeacherPartTimeRecruitmentPersistence` 交易內讀舊鍵衝突／既存，異值拒絕，同值保留，新增 N；Gate 4 真 SQL 隔離驗收尚未執行 |
| 問題清單 | UTF-8 CSV 原列／校碼／欄名／原值／原因，輸入錯誤先寫清單；Gate 3 單元測試通過，Gate 4 來源變異實測待辦 |

與 Expected Graph 的設計節點相符；本圖只代表程式路徑及 Gate 3 已執行事實，尚不代表隔離 SQL 或正式資料寫入驗收。
