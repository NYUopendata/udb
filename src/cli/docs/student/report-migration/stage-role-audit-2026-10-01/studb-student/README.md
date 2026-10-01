# STUDB在學生統計角色審查

原泛型Seed七stage，Importer只有delegation；每school八source program人數保留原school grain。

```mermaid
flowchart LR
 R[Read Effect] --> V[Validate Pure：結構]
 V --> A[Apply Effect：private year／原TypeDescriptor／readonly university／source headers counts]
 A --> S[Shape Pure：八固定code對應與展列／真target容量]
 S --> P[Prepare Pure：技術key與audit] --> C[Commit Effect：wide checked sequence／原transaction] --> O[Project Pure]
 A -.-> Q[既有readonly University port]
 classDef fixed fill:#d1fae5,stroke:#059669
 class V,A,S,C fixed
```

三既有實作檔最小修正：typed year positive移Apply第一private，保InvalidYear原message/nullrow/Year；CLI originalpositive input文法早拒保持。原ProgramCount單fieldEducationSystemId改SourceHeader，Rules保存八來源名稱/typedcounts，Shape才原固定D/MR/MT/4R/4T/2R/2T/5對應与school-major八列，零列不省、沒有新DTOcopy。Shape真DataSource/UniversityKey/生成EducationSystemId12容量，FieldTooLong row/field、Prepare前停，不truncate/NFKC。原Rules localTypeDescriptor signed/hex0x與&h/trimquotes再whitespace/blankmissingheadercell0、不負count限制/不subtotalrewrite保持，missingSchool優先於badcount原lookupfirstcontrol。既有University query的RIGHTpadID參數、ACTIVE、key+nameprojection/noTOP/noORDER/QueryFirstOrDefault、resolverTrim/empty維持；無新helper/port/engine/學位lookup/mock。原allocator adapter privatewide hex−1 checkedInt32/nonnegative/fullDataTablebeforeBulk，legalkeys1..2147483648，noMAXrepair；bootstrap NOW>MAX且新首RPT_SEQ=oldNOW。

Design PASS→25compiled19Assertred6controls→fill→必要build62既有warnings0err/focused50Unit5integration4functional/freshRoslyn3compile0err/37pipeline259bindings/student26/182/accounting11/77→獨立architecture/toolPASS→CLI1501/Python170/fullbuild0w0e→新isolatedDB驗收。Raw643440與147×12lexical/Year114保持；Before/after各wholeJSON1176、各two-run2352，全13schema/model/DataTable/probe/allfields、8numeric buckets、1062zero rows/SEQ2352 PASS。Degree原legacyfixed，不需要HEIP/GIVE_GEGREE對照或模擬。

7實際negative：BulkCHECK、missingSchool、unavailableSchool、trueLateallocatoroverflow、原CLI year0、lateInvalidInteger、lateShapeUniversityKey13；target/schema/SYSSEQ完整三hash回復，overflow臨時NOW2147483647比同fixture再還原2352。LateShape僅隔離reference暫擴nvarchar13，完整149school及nvarchar12DDL復原，CHECK0/readinessNOW2352>MAX2351。正式SchoolSQL NOT_RUN、Linuxfulllegacy沿COE；下一休學逐項SOP。

[QA](contract-qa.md)、[pins](source-manifest.json)、[red](compiled-red.json)、[驗收](acceptance-facts.json)、[schema](schema-facts.json)、[validation](validation-facts.json)。[verify-acceptance.py](verify-acceptance.py)唯讀完整XML/JSON/DB，4工具反例PASS，count grammar只限pin來源numeric（不是runtime TypeDescriptor完整grammar替身）；[capture-db.py](capture-db.py)可唯讀重查。

LateShape測試fixture的UniversityKey原為reference nvarchar12 composite clustered PK，與target varchar12分開核；最初直接ALTER被PK阻止未改資料，resume暫移PK/擴nvarchar13測source最後row148，再finally完整149rows、原nvarchar12schema、原UNIVERSITY_KEY＋UNIVERSITY_SERIAL_KEY ASC clusteredPK bytefacts回復。修正過測試fixture還原type後針對該case重播PASS，六其它已PASS案例不重跑，no runtime schema/query extension。
