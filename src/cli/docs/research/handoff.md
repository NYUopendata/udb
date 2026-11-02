# Session Handoff

## 目前交接：研2逐年度匯入（2026-10-05）

使用者核准raw匯入範圍：最新113年優先，各年度原件獨立比對；跨年度校名與教師分母不列為匯入阻礙。113高教／技專第三次、105–112各年度，共10 profiles的JSON及SQL雙輪、真bulk rollback/retry已通過；原件與參照資料保持不變。最終44857列／SEQ44856。正式schema/reference未驗證；1R10及歷史缺碼依既有`-`規則且明示限制。

範圍與證據：[修訂](report-migration/research-2-import-scope-amendment.yaml)、[逐年度驗收](report-migration/research-2-annual-import-acceptance.md)、[清單](report-migration/research-migration-checklist.yaml)。CLI build成功（8項CS8602警告），Python435通過；runtime無變更。研2驗收工具、測試、範圍修訂與收尾文件納入本次本地提交，未push；原鎖定contract／歷史收據保留。提交前完整.NET1918通過／1 formal-reference略過，Python435通過。核准的匯入範圍無剩餘阻礙。

以下為歷史交接紀錄，其中舊未決項／未提交文字以本節與最新Git紀錄為準。

## 最新入口：研5（2026-10-05）

研5兩份113第三次profile離線完成，未commit/push。見 [研5handoff](report-migration/teacher-research-sponsor/handoff.md) 與 [驗收結果](report-migration/teacher-research-sponsor/acceptance.md)。專用14355保留463492列／SEQ463491；正式schema/reference及其餘歷史profile未驗證。研4已在HEAD `13776dfb4`，下方舊未commit文字僅歷史；研2問題及其他dirty仍保留，不自動開始研6。

## 最新入口：研4（2026-10-04）

目前研4已完成contract 1.1.0兩份來源的離線驗收，見 [研4handoff](report-migration/intellectual-property/handoff.md) 及 [驗收結果](report-migration/intellectual-property/acceptance.md)。14349庫保留11573筆／SEQ11572；未commit/push。正式參照與其他歷史profile不在已通過範圍，其他表冊dirty成果保留。

以下為研2尚待處理的歷史交接；其四校名稱及105–111教師分母問題未因研4完成而解除。

**Repository:** `/home/cys/core/projects/udb-research`
**Branch:** `refactor/research`

## Current State

refactor/research HEAD682a5b88608743be94a289a894983b19423120b9，研2dirty未commit/push。ROOT_PASS_PARTIAL；隔離14348 raw24013/SEQ24012，78view，無執行中程序。Root最新Python320PASS及完整.NET1597PASS/1formal-reference SKIP/0fail，既有nullable/xUnit warnings保留；正式DB未連線。未fresh Roslyn、未stage/hooks/commit。等待使用者決定4校metadata與歷史deferred範圍，不開始研3。

## Next Recommended Actions

- 由root向使用者確認112/78校名稱版本權威；不能由agent採新名字或忽略4差異。
- 確認105–111 deferred仍屬後續profile；既有契約112單profile不得擴稱歷史全完成。
- 決策後更新候選/核准紀錄，再審最終SOP剩餘gate及regression需求；未另准不commit、不開始研3。

## Guardrails / Decisions to Preserve

- 只研究worktree；原Excel唯讀、正式DB零連線，禁止push。
- 研1/研2及其他containers全部保留不reset；14348固定containerId9aa82b9efd45b008ca1ac60fb76b0384d402503fa11a3421c19c0e26645a4f2a。
- 原view、七stage CLI、shared query不改；teacher staging是view-input fixture不是teacher CLI完成。
- 保持PARTIAL_NOT_CLI_DONE；source metadata、historical分母、formal reference限制全部揭露。

## Unresolved Blockers

- 112四校名稱基準尚未獲使用者或独立同時點來源裁定。

## Open Questions

- 使用者是否以單一112校名冊作112profile metadata權威，還是提供與研2輸出同時點的獨立名冊？
- 105–111缺真教師分母是否維持契約中deferred profile？

## Evidence Refs

- `src/cli/docs/research/report-migration/research-2-acceptance.md`
- `src/cli/docs/research/report-migration/research-2-architecture-review.md`
- `src/cli/.local/research-2-acceptance/replay-attempt2/receipt.json`
- `src/cli/.local/research-2-acceptance/typed-sql-attempt1/receipt.json`
- `src/cli/.local/research-2-acceptance/fresh-build-lock.json`
- `/tmp/research-2-school-code-fullgreen.log`
- `/tmp/research-2-root-dotnet-regression-20261003/events/root/2026-10-03/events.jsonl`

## File Refs

- `src/cli/docs/research/report-migration/research-migration-checklist.yaml`
- `src/cli/docs/research/report-migration/research-2.contract.yaml`
- `src/cli/docs/research/report-migration/research-2-source-coverage.md`

## Command Refs

- `build collect -> execute --catalog /tmp/research-1-build-catalog.json --target research-cli -- /t:Rebuild`
- `test run --type pytest --project src/cli/tests/python`
- `replay-task.py --execute (authorized exact SHA only)`
- `typed-sql-task.py --execute (authorized exact SHA only)`

## 最新研6交接（2026-10-05）

研6全17來源離線驗收完成，root四gate獨立PASS；主2011／從8041，正式schema/reference尚未驗證。待root選擇性stage/hooks/commit後記錄實際hash，禁止push，不開始研7。

[研6worklog](report-migration/spin-out/worklog.md)、[研6handoff](report-migration/spin-out/handoff.md)、[驗收](report-migration/spin-out/acceptance.md)、[root驗收審查](report-migration/spin-out/root-acceptance-review.md)。以上新增研6狀態；前文研2／研3及研4／研5歷史紀錄與共同lineage保持。

研6已提交 `68cd35dfd945574e849fba39d34fd56d8465f0b3`；範圍與保留項目見 `report-migration/spin-out/commit-receipt.md`。

## 最新研7交付（2026-10-05）

研7全部14來源離線migration完成，root四gate獨立PASS；新cooperative command、共用同表persistence、category2/investment0，.NET1826PASS/1formalSKIP、Python406PASS。每輪320来源+261模擬補零＝581主/2324從，兩輪不reset及child真rollback/retry通過，最終1239/4953。正式schema/reference未驗；待root scoped commit，禁止push。

[研7worklog](report-migration/cooperative/worklog.md)、[研7handoff](report-migration/cooperative/handoff.md)、[驗收](report-migration/cooperative/acceptance.md)、[root審查](report-migration/cooperative/root-acceptance-review.md)。既有研2、研3候選及其他dirty保持，未開始其他slice。

研7已提交 `6eddc39a8fc4f97c1ae3b3b98acd5c50198fdd2e`；[提交紀錄](report-migration/cooperative/commit-receipt.md)。未push。

## 最新研3進度（2026-10-05）

研3選定11410最新第三次兩來源，資料年度113，離線migration完成。Contract1.0.1／七階段／新research-authorization CLI；InvalidCount整批拒絕且公開原file/row/column/raw，原numeric精度不round。最新Observed為research-authorization/observed-graph-amended2.json，原numeric→normalizedtext僅同raw承載，其他歷史/failed圖保留。

.NET1918PASS／1既有formal SKIP、Python435PASS；每輪123來源→861列，兩輪不reset、五schema／三sequence／十InvalidCount真CLI負向與bulk rollback/retry通過，最終2150列/SEQ2150。正式schema NOT_VERIFIED、reference NOT_RUN，113 SIM校與identity(101,3)/CP950僅offline。root獨立原XML／live SQL／negative／rollback／20lock審查PASS，待scoped commit，不push。

[研3驗收](report-migration/research-authorization/acceptance.md)、[交接](report-migration/research-authorization/handoff.md)、[修訂](report-migration/research-authorization/amendment.md)。研2及其他既有dirty保持；研7已提交不改。

研3已提交 `9aa327a43061d24cab7c11318b65aeecc6517d6d`；[提交紀錄](report-migration/research-authorization/commit-receipt.md)。離線驗收完成，正式schema／reference未驗證，未push。
