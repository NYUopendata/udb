# 教7 交接

113 學年度、11410 第三次技專與高教兩份教7原件的 raw 匯入已完成本機隔離驗收；主 agent 終審通過；實作與證據 commit `4f652c25a`（未推送）。證據入口：[契約](contract-candidate.md)、[來源與前處理](preprocessing-evidence.json)、[原 18 案 RED](red-evidence.json)、[新增三案批次 RED](batch-red-evidence.json)、[Observed Graph](observed-graph.json)、[驗收紀錄](acceptance-record.json)及[最終證據索引](evidence/final-evidence-index.json)。

最終程式快照 build 成功，Unit 1,390／1,390、Architecture 37／37、Python 2／2，TRX 與原始 logs 已封存。兩來源 312 原列展開 1,248 raw；原件獨立 oracle 對 JSON 與本機隔離 SQL 逐欄零差。完整重匯忽略 1,248 筆；獨立預置 1,246 筆的 partial DB 只補 2 筆且既存列與序號正確；真 SQL CHECK 故障後既存列及 `SEQ_RPT` 均未變，移除故障重試補 1,247 筆且原件 oracle 通過。正式 schema 與 206 校主檔僅唯讀，最終三個隔離庫的正式 metadata 比對和 master digest 證據已封存，正式庫零寫入。

commit 前審查補強了兩個校碼解析到同一 `UNIVERSITY_KEY` 的來源內自然鍵碰撞檢查，寫庫前拒絕並列明兩個原列；跨 `DATA_SOURCE` 的同 key 可分開匯入。新增兩個回歸測試；原 RED／Expected 快照保留原樣。原主 DB 的刪列後再補入僅為探索性測試，正式 partial 驗收採獨立預置 DB。衍生 view、其他年度、正式庫匯入與發布另案。
