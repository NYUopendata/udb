# 學20／21實習主明細七階段重審

只含使用者保留的StudentInternshipInstitution／Situation，與排除的SIRD校外實習不同。Contract1.2.0／QA獨立design PASS；96 compiled red（25assertfails／71controls）後填充，聚焦unit84／functional12 PASS、essentialbuild0warning0error。Fresh Roslyn3compilations0errors，26／182、wrapper6→4；獨立架構及oracle PASS；完整CLI1058／Python125／build0w0e。

```mermaid
flowchart LR
 R[Read Effect] --> V[Validate Pure] --> A[Rules Effect：原context／naturalId／具名metrics]
 A --> S[Shape Pure：主1+權益8 或 主1+counts10+hours5]
 S --> P[Prepare Pure：序號／audit／ParentIndex→既有Id] --> C[Commit Effect：原MAXoffset／共同transaction] --> O[Project Pure]
 A -.-> X[已修：parser改stage private／readonly QueryDTO]
 S -.-> Y[已修：平坦target collections／ParentIndex]
 C -.-> Z[已修：5checked offsets／所有DataTables先完成]
 classDef fixed fill:#d1fae5,stroke:#059669
 class X,Y,Z fixed
```

原source-intrinsic SHA Id保留Rules，完全不依賴DBallocator、school/Systemreference、audit或technical RptSeq。原UTF8 trim/uppercase12hex及70／50上限、numeric在Id之前的failurepriority不變。Shape只對Institution target DepartmentName NFKC，保留Rules原name作hashinput；完整before17字形轉換已限定pin，after此欄declared修正，其他欄及父子Idexact。Situation NVARCHAR150、industry NVARCHAR100，無此NFKC。

SYSDET仍name-only exact TOP1 ORDER BY、Key AND Id、noACTIVE／nofallback，同connection；readonly port為現有兩consumer的family query boundary，不擴充Seed／通用helper。學20捕捉既有學21resolver structured issues轉自己的型別，保code/message/row/field。工時原Number／nonnegative／round2保留，SQL DECIMAL10,2超界回原InvalidTotalHour；所有zero保留。

四sourcepins與source→normalized完整lexicalcells、before全JSON／五DB全欄／original Id／分類numeric sums／schema／SEQunchanged PASS；before母數為Institution6681／Equity53448／Situation2961／Stats29610／Hours14805。五model／DataTableprobe強制，兩oracle P2修正及9對抗測試保留。正式reference NOT_RUN，使用已授權來源衍生school與原contractSYSDET fixture，待正式SQL另新DB同source重播。

重現：`python verify-acceptance.py --workdir /tmp/student-internship-role-20261002 --before-only`；全驗收移除`--before-only`。`capture-db.py --database IPWEB_INTERNSHIP_ROLES_20261002 --workdir <dir> --phase <phase>`只SELECT，SQLCMDPASSWORD由env提供。原Excel／完整exports／configcredentials留本地不提交。

兩輪四source全欄PASS：Institution13362／Equity106896／Situation5922／Stats59220／Hours29610，original Id／parentassociation／所有numeric分類桶及15／10／13／10／9schema精度/length/nullability/order與五model/DataTable probe對齊。JSON兩次輸出無DB副作用，SYS_SEQ保持不變（本family原先不用allocator）。實際第二equity／第二stats／第三hours Bulk失敗，五表／五schema／SYS_SEQ全部11snapshot hashes共同還原；缺學校／缺SYSDET，兩importers均structured failstop，reference scope完全finally restore。Final staged review PASS，獨立live五表／五schema／SYSSEQ全bytes與after exact、reference還原及CHECK殘留0，無阻擋finding。
