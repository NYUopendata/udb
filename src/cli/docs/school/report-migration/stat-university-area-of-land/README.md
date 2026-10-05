# 校7校舍及校地面積

[契約0.1.0](../../../contracts/school-stat-university-area-of-land.contract.yaml)限定114原件217列／147校／22縣市，六項按physical順序展開1302列；跨縣市與重複列保留。AREA依legacy Int32四旗標解析，附decimal10,2範圍guard。縣市去Unicode數字及hyphen後查CITY，ID不Trim。

入口：`stat-university-area-of-land import --file <byte-copy.xlsx> --manifest <manifest.json> --target json --output <new.json>`；前處理：`python3 src/cli/tools/excel/normalize_stat_university_area_of_land.py <source> <output> <manifest>`。JSON唯讀reference且零DB寫入；MSSQL須explicit Test target，atomic append。

[A](gate-a-review.md)、[RED](behavior-red.md)、[Expected](expected-graph.json)、[Observed](observed-graph.json)、[D](gate-d-plan.md)、[驗收](acceptance-2026-10-05.md)、[封存](evidence/manifest.json)。identity overlay與synthetic reference不代表正式schema/reference驗證。
