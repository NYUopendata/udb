# 學16 contract / QA 設計（implementation前）

authority：report contract0.3.0／shared SOP1.19.0／student roleconformance；legacy FrmStatStudentRetentionRateStatistics 全路徑及17欄DDL。

| 原因 | contract action | observable test |
|---|---|---|
| Rules已造target／Shape wrapper | source-school typed metrics→Shape5codes | 1school多metrics仍1rule、Shape來源順序與零值／code projection |
| report-only public ValueParser | stageprivate parser | technical guard 無該public型別；原fraction test改由stage輸入 |
| resolver directSQL | readonly DTO QueryService | technical constructor dependency；DTO trim／missing／query failure issue attribution |
| 每batch RPT_SEQ0非identityPK | adapter checked allocated key−1 | existingcontext sequence101→RptSeq100；零及overflow無Bulk／Commit；DB兩輪 |
| decimal integral count超Int32 | InvalidCount explicitrange | business source count2147483648不進Prepare／write |

GWT：既知學校且兩個有率學制，Rules仍1school，Shape兩targets；空率且相應counts不是數值時只略該metrics；unknownschool仍保留required cell讀取及略過numeric先後；合法zero metrics不能被刪。Shape以已驗證typed business fixture獨立驗code/order/default，不反射 private numeric 方法。

AAA：baselinecompatible reflection assertions先驗 source-grain／public parser／query dependency失敗；PK使用existingcontext可編譯5case(red先失敗再修正)，range新增stage案例。Fill後directtyped Shape projection／resolver scenarios補足reviewedcase，既有tests不鏡像搬method。

Guardrails：materialized header apply（4header rows18width、source checksum all147×18）；verification totals skip（本表無 subtotal）；derivedsummary skip（無 companion table）；identifier apply（1R04及149pool fullcoverage）；run-dir apply（isolated config/DB_NAME/SQLCMD-v）。

Acceptance inventory：target17欄DDL clone／SYS_SEQ SEQ_RPT／SYS_B_UNIVERSITY source-derived149／SYS_B_PERIOD114/1=RPTMST1141；新庫IPWEB_RETENTION_ROLES_20261001、只reset本庫target與SEQ、不動前批DB；run-dir override。Before/after完整 ordered JSON exact、independent raw/normalized18cells與Decimal rateoracle、DB17欄及5numeric buckets／keys／SEQ；兩輪及真實CHECK failure Bulk rollback；duplicate period query failure beforeWrite。正式reference NOT_RUN。

QA review補充：all5rates blank／pairedcounts invalid但已知校及validperiod，Rules1school＋Shape0target；period缺失仍PeriodLookupNotFound，不能提前略查。Count2147483648及2147483648.0分別於ExFreshman／CurrentSophomore報InvalidCount（source row/field），2147483647.0合法control；late-row overflow無write。保留rate原倍率policy：0.87555→87.56、1→100、1%→1、63.454→63.45、scientific notation。直接parser舊test移到stage輸入，額外Shape typed fixture分離target映射。Before source facts採raw OpenXml tokens（不用openpyxl float重新字串化）147×18 exact。
