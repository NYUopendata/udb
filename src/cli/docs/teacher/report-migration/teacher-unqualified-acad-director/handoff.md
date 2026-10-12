# 教12 114 年 raw 匯入交接

工作目錄 `/home/cys/core/projects/udb-teacher`，分支 `refactor/teacher`。本批只處理技職司與高教司兩份 114 年核定後續平面檔共 23 原列，匯入 `dbo.SIRD_UNQUALIFIED_ACAD_DIRECTOR` raw；來源、空備註與重匯規則見[鎖定契約](contract-candidate.md)。

Gate 1–4 經主 agent 審查通過。獨立原件 oracle 對兩份 Python 產物 200 格零差，CLI JSON 預覽 23 列八格與目標值相符；隔離 SQL 首匯 23、保留既存重匯忽略 23、部分既存補 21、兩種 COMMENT 異值整批拒絕、真 SQL CHECK 故障完整回滾且 `SEQ_RPT` 不變、retry 成功。兩筆部分既存列的 14 欄前後相同；`UNIT_NAME` Big5 bytes 嚴格讀回相符，13 個空備註是 `''`。[驗收紀錄](gate4-acceptance-record.md)／[最終機器證據](evidence/gate4-evidence.json)。正式 schema 與 14 校參照僅 SELECT，正式庫 0 寫入。

Gate 5 提交前完整 solution build 0 error／13 warning，C# unit 1,525／1,525、architecture 37／37；inventory JSON 與 `git diff --check` 通過。[收尾證據](evidence/gate5-closeout.json)。

實作與證據 scoped commit `51a46c15091cba3d47300be3b629f4dacb901bec` 已建立，未推送。

112／113 年、原始回填檔額外欄、衍生 view、正式匯入與發布不在本批。核定原件及 normalized XLSX 保留本機原處與 `/tmp/udb-teacher12-gate2/`，版本控制保存契約、程式、驗收腳本與摘要證據；完整 log／TRX 依本 worktree ignore 規則保留本機。教11 的 13 個未追蹤 TRX 不屬本次提交。後續正式作業須另行核定。
