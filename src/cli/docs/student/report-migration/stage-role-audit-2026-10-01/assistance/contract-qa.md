# 助學角色修訂／QA

Before相同303源lexical13欄、全JSON606、兩輪DB1212／16schema欄與SEQ完整PASS。原query已readonly DTO／parser Apply-private，Shape兩性展列、Prepare單plan合法，不因重審重造物件或新增statichelper。

| Gap | Contract action | Observable cases |
|---|---|---|
| Validate做positive year／semester／mixed period業務 | 保留結構MissingCell，將結構完整時的原period aggregation移Apply第一private方法、查詢前完成 | 結構Validate接受badperiod；Apply同code/row/field零校及mastercalls；三invalid年、badsem、exactrawyearmixed／normalize上1controls |
| Convert.Int32(hex)−1 unchecked接受負序號 | same allocated key先wide減再checked與nonnegative；首次Bulk前完整materialize | key0及2147483649／FFFFFFFF fail零Bulk、lateoverflow零Bulk；key1/101/2147483648正常control |

AAA各case只測單一可觀察責任；既有Mixed_period test在fill後改從Apply取得原issue（不刪assert）。有效signedInt32、overflow／decimal／comma／blank逐欄fallback0、negative值、kind exact/unknown/blank、男女major順序與Prepare原audit/localkeys保留controls。不可把refactor變成strictnumeric或重算C。

Guardrails：fixedmanifest/sourcelexical apply；wholeJSON/allnumeric/schema apply；C=A+Bverification-only apply；no data transforms apply；queryreadonly已符合skip改動但核原TOP1/ACTIVE/noORDER；oneplan/transaction/keycontinuity apply；NFKC skip真實文字無loss與kind原policy；summary skip單target無summary；run-dir/configisolation apply；正式references/HEDB deferred；businessperiodscope維持只113/1，不新增多期execution。完整architecture gate先於fullgreen/after。

Sequence readiness NOW_VALUE>MAX RPT_SEQ，firstnextRPTSEQ=oldNOW；空tableSEQ0合法；無runtimeMAX repair。上界是allocatedkey2147483648合法→IntMax，下一key溢位；privateDataTable既有字串長度validation完整枚舉先於Bulk，no alternateengine。

設計review補正：cross structural+period errors原本混合在Validate收集；移後按七階段Validate structural-first fail-stop，period pre-scan只在structural-clean input才整批聚合。contract明載priority例外；新增badperiod＋後列MissingCell只回MissingCell control，完整period aggregation case核兩種querycalls0。不能為聚合長旁路引擎。
