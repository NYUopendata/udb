# Worklog

日期：2026-11-02。P1～P3屬本輪規劃交付；產品WI00～WI09仍為PLANNED。

## P1：來源與舊版分析

- 完成：四個入口與資料寫入／書冊下游調查；讀取 research 知識及 Kernal Seed。
- 證據：15 活頁簿 metadata（13 原始候選＋2 舊整理參考）、19 DataTable、32 SQL 靜態索引。
- 驗證：來源唯讀；JSON 可解析；不執行外部 SQL；未啟動 Docker，未執行 legacy WinForms。
- 關鍵發現：原始 `.xls`、多列表頭、sheet 別名不符、跨表非原子 bulk、專長身份歧義、缺出版 View 定義。
- 使用者補充已接收：不使用 plan skill；教師專長獨立命令；新增 create-material-view／creat-book；標準表單列標題與標準欄名。
- 下一步：標準 workbook 契約、19 表 schema 與參照關係、四命令架構和規則決策表。
- commit：本段與本階段文件一同原子簽入，SHA 由下一邊界記錄，避免自我引用。

## P2：資料契約與架構

- P1 commit：`4bd52f98f`。
- 完成：12表單列表頭與標準中文欄名JSON／投影，114兩來源映射，四命令介面，分層依賴、具名規則、交易與19表schema計畫。
- 發現：正常教師專長450字，但QC歷史與查詢表只有250字；學制DataTable decimal對到SSDL numeric(18,0)。這些需要明示相容裁定，不能靜默截斷或捨入。
- 已區分：create-material-view為資料表實體化；creat-book只讀書冊snapshot；expertise-diff獨立命令。
- 驗證：標準欄名無重複／換行、JSON解析、文件連結檢查。沿用同程式基準build與4,155通過／33條件跳過的回歸結果；本批只有文件與設計契約。
- 下一步：BDD驗收矩陣、完整來源回放、獨立oracle、分批執行與停止規則。

## P3：驗收與執行計畫交付

- P2 commit：`cef6d4060`。
- 完成：53個BDD情境、T0～T6驗證層、來源／DB／衍生產物獨立oracle、Docker完整回放、scope保護、故障與產物恢復、DOCX內容／版面驗收。
- 完成：WI00～WI09十項工作，每項明訂Outcome、Verification Surface、Constraints、Boundaries、Iteration Policy、Blocked Stop Condition、Current progress／atomic commit。
- 完成：U01～U08使用者已指定事項、A01～A08設計建議、Q01～Q13證據／決策缺口，並區分阻塞的工作項目。
- 文件驗證：JSON、Markdown本機連結、12表單列表頭／欄名唯一性、欄位投影、19表EDMX對照存在、四命令契約、CaseId唯一性、73筆來源hash均通過。清除P2欄位投影檔案多餘EOF空白。
- 實際命令：`python3 core/design/ulist-cli-migration/scripts/validate_documents.py --repo . --verify-input-hashes --output core/design/ulist-cli-migration/evidence/document-validation.json`；結果exit0。
- Python盤點與檢查工具：語法編譯通過；collector在13份raw＋2份legacy整理檔實際執行，僅讀取metadata／headers，不做產品轉換。
- 既有CLI驗證：本輪P1前已執行 `dotnet build src/cli/IPWeb.AccountingImport.slnx --no-restore` 與 `dotnet test ... --no-build --no-restore --filter FullyQualifiedName!~IPWeb.AccountingImport.UnitTests.UniversityRegistrationImportExceptionTests`，兩者exit0；4,155 passed、33 skipped、0 failed。排除的是使用者既有未追蹤測試，不屬本案；後續P2／P3無產品程式改動，未無理由重跑。
- 限制：沒有新版normalize／四命令／DDL／Docker實寫或書冊渲染驗收；不能以既有CLI回歸替代本案產品驗收。
- 下一輪：從WI00鎖定來源profile及規則，再進WI01～WI03；缺書冊View只阻塞書冊相依工作。
- P3 commit與本段一起簽入；最新SHA由 `git log -1 -- core/design/ulist-cli-migration` 查詢。
