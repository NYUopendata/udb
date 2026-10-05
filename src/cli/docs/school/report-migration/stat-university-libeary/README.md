# 校5圖書館統計

契約：[0.1.0](../../../contracts/school-stat-university-libeary.contract.yaml)。114原件147校×23項＝3,381列，僅完整平面profile；欄位順序與23個MIDEA對照見[source facts](source-facts.json)。

入口：`stat-university-libeary import --file <byte-copy.xlsx> --manifest <manifest.json> --target json --output <new.json>`。來源複製工具 `src/cli/tools/excel/normalize_stat_university_libeary.py <source> <output> <manifest>` 保留原始bytes。JSON唯讀查參照、不配置序號；MSSQL explicit target於Test policy下atomic append。

[A審查](gate-a-review.md)、[Behavior RED](behavior-red.md)、[Expected](expected-graph.json)、[Observed](observed-graph.json)、[D計畫](gate-d-plan.md)、[驗收](acceptance-2026-10-05.md)、[封存](evidence/manifest.json)。正式schema/identity/reference未驗，離線overlay不得作正式部署依據。
