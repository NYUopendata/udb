# 校10／11隔離验收

核准範圍為113/1三個flat來源：教育部／高教司校10 MOE67→134、高教第三次校11 HEDB374→748、技專第三次校11 TVEDB303→606。每workbook獨立交易、不合併或去重。校10原9欄保留、B男女0為legacy缺header model default，並非原件實值，不補C。兩校11保原13欄，C=A+B僅來源驗證。原件及排除來源SHA见[source facts](source-facts-2026-10-06.json)。

教育部／技職司校10的73列缺學期／經費、技專第三次校10的7329列為系所／學制grain且缺學期，均排除，沒有推學期、aggregation或補造金額。完成判定只限三核准flat profiles。

新容器udb-acceptance-school1011-20261006／127.0.0.1:14375／IPWEB_SCHOOL1011_20261006；146school及113/1 master皆synthetic。16欄、PK RPT_SEQ nonidentity、decimal18,2及CP950為離線設定，正式schema／identity／reference未驗。

3JSON逐15plan欄、零DB/SEQ副作用。雙輪分別新增134+748+606，SEQ1→1489→2977；每profile真CHECK拒Female產生bulk失敗，完整rows及SEQ回滾，之後各retry成功，最終4465列含sentinel／SEQ4465。9成功SQL批次逐16欄含TRX_DATE clockwindow、key與numeric sums全一致。root使用獨立openpyxl，沒有匯入runner oracle，另核原件→normalized所有來源欄、JSON／SQL、CP950中文字原樣、C totals、schema/PK/reference前後、sentinel及process前connectionpins全部PASS。

首replay setup因指定不存在的ipweb-import.dll而啟動exit1，不能作業務RED；保留acceptance/完整log。當時只置sentinel0及SEQ1，未執行業務匯入。改用真IPWeb.AccountingImport.Cli.dll，--resume-from先核DB全state恰等舊sentinel快照且只有1列／SEQ1，另acceptance-resumed/續跑；未重建、reset、重插sentinel或重跑bootstrap。runner新增在任何DB動作前驗CLI檔存在。

.NET2195pass／1既有skip；Python426主tests+28subtests（JUnit454case、0failure/skip）；新增runner後layout4pass。真Roslyn33types／7bindings／304calls／0errors符合locked Expected。歷史test-first缺口與本輪52case remediation分開；新增22.NET+12Python有效RED先root審核再fill。

[Root独立結果](root-independent-review.json)、[receipt](acceptance-receipt.json)、[RED](behavior-red.md)、[封存](evidence/manifest.json)。不代表正式匯入、其他來源、部署或發布完成。
