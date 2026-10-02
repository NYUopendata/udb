# STAT 休學／退學職責修正

兩份 contract 0.2.0 先完成 QA 與獨立 review，正式可編譯 red 55 件中 32 項失敗、23 項相容控制通過，再填充既有泛型 Seed stages。fresh Roslyn 26 pipelines／182 bindings、semantic 0 errors；独立架構 gate PASS 後完整 CLI 844、Python 90、build 0 errors。

```mermaid
flowchart LR
 R[ReadSource Effect] --> V[Validate Pure]
 V --> A[Apply Effect：來源系所與性別／typed counts]
 A --> S[Shape Pure：17／13明細＋校級彙總]
 S --> P[Prepare Pure：audit／placeholder／單一plan]
 P --> C[Commit Effect：兩表／同一transaction] --> O[Project Pure]
 A --> Q[Period resolver → readonly QueryService／DTO]
```

| 差異節點 | 修正前 | 修正後 |
|---|---|---|
| Rules／Shape | Rules 已展開明細，Shape 只包裝 | Rules 維持一筆來源粒度；Shape 保留全部 factors、零值、status 與順序 |
| 校級彙總 | Prepare group／sum | Shape 擁有第二集合與原始 ordinal 分組排序；Prepare 只投影 |
| public parser／period SQL | 額外 business 入口、business 直接 Dapper | stage 私有解析；既有 QueryService pattern 與 readonly DTO，SQL 語意不變 |
| RPT_SEQ | 每次從 0 起算，第二輪 PK 失敗 | 同 transaction 使用既有 SEQ_RPT 配置、checked key−1；兩 DataTables 成功建立才第一 Bulk |
| 數值 | subtotal 可能溢位／繞過 mismatch | Int64 計算保留 signed Int32 count；校級彙總超界於 Shape 結束 |
| Schema | model／DataTable nullable 與 DDL 不符 | 明細 DEPARTMENT_ID／COUNT／CLASS／IDENTITY_STATUS，彙總 COUNT 完整對齊 |

來源 148 校全涵蓋於 150 校 fixture，raw 與 normalized 逐 28 欄字面相同；完整修正前後 write plan（含 metadata）相同。獨立 source oracle 比對所有明細與彙總、四表 DDL／model／DataTable 22/19 與 21/18 欄、兩輪 DB 全欄與 keys／SEQ。

| 報表 | 來源列 | 每輪明細／彙總 | 兩輪總筆數／SEQ |
|---|---:|---:|---:|
| 休學 | 18,986 | 322,762／25,330 | 696,184 |
| 退學 | 38,989 | 506,857／39,039 | 1,091,792 |

實際第二 Bulk CHECK 失敗：第一 Bulk 與兩次 SEQ 配置共同回滾。重複 period lookup：休學 18,986／退學 19,447 issues，無 Prepare／Commit。負向前後兩表完整快照與 SEQ 完全相同。正式 reference **NOT_RUN**；本批使用使用者授權的來源衍生 fixture。其他學生報表仍逐項審查。

重現：`capture-db.py --database <db> --kind suspend|dropout --output <export-dir>` 唯讀匯出，認證由 SQLCMDPASSWORD 環境提供。`verify-acceptance.py --workdir <profile-workdir> --kind suspend|dropout --db-export-dir <export-dir> --schema-probe-dir <probe-dir>` 使用 stdlib 串流全資料比對；canonical DDL 從 repo 讀取。SchemaProbe 針對四個既有 model／DataTables 的 CreateDetail／CreateUniversity 反射空集合；預設 Create 相容性已另驗。TRX_DATE 真實 DB 驗格式，固定 clock 的欄值由單元測試驗證。

[最終獨立審查 PASS](../../../../../../../plan/reviews/migration-batch-closeout/2026-10-01-stat-status-role-second-agent-review.md)，無未解決 finding；其餘22個 pipeline 與正式 reference 驗收仍維持待辦。
