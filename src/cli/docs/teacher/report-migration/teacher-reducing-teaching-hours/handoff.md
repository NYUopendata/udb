# 教21-1 raw 遷移交接

2026-11-04 最新裁定：使用者要求系名直接寫入，撤銷必須使用 nvarchar 的限制；文字 NULL 轉空。當期高教個人列由 Python 投影標準15欄、CLI 彙總八原因，依[直接寫入契約](../teacher-direct-storage-20261104.md)執行；驗收與補匯見[當期紀錄](../teacher-direct-storage-acceptance-20261104.md)。以下保留 11410 舊批次歷史，不能作為當期 schema 阻擋依據；舊48筆修復及衍生 view 未因此執行。

## 範圍與狀態

工作目錄 `/home/cys/core/projects/udb-teacher21`，分支 `migration/teacher21`。公開 CLI `teacher-reducing-teaching-hours import` 以兩份核定的 11410 原件，經 JSON mapping 與共用 Python 平面化後寫入 `dbo.sird_regular_teacher_reducing_teaching_hours`。技職 4,208 列與高教第二次 7,404 列各展開八原因，合計 92,896 raw 列。時數以 DECIMAL(10,2) 及來源浮點殘差容差處理；系名只去頭尾空白並保留來源 Unicode 碼點。

Gate 1–4 已由主 agent 分關審查；狀態為 **114_UNICODE_ISOLATED_RAW_PASS_FORMAL_SCHEMA_PENDING**。實作與證據本地 scoped commit 為 `a64157369db4be99e69fef501f66b0adc2b70239`，未推送。本次僅本機 `nvarchar(150)` 隔離庫 raw 驗收通過，正式庫 0 寫入。正式 schema 目前是 `varchar(150)`，會改變六個來源列的字形；正式 DDL、既存 48 筆修復、正式匯入及發布均未完成。教21-2 從同一 raw 產生校級 view，無獨立匯入，本輪未驗 view 輸出。

## 可重查證據

- [來源評估](gate1-source-assessment.md)、[使用者決策](decision-record.md)、[契約](contract-candidate.md)：兩份來源的粒度／SHA、八原因、重匯鍵、缺值與原字形語意。
- [Gate 2 RED](gate2-red-record.md)、[Gate 3 實作](gate3-implementation-record.md)、[Expected Graph](expected-graph.md)與[Observed Graph](observed-graph.md)：有效 assertion RED、公開 CLI JSON 預覽及功能／架構測試。
- [Gate 4 Unicode 隔離驗收](gate4-unicode-acceptance.md)：獨立原件 oracle 對平面、JSON 與隔離 SQL 逐鍵逐欄；同值、舊鍵、異值、缺原因、雙鍵、SQL rollback／retry 及正式 48 筆隔離轉型回放。原始摘要[唯讀副本](evidence/gate4-unicode-summary-original.json)，完整暫存證據 `/tmp/udb-teacher21-gate3/`。舊 `varchar` 庫字形失配另有[保留紀錄](gate4-blocked-status.md)，不得視為通過。
- [Unicode 設計變更](gate4-unicode-design-change.md)與[正式 schema 草案](formal-unicode-schema-plan.md)：追加 RED→GREEN、SQL type guard、索引及 view 依賴、六組 48 筆修復前置檢查；草案未在正式庫執行。
- [Gate 5 收尾](gate5-closeout.md)：本地驗證及提交範圍。

## 後續界線

正式 schema 變更須取得獨立授權，由 DBA 核對目前 schema／唯一鍵／既存值、下游 view 契約與回退條件後執行；接著重做正式匯入及教21-1／教21-2 view 驗收。隔離庫 PASS 不能替代這些正式步驟。112／113 及其他 11410 候選版本未納入本次來源範圍；跨年度盤點身分維持 provisional。
