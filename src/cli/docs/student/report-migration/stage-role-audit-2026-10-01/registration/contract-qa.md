# 註冊率三份contract／QA design

Before來源矩陣／wholeJSON／DB／schema與原key序列完整保存；legacyWinForms／current解析差異明載。Formal refs NOT_RUN，原150schools及114/1period fixture，不runtimemock。目標1:1為合法identity，Rules與Shape共用既有business Row是可組合介面；不跨xlsx DTO／infra model。No NFKC：五source相容字形before target exact，無loss；不套用其它family normalization。

| Gap | Contract action | Observable red／controls |
|---|---|---|
| public report-only ValueParser | Apply private，不新增額外public入口 | publicType absent紅燈；實際stage有效／invalid／priority controls |
| resolver自行SQL | readonly report PeriodDto/QueryService ports | constructor port＋readonlyDTO red；original SQL/params/exceptions/OOM/duplicate controls |
| 第2輪RPT_SEQ每批0撞PK | same transaction already allocated SEQ_RPT hex checked int−1／nonnegative | 非localkey、有前序已配key／overflow零Bulk；actual3 reimport failure baseline；two-round/live rollback |
| count decimal.ToInt32超界Unexpected | 非負完整Int32容量，原int/decimal forms保留 | 2147483648 InvalidCount row/field紅燈；max／1.0／blank／signedzero／negative/fraction controls |
| decimal10,4越界 | 原2/4 rounding後容量 | 超界InvalidPercent與round carry紅燈；maxboundary、scientific percent、>100仍合法 controls |
| escapedFeatures超column容量 | 原rawmax之後，decode/doubling後長度failstop | 大量apostrophes FieldTooLong紅燈；named entities literal、nullable/empty與numeric decode controls |
| Dept/System漏legacy numeric decoder | numeric-only HtmlDecode後原quote doubling | O&#39;Brien→O''Brien及&#x6578;紅燈；named&reg;unchanged，真實source0entities |
| Systemforeign model非nullableDDL | model int?、DBNull，business仍blank0 | nullable/DBNull紅燈；full22/20/17 schema/probesmandatory |

公布filter只有Dept，但ReadRawRow既有required extraction先於IsPublished，不能宣稱全missingrequired unpublished都skip；test非法numeric unpublished跳過，缺required仍原錯。Unknownschool key空skip，不改硬fail；period取原QuerySingleOrDefault：無TOP1/order/ACTIVE，不吞duplicate；年字串可負原policy，不加新限制。百分比不是比值重算，不加100cap，保留系所2位與其它4位AwayFromZero。FEATURES雙quote已有contract批准，即使新Bulk可不escape也不默改；本批只補legacy numericdecoder與outputcapacity，不解HTMLnamed或截斷。

Guardrails：source-boundaries apply三sourceheaders/pins；noRowMutation apply transforms[]；explicitquerypayload apply DTO；failstop/bulktransaction apply；keysequence apply；summary skip source/target1:1无summary；NFKC skip fullbeforeloss0；run-dir isolation apply；fullfield numeric/schema apply；formal refs deferred，fixture不升格production。完整architecture掃描／independent gate須在fullgreen／after前；測試不以sourcefile字串代行為、不因不存在type而compilefail當red。新增tests先compiledassertred，再fill。

SEQ_RPT fixture readiness：existing allocator NOW_VALUE必須 > 每個既有target MAX(RPT_SEQ)（等價NOW_VALUE≥MAX+1；first new RPT_SEQ=原NOW_VALUE）；本批bootstrap三空target與SEQ0滿足，正式接續需事先對照target／sequence，不在runtime加MAX修復或改query。RPT_SEQ=allocated hex key先以Int64減1後checked castInt32且非負；合法keys1..2147483648→0..2147483647，key0結構外錯誤、key2147483649 overflow，所有case均首次Bulk前materialize失敗無write。

細邊界controls：Dept999999.994→999999.99 legal／.995→1000000 InvalidPercent；System／University999999.99994→999999.9999 legal／.99995 InvalidPercent。原rawFeatures限600/800及decoder／quote後600/800分別驗，不truncate；numericEntity非法／0／C1與Unicode supplementary需對.NETactualdecoder精準probe，不能以Pythonhtml.unescape寬容替代。
