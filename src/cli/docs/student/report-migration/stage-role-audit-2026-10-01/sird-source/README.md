# SIRD參與統計／國際合作／院系學位：職責重審

Contract／QA design gate及獨立 architecture／oracle gate PASS；formal compiled red48（25assertionfail／23controls）後填充。Fresh Roslyn26／182，三compilation0error、wrapper9→7。完整CLI963／Python109／build0warning0error；真實六來源兩輪DB6872／17648／18202，全欄19／14／19、SEQ6872／17648／0，以及actual Bulk rollback／缺學校零寫入PASS。Final staged review PASS，無阻擋finding。

```mermaid
flowchart LR
 R[ReadSource Effect] --> V[Validate Pure]
 V --> A[Rules Effect：來源粒度／parse／readonly lookup]
 A --> S[Shape Pure：參與及合作原4列
院系學位1:1 identity]
 S --> P[Prepare Pure：single plan／audit／placeholder]
 P --> C[Commit Effect：原MAXoffset＋checked
原SEQ策略及transaction] --> O[Project Pure]
 A -.-> X[已修：Rules提前展4target列]
 A -.-> H[已修：public parser→stage private]
 A -.-> U[院系學位僅3name欄NFKC
修復NBSP寫VARCHAR變問號]
 classDef fixed fill:#d1fae5,stroke:#059669
 classDef pending fill:#fef3c7,stroke:#d97706
 class X,H,U fixed
 class C fixed
```

| 報表 | 修改前基準 HEDB／TVEDB | 原DB一輪 | 目標列粒度 | schema |
|---|---:|---:|---|---:|
| Participation | 451／408 | 3436 | Rules1／Shape4 | 19 |
| Cooperation | 1858／348 | 8824 | Rules1／Shape4 | 14 |
| College | 5720／3381 | 9101 | 合法1:1，兩性同列 | 19 |

College baseline逐欄揭露：2系所名／33中文學位CJKcompat glyph bestfit、7英文學位NBSP→?，actualSQLprobe Chinese_Taiwan_Stroke_CI_AS／CP950。此42cell差異先保存，不拿baseline丟資料當正確答案。限定DepartmentName／DegreeChineseName／DegreeEnglishName按原trim或dash後NFKC，rawnormalizedlexical保留；beforewholeplan原值、after僅三欄明示normalize，其他欄exact。schema與source-derived逐欄驗收，不對任意Unicode作VARCHAR可表示保證。

QueryService沿既有report-owned readonlyDTO模式；code/name在同connection依原優先與blankkeyfallback，resolvertrim並map原row／field錯誤。School／master／education／numeric原errororder保留。College沒有SEQallocator，仍SEQ0，不為掃描wrapper造無語意DTOcopy。三nullableprops只infra對齊原DDL，source要求保持。

現在來源由第三次114學生全workbooks六profiles；source-manifests固定currentraw SHA及normalized/checksum，historicalcontractprovenance保持。TVEDBCollege目前14欄，備註optional缺席，HEDB17欄；無data-rowtransform，rawnormalized全lexicalmatrix exact。正式reference NOT_RUN，使用已授權source-derived150學校／既有contractSYSDET與masterfixture；正式SQL到位新DB同source重播。

獨立oracle複審三P2已修：lookup先排序TOP1再判blank key／fallback；College before例外固定repo三欄11轉換、42cell與CP950／collation，after逐值source exact；六manifest逐欄對repo pins，禁止替換來源自改SHA。13個反例tests PASS。實際before DB loss系所名2cell，但after NFKC系所名4cell（另外2個原值可正確入VARCHAR）；兩事實各自保留，Chinese33／English7。

重現：`python verify-acceptance.py --kind participation|cooperation|college --workdir /tmp/student-sird-source-role-20261001`（各kind分開執行）；`capture-db.py`只唯讀擷取。完整事實見source-manifests／acceptance-facts／schema-facts／validation-facts JSON；來源、normalized檔、credentials和DB快照皆留本地不提交。
