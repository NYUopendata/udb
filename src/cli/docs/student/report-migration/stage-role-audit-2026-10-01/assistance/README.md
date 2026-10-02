# 助學角色審查

完整SOP驗收：原泛型Seed／七階段、private parser、readonly QueryService／DTO、男女Shape／Prepare單plan保持。

```mermaid
flowchart LR
 R[Read Effect：原來源] --> V[Validate Pure：表頭／cell位置]
 V --> A[Apply Effect：原period整批pre-scan／parse／lookup／kind] --> S[Shape Pure：全男再全女]
 S --> P[Prepare Pure：技術keys／audit／單plan] --> C[Commit Effect：wide checked key−1／原transaction] --> O[Project Pure]
 A -.-> Q[既有readonly query／TOP1 ACTIVE no ORDER]
 classDef fixed fill:#d1fae5,stroke:#059669
 class V,A,S,P,C,Q fixed
```

期間業務validation移Apply最前private方法，任何lookup前完成；structural-clean保原periodissue aggregation／code／row／field。混合結構及業務錯誤按七階段Validate-first fail-stop，只回結構錯誤，明載contract0.2.0。Numeric signedInt32逐欄fallback0、negative、kind exact／unknown／blank、male-major均保留。不新增helper、engine或DTOcopy。

序號先Int64 allocatedkey−1再checked Int32／nonnegative；合法key1..2147483648→0..IntMax，invalid在完整DataTable建立且Bulk之前停止，原一transaction配置及write不變；正式接續前NOW_VALUE須>MAX(target RPT_SEQ)，沒有runtimeMAXrepair。

相同真實303源／13欄lexical／JSON606，before與after各兩輪1212；全16欄schema／DB／3numeric／606來源Ctotal／keys／SEQ1212 PASS，JSON前後3完整snapshot unchanged。7actualnegative：BulkCHECK、missing校／missingMaster／unavailableMaster、Int32邊界真實allocator晚列overflow、invalidPeriod／mixedPeriod；所有table/schema/完整SEQ不變，full校150／master1復原，CHECK0。序號overflow負向用臨時NOW2147483647核同fixture完整hash後還原1212；不把fixture setup當runtime副作用。

19compiledformal＝13Assertred＋6controls→fill→freshRoslyn學生26/182、會計11/77、3compile0err／独立architecture→完整CLI1343／Python151／build0w0e→same-source全oracle及actualnegative。Essential首次build62既有warning／0error如實保留，沒有新tests warning。正式references NOT_RUN；HEDB真實來源DEFERRED；Linux完整legacy沿既有COE未跑。最終staged review另附。

[契約QA](contract-qa.md)、[固定sourcepin](source-manifest.json)、[紅燈](compiled-red.json)、[驗收facts](acceptance-facts.json)、[schema](schema-facts.json)、[驗證](validation-facts.json)；[verify-acceptance.py](verify-acceptance.py)重播完整來源／JSON／兩輪DB／schema，[capture-db.py](capture-db.py)唯讀現况。其餘5近期slice尚未本輪關閉。
