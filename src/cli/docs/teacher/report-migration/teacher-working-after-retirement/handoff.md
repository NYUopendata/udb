# 教14 114 學年度 raw 匯入交接

工作目錄 `/home/cys/core/projects/udb-teacher`，分支 `refactor/teacher`。本批只處理教育部人事室 114 學年度教14 核定獨立平面檔，100 原列展開 300 筆 `dbo.SIRD_WORKING_AFTER_RETIREMENT` raw。原件 SHA、職技人員欄位語意、計數與重匯規則見[鎖定契約](contract-candidate.md)；1141208 整包公告僅為版本對照。

Gate 1–4 由主 agent 逐關審查通過。原件獨立 oracle 對 Python 平面 900 格、CLI JSON 100 原列／900 格與 300 目標列／2400 格均零差；本機五個新隔離庫的 11 欄 schema 與正式表比對相符。首匯、保留既存 `ACTIVE=Y` 同值重匯、部分補列、既存異值拒絕、六種來源錯誤拒絕、真 SQL 故障完整 rollback 與 retry 均通過；逐列稽核欄、identity 及日期格式已核對。詳[Gate4 紀錄](gate4-isolated-replay-record.md)及其機器證據索引。正式 `HEIP_114_PRODUCTION` 只作 SELECT，正式寫入 0。

Gate 5 solution build 0 error／13 warning，unit 1,581／1,581、architecture 37／37；inventory JSON、scope diff 與 `git diff --check` 通過。本 worktree 無啟用的 commit hook。結果見[收尾證據](evidence/gate5-closeout.json)。實作與證據 scoped commit `28c2f45f942ab9118c6f289a5af5fd55e735bfcf` 已建立，未推送；此交接與清單的提交識別由後續文件補記 commit 記錄。

完整 raw preview、TRX 與合成拒絕來源留本機，不納入版控。

112／113 年來源、衍生 view、正式資料匯入與發布未納入本批。若啟動這些工作，須另定來源與業務契約；本批隔離驗收不代表正式庫已執行匯入。
