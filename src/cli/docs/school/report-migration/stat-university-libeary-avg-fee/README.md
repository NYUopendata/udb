# 校6圖書館平均經費

契約：[0.1.0](../../../contracts/school-stat-university-libeary-avg-fee.contract.yaml)。指定114原件147列，逐列YEAR動態－2／－3／－4映射，source supplied averages不重算。7decimal費用AwayFromZero0、3int學生數；缺numeric預設0，present blank拒絕。

入口：`stat-university-libeary-avg-fee import --file <byte-copy.xlsx> --manifest <manifest.json> --target json --output <new.json>`。normalizer為`src/cli/tools/excel/normalize_stat_university_libeary_avg_fee.py <source> <output> <manifest>`。JSON唯讀reference且零DB寫入；MSSQL explicit Test target atomic append。

[A](gate-a-review.md)、[RED](behavior-red.md)、[Expected](expected-graph.json)、[Observed](observed-graph.json)、[D](gate-d-plan.md)、[驗收](acceptance-2026-10-05.md)、[封存](evidence/manifest.json)。identity離線overlay與synthetic references不能當正式schema/reference驗證。
