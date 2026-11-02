# Session Worklog

**Repository:** `/home/cys/core/projects/udb-school`
**Branch:** `refactor/school`

## Summary

校12學雜費減免人數完成兩個跨期整本來源遷移。

## Completed Work

- 契約0.1與Expected先鎖定，再112.NET＋9Python有效RED後fill
- 新增五類原欄序、signedInt32嚴格、rawperiod與rawschool lookup，bytecopy原path分類
- SQL13欄三PK與batch RPT_SEQ、business-key readiness、SEQ與bulk同交易；兩原件各完整113兩期

## Recent Commits

- `b64461e75 feat: 完成校10與校11三來源離線匯入驗收`
- `624c8803f fix: 完成校8與校9共用住宿匯入防護及新版驗收`
- `c02c920d7 feat: 完成校7校舍校地面積限定114來源遷移`
- `48c26c13b feat: 完成校6圖書館平均經費遷移與隔離驗收`
- `c84689327 feat: 完成校5圖書館統計遷移與隔離雙輪驗收`
- `03cb6c935 feat: 完成校4課程授課人數遷移與四來源離線驗收`
- `28f9e9d14 feat: 完成校3畢業學分結構遷移與隔離雙輪驗收`
- `aad907788 feat: 完成校2學分表冊遷移與離線雙輪回滾驗收`
- `112777656 feat: 將校1-2遷移成果移回校務分支`
- `5fda00bd0 feat: 完成校1-1 CLI 遷移與離線雙輪回滾驗收`

## Verification Summary

.NET2307pass/1既有skip，Python435主tests+28subtests=463JUnit；Roslyn30types/7bindings/288calls/0errors。Root獨立原件逐欄、JSON12/SQL13、20period/kind sums、6batch/2rollback、clock/key/schemaPKrefs/sentinel/pins PASS，final4351/SEQ4351。

## Retained Issues / Follow-up

- 正式schema/identity/reference未驗；nonidentity離線overlay，146school及兩master synthetic
- secondarygender/money sheet及merged/formula presentation來源未進runtime
- 初Python exact工具清單未列新normalizer造成1fail，僅清單補項後全綠，原log留存

## Governance Delta

Root A–E PASS准scopedcommit；核實後stop exact容器保留，下一張校13只讀Gate A。production零連線/寫入、未push。

## Evidence Refs

- `src/cli/docs/school/report-migration/tuition-and-miscellaneous-fees-exemption/acceptance-receipt.json`
- `src/cli/docs/school/report-migration/tuition-and-miscellaneous-fees-exemption/root-independent-review.json`

## File Refs

- `src/cli/docs/contracts/school-tuition-and-miscellaneous-fees-exemption.contract.yaml`
- `src/cli/docs/school/report-migration/school-migration-checklist.yaml`

## Command Refs

- `dotnet build src/cli/IPWeb.AccountingImport.slnx --nologo`
- `dotnet test src/cli/IPWeb.AccountingImport.slnx --no-build --logger trx`
- `python -m pytest src/cli/tests/python`
