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

2026-10-06 文件校正（候選，待 PR review）：2026-10-02 已依 runtime2.0 移除十個會計 command 的 lookup selector；舊 token 在 IO 前拒絕，Mode=Legacy 只保留 artifact 相容。學校查詢依使用者已核准的 [shared.university_lookup 3.0.0](../../src/cli/docs/contracts/shared-university-lookup.contract.yaml)，保留既有四字元匹配、ACTIVE=Y、IS_OLD 為 NULL 或非 Y，以及 DISTINCT key/name 與唯一候選拒絕。CURRENT／state 屬呈現端事項；Closed、Reorganized 或無 state 的合格來源仍回傳來源 master key，不映射至後繼學校。各表缺校策略、exact-ID 方法與共用 resolver API 保持不變，下列歷史 exact-ID 提案不作為現行規則。

來源查詢隔離 SQL 驗證見 [2026-10-05 source lookup sync](../../plan/reviews/migration-batch-closeout/2026-10-05-source-lookup-sync.md)；未宣稱目前正式資料庫或全部來源活頁簿重播通過。

2026-10-06 oracle 修正（候選，待 PR review）：依使用者核准，snapshot oracle 的代碼、key、名稱候選比較去除頭尾空白、不區分大小寫；輸出 key 保留首個等價候選的大小寫並 trim，真實異鍵／異名仍拒絕。ACTIVE／IS_OLD 資格與 runtime SQL 不變，原始 snapshot 原值保留。規則與測試計畫見 [共用來源學校查詢 narrative](../../src/cli/docs/contracts/narratives/shared-source-university-lookup.md)。新增案例在修正前重現 9 failures／8 errors（含 subtests），修正後同一組 13 tests 通過；對應 [PR #325 review](https://github.com/NYUopendata/udb/pull/325#discussion_r4181889646)。此正規化不代表完整 SQL Server collation 模擬，尤其不宣稱 SQL 原始比較忽略前導空白。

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

- [Accounting CLI 學校查詢策略語意不一致 Issue](../../external/issues/accounting-university-lookup-strategy-issue.md)：外部問題來源與歷史提案；現行規則以上述 3.0 契約為準。
- `src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/`：10 個受影響子命令的實作位置。
- `src/cli/src/IPWeb.AccountingImport.Cli/Queries/DapperUniversityQueryService.cs`：現行學校查詢 SQL。
- `src/cli/src/IPWeb.AccountingImport.Cli/Accounting/UniversityKeyResolvers.cs`：現行 resolver 行為。
