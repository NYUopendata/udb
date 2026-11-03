# 教16 114 學年度 raw 匯入交接

工作目錄 `/home/cys/core/projects/udb-teacher`，分支 `refactor/teacher`。本批只處理教育部人事室 114 學年度核定獨立平面檔 `工作表1`，147 校展開 2,646 筆 `dbo.SIRD_PART_TIME_TEACHER_NOT_REHIRE_REASONS` raw；1141208 公告僅供版本對照。來源 SHA、18 理由與總計、校鍵、重匯及錯誤清單規則見[鎖定契約](contract-candidate.md)。

Gate 1–4 已由主 agent 逐關審查通過。原件獨立 oracle 對平面 3,528 格、CLI JSON 2,646 筆及隔離 SQL 2,646 個業務鍵零差，理由人數總和 9,480。本機七個隔離庫與正式目標 11 欄 schema、149 校碼參照逐項相符；同值重匯、保留既存 `ACTIVE=Y`、半數補缺、異值拒絕、0007 舊鍵 18 列衝突拒絕、真 SQL 故障 rollback／retry 及四種來源／輸出負例均通過。identity 後置唯讀複核已完成；原始執行未記 identity 歷史前後值，限制明列於[補充](gate4-identity-review-supplement.md)。正式庫 `HEIP_114_PRODUCTION` 僅 SELECT，正式寫入 0。

**正式執行限制：**正式 114 MOE 教16已有 0007 舊鍵 `0000000A4983` 的 18 筆資料；新 CLI 使用現行鍵 `00001820B2E6`，在此既存狀態下會整批拒絕並匯出 CSV。正式資料更正須另案設計、審核及執行；本批不自行改鍵、刪除或複製正式列。JSON 預覽只驗來源與參照，明示 `existingConflictCheck=not_run`、`committable=false`。

Gate 5 最終 solution build 0 error／0 warning、unit 1,622／1,622、architecture 37／37；inventory 與本批共 28 個 JSON 解析、`git diff --check` 均通過。本 worktree 無啟用的 commit hook。結果見[收尾證據](evidence/gate5-closeout.json)。完整 JSON 預覽、TRX、合成錯誤測資留本機，不納入版控。

實作與證據 scoped commit `7c64b8c03e48fd0a6a9678ce3bb9c9ff5df8a193` 已建立，未推送；清單與交接的提交識別由後續文件提交補記。

112／113 年原件、衍生 view、正式資料寫入及發布均未驗。此本機隔離 raw 驗收不等於正式匯入完成。
