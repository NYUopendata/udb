# 校8／9學生住宿

目前校8與校9皆完成共用Python+JSON、固定20欄必填各自manifest及獨立原件離線驗收，見[校8](school8-normalization/README.md)、[校9](school9-normalization/README.md)。住宿原表heuristic/fallback已移除，combined單transaction不變；以下為舊批次歷史證據。

沿用student-stat-accommodation-status import共用boundary，契約0.4只補SQL schema/readiness/target guard。指定114兩profiles合計329列，整批一transaction；RPT_SEQ維持hex key−1，nonidentity為離線overlay。

[A](gate-a-review.md)、[歷史缺口與本輪RED](behavior-red.md)、[Expected](expected-graph.json)、[Observed](observed-graph.json)、[驗收](acceptance-2026-10-06.md)、[證據](evidence/manifest.json)。正式DB與reference未驗；舊historical_sequence_gap未被本輪補救消除。
