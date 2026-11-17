# Verification 遷移準備

- status: candidate（未核定的現況與設計提案）
- owner: 待指定之系統負責人；分析起草：Codex
- captured: 2026-11-17
- source revision: `aef7322e77c6f8e12fc44b9de7fb5a73e2b5f4c5`
- 範圍：`slnOpenInfo/Areas/Backend/Controllers/Verification` 的四個 Qa Controller，以及理解它們所必要的 View、Service、Repository、共用檔案操作與 DB View 文件。
- 明確排除：`QcTeacherExpertiseController`、`QcTExpertiseErrorController`、`QcPublishedController`、`QcPublishedErrorController`，未分析其實作。

使用者已確定：以能力、職責、核心邏輯等價、驗證機制及執行流程為優先；既有 IdentityServer 負責登入；API 服務先於 UI。這不等於核定所有舊有行為，或授權本輪開始實作與切換。

## 閱讀入口

**本輪優先審查：[規格審查稿](review/README.md)**。已補逐入口／Service行為、L1–L6規格、Google API契約及[待裁定事項](review/05-review-decisions.md)。API設計以[新契約](review/03-api-contract.md)為準；前版路由不再作為本輪設計依據。原20個schema物件外，另補[SYS_B_FILE_LOG](review/04-data-and-acceptance.md)。

1. [現況、證據與差異候選](analysis.md)：能力清冊、執行流程、資料口徑、O/D 對照。
2. [API 與遷移準備提案](api-preparation.md)：職責邊界、操作契約、驗收與切換待決。
3. [來源錨點](evidence.md)：版本、檔案、行號及雜湊。

4. [完整分析範圍與完成口徑](analysis-scope.md)：Controller、驗證、Service、Repository 與 schema 的覆蓋與缺口。
5. [資料結構分析](schema/README.md)：20 個物件的欄位清冊、來源證據與 schema 差異。

6. [SQL Server 容器模擬](simulation/README.md)：隔離資料庫、合成資料與18項SQL檢查；正式API／舊應用程式驗收仍未執行。

7. [後續有序工作項目](work-items/README.md)：23 項候選工作及其依賴、驗收成果、滿足／失敗／終止／成功條件；先補證據及核定邊界，再進行 API、UI 與切換。清單完成不等於實作或上線放行。

## 多輪工作接續

使用 [state.json](state.json) 作為唯一執行進度，搭配 [goal 多輪執行規則](work-items/goal-runbook.md)。每輪交付成果、證據與狀態同一次 atomic coding commit；未滿足前置或驗收的工作不能跳過。建立狀態檔不等於已啟動 goal 或已完成遷移。

## 已確認的業務規則

M18–M20 最新補充：[即時學校進度、紅黃綠狀態及 legacy UI 操作](review/06-ui-and-progress.md)。第一階段全部表冊檢核完成但尚未核章上傳仍為黃色；有效上傳才轉綠。可建立本期兩階段表冊，並依角色提供檢核、快速檢核、多選完成、列印與作業完成。

M16/M17最新確認：[核章前允許撤回、批次允許部分成功](review/decisions-withdrawal-and-batch.md)。撤回後該表回未檢核並保留歷史；批次成功項保留、失敗項可補做；全校全部表冊完成才能下載核章總表的門檻不變。

最新補充見[M11–M15確認紀錄](review/decisions-2026-11-17.md)：解鎖到作業期程結束；未完成者到期仍未完成；第一階段全校負責表冊全部完成才能下載核章總表；管理者只能解鎖、不能代填；兩階段各自檢核，只有第一階段由學校檢核並核章上傳，第二階段由內部人員檢核完畢後結束準備公開。以下學校核章規則適用第一階段；第一階段依預定日期公開，實際發布介接另行查證。

- M10：API使用Google API設計指引；先從legacy回填規格供使用者審查。來源為本輪使用者要求；不代表新資源名稱、數值限制及其餘政策已核定。

- M01／D02：以「學校＋期別＋表冊」共用完成狀態，另記實際操作人。同校 A 完成後，有該表冊讀取權的 B 看到相同完成狀態。來源為本次對話使用者確認；其餘規則不因此視為核定。

- M02／D05（業務判準）：完成檢查並送出問題備註仍算完成檢核；資料修正由資料單位在期間內重新供數，另行處理。重新供數後的再檢核規則見 M03。

- M03、M04／D20：以「期別＋表冊＋學校」判定再檢核範圍。同張表冊即使包含 150 校，也只有該表冊資料實際異動的學校需重驗這張；其他學校及該校未異動表冊保留原狀態。受影響學校重驗後須重新核章上傳（M05）。

- M05／D21：受影響學校再次檢核完成後，須重新列印核章總表、核章並上傳；舊附件不能充當此次重新核章上傳的完成證據。舊檔保存方式仍待定；一般核章後修改規則見 M06。

- M06／D09：核章總表上傳完成即結束該次作業，學校不能自行修改檢核備註。資料異動後依 M03–M05 再次檢核、重新核章上傳；管理者可設定或解鎖作為例外（M07），解鎖範圍見 M08。

- M07／D09：管理者可透過設定或解鎖，允許已上傳核章的作業後續修改；一般學校帳號不能自行解除限制。解鎖範圍已由M08確認、期限已由M11確認至作業期程結束；M14禁止代校填寫；修改後核章處置見M09，未修改核章效力仍待確認。

- M08／D09：管理者解鎖須支援「某校在指定期別的指定表冊」及「某校整期作業」兩種範圍；不影響其他學校、其他期別。

- M09／D09、D21：管理者解鎖後，學校修改檢核內容，須重新列印核章總表、核章並上傳；兩種解鎖範圍均適用。僅解鎖而未修改的處置尚未確認。

## Context

- `/home/cys/core/research/core/knowledge/brownfield-requirements-interview-standard.md`
- `/home/cys/core/research/core/knowledge/migration-standard.md`
- 本專案 `CHARTER.md`、`PRINCIPLES.md`、`core/README.md`、`external/README.md`。

依棕地規範將候選資料保留在 external，不升格為已核定 As-Is／To-Be。現況解析與遷移執行提案分檔；後者尚非可執行切片計畫。

## 證據界線

已完成範圍內靜態程式走查及既有 ERD View 定義閱讀。**未連正式 DB、未操作舊 UI、未執行正式 API、未寄信、未上傳真實檔案、未變更應用程式。** 後續已依使用者授權完成隔離容器SQL模擬（18項檢查），詳見 simulation/；這不構成正式等價驗收。 View 文件匯出日期為 2026-02-12，不能當作當前正式 DB 定義。使用率、實際資料值域、部署與交易效果尚未知。

Phase 0 尚未完整通過：仍缺現行 DB／資料剖析、共用骨幹遞移依賴圖與 fan-in/out、獨立第二分析者比對及維護方人工審核。不得宣稱遷移可開工或行為等價已驗證。本輪未派第二 agent；雙分析與抽樣審核列入後續門檻。
