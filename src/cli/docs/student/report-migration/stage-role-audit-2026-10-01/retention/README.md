# 學16職責修正

contract0.3.0／QA先review，formalred14fail，相容性controls保留。freshRoslyn26pipelines／182bindings／semantic0errors；本family角色透過code與contract review，wrapper數量不是自動批准。

```mermaid
flowchart LR
  A[ReadSource Effect] --> V[Validate Pure]
  V --> R[Apply Effect：來源學校＋typed數值]
  R --> S[Shape Pure：學制碼＋STUDB＋目標列]
  S --> P[Prepare Pure：audit與placeholder]
  P --> C[Commit Effect：單一port／transaction]
  C --> O[Project Pure]
  R --> Q[Period resolver → QueryService → readonly DTO]
```

| 差異節點 | before | 預期及after |
|---|---|---|
| Rules／Shape | Rules直接new target、Shapewrapper | accepted-school sourcegrain，Shape擁有五種targetprojection |
| ValueParser | publicreport-onlynumeric入口 | stageprivate；無新engine／helper |
| Period resolver | business直接Dapper | QueryService／DTO、SQL原樣，reporterror維持 |
| RPT_SEQ | 每runlocalindex碰非identityPK | SQLadapter沿existingallocatedSEQcheckedkey−1；JSON不變 |
| count bounds | 超界decimal.ToInt32漏UnexpectedImportError | InvalidCount含sourceRow/field，late-row零write |
| HeaderMapBuilder | ReadSource與Validate共用 | 必要既有alias recognition，無business／target邏輯，保留 |

完整green786CLI／84Python／build0；真實147→301，兩輪DB602／17欄／五numeric桶／continuouskeysSEQ、actualfailedBulk共同rollback及duplicateperiodfailstop零write皆PASS。正式reference尚未提供，來源衍生149校fixture不升格正式碼驗收；[審查板](../audit-board.md)仍逐family重審，其餘未升格。正式reference NOT_RUN。

可重跑的independent oracle：`verify-acceptance.py --workdir <packet-workdir> [--db <isolated-db> --server <server> --user <user>]`。DB讀取使用環境SQLCMDPASSWORD；不包含secret。來源／normalized／before及afterplan／reference snapshot由本輪暫存資料夾提供，原檔不提交。
