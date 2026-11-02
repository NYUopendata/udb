# Session Worklog

**Repository:** `/home/cys/core/projects/udb-school`
**Branch:** `refactor/school`

## Summary

校13董事與監察人兩來源完成原語意遷移及隔離驗收。

## Completed Work

- 契約0.1與Expected先鎖、143.NET+9Python有效assertionRED後fill
- 保CURRENT joined snapshot/firstduplicates/rawkey、原Date regex與Substring、先lookup/date/year再四角色filter、nonblocking diagnostics
- 18NVARCHAR schema與global key減一RPT_SEQ明示離線差異、SEQ/bulk同交易，兩正常profile與synthetic emptyplan

## Recent Commits

- `282c5f97e feat: 完成校12學雜費減免跨期整本匯入驗收`
- `b64461e75 feat: 完成校10與校11三來源離線匯入驗收`
- `624c8803f fix: 完成校8與校9共用住宿匯入防護及新版驗收`
- `c02c920d7 feat: 完成校7校舍校地面積限定114來源遷移`
- `48c26c13b feat: 完成校6圖書館平均經費遷移與隔離驗收`
- `c84689327 feat: 完成校5圖書館統計遷移與隔離雙輪驗收`
- `03cb6c935 feat: 完成校4課程授課人數遷移與四來源離線驗收`
- `28f9e9d14 feat: 完成校3畢業學分結構遷移與隔離雙輪驗收`
- `aad907788 feat: 完成校2學分表冊遷移與離線雙輪回滾驗收`
- `112777656 feat: 將校1-2遷移成果移回校務分支`

## Verification Summary

.NET2450pass/1既有skip，Python444主tests+28subtests=472JUnit；Roslyn32types/7bindings/321calls/0errors。Root獨立623/727來源→623/689retained、38filtered、JSON17/SQL18全欄、6batch/2rollback、14diagnostics含filtered、emptySQL/2diagnostics、CURRENTrefs/schema/PK/pins/clock/sentinel PASS，final3937/SEQ3937。

## Retained Issues / Follow-up

- 正式schema/identity/reference未驗；nonidentity hexkey−1是明示技術差異，不宣稱legacy自增等價
- 100CURRENT refs synthetic；sharedrenderer需要UNUSED1141 seed，但CLI沒有master lookup依賴
- 早期批次與異常名單不在核准來源；原Date怪異輸出/throw保持不修
- GREEN runner錯用不存在venv造成setup invocation failure，留原script及失敗記錄後只續跑Python；非業務RED

## Governance Delta

Root A–E PASS准scopedcommit；核實後stop exact容器保存，下一张校14只讀Gate A。production零連線/寫入、未push。

## Evidence Refs

- `src/cli/docs/school/report-migration/sird-director-and-supervisor-list/acceptance-receipt.json`
- `src/cli/docs/school/report-migration/sird-director-and-supervisor-list/root-independent-review.json`

## File Refs

- `src/cli/docs/contracts/school-sird-director-and-supervisor-list.contract.yaml`
- `src/cli/docs/school/report-migration/school-migration-checklist.yaml`

## Command Refs

- `dotnet build src/cli/IPWeb.AccountingImport.slnx --nologo`
- `dotnet test src/cli/IPWeb.AccountingImport.slnx --no-build --logger trx`
- `python -m pytest src/cli/tests/python`
