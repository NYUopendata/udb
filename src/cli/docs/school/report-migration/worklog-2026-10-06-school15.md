# Session Worklog

**Repository:** `/home/cys/core/projects/udb-school`
**Branch:** `refactor/school`

## Summary

校15全外語學程兩profile完成mixed schema隔離驗收並明示兩字CP950投影。

## Completed Work

- contract/Expected先鎖、124.NET+10Python有效assertionRED後fill
- 保physical count/query順序、code/name覆蓋、rawyearDistinct master1、TVEDB缺teacher headers model0 provenance
- 19mixedcols/whole-secondDATETIME，無businesskey的globalRptSeq非identity技術差異，SEQ/bulk同交易
- source/JSON/DataTable保F9E4/F969原字，SQL限定投影7406/6578與診斷；兩driver/shared+CAST synthetic先root核後匯原件

## Recent Commits

- `98bd8fe76 feat: 完成校14公開網址資料匯入與隔離驗收`
- `8e948bfb3 feat: 完成校13董事監察人名單與任期隔離驗收`
- `282c5f97e feat: 完成校12學雜費減免跨期整本匯入驗收`
- `b64461e75 feat: 完成校10與校11三來源離線匯入驗收`
- `624c8803f fix: 完成校8與校9共用住宿匯入防護及新版驗收`
- `c02c920d7 feat: 完成校7校舍校地面積限定114來源遷移`
- `48c26c13b feat: 完成校6圖書館平均經費遷移與隔離驗收`
- `c84689327 feat: 完成校5圖書館統計遷移與隔離雙輪驗收`
- `03cb6c935 feat: 完成校4課程授課人數遷移與四來源離線驗收`
- `28f9e9d14 feat: 完成校3畢業學分結構遷移與隔離雙輪驗收`

## Verification Summary

.NET2680pass/1既有skip，Python463main+28subtests=491JUnit，真Roslyn30types/7bindings/322calls/0errors。Root獨立268/168、JSON18/SQL19唯一row139投影、sixsums/teacherdefaults、6batch/2rollback、DATETIME/refs/schema/PK/pins/sentinel/diagnostics PASS，final1309/SEQ1309。

## Retained Issues / Follow-up

- HEDB row139兩codepoint有損SQL projection，不能宣稱source→DB Unicode全等價
- 純synthetic driver probe在net10.0，正式.NET Framework4.8 runtime NOT_RUN
- 正式schema/identity/reference未驗；無businesskey/nonidentity globalRptSeq是明示技術差異
- 72school與5code/5name/master全部synthetic，不推真實code/name映射或來源學期
- 首次C全綠後修VARCHAR-only CodePage metadata CASE，c-final-*重測與原log保留

## Governance Delta

Root A–E及encoding gate PASS准scopedcommit；核實後stop exact保留，接校16Gate A。正式DB零連線/寫入、未push。

## Evidence Refs

- `src/cli/docs/school/report-migration/foreign-language-teacher-and-student/acceptance-receipt.json`
- `src/cli/docs/school/report-migration/foreign-language-teacher-and-student/root-independent-review.json`

## File Refs

- `src/cli/docs/contracts/school-foreign-language-teacher-and-student.contract.yaml`
- `src/cli/docs/school/report-migration/school-migration-checklist.yaml`

## Command Refs

- `dotnet build src/cli/IPWeb.AccountingImport.slnx --nologo`
- `dotnet test src/cli/IPWeb.AccountingImport.slnx --no-build --logger trx`
- `python -m pytest src/cli/tests/python`
