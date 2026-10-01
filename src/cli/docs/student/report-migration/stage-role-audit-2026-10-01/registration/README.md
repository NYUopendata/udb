# 註冊率三份角色審查

系所／學制／全校三份完整 SOP 已驗收。原 SeedPipeline 七階段、泛型介面保持；來源到目標 1:1 的 Shape 是合法設計，保留同一 Rows reference。

```mermaid
flowchart LR
 R[Read Effect：來源] --> V[Validate Pure：結構] --> A[Apply Effect：private parse／period與校lookup／publication]
 A --> S[Shape Pure：合法1:1]
 S --> P[Prepare Pure：technical projection] --> C[Commit Effect：原transaction及allocated key] --> O[Project Pure]
 A -.-> Q[readonly report QueryDTO／原期間SQL]
 classDef fixed fill:#d1fae5,stroke:#059669
 class A,S,P,C,Q fixed
```

三 public value parser 收回 Apply private；期間查詢經唯讀 QueryService/DTO，原 QuerySingleOrDefault、無 TOP1／ACTIVE／ORDER 與例外政策保留。Count 上界、round 後 decimal10,4 容量及 FEATURES numeric-only HTML decode／escaped UTF-16 容量在 Rules 完成；named entity 與原 quote doubling 保持，沒有 NFKC。Prepare 只做技術投影。Commit 使用原交易分配的 SEQ_RPT key−1：先 Int64 減一再 checked Int32；所有 DataTable 完成後才 Bulk。原每輪從0造成三表 PK collision 已由兩輪驗收確認修復。System FOREIGN_REGISTER_COUNT model int?／DBNull 對齊既有 nullable DDL，業務空值仍0。

Before 真實來源8023→8005（18未公開）、720→720、146→146；before三第二輪均實際 PK failure 且七快照不變。修正後全 lexical 矩陣／ordered JSON／22／20／17欄 schema與DB、两輪16010／1440／292（共17742）、allocated keys與完整SYS_SEQ PASS；全球序號造成各表間隙屬預期。九次 actual Bulk／missing period／duplicate period 負向驗證，七完整 hash 不變，期間完整欄位還原。150校、3期間為隔離 fixture；正式 reference NOT_RUN。

133 successfully compiled formal cases＝53 assertion red＋80 controls；聚焦155、完整 CLI1324／Python146、build0w0e。Fresh Roslyn37／259、學生26／182、會計11／77 control、3 compilation0errors；四 wrapper 為已核合法 College＋Registration3。独立 design／architecture／oracle review PASS，最終 staged review另附。Linux完整legacy未執行，沿既有COE的CLI驗證範圍。

[契約及QA](contract-qa.md)、[來源pins](source-manifests.json)、[compiled red](compiled-red.json)、[完整驗收facts](acceptance-facts.json)、[schema](schema-facts.json)、[測試facts](validation-facts.json)。[verify-acceptance.py](verify-acceptance.py)獨立重播源矩陣／JSON／DB及schema；[capture-db.py](capture-db.py)只讀現況。
