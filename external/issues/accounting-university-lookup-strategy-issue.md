# Accounting CLI 學校查詢策略語意不一致 Issue

## Metadata

- item_type: `issue`
- status: `resolved_under_runtime_2_0`
- priority: `high`
- owner: `尚待確認`
- source: `2026-07-14 校務評鑑 CLI PR #312 review 修正後的橫向檢查`
- related_artifacts:
  - `src/cli/src/IPWeb.AccountingImport.Cli/Queries/IUniversityQueryService.cs`
  - `src/cli/src/IPWeb.AccountingImport.Cli/Queries/DapperUniversityQueryService.cs`
  - `src/cli/src/IPWeb.AccountingImport.Cli/Accounting/UniversityKeyResolvers.cs`
  - `core/progress/accounting-university-lookup-handoff.md`
- proposed_promotion_target: `core/design/specs`

## Problem

現行處置（2026-10-06 文件校正）：會計 CLI 依 runtime2.0 移除不實 selector；SQL／normalization 遵循已核准的 [shared.university_lookup 3.0.0](../../src/cli/docs/contracts/shared-university-lookup.contract.yaml)。保留既有四字元匹配、ACTIVE=Y、IS_OLD 為 NULL 或非 Y、DISTINCT key/name 與唯一候選拒絕；CURRENT／state 不限制來源 master 選取，Closed、Reorganized 或無 state 的合格來源仍回傳來源 key。各表缺校策略與 exact-ID 方法不變，不採用本歷史 issue 的 exact-ID 重寫提案。共用 resolver 的 Legacy 名稱保留 artifact／學生 caller 相容，不代表另有 legacy adapter。最新隔離驗證見 [2026-10-05 source lookup sync](../../plan/reviews/migration-batch-closeout/2026-10-05-source-lookup-sync.md)，不代表目前正式資料庫或全部活頁簿重播已驗收；下文保留原始問題及提案。

Accounting CLI 的 10 個匯入子命令都公開 `--university-lookup legacy|dapper` 選項，但兩個選項都建立相同的 `DapperUniversityQueryService`，並交由相同的 `LegacyUniversityKeyResolver` 執行查詢。選項值僅改變 `Mode` 追蹤字串，並不改變查詢服務、SQL、資料來源或回傳結果。

此行為與 CLI 選項所表達的可選策略不一致，也使使用者難以判斷 `legacy` 與 `dapper` 是否有不同資料相容性、連線條件或查詢語義。

## Goal

將 Accounting CLI 的學校查詢收斂為一個真實且可說明的公開行為：

1. 移除沒有行為差異的 `--university-lookup legacy|dapper` 公開選項，或在有明確需求與驗收條件時實作兩個真正不同的策略。
2. 由 `IUniversityQueryService` 承擔學校查詢邊界；呼叫端先完成學校代碼的正規化，再交由服務執行精確、參數化的查詢。
3. 讓 CLI 使用說明、契約、測試與實際行為一致。

## Scope

本 issue 的處理範圍如下：

1. 檢視並修正下列 10 個子命令中的 `--university-lookup` 使用說明、參數解析與 resolver 建立邏輯：
   - `BalanceOfPaymentsCommand`
   - `BalanceSheetCommand`
   - `CashFlowsCommand`
   - `FinancialSituationCommand`
   - `PrivateAllIncomesCommand`
   - `PrivateCapitalExpenditureCommand`
   - `PrivateCurrentExpenditureCommand`
   - `RelatedRatioCommand`
   - `TuitionsFeesIncomeCommand`
   - `WebAddressCommand`
2. 檢視 `DapperUniversityQueryService` 與 `LegacyUniversityKeyResolver` 是否仍以名稱或查詢語義暗示不存在的雙策略。
3. 更新受影響的 CLI 契約、敘事、PRD、品質報告與功能測試。
4. 補齊正常化、找不到學校、CLI 不接受已移除選項，以及查詢策略一致性的測試。

## Non-goals

- 不在本 issue 變更 `SYS_B_UNIVERSITY` 的資料內容或資料表結構。
- 不在未取得需求與驗收證據前新增第二套 legacy adapter。
- 不變更各財務匯入資料的業務欄位、持久化規則或資料庫寫入流程。

## Risks And Friction

- 保留沒有實際差異的選項會形成虛假的相容性承諾，並使維運與除錯誤判策略差異。
- 若學校代碼正規化仍分散在 SQL 或命令端，跨子命令的查詢結果可能不一致。
- 直接刪除選項但未更新契約、說明與測試，會造成公開 CLI 介面與文件漂移。

## Done Criteria

1. 10 個子命令不再公開無效的 `legacy|dapper` 策略選項，或每個選項都有不同且已驗收的行為。
2. 學校代碼在查詢服務前正規化為四碼，且查詢採精確、參數化比對。
3. 所有受影響的契約、敘事、PRD、品質報告及測試與實際 CLI 行為一致。
4. 受影響的單元、功能與整合測試通過。
5. 不存在只改變 `Mode` 字串、卻不改變查詢行為的公開選項。

## Notes

- 此 issue 來自 PR #312 的兩項 review 建議：SQL 大小寫問題已修正；學校查詢選項問題已於校務評鑑 CLI 收斂，但 Accounting CLI 尚未套用。
- 來源活頁簿與正式資料庫的完整驗收證據不屬本次橫向檢查範圍，狀態為尚待確認。

## 參考來源

- [PR #312](https://github.com/NYUopendata/udb/pull/312)：`--university-lookup legacy|dapper` review thread 與校務評鑑修正背景。
- `src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/`：10 個受影響 Accounting 子命令的實作來源。
- `src/cli/src/IPWeb.AccountingImport.Cli/Queries/DapperUniversityQueryService.cs`：目前兩個選項共用的查詢實作。
- `src/cli/src/IPWeb.AccountingImport.Cli/Accounting/UniversityKeyResolvers.cs`：目前僅將選項值保留為 `Mode` 字串的 resolver 實作。
