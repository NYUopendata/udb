# 論文主明細職責與 QA 設計

Failure baseline：Rules呼public BuildDetails造13 target；Shape wrapper；Prepare SelectMany才展detail；學制resolver直接Dapper；decimal百分比乘100/SQL10,3容量錯誤及兩offset unchecked。既有Seed能力足以承接，不擴充engine或publichelper。

| root cause | contract action | 可觀察 QA |
|---|---|---|
| Rules展target／Prepare展detail | source ruled13named decimal→Shape1master13flatdetail及ParentIndex→Preparetechnicalonly | Rules无Details/DataType/DataItem；兩校全13tuple/zero/source-major-parent index；Prepare與Shape相同兩集合筆數及links；actualSeed trace1→14 |
| public parser旁路 | Rules private原conversion | assembly不存在publicparser；原percentage/blank/scientific/errororder/sourcepriority透過stage |
| direct Dapper query | report-owned readonly DTO exact name-first/codefallback同connection | 實際Dapper假connection驗SQL/參數/noACTIVE/name成功不查code/blankkeyfallback/notfound/unavailable/OOM |
| numeric capacity | 原round後SQL10,3上界，乘100溢位structured | Max合法、round跨界、percent乘法overflow及原row/field InvalidMetricValue；blank0、100%以上維持原語義 |
| offset overflow | 原MAXstrategy兩加法checked | master末列或detail末列overflow零Bulk/Commit；Int32Max合法且父子keys保持 |

Guardrails：normalization/data/source pins apply；百分比語义與round apply，三percentage原blank0，不任意INTparse；父子association／actual第二Bulkrollback apply；多人分組及校級derivedsummary skip（本slice無此target）；NFKC skip（master NVARCHAR且不得泛化上批VARCHAR補償）；nullable skip（16master/7detail全NOTNULL），全schema仍apply；正式referenceNOT_RUN保持。

先核contract/QA再compiledred。红用現有輸出reflection檢查新增角色能力，不能以缺類型compilefailure作red。新1:13型別是既有stage泛型可行解，artifact/CLI/publiclookupinterface不改。Actualsource before完整JSON/DB、raw→normalized全cells（TVEDB尾grouping blank是已宣告synthetic）留本地；after allorderedplan exact，兩輪master9232/detail120016/SEQ129248、schema16/7及keys/interleavedparents、actual第二BulkCHECKfail+學制/學校缺scope零write完整快照hash。正式SQL到位新DB same source replay。

QA補充具體case：十三具名metrics互異並含零，兩校／兩dept固定source-major13tuple及ParentIndex；原actualkey順序每來源master1接detail13（第一parentkey1、第二15）且placeholder不交叉。B/D/H逐欄fraction／literal%／scientific／blank、百分比200合法；9999999.999及原round9999999.9994合法、.9995跨界、DecimalMax百分比乘100晚H欄 structured InvalidMetricValue原row/field且failstop無Shape。school缺優先於latebadnumeric，原A/Csubtotal consolewarning不升blocking。Name成功忽略contradictorycode、name空key→code、blankcode不query、name missing／blankkey→code；name/code皆missing→NotFound；nameSQLthrow不fallback、OOM不得吞；沿原TOP1/ORDER/noACTIVE/sameconnection。

兩DataTable完整Create在任一Bulk之前，避免detail materialization錯誤於首Bulk後出現。新增details DataItem超長technicalred零Bulk，兩offset lateoverflow零Bulk/Commit及合法Int32Max正例。Actual secondBulk DBconstraint失敗仍測已進第一Bulk的master/detail/SEQ共同rollback；不以fake零Bulk代替交易驗收。
