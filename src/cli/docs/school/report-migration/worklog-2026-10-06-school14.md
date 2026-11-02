# Session Worklog

**Repository:** `/home/cys/core/projects/udb-school`
**Branch:** `refactor/school`

## Summary

校14課程、採購及校務資訊網址完成資料匯入限定scope與隔離驗收。

## Completed Work

- contract0.1/Expected先鎖、106.NET+9Python有效assertionRED後fill
- 保basename、unfiltered首key.Trim/miss空值、物理URL展開、整本lookup-before-year、逐輸出rowclock
- 13col nonidentity hexkey−1明示技術差異、SEQ/bulk同交易；HTTP/問題xlsx deferred且outcome明示未跑

## Recent Commits

- `8e948bfb3 feat: 完成校13董事監察人名單與任期隔離驗收`
- `282c5f97e feat: 完成校12學雜費減免跨期整本匯入驗收`
- `b64461e75 feat: 完成校10與校11三來源離線匯入驗收`
- `624c8803f fix: 完成校8與校9共用住宿匯入防護及新版驗收`
- `c02c920d7 feat: 完成校7校舍校地面積限定114來源遷移`
- `48c26c13b feat: 完成校6圖書館平均經費遷移與隔離驗收`
- `c84689327 feat: 完成校5圖書館統計遷移與隔離雙輪驗收`
- `03cb6c935 feat: 完成校4課程授課人數遷移與四來源離線驗收`
- `28f9e9d14 feat: 完成校3畢業學分結構遷移與隔離雙輪驗收`
- `aad907788 feat: 完成校2學分表冊遷移與離線雙輪回滾驗收`

## Verification Summary

.NET2556pass/1既有skip，Python453main+28subtests=481JUnit；真Roslyn30types/7bindings/281calls/0errors。Root獨立原件74/73→222/219、JSON12/SQL13全欄、6batch/2rollback、year/category/key/clock/pins/refs/schema/PK/sentinel及每success exactly1未跑HTTP診斷PASS，final1324/SEQ1324。

## Retained Issues / Follow-up

- HTTP可達性与原件旁問題xlsx deferred，不宣稱UI完整等價
- 正式schema/identity/reference未驗；nonidentity hexkey−1為明示技術差異
- 147synthetic references；unused114/1 seed不代表來源學期或master依賴
- 較早批次及既有問題檔不在匯入範圍，12候選/問題檔SHA前後保持

## Governance Delta

Root A–E PASS准scopedcommit；核實後stop exact容器保留，下一張校15只讀Gate A。正式DB零連線/寫入，未push。

## Evidence Refs

- `src/cli/docs/school/report-migration/sird-opendata-website-list/acceptance-receipt.json`
- `src/cli/docs/school/report-migration/sird-opendata-website-list/root-independent-review.json`

## File Refs

- `src/cli/docs/contracts/school-sird-opendata-website-list.contract.yaml`
- `src/cli/docs/school/report-migration/school-migration-checklist.yaml`

## Command Refs

- `dotnet build src/cli/IPWeb.AccountingImport.slnx --nologo`
- `dotnet test src/cli/IPWeb.AccountingImport.slnx --no-build --logger trx`
- `python -m pytest src/cli/tests/python`
