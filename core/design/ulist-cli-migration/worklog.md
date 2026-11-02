# Worklog

## P1：來源與舊版分析

- 完成：四個入口與資料寫入／書冊下游調查；讀取 research 知識及 Kernal Seed。
- 證據：15 活頁簿 metadata（13 原始候選＋2 舊整理參考）、19 DataTable、32 SQL 靜態索引。
- 驗證：來源唯讀；JSON 可解析；不執行外部 SQL；未啟動 Docker，未執行 legacy WinForms。
- 關鍵發現：原始 `.xls`、多列表頭、sheet 別名不符、跨表非原子 bulk、專長身份歧義、缺出版 View 定義。
- 使用者補充已接收：不使用 plan skill；教師專長獨立命令；新增 create-material-view／creat-book；標準表單列標題與標準欄名。
- 下一步：標準 workbook 契約、19 表 schema 與參照關係、四命令架構和規則決策表。
- commit：本段與本階段文件一同原子簽入，SHA 由下一邊界記錄，避免自我引用。
