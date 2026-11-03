# 教17 11410 raw 遷移交接

工作目錄 `/home/cys/core/projects/udb-teacher`，分支 `refactor/teacher`。本批核定教育部人事室 `11410` 獨立平面檔「教17.私立學校調整學術研究加給情形.xlsx／工作表1」，包含 113 下與 114 上各 100 列，共 200 原列→200 筆 `dbo.sird_payment_of_academic_research` raw。1141208 公告只供版本對照；來源 SHA 與具體轉換見[契約](contract-candidate.md)及[決策紀錄](decision-record.md)。

Gate 1–4 經主 agent 逐關審查通過。獨立原件 oracle 對 Python 平面 1,800 格、真 CLI JSON 原值 1,800 格及目標欄 1,800 格均零差。本機六個新隔離庫的 12 欄 schema、兩個期間及 101 筆學校參照與正式唯讀快照一致；首匯、同值重匯保留既存 Y、部分補列、三欄異值與舊鍵拒絕、來源及 manifest 問題 CSV、真 SQL 約束故障保留既存資料與解除後重試均通過。詳[Gate 4 紀錄](gate4-isolated-replay-record.md)與[驗收摘要](acceptance-record.json)。

Gate 5 收尾時 Release solution build 0 error，教17 targeted 52/52、全部 unit 1,713/1,713、architecture 37/37；完整命令、TRX SHA、來源雜湊與隔離庫清單見[執行摘要](evidence/gate4-run-summary.json)。正式 `HEIP_114_PRODUCTION` 只作 schema／參照 SELECT，正式寫入 0。完整逐列 JSON、合成錯誤來源、問題 CSV 和 TRX 留本機，不納入版控。

教17實作與驗收證據 scoped commit `92c8b4b6f9bf86d57702cdd85c42d688ddaec629` 已建立，未推送；清單與本交接的提交識別由後續文件提交補記。

112／113 年來源、衍生 view、正式匯入、發布及部署未納入本批。本次本機隔離驗收不能作為正式資料已匯入的證明。
