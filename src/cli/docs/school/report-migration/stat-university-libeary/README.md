# 校5圖書館統計

契約：[0.2.0](../../../contracts/school-stat-university-libeary.contract.yaml)。114原件147校×23項＝3,381列，僅完整平面profile；欄位順序與23個MIDEA對照見[source facts](source-facts.json)。

入口：`stat-university-libeary import --file <normalized.xlsx> --manifest <manifest.json> --target json --output <new.json>`。前置使用 `python3 src/cli/tools/excel/normalize_excel.py --source <source> --config src/cli/config/school-normalization.headers.json --out <new-directory>`，由JSON mapping產生固定28欄及完整來源ledger。舊byte-copy工具只供歷史證據，其manifest不再受現行CLI接受。JSON唯讀查參照、不配置序號；MSSQL explicit target於Test policy下atomic append。

目前驗收見[physicalProjection](physical-projection/README.md)。以下為歷史來源核准與驗收證據：[A審查](gate-a-review.md)、[Behavior RED](behavior-red.md)、[Expected](expected-graph.json)、[Observed](observed-graph.json)、[D計畫](gate-d-plan.md)、[驗收](acceptance-2026-10-05.md)、[封存](evidence/manifest.json)。正式schema/identity/reference未驗，離線overlay不得作正式部署依據。
