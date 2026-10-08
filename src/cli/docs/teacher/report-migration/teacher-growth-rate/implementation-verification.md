# 教6 實作與驗證

狀態：**114 raw 匯入已在本機隔離庫通過；主 agent commit 前審查通過**。未寫正式資料、未驗衍生 view 或 112／113 年度。

- CLI 指令 `teacher-growth-rate import` 僅接受核定 JSON mapping 的平面 XLSX／manifest；來源原件及平面逐格、checksum 與三方雜湊均核對。`--target json` 只產生本機預覽；`--target mssql` 以單一交易查重、配置 `SEQ_RPT`、bulk 寫入並提交。正式表 `RPT_SEQ` 為 identity，bulk 不帶此欄。
- [Expected Graph](expected-graph.md)對[Observed Graph](observed-graph.json)：七階段、Program route、目標政策及 SQL 查重→配號→插入→提交順序均 `MATCH`。靜態圖的限制見 [observed-graph.md](observed-graph.md)。
- `dotnet build` CLI：exit 0。完整 Unit 1,367／1,367 PASS；其中教6 12 案 PASS、來源學校查詢 3 案 PASS。Architecture 37／37 PASS。共用 Python 教6結構測試 2 案以函式直接執行 PASS；此環境的系統 Python 無 pytest 套件，因此沒有宣稱 pytest runner 的正式收集結果。
- 完整 build／unit／lookup／architecture 原始 log 與 process exit 封存於 [implementation-validation-logs.tar.gz](evidence/implementation-validation-logs.tar.gz)，SHA-256 `6ab927063e816fee7766733a3931bad5a891b03fbb41e17118d96fc1212a528c`。
- 原件、CLI JSON、正式 schema 唯讀 metadata 與隔離 SQL 的逐欄結果及重匯／故障重試見[驗收紀錄](acceptance-record.json)。
