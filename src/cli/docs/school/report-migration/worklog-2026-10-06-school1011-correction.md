# Session Worklog

**Repository:** `/home/cys/core/projects/udb-school`
**Branch:** `refactor/school`

## Summary

校10／11完成四來源分流、明細加總與正式結構相容修訂。

## Completed Work

- 契約0.4鎖定來源profile與manifest，A取教育部司處、非A取資料庫，sector HEDB/TVEDB、住宿D、明示113/1與缺金額0
- 保七stage與shared allocator，Apply明細彙總、SQL identity/UK/CP950/業務序號guard、重複整批拒絕
- 四原件輸出1700筆，真CHECK回滾重試、重複拒絕、混合new/existing全回滾、empty no-op

## Recent Commits

- `27cec7772 docs: 更正校3待完成狀態並維持舊匯入流程`
- `d8c2583c7 fix: 完成校17雙表來源補驗並收尾校務十八表清單`
- `077f39f3c feat: 完成校16親屬任職人數匯入與隔離重播验收`
- `99d2132f1 feat: 完成校15全外語學程匯入與明示編碼投影驗收`
- `98bd8fe76 feat: 完成校14公開網址資料匯入與隔離驗收`
- `8e948bfb3 feat: 完成校13董事監察人名單與任期隔離驗收`
- `282c5f97e feat: 完成校12學雜費減免跨期整本匯入驗收`
- `b64461e75 feat: 完成校10與校11三來源離線匯入驗收`
- `624c8803f fix: 完成校8與校9共用住宿匯入防護及新版驗收`
- `c02c920d7 feat: 完成校7校舍校地面積限定114來源遷移`

## Verification Summary

新56.NET assertion RED+1control、14Python RED後fill。完整.NET2921pass/1既有skip，Python496+28=524pass，Roslyn33/7/427/0。Root獨立全1700筆JSON與SQL16欄及直接隔離DBreadback PASS，final1701/SEQ1701/identity4259。

## Retained Issues / Follow-up

- 仅指定113/1四來源；參照為synthetic，正式部署/寫入未執行
- 校3維持CLI_PENDING與舊程式，Issue327未改
- 歷史三來源nonidentity/append資料保留為historical，本次未倒填歷史test-first

## Governance Delta

Root A–E PASS，限定本slice commit，不push；commit後只停止精確新容器保留資料。

## Evidence Refs

- `src/cli/docs/school/report-migration/sird-assistances-for-student/correction-acceptance-receipt.json`
- `src/cli/docs/school/report-migration/sird-assistances-for-student/root-independent-correction-review.json`

## File Refs

- `src/cli/docs/contracts/student-sird-assistances-for-student.contract.yaml`
- `src/cli/docs/school/report-migration/school-migration-checklist.yaml`

## Command Refs

- `dotnet build src/cli/IPWeb.AccountingImport.slnx --no-restore`
- `dotnet test five projects --no-build --logger trx`
- `python -m pytest src/cli/tests/python`
