# 教11 114 年 raw 匯入交接

工作目錄 `/home/cys/core/projects/udb-teacher`，分支 `refactor/teacher`。114 年技職司扁平主檔、高教司主檔與六列修正檔、1195 排除及重匯政策見[已鎖契約](contract-candidate.md)。本批只匯入 `dbo.MOE_NON_REGULAR_TEACHER_STATISTICS` raw。

Gate 1–4 經主 agent 審查通過。獨立原件 XML oracle 對 447 原列、5,811 格平面、4,851 個 CLI JSON 目標欄與隔離 SQL 全量 5,292 欄逐項零差。隔離首匯 441、全重匯忽略 441、兩筆已發布既存保留並補 439、異值整批拒絕、真 SQL 故障完整回滾且序號不變，重試成功。正式 schema 及主檔僅 SELECT，正式庫 0 寫入。[驗收紀錄](gate4-acceptance-record.md)／[機器證據](evidence/gate4-evidence.json)。

Gate 5 提交前完整 solution build 0 error／13 個既有 warning，C# unit 1,504／1,504、architecture 37／37，教11 Python control 1／1 通過；[收尾證據](evidence/gate5-closeout.json)。

112／113 年、測試檔、其他候選版本、衍生 view、正式匯入及發布不在本批。原件、平面 XLSX、完整逐列 CLI 結果與合成變造檔保留在本機原目錄或 `.local`；版本控制只保存契約、摘要、腳本及必要證據。實作與證據 scoped commit `af4c98267db86503a17ce80d5eca96256754f5b8` 已建立（未推送）；原始 log 留本機且受 ignore 規則保護，13 個原始 TRX 留本機未追蹤，無已追蹤檔案未提交。主 agent 終審後再決定後續程序。
