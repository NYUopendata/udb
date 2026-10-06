# Session Worklog

**Repository:** `/home/cys/core/projects/udb-school`
**Branch:** `refactor/school`

## Summary

校14新增網址檢查與完整原始列及原因雙工作表，匯入與報表結果獨立。

## Completed Work

- ApplyBusinessRules注入HTTP checker，3秒整請求、最多10併發、typed失敗分類
- ProjectResult Effect輸出問題資料與全URL14欄明細，CreateNew及路徑預檢
- 保留既有SQL新增語意；晚報表失敗不誤報匯入失敗、不重跑匯入

## Recent Commits

- `0ba7341a3 fix: 修正校10與校11來源分流及明細加總驗收`
- `27cec7772 docs: 更正校3待完成狀態並維持舊匯入流程`
- `d8c2583c7 fix: 完成校17雙表來源補驗並收尾校務十八表清單`
- `077f39f3c feat: 完成校16親屬任職人數匯入與隔離重播验收`
- `99d2132f1 feat: 完成校15全外語學程匯入與明示編碼投影驗收`
- `98bd8fe76 feat: 完成校14公開網址資料匯入與隔離驗收`
- `8e948bfb3 feat: 完成校13董事監察人名單與任期隔離驗收`
- `282c5f97e feat: 完成校12學雜費減免跨期整本匯入驗收`
- `b64461e75 feat: 完成校10與校11三來源離線匯入驗收`
- `624c8803f fix: 完成校8與校9共用住宿匯入防護及新版驗收`

## Verification Summary

.NET2960 passed/1既有skip，Python524，新增39 RED→GREEN，真Roslyn39types/7bindings/420calls/0errors。Root獨立441原件URL/JSON12/SQL13/8Excel1764明細/2rollback與localhost8checks/race/live1324列全欄核對PASS。

## Retained Issues / Follow-up

- 外部147校HTTP未執行，受控localhost通過不證明現時網站可達
- 正式schema/identity/reference未核對，nonidentity overlay與147synthetic refs限制保留
- 校3維持舊匯入與CLI_PENDING，Issue327追蹤

## Governance Delta

Root A–E核可，scoped commit前最後review；正式資料庫零存取、未push。

## Evidence Refs

- `src/cli/docs/school/report-migration/sird-opendata-website-list/http-report-acceptance-receipt.json`
- `src/cli/docs/school/report-migration/sird-opendata-website-list/http-report-root-review.json`

## File Refs

- `src/cli/docs/contracts/school-sird-opendata-website-list.contract.yaml`
- `src/cli/docs/school/report-migration/school-migration-checklist.yaml`

## Command Refs

- `dotnet build src/cli/IPWeb.AccountingImport.slnx --no-restore`
- `dotnet test each of five test projects --no-build with unique TRX`
- `python -m pytest src/cli/tests/python`
