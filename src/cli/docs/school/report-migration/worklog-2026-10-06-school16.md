# Session Worklog

**Repository:** `/home/cys/core/projects/udb-school`
**Branch:** `refactor/school`

## Summary

校16两年度flat來源與identity overlay全欄隔離驗收完成。

## Completed Work

- contract/Expected31/7先鎖、106.NET+9Python有效assertionRED後fill
- 保Year→ACTIVE首筆非CURRENT lookup→Count.TryParse0／負數→missing/oldfilter、固定MOE與單批slashclock
- lowercase10欄/trx_user、syntheticidentity1_1、JSON本地RptSeq與SQLgenerated區分、不消耗SEQ
- 私有temp sharedBulk probe與兩輪/真CHECK rollback保identitygap、不reseed，空SQL不變

## Recent Commits

- `99d2132f1 feat: 完成校15全外語學程匯入與明示編碼投影驗收`
- `98bd8fe76 feat: 完成校14公開網址資料匯入與隔離驗收`
- `8e948bfb3 feat: 完成校13董事監察人名單與任期隔離驗收`
- `282c5f97e feat: 完成校12學雜費減免跨期整本匯入驗收`
- `b64461e75 feat: 完成校10與校11三來源離線匯入驗收`
- `624c8803f fix: 完成校8與校9共用住宿匯入防護及新版驗收`
- `c02c920d7 feat: 完成校7校舍校地面積限定114來源遷移`
- `48c26c13b feat: 完成校6圖書館平均經費遷移與隔離驗收`
- `c84689327 feat: 完成校5圖書館統計遷移與隔離雙輪驗收`
- `03cb6c935 feat: 完成校4課程授課人數遷移與四來源離線驗收`

## Verification Summary

.NET2786pass/1既有skip，Python472main+28subtests=500JUnit，真Roslyn31/7/279/0。Root獨立43/60、sums34/151、JSON9/SQL10、6success/2rollback、gap207→250/293→353與retry251/354、final310rows identity413 SEQ0、empty/refs/schema/PK/pins/sentinel PASS。

## Retained Issues / Follow-up

- identity1_1只是synthetic overlay，正式schema/identity/reference未驗
- nonidentity target不支援；JSON/DT本地序號不等於SQLgeneratedidentity
- SQL rollback保rows/SEQ但不回復identity，保gap不reseed
- 83refs全部synthetic，unusedsharedperiod不是來源學期
- 舊版flat／多sheet原始件不屬本輪
- assembly候選preflight不存在即退出未觸DB，已改實存DLL，非業務RED

## Governance Delta

Root A–E與identity probe PASS准scopedcommit；核實後stop exact保留，接校17只讀audit現source/SOP gaps、保existing importer。正式DB零連線、未push。

## Evidence Refs

- `src/cli/docs/school/report-migration/member-of-the-board-relatives-by-blood/acceptance-receipt.json`
- `src/cli/docs/school/report-migration/member-of-the-board-relatives-by-blood/root-independent-review.json`

## File Refs

- `src/cli/docs/contracts/school-member-of-the-board-relatives-by-blood.contract.yaml`
- `src/cli/docs/school/report-migration/school-migration-checklist.yaml`

## Command Refs

- `dotnet build src/cli/IPWeb.AccountingImport.slnx --nologo`
- `dotnet test src/cli/IPWeb.AccountingImport.slnx --no-build --logger trx`
- `python -m pytest src/cli/tests/python`
