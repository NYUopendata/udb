# 教5 交接

114 統計處單表摘要 `工作表1` 的 raw 表匯入、共用 Python 前處理與本機隔離驗收已完成；證據入口為 [驗收紀錄](acceptance-record.json)、[Observed Graph 擷取](observed-graph.json)及[來源對帳](source-parity.json)。目標為 `STAT_UNIVERSITY_TEACHER_STUDENT_RATIO`，147 校逐欄差異 0；重匯拒絕、實際 SQL 失敗回滾及修正重試均已驗。

本次正式庫只唯讀查驗 schema metadata，未查表內資料或寫入。參照學校主檔來自 2026-10-07 已驗的正式來源快照，隔離驗收不能替代正式資料作業。112／113 年及衍生 view 不在本次授權範圍，後續需各自建立契約與驗收。

可重跑的驗收工具位於 `oracle/`；本地原件及含完整參照／資料列的暫存留在忽略的 `.local/`，交付檔只保留摘要、雜湊和已篩選的執行 log。Python `pytest` 套件在此環境不可用，兩個相關回歸函式已直接執行通過；完整 .NET Unit 1355 案及架構 37 案通過。
