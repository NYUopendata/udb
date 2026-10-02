# 既有四份 SIRD Shape 審查

進修交換、雙聯、就學、延畢：Rules本來來源粒度，Shape本來2／2／4／10，保留可組合泛型Seed及原介面。圖中綠色為本輪已修正責任邊界；關閉證據須以compiled tests、fresh Roslyn、完整來源驗收與獨立final review共同判定。

```mermaid
flowchart LR
 R[ReadSource Effect] --> V[Validate Pure] --> A[Apply Effect：1來源／parse／lookup]
 A --> S[Shape Pure：2／2／4／10]
 S --> P[Prepare Pure：projection／key／audit]
 P --> C[Commit Effect：persistence port] --> O[Project Pure]
 A -.-> H[數值解析：Rules private]
 A -.-> Q[resolver：readonly QueryService／DTO]
 P -.-> M[前三報表target欄映射：Shape]
 S -.-> N[Study科系44列相容字形：僅target NFKC]
 C -.-> E[四checked offset／兩COUNT schema對齊]
 classDef fixed fill:#d1fae5,stroke:#059669
 class H,Q,M,N,E fixed
```

Before八source整體矩陣與全JSON、DB欄位PASS：Exchange23408／Joint8894／Study64044／Delay127810，SEQ224156。production DDL24／26／19／21欄；四before schema probes僅允精確兩deviation：StudyCOUNT model非nullable、DelayCOUNT DataTablenullable。44損失逐列限定before-text-loss-facts.json；After不得沿用丟值例外。sourcepins固定hash／sheet／range／headers／transform/checksum。

[contract／QA](contract-qa.md)與review結果為gate。正式reference資料未提供，沿使用者授權來源fixture驗收，正式Reference NOT_RUN；不變更legacy既有批准差異或其餘九條待審狀態。

正式紅燈133 compiled（26assertfail／107controls），填充後聚焦190 PASS；fresh Roslyn37／259、學生26／182、會計11／77均無semantic errors與會計callgraph變更。CLI1191／Python138／build0w0e；八來源完整矩陣及JSON計畫核對PASS，兩輪四表46816／17788／128088／255620，共448312，24／26／19／21 schema與全欄PASS。實際Bulk與缺少學校／學制／報表主檔16失敗案例及獨立final review另見acceptance-facts與review-process。

重核命令：`python verify-acceptance.py --workdir <evidence-dir>`；先使用`capture-db.py --database IPWEB_SIRD_FOUR_ROLES_20261002 --workdir <evidence-dir> --phase after`唯讀重拍資料／schema／完整SYS_SEQ。SQLCMDPASSWORD由環境注入，不置於命令或產物。保留原sourcepins及四before／after model/DataTable probes；oracle拒絕缺少任一probe或修改pinned source。

Reference inventory：四slice seed union54筆去重為44 unique；bootstrap另有1 shared baseline，實際SYS_SYSTEM_DET snapshot45筆，negative還原核完整45筆，schools150／masters3。正式參照仍NOT_RUN。
