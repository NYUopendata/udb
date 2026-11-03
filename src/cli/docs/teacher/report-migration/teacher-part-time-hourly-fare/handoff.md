# 教13 114 年 raw 匯入交接

工作目錄 `/home/cys/core/projects/udb-teacher`，分支 `refactor/teacher`。本批只處理技職司與高教司兩份 114 學年度核定後續平面來源，198 原列展開 792 筆 `dbo.SIRD_PART_TIME_TEACHER_HOURLY_FARE` raw；來源 SHA、日期／旗標／薪額與重匯政策見[鎖定契約](contract-candidate.md)。

Gate 1–4 已由主 agent 審查通過。原件獨立 oracle 對 Python 平面 2,178 格零差，對 CLI JSON 的 198 原列／2,178 格與 792 目標列／9,504 欄值零差；本機隔離 SQL 完整首匯、保留既存同值重匯、部分補列、既存異值與自然鍵雙筆拒絕、真 SQL 故障完整回滾與重試均通過。`HAVE_DATA`、`ACTIVE`、流水鍵、identity 與稽核欄依 16 欄斷言驗證；兩司薪額總和 423,050／312,450。詳[驗收紀錄](gate4-acceptance-record.md)與[機器證據索引](evidence/gate4-evidence.json)。正式 `HEIP_114_PRODUCTION` 僅 SELECT，正式寫入 0。

Gate 5 收尾時完整 solution build 0 error／13 warning，C# unit 1,549／1,549、architecture 37／37；inventory JSON、scope diff 與 `git diff --check` 通過。TRX 由教13 `evidence/.gitignore` 的 `*.trx` 局部規則留本機，雜湊與測試摘要見[收尾證據](evidence/gate5-closeout.json)。本 worktree 沒有啟用的 Git commit hook，僅樣板 hook；已檢查 staged scope。

實作與證據 scoped commit `a76b7b2f1f45659bb7b1f924fb05f5c025d771e8` 已建立，未推送；本交接及進度清單以後續文件補記 commit 記錄該識別。

112／113 年來源、回填與公告版本的額外欄、衍生 view、正式資料寫入及發布未納入本批。核定原件與 normalized XLSX 留原處及 `/tmp/udb-teacher13-gate2/`；合成負例與 CLI 原始輸出留 `/tmp/udb-teacher13-gate4/`。後續正式作業須另行核定。
