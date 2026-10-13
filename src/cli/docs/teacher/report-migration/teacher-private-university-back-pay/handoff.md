# 教18 114 學年度 raw 匯入交接

工作目錄 `/home/cys/core/projects/udb-teacher`，分支 `refactor/teacher`。本批核定教育部人事室 11410 獨立平面檔 `教18.私立學校積欠教師薪資情形.xlsx／工作表1`，100 校、100 原列→100 筆 `dbo.sird_private_university_back_pay` raw。1141208 公告只作版本對照；112／113 年來源另案。來源 SHA、五業務欄、現行校鍵、重匯及問題 `.xlsx` 規則見[鎖定契約](contract-candidate.md)。

Gate 1–4 由主 agent 逐關審查通過。共用 Python 平面與核定原件 1,000 格零差，真 CLI JSON 目標 1,100 欄值零差；六個本機隔離 SQL 庫從正式唯讀 schema 與 100 校參照建立。首匯 100、同值重匯、既存 Y 保留、50 筆補列、五業務欄異值、1036 舊鍵衝突、真 SQL 約束故障 rollback／retry 均已驗。六個問題 Excel 的來源原值 60 格與原件零差。詳[Gate 4 隔離驗收](gate4-isolated-acceptance.md)及[機器證據索引](evidence/gate4-evidence-index.json)。

**環境界線：**正式 `HEIP_114_PRODUCTION` 僅 SELECT 查 schema、學校參照與既存 114 MOE 100 列；正式資料寫入 0，正式 CLI `mssql` 匯入、正式更正及發布均未執行。JSON 預覽明示既存衝突未查、不能提交。本機六個教18隔離庫仍保留供查核。

來源重鍵、非法旗標、空白和過長的變造平面檔，真 CLI 會先在核定來源 checksum 關卡拒絕並產生問題 `.xlsx`；逐欄錯誤與完整來源列輸出另由 boundary＋公開 command 測試驗證。這項入口檢查順序及測試範圍詳[驗收紀錄](gate4-isolated-acceptance.md)。

最新 Gate 4 targeted 50/50、full unit 1763/1763、architecture 37/37；Release build 0 error。112／113 年原件、衍生 view、正式匯入、正式資料更正與發布待另案。提交識別以[teacher inventory](../inventory.json)之教18 `implementation_commit` 為準；本交接記錄只代表 114 raw 本機隔離驗收。
