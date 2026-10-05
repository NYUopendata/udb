# 校15 Gate D：新隔離庫與 CP950 邊界探針

候選 `udb-acceptance-school15-20261006`、`127.0.0.1:14379`、`IPWEB_SCHOOL15_20261006`。render `/tmp/udb-school15-evidence/bootstrap-reviewed`；bootstrap-summary SHA256 `0496b169114546b3c94b78725e20cdda696c5760b585dab485eb1f0a4a9161ba`。只新空庫00/01/02/03/90各一次；02 DROP不得重跑、04不用、不reset。尚未建庫。

19col mixed schema（8int、DATA_SOURCE nvarchar12、9varchar CP950、1datetime length8/precision23/scale3），全NOT NULL、單PK RPT_SEQ/nonidentity明示overlay。無businesskey欄；SEQ配置keys只供RptSeq=hex−1，既有RptSeq collision readiness按max+1，與legacy unused keys+batch自增不同。真metadata驗byte lengths/CP950/PK/identity；不假造key欄。

72校synthetic refs、113/1=S15M1131 master、5個source code與5個source name分開synthetic SYS_SYSTEM_DET keys。code seeds用SyntheticCode名稱，name seeds用SYNTH編號code，**不推定code/name業務對應**。baseline current/combo未由本CLI查詢，仍snapshot前後保全。`synthetic-dependencies.json`只提供renderer seed overrides，不修改已鎖business contract。正式schema/reference未驗。

## 先行 CP950 runtime gate

執行repo `reproduce/cp950-driver-probe/Probe.csproj`，環境變數只pin新DB；不把連線字串列入logs。僅字元U+F9E4/U+F969寫各connection私有 `#CP950Probe` temp table，明示Chinese_Taiwan_Stroke_CI_AS/CP950：

- System.Data.SqlClient 4.8.6 compatibility probe（net10.0，**不是正式.NET Framework4.8執行**），KeepNulls/ordinal。
- 當前Microsoft.Data.SqlClient，ordinal。
- 真shared SqlAccountingDbContext.BulkInsert name mapping/CheckConstraints/transaction，scope退出rollback，temp表消失。
- SQL NVARCHAR→VARCHAR CAST對照。

四者必須同為B27ABCC6→U+7406/U+6578，保留原輸出/argv/exit/provider版本及targetrows/SEQ before-after。不碰target／SEQ、不新增持久probe表。Root另核probe結果之後才啟动原件E（尤其HEDB）；不一致即停HEDB回root，不改字串、Expected或取消guard。舊Framework正式runtime仍NOT_RUN。

## E 原件驗收

HEDB268、TVEDB168，2JSON18保source原Unicode；SQL19全部欄對照，HEDB row139系名兩個已核字另列不可逆projection（預期「理工學院大數據科學國際學士班」），其他source→DB文字逐字一致；每HEDB success有1個LegacyVarcharBestFitProjection診斷、TVEDB無此診斷。tech兩師資0來自legacy model defaults，manifest legacyDefaultFields明示，不當source欄實值。

六sums HEDB2452/2624/3268/3271/1110/807，TVEDB842/976/1486/1229/0/0。兩輪不reset，NOW1→437→873；各profile真CHECK拒最後新RptSeq，整批rows與SEQ exact rollback，移constraint後retry，final1309列含sentinel0/SEQ1309。每輸出row取whole-second clock，SQL真DATETIME逐欄時間窗內、fraction0；refs/schema/PK/pins/sentinel/原件SHA前後相同。2JSON／6成功SQL／2預期rollback；正式DB零連線、不push。

Runner `src/cli/tools/acceptance/school_foreign_language_teacher_and_student_acceptance.py` 要求 `--encoding-gate`成功probe JSON，且外層必須先取得root的probe結果核可。所有程序前pin Opendata/Ulist同新庫，settings只private local；logs封存前scan secret。
