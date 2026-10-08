# 教8 交接

工作目錄 `/home/cys/core/projects/udb-teacher`、分支 `refactor/teacher`。使用者核定 11410 第三次技專 `工作表1` 與高教 `工作表2` 兩份單表，資料為 113 學年度；本批只匯入 `dbo.SIRD_EMPLOYMENT_COUNSELOR` raw。重匯同鍵忽略且保留既存值，部分既存補缺；無效分類／人數逐列拒絕，CLI JSON 留原列、原值與中文原因。衍生 view、其他版本與正式發布另案。

Gate 1 契約與 Gate 2 原 22＋批次 4 案 Behavior RED 已由主 agent 審查；填充實作、Observed Graph、Python 前處理與本機隔離 SQL Gate 4 已通過審查。驗收入口：[契約](contract-candidate.md)、[前處理](preprocessing-evidence.json)、[RED](red-evidence.json)、[批次 RED](batch-red-evidence.json)、[Observed Graph](observed-graph.json)、[隔離驗收](acceptance-record.json)、[可提交證據索引](acceptance-evidence.json)。

隔離首匯 1,034 筆；原件獨立 oracle 對 8,272 原格與 JSON／SQL 逐欄零差。完整重匯 1,034 筆全忽略，既存完整列雜湊及 `SEQ_RPT` 不變；獨立預置庫 2 筆既存只補 1,032 筆，差異人數保留並在逐列原因顯示。真 SQL CHECK 故障後 1,032 筆回滾、2 筆既存忽略，完整列雜湊及序號不變；移除故障後重試補 1,032 筆。無效列隔離 fixture 4 筆拒絕、2 筆有效寫入。Unit 1,419／1,419、Architecture 37／37、Python unittest 2／2；正式庫零寫入。

Gate 4 重查正式 `HEIP_Conn` 得 SQL 18456；先前同輪唯讀 `sys.*` 查得之 schema 事實及 206 校主檔雜湊用於隔離重建，但完整 `sys.*` 原始輸出未保存，故不能宣稱本階段重新取得正式 live metadata 快照。完整逐列 process result 與本機 DB 設定留在 ignored `.local`；可提交 archive 只含摘要及測試 logs／TRX。

目前尚未 commit、push、merge 或寫正式庫。待主 agent 終審可提交證據與範圍，再選擇性 stage／commit 教8檔案並回填提交識別。
