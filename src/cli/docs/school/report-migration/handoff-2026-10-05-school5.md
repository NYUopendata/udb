# 校5交接

校5指定114圖書館統計原件147校×23項完成離線migration及root A–E review。1JSON、兩輪no-reset、真CHECK rollback/retry，root原件獨立全13欄與23項數值重算PASS；final10,144列含sentinel／SEQ10,144。入口[驗收](stat-university-libeary/acceptance-2026-10-05.md)及[封存](stat-university-libeary/evidence/manifest.json)。

下一張校6：`FrmStatUniversityLibearyAvgFee.cs` → `STAT_UNIVERSITY_LIBEARY_AVG_FEE`。須重新確認來源、decimal/Int32規則、分母／平均值、實際schema及七stage契約，完整走新版SOP；不能照搬校5的23項或sequence模式。等待root核實本slice hash/clean後再dispatch，尚未編輯校6。

校5RPT_SEQ identity為離線overlay，參照synthetic；正式schema/identity/reference未驗。112/113與綜合workbook排除。slice lookup刻意保legacy無active/nonold且first-match無排序，不能混同shared v3。校17歷史DONE仍需本輪新版SOP最後補驗。未push／部署／正式DB連線。

證據 `/tmp/udb-school5-evidence`；唯一新container `udb-acceptance-school5-20261005`仍保留，需root核實後指示stop，不得rm/reset。SOP、Roslyn及operation入口沿用校4交接；新增獨立oracle runner `src/cli/tools/acceptance/school_stat_university_libeary_acceptance.py`。82.NET＋14Python有效RED snapshots與unique full-suite TRX均已封存。
