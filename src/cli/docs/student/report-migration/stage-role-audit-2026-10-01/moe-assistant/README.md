# MOE 學17／18／19職責修正（驗收中）

Design gate PASS → compiled red62（17assertionfail／45controls）→填充，focused74unit／22functionalPASS；fresh Roslyn學生26／182 semantic0errors，wrapper12→9。獨立architecture gate PASS後完整CLI890／Python96／build0error，兩來源全欄與實際DB驗收PASS；獨立 final review PASS（[review](../../../../../../../plan/reviews/migration-batch-closeout/2026-10-01-moe-assistant-role-second-agent-review.md)）。

```mermaid
flowchart LR
 R[ReadSource Effect] --> V[Validate Pure]
 V --> A[Apply Effect：來源學校／月數／typedmetrics]
 A --> S[Shape Pure：原順序2／5／12筆]
 S --> P[Prepare Pure：audit／placeholder]
 P --> C[Commit Effect：原SEQ與MAXoffset單transaction] --> O[Project Pure]
 A --> Q[既有readonly school port]
 classDef fixed fill:#d1fae5,stroke:#059669
 class A,S,C fixed
```

| 差異 | 修正前 | 修正後 |
|---|---|---|
| Rules／Shape | Rules直接target展列，Shape只包裝 | Rules來源grain，Shape全部分類展列 |
| Parser | 3public report-only helper | Apply private parsing；Shape private分類tokens |
| 學18storage | decimal合法即可、JSON通過SQL才溢位 | 原rounding後NT／HOUR上限、原row／fieldstructuredfailure |
| RPT_SEQ | offset加法可能wrap | 原MAXoffset／SEQtransaction、checkedInt32，Bulk前完成materialization |
| 學17COUNT | DDLnullable、modelint | infraint?／DBNull，business必填不變 |

完整before雙來源plan／DB294／735／20304及13／16／15欄已保存；currentrawSHA與history分別pin，六manifest具來源與normalizedSHA。使用使用者授權來源衍生reference，正式reference NOT_RUN；當前仍22未關，此批3完成後其餘19逐SOP。

| 報表 | accepted來源HEDB／TVEDB | 每輪target | 兩輪DB／SEQ | schema |
|---|---:|---:|---:|---:|
| 學17 | 74／73 | 294 | 588 | 13 |
| 學18 | 74／73（normalized74含year-onlyaggregate） | 735 | 1470 | 16 |
| 學19 | 888／804 | 20304 | 40608 | 15 |

六profile raw／normalized 7／20／18欄 lexicalmatrix exact（學19只移除核准blankspacers），before／after完整source-derivedorderedwriteplan exact，DB兩輪全部欄位／keys／SEQ通過。三表canonicalDDL exactSQLtype、Unicodebyte length、precision／scale與DataModel／DataTable／actualschema一致。實際CHECK Bulk失敗及缺0001 school各1／1／12個issues均failstop；targets全列與SEQ負向前後SHA相同，temporaryconstraint／schoolACTIVE已還原。TRX_DATE真實DB驗格式，固定clock已由既有unitcontrols驗值。

重現：`capture-db.py --database <isolated-db> --table <one-of-three> --output <profile-dir> --phase <label>`認證走SQLCMDPASSWORD環境，唯讀匯出。`verify-acceptance.py --kind headcount|implementation|salary --workdir <family-workdir>`只使用標準函式庫讀取sourceXML／JSON／canonicalDDL。SchemaProbe建置需既有`AuditCliProject`指向CLI csproj，使用`--model <existingmodel> --table-type <existingDataTable>`，無新增probe能力。
