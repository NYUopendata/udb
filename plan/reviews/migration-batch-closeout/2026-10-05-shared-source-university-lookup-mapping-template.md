# 共用來源學校查詢：等價與刻意差異

## 對照範圍

- Legacy：`ImportExcel/Queries/UniversityQueryService.cs` 的 `Initial`／`Find`。
- 修改前新 CLI：HEAD `b9dafcb5e` 的 `DapperUniversityQueryService.CurrentUniversityKeySql`。
- 本批：`src/cli/src/IPWeb.AccountingImport.Cli/Queries/DapperUniversityQueryService.cs` 的 `SourceUniversityKeySql`，以及共用服務介面說明、學生／會計／研1／研4長期驗收 oracle。
- 完整 caller inventory：`src/cli/docs/shared-source-university-lookup/2026-10-05/callers.md`。39個已提交入口；既有 dirty AcademicExchange 不納入提交。

## 保持與修改

| 面向 | Legacy／原新 CLI | 本批 |
| --- | --- | --- |
| 匯入來源 | SYS_B_UNIVERSITY；Legacy額外left join呈現表 | 仍以SYS_B_UNIVERSITY為準 |
| 呈現狀態 | Legacy Find預設CURRENT，false取消；原新CLI固定EXISTS CURRENT | 依使用者核准取消CURRENT資格，不做successor映射 |
| 有效／舊校 | 原新CLI ACTIVE=Y且IS_OLD null或非Y | 完全保留，不改為Legacy Find(false)的全候選 |
| 代碼 | 原新CLI RIGHT('00'+CAST(ID AS VARCHAR),4) | 原式不變；短碼與英數同樣匹配 |
| 候選 | Legacy FirstOrDefault；原新CLI DISTINCT key/name與QuerySingleOrDefault | 保留原新CLI唯一候選；不退回第一筆 |
| exact-ID | 校務評鑑／研5使用既有第二種查詢 | SQL與行為完全不變 |
| 缺校 | 各CLI既有skip、empty、'-'或error | 不統一改策略 |
| 寫入／副作用 | 原各表writer、transaction、sequence與log | 不修改；查詢測試只寫明示隔離fixture並rollback |
| 架構 | 同一query service與pipeline executor | 無新介面／策略字典／executor；Roslyn節點／邊無漂移 |

這是使用者授權的業務修正，不聲稱對Legacy CURRENT或FirstOrDefault完全等價。路由、分頁、排序、匯出與報表呈現不在本批修改範圍。

## 驗證與限制

已完成predicate與oracle有效RED、完整測試、fresh Roslyn和全新14356隔離SQL交易驗證；提交快照結果另見同批second-agent-review-prompt與commit-closeout。正式DB未連線、今日schema/reference未驗、全部報表Excel未重播。10/2 snapshot僅歷史觀察，既有各表驗收證據不追溯升格。
