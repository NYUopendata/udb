# STUDB休學角色審查

原泛型Seed七stage，Importer只有delegation，八counts來源一對一保留。

```mermaid
flowchart LR
 R[Read Effect] --> V[Validate Pure：結構]
 V --> A[Apply Effect：private year invariant／原signed counts／readonly lookup]
 A --> S[Shape Pure：1:1八counts／三key容量12]
 S --> P[Prepare Pure：技術projection] --> C[Commit Effect：wide checked sequence／原transaction] --> O[Project Pure]
 A -.-> Q[既有shared HEIP readonly ID port]
 classDef fixed fill:#d1fae5,stroke:#059669
 class V,A,S,C fixed
```

兩實作檔最小修正：typed year positive從Validate移Apply第一private檢核，保InvalidYear原message/nullrow/Year並在counts/lookup之前；CLI原positive --year公開輸入文法及before-read失敗保持，mixed typed structural-first已明示。Shape保原school-degree一對一flatten八counts，補真實DataSource/UniversityKey/EducationSystemId各12字capacity，FieldTooLong帶row/field、Prepare前停；沒有DTOcopy/NFKC/truncate/subtotalrewrite/negative限制。原Rules localCount CurrentCulture signedInt32 grammar、共用HEIP exactname unsortedTOP1/noACTIVE/原IDtrim/unknownempty不改，無新helper/port/engine。原allocator adapter private wide hex−1 checkedInt32/nonnegative，全DataTable先於Bulk，legal key1..2147483648，無MAXrepair。

Design PASS→27成功compiled、15 Assertred/12 controls→fill→必要build62既有warnings0err、focused40Unit/7integration/4functional、freshRoslyn3compile0err/37pipeline259bindings/student26/182/accounting10/70＋Schoolcontrol1/7→獨立architecture/toolPASS→CLI1528/Python174/fullbuild0w0e→新isolatedDB驗收。原raw SHA643440…及631×13 lexical保持，literal113休學總人數header及兩列merge-anchor materialized headers獨立XML exact、Year113不改；不套用退學typo/alternate決策。Before/after各wholeJSON631、各two-run1262、全17schema/model/DataTable/probe/allfields、8numeric buckets/1893來源小計驗收/SEQ1262 PASS。小計只驗收工具核，不新增runtime invariant。

7實際負向：BulkCHECK、missingSchool、unavailableHEIP、真正lateallocatoroverflow、原CLI year0、lateInvalidInteger、lateShape capacity；全target/schema/SYSSEQ三hash回復，overflow以臨時NOW2147483647基準比較後還原1262。LateShape只在隔離reference暫擴nvarchar13，測完完整DDL＋8rows恢復。另missingdegree全631 JSON空ID成功、zeroDBeffects保原policy。Fullschool149/HEIP8 restore且CHECK0、readinessNOW1262>MAX1261。

[QA](contract-qa.md)、[pins](source-manifest.json)、[red](compiled-red.json)、[驗收](acceptance-facts.json)、[schema](schema-facts.json)、[validation](validation-facts.json)。[verify-acceptance.py](verify-acceptance.py)為唯讀完整XML／JSON／DB核驗，4反例PASS；[capture-db.py](capture-db.py)可唯讀重查。正式HEIPSQL NOT_RUN、Linux完整legacy沿既有COE未跑；此為最後pipeline，前25已各完成role SOP；all26總board及圖在implcommit後更新，formalreference不升格。
