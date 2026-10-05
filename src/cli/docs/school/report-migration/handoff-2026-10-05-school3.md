# 校3 交接

工作樹 `/home/cys/core/projects/udb-school`，分支 `refactor/school`。114高教／技專兩真來源離線 migration 完成，root A–E逐gate核對通過。提交識別以包含本文件的 Git commit 為準，未 push。見[驗收](graduate-credit-structure/acceptance-2026-10-05.md)與[收據](graduate-credit-structure/acceptance-receipt.json)。

下一張校4：`FrmMoeLectureInfo.cs` → `MOE_LECTURE_INFO`。必須獨立讀當前[SOP](../../shared-workbook-normalization/migration-sop.md)，完成來源、契約、有效RED、Expected/Observed、兩JSON／雙輪SQL／各rollback/retry，不能直接沿用校3語意。校17是歷史DONE，尚待本輪新版SOP的最後補驗審查。

校3隔離container `udb-acceptance-school3-20261005`／`127.0.0.1:14369`／`IPWEB_SCHOOL3_20261005` 保留264,421列含sentinel與SEQ290,872。root已授權在本張review及commit完成後停止本輪自建校2、校3container以控RAM；不得remove/reset。停止後的實際ID/status另由root交付核對。其他既有container不動。

正式YEAR與RPT_MST_KEY schema衝突仍未解，只有YEAR nvarchar12 offline overlay；正式identity/reference、其他來源與部署未驗。numeric General／@限定G15後最多2小數且abs<1e8，其他precision拒絕；文字credits保持decimal解析。來源raw尾數初次失敗證據、NPOI全格比對、契約0.1→0.2核准與增量RED、same-container exact-sentinel續跑均封存。沒有修改shared lookup runtime或原始檔。
