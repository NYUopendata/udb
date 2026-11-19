# FORM schema 接線前的測試來源快照

保存 LegacyConsolidatedHttpTests、LegacyConsolidatedResourceReadTests、LegacyConsolidatedConfigRepositoryTests 修改前完整原碼。來源為基線 HEAD 17d3b361a45696eaf56126e080e128b6f95450f1. 這些是隨 schema 接線調整的 fixture，不標為既有測試錯誤。

對照：舊名稱 fixture 明確寫入 RESOURCE_ID，未知時間 fixture 明確保持 NULL；Repository 回執案例改用 63 字元 ID 並驗證歷史排序／時間，HTTP 並行及故障案例也使用 63 字元 ID。保留原測試目的，不新增排列組合案例。各原碼 SHA-256 隨本輪 state.artifact_hashes 保存。
