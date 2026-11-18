# Verification 遷移規格審查稿

> 2026-11-19 核章流程已依[截止前重傳、單檔刪除及檢核修改裁定](decisions-signature-replacement.md)修訂；舊的「上傳即鎖定」文字與實作待分輪汰換，不能作為目前驗收判準。

- status: candidate / pending-review；2026-11-17。
- owner: 業務與系統負責人待指派；起草：Codex。
- legacy revision: `aef7322e77c6f8e12fc44b9de7fb5a73e2b5f4c5`；來源行號與雜湊見 [來源錨點](sources.md)／[機讀清單](sources.json)。
- 本稿回填已走查的 Controller、Service、Repository、驗證與資料結構；新設計仍須審查，不是實作或上線放行。

目前基線進度請從 [WI-01 審查交付與剩餘界線](../baseline/review-readiness.md) 進入：已完成現行唯讀 metadata／聚合剖析及隔離容器對照，背景排程已依[使用者範圍確認](05-review-decisions.md#scope-2026-11-18)排除，不再要求 job 清冊；待核對既有來源版本、受控輸出及獨立複核。舊結構只作現況證據，新設計依[合理設計原則](04-data-and-acceptance.md)與已確認業務規則；歷史各輪「尚未取得 DB」等描述不再當作目前缺口。唯一執行狀態見 [state.json](../state.json)。

建議先讀[業務規則與流程](02-requirements-and-flow.md)，再看[審查清單](05-review-decisions.md)。M01–M20已確認的部分不重問；[五項回答紀錄](decisions-2026-11-17.md)回填期程、全校下載門檻、禁止代填及兩階段流程；[M16/M17](decisions-withdrawal-and-batch.md)已確認核章前允許撤回、批次允許部分成功，Q04關閉。最新[M18–M20](06-ui-and-progress.md)補上即時全校進度、核章成功才綠、本期兩階段作業及legacy UI對照。

| 文件 | 目的與規格層次 |
|---|---|
| [01 現況行為契約](01-legacy-contracts.md) | As-Is：逐入口、Service 查詢語意、驗證及副作用，不把程式缺陷提升成需求 |
| [02 業務規則與流程](02-requirements-and-flow.md) | L1–L3：能力、責任、已確認不變式、狀態與事件 |
| [03 API 契約](03-api-contract.md) | L4–L5：資源、操作輸入／輸出、授權、HTTP、冪等、錯誤；依 Google AIP |
| [04 資料與驗收](04-data-and-acceptance.md) | L5–L6：舊表到新概念、唯一性、交易、查證與驗收 |
| [06 UI 與即時進度](06-ui-and-progress.md) | M18–M20、核章成功才綠、legacy操作對照及來源；不變更階段權限 |
| [05 待裁定事項](05-review-decisions.md) | 業務問題、技術提案、外部證據缺口分開；每項有建議及影響 |
| [後續有序工作項目](../work-items/README.md) | 23 項候選工作：依賴、驗收成果、滿足／失敗／終止／成功條件；API 先於 UI，尚未執行 |
| [M11–M15確認紀錄](decisions-2026-11-17.md) | 使用者原文、已確認範圍及尚未回答部分；避免把對話1–5錯當文件Q01–Q05 |
| [M16/M17確認紀錄](decisions-withdrawal-and-batch.md) | 核章前撤回與批次部分成功已確認；接續關閉前輪疑義 |

本輪 API 審查以 03 為準；上層 [api-preparation.md](../api-preparation.md) 的舊路由與錯誤封裝只保留為前版紀錄，不能混用。完整舊觀察 O01–O19、差異 D01–D21、M01–M09 與 E1–E15 仍保留在 [analysis.md](../analysis.md)、[前版提案](../api-preparation.md)，本稿以穩定編號串接，不覆寫原始事實。

範圍固定為四個 Qa Controller。`QcTeacherExpertiseController`、`QcTExpertiseErrorController`、`QcPublishedController`、`QcPublishedErrorController` 不分析。SysFile、身分／學校對照、共用 Controller／Service／Repository 僅作為必要依賴分析。

採用 context：[棕地規範](/home/cys/core/research/core/knowledge/brownfield-requirements-interview-standard.md)、[遷移規範](/home/cys/core/research/core/knowledge/migration-standard.md)、[規格分層](/home/cys/core/research/core/knowledge/spec-layering-policy.md)，以及專案 CHARTER／PRINCIPLES。依 `external/README.md` 留在候選層，未升格 `core/`。

證據級別：**observed** 是指定版本的靜態程式／模型事實；**confirmed** 是使用者已確認業務規則；**proposed** 是可供審查的設計；**open** 必須補證據或裁定。Google 指引決定 API 表達方式，不替代業務決策。

目前完成的是可審查規格與部分實際基線，不是完整遷移驗收。現行 DB 已完成指定範圍唯讀查證；舊站正式入口、外部登入權限實例、正式 API、實際檔案／郵件故障測試仍未驗證。既有 SQL 容器 18 項模擬 PASS 的證據邊界不變，不涵蓋後續期程及 Second 內部檢核新增規格。Second 舊入口／任務粒度與發布邊界（X08）、獨立複核及 cutover 核定仍未完成；最新資料剖析範圍與剩餘缺口見上方 WI-01 交付表。

本輪[文件檢查紀錄](checks.json)核對本地連結、41個來源檔的SHA-256與325個宣告行錨點，以及排除範圍；未把文件檢查標作API、AIP合規或業務驗收通過。
