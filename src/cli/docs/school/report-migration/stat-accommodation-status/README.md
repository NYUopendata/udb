# 校8／9學生住宿

目前校8 Grade=N 已補共用Python+JSON、固定20欄必填manifest與原件166列離線驗收，見[校8本輪證據](school8-normalization/README.md)。校9 Grade=1仍保歷史入口，逐表補齊待辦不因本批關閉。以下為原校8/9批次歷史證據。

沿用student-stat-accommodation-status import共用boundary，契約0.4只補SQL schema/readiness/target guard。指定114兩profiles合計329列，整批一transaction；RPT_SEQ維持hex key−1，nonidentity為離線overlay。

[A](gate-a-review.md)、[歷史缺口與本輪RED](behavior-red.md)、[Expected](expected-graph.json)、[Observed](observed-graph.json)、[驗收](acceptance-2026-10-06.md)、[證據](evidence/manifest.json)。正式DB與reference未驗；舊historical_sequence_gap未被本輪補救消除。
