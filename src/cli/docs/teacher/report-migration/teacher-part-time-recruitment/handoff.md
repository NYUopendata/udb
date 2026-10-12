# 教15 114 學年度 raw 匯入交接

工作目錄 `/home/cys/core/projects/udb-teacher`，分支 `refactor/teacher`。本批只處理教育部人事室 114 學年度核定獨立平面檔 `工作表1`，147 校展開 882 筆 `dbo.SIRD_PART_TIME_TEACHER_RECRUITMENT` raw；1141208 公告僅供版本對照。來源 SHA、六分類、校鍵、重匯和 CSV 錯誤清單規則見[鎖定契約](contract-candidate.md)。

Gate 1–4 已由主 agent 逐關審查通過。原件對 Python 平面 1617 格、CLI JSON 882 筆及隔離 SQL 882 個業務鍵零差；六欄合計 49,340 人次，33 個零值保留。七個教15專用本機隔離庫與正式目標 12 欄 schema、149 校碼參照逐項相符。同值重匯、保留既存 `ACTIVE=Y`、441 筆部分補列、異值拒絕、0007 舊鍵六列衝突拒絕、真 SQL 故障 rollback／retry 及來源錯值／重列／錯年和 CSV 預檢均通過；每項皆同步記錄執行前後 identity。隔離故障後 identity 前進 5，重試後達 887，列資料仍完整。正式庫 `HEIP_114_PRODUCTION` 僅 SELECT，正式寫入 0。

**正式執行限制：**正式 114 MOE 教15已有 0007 舊鍵 `0000000A4983` 的六筆資料；新 CLI 使用現行鍵 `00001820B2E6`，在此既存狀態下會整批拒絕並匯出 CSV。正式資料更正須另案設計、審核及執行。JSON 預覽只驗來源與參照，明示 `existingConflictCheck=not_run`、`committable=false`。

Gate 5 最終 solution build 0 error／0 warning、unit 1,661／1,661、architecture 37／37。結果見[收尾證據](evidence/gate5-closeout.json)。完整 JSON 預覽、TRX、衍生錯誤測資留本機，不納入版控。

實作與證據 scoped commit `585755cff976180b20f8a50229964e94188ff0da` 已建立，未推送；清單與交接的提交識別由後續文件提交補記。

112／113 年原件、衍生 view、正式資料寫入及發布均未做。此本機隔離 raw 驗收不等於正式匯入完成。
