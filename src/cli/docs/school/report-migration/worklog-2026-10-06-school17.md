# Session Worklog

**Repository:** `/home/cys/core/projects/udb-school`
**Branch:** `refactor/school`

## Summary

校17四flat來源完成新版SOP補驗；school完整18身分清單與逐批commit同步。

## Completed Work

- 保existing importer/parser/resolver，ApplyEffect、optional原path manifest、JSON新輸出及雙表guards
- historical13隔離remediation與本輪78.NET+11Python assertionRED分離，original fake fixture-only修正
- 四原件147/8/74/73 rawXML→NPOI→2dp與JSON11/9_SQL12/10全欄
- 雙輪12success、各profile第二表CHECK真rollback/retry、兩identitygap保留、SEQ0

## Recent Commits

- `077f39f3c feat: 完成校16親屬任職人數匯入與隔離重播验收`
- `99d2132f1 feat: 完成校15全外語學程匯入與明示編碼投影驗收`
- `98bd8fe76 feat: 完成校14公開網址資料匯入與隔離驗收`
- `8e948bfb3 feat: 完成校13董事監察人名單與任期隔離驗收`
- `282c5f97e feat: 完成校12學雜費減免跨期整本匯入驗收`
- `b64461e75 feat: 完成校10與校11三來源離線匯入驗收`
- `624c8803f fix: 完成校8與校9共用住宿匯入防護及新版驗收`
- `c02c920d7 feat: 完成校7校舍校地面積限定114來源遷移`
- `48c26c13b feat: 完成校6圖書館平均經費遷移與隔離驗收`
- `c84689327 feat: 完成校5圖書館統計遷移與隔離雙輪驗收`

## Verification Summary

.NET2864pass/1既有skip；Python483+28=511；真Roslyn46/7/559/0。root原XML獨立覆核12success/4rollback及全部欄/refs/schema/PK/pins/sentinels PASS；final907/3625、identity1209/4833、SEQ0。

## Retained Issues / Follow-up

- 雙identity1_1 synthetic，正式schema/identity/reference未驗，nonidentity targets不支援
- 四profile獨立append，不稱合併最新修正dataset；原始course-network row81/formula-cache/multisheet驗收deferred
- historical_sequence_gap保留，補救不回填原testfirst
- 首次分類oracle MOE錯誤保留，root核未改完整path技.*專跨目錄檔名→TVEDB；sameDBresume未bootstrap/插sentinel
- 各既有slice正式或來源/功能限制仍見完整18身分清單

## Governance Delta

root A/B/C/D/E通過；coding/migration-batch-closeout收尾，送scopedstaged/封存/hash供commit核對；commitclean後stop exact保留，不push。

## Evidence Refs

- `src/cli/docs/school/report-migration/teacher-teaching-ratio/acceptance-receipt.json`
- `src/cli/docs/school/report-migration/teacher-teaching-ratio/root-independent-review.json`

## File Refs

- `src/cli/docs/contracts/school-teacher-teaching-ratio.contract.yaml`
- `src/cli/docs/contracts/school-teacher-teaching-ratio-persistence.contract.yaml`
- `src/cli/docs/school/report-migration/school-migration-checklist.yaml`

## Command Refs

- `dotnet build src/cli/IPWeb.AccountingImport.slnx --nologo`
- `dotnet test src/cli/IPWeb.AccountingImport.slnx --no-build --logger trx`
- `python -m pytest src/cli/tests/python`
