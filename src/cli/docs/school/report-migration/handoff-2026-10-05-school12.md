# 校1-2 交接

目前工作樹 `/home/cys/core/projects/udb-school`、分支 `refactor/school`。原提交 `87bf6841d` 誤置 research，現移回校務分支；原驗收紀錄保留執行時的位置。本輪校1-2已達 `CLI_DONE`，範圍限114兩來源離線驗收；詳 [驗收紀錄](moe-tuition-fee-standard/acceptance-2026-10-05.md)。已移回school、未push，其他校務表冊不在本輪範圍。

後續若需重跑，使用新驗收container/database，不得reset本輪或其他既有容器。本輪容器 `udb-acceptance-school12-20261005` 保持運行，DB `IPWEB_SCHOOL12_20261005` 已有4408筆，不能當作空白bootstrap重用。

正式RPT_SEQ identity、正式schema/reference、其他年度與多列表頭仍不在已驗範圍；runtime遇identity/schema不符會在SEQ配置前拒絕。校務主工作樹保留校1-1成果；共用lookup依校務分支現況驗證。

已核准的例外與差異以契約為準：actual emitted rows配置SEQ、單批clock、NBSP轉空白、flat byte-copy保留presence、來源profile外fail-closed。交付提交識別以Git中新增本交接與驗收紀錄的commit為準。

移植驗證：school分支建置成功；.NET 1660 passed／1 skipped；Python 334 passed／28 subtests passed。校1-2實作及原驗收封存檔與87bf6841d逐位元相同，共用Infrastructure除各領域專屬persistence外無差異。本次未重跑SQL寫入，原驗收結果不冒充school重新驗收。下一張校2。
