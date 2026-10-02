# Accounting CLI 學校查詢策略收斂 Handoff

## Metadata

- item_type: `handoff`
- status: `superseded_by_current_contract`
- owner: `尚待確認`
- layer: `core.progress`
- created_at: `2026-07-14`
- modified_by: `codex`
- source:
  - `external/issues/accounting-university-lookup-strategy-issue.md`
  - `PR #312 review：UniversityQueryService 與 --university-lookup 修正`
- related_artifacts:
  - `src/cli/src/IPWeb.AccountingImport.Cli/Queries/IUniversityQueryService.cs`
  - `src/cli/src/IPWeb.AccountingImport.Cli/Queries/DapperUniversityQueryService.cs`
  - `src/cli/src/IPWeb.AccountingImport.Cli/Accounting/UniversityKeyResolvers.cs`

## 現行處置

2026-10-02已依runtime2.0移除十個會計command的lookup selector；舊token在IO前拒絕，Mode=Legacy只保留artifact相容。SQL遵循使用者後續核准的shared-university-lookup2.1，保留CURRENT／IS_OLD與既有匹配，不套用下列舊草案的SQL重寫。shared resolver仍被學生command使用，不在會計範圍內改其API。最新驗證見`src/cli/docs/accounting/stage-role-refactor-2026-10-02/audit-board.yaml`與`plan/reviews/migration-batch-closeout/2026-10-02-accounting-maintenance-review.md`。

## 歷史分析 — 2026-07-14

1. 校務評鑑 CLI 已移除不實的 `legacy|dapper` 公開選項，改為單一 `UniversityQueryService` 邊界，並在呼叫前處理四碼學校代碼正規化。
2. Accounting CLI 的 10 個子命令仍接受 `--university-lookup legacy|dapper`。
3. 10 個子命令的兩種選項皆建立 `DapperUniversityQueryService` 與 `LegacyUniversityKeyResolver`；唯一差異是 resolver 的 `Mode` 文字。
4. `DapperUniversityQueryService` 目前以 `RIGHT('00'+CAST(UNIVERSITY_ID AS VARCHAR),4)` 處理比對，尚未將正規化與精確比對收斂到與校務評鑑相同的責任邊界。

## 歷史待交接工作（由現行處置取代）

1. 以 issue 的 Done Criteria 決定公開介面：預設採移除 `--university-lookup`，除非需求方明確要求兩種不同且可驗收的策略。
2. 將學校代碼四碼正規化集中於查詢服務呼叫前的共用邊界，並改用精確、參數化查詢。
3. 收斂或重新命名 `LegacyUniversityKeyResolver`，避免名稱暗示不存在的 legacy adapter。
4. 同步更新 10 個子命令的使用說明、契約、PRD、品質報告與功能測試。
5. 在隔離驗收環境驗證學校查詢結果；正式資料庫驗收資料與連線資訊尚待確認。

## 歷史驗證要求

- 對每個受影響子命令驗證：無效的已移除選項不再出現在使用說明或契約中。
- 驗證四碼正規化、找不到學校與查詢例外會在寫入計畫前停止。
- 驗證查詢 SQL 使用參數，且不再依賴資料庫端的字串補零運算作為公開行為。
- 執行受影響的單元與功能測試；完整驗收結果尚待確認。

## 歷史交接邊界

- 本 handoff 是後續修正工作的進度快照，不代表 Accounting CLI 已完成修正或已通過正式資料庫驗收。
- 不得將本文件中的待交接工作與 PR #312 已完成的校務評鑑修正混為同一份變更。

## 參考來源

- [Accounting CLI 學校查詢策略語意不一致 Issue](../../external/issues/accounting-university-lookup-strategy-issue.md)：正式待處理範圍與完成條件。
- `src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/`：10 個受影響子命令的實作位置。
- `src/cli/src/IPWeb.AccountingImport.Cli/Queries/DapperUniversityQueryService.cs`：現行學校查詢 SQL。
- `src/cli/src/IPWeb.AccountingImport.Cli/Accounting/UniversityKeyResolvers.cs`：現行 resolver 行為。
