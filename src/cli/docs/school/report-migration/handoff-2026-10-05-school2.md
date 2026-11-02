# 校2 交接

工作樹 `/home/cys/core/projects/udb-school`，分支 `refactor/school`。校2已完成113高教／技專兩平面真來源的離線驗收，見[驗收紀錄](compulsory-course-credits/acceptance-2026-10-05.md)與[收據](compulsory-course-credits/acceptance-receipt.json)。提交識別以包含本交接的Git commit為準；未push。

下一張為校3，本輪未開始。須獨立執行指定[SOP](../../shared-workbook-normalization/migration-sop.md)的契約、有效RED、Expected/Observed及真來源驗收關卡。不得把校2結果當校3授權或驗收。

新建容器 `udb-acceptance-school2-20261005`、資料庫 `IPWEB_SCHOOL2_20261005`、`127.0.0.1:14367` 保持運行，已有55,672列含sentinel與SEQ同值；不得reset。重跑請新建容器及資料庫，保留原件唯讀。校1-1、校1-2及其他既有容器均保留。

正式schema、identity、reference、其他年度與多列表頭未驗，部署不在完成範圍；writer遇schema不符在SEQ配置前拒絕。既有reference lookup runtime未修改。
