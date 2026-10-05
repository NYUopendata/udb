# Session Worklog

## 最新：研5兩份契約來源離線完成（2026-10-05）

Contract 1.1.0、有效RED、七階段實作及Expected／Observed無偏移；.NET1726通過／1正式跳過，Python357通過。兩真Excel每輪140733／20646筆、20欄雙輪與rollback/retry通過，14355庫最終463492列／SEQ463491。正式schema/reference未驗證、未commit/push。

Coding共同lineage `a60eaaee209b266a47473e37893228655fc7e66db6e6d67525dd4e75ca3f7632`：[研5worklog](report-migration/teacher-research-sponsor/worklog.md)、[研5handoff](report-migration/teacher-research-sponsor/handoff.md)、[驗收證據](report-migration/teacher-research-sponsor/acceptance.md)。以下研4／研2歷史紀錄保留，舊未commit狀態不代表今日HEAD。

## 最新：研4兩份契約來源離線完成（2026-10-04）

研4 contract 1.1.0：七階段CLI、38項專屬測試、Expected／Observed及兩份真Excel的雙輪／16欄比對／rollback-retry通過。完整.NET1681通過、1正式參照跳過；Python338通過。未commit/push，正式schema／reference未驗證，非18份歷史來源全覆蓋。

同一coding驗證lineage產物：[研4worklog](report-migration/intellectual-property/worklog.md)、[研4handoff](report-migration/intellectual-property/handoff.md)、[驗收證據](report-migration/intellectual-property/acceptance.md)。Shared lineage：`1cb838e7322f3e7b699ff365641a7155a3533a2fdec1b17e1fe7d4c521a49a28`。

以下保留研2歷史工作紀錄，不被研4覆蓋。

**Repository:** `/home/cys/core/projects/udb-research`
**Branch:** `refactor/research`

## Summary

研2完成唯讀derived oracle/reader、獨立setup及112/78校離線pipeline驗證；root独立複核PASS_PARTIAL。保留4校名稱版本差異與105–111缺教師分母，未CLI_DONE、未commit/push，未開始研3。研1既有commit e8ceb3f74及治理682a5b88不變。

## Completed Work

- 依SOP逐gate contract/QA→可執行RED→fill→review；研究研2無第二importer，原view及研1runtime不改。
- Python320PASS、fresh net10 CLI Rebuild0warning/error，985binary/runtime/source hashes鎖定；歷史錯誤build參數與attempt1 headerguard完整保留。
- 專屬14348新庫11表/15view欄/162school/156teacher/5combo及OBJECT_DEFINITION獨立核對；分類ID與中文label分離，宗教1R02–1R09保留。
- 667真raw全量normalization逐cell/JSON8004×15、兩輪append/真bulkfail rollback+retry通過；最終raw24013/SEQ24012，references全欄不變。
- root重新讀原112輸出：78校×三成功輪教師/四金額/重算平均逐格PASS，設立別及學校類別全同，每輪名稱差異exact1042/1052/1084/1185。
- typed33=27query+3scalar+3client，實error8134一次/8115四次，完整八表+SYS_SEQ before/after位元hash一致。

## Recent Commits

- `682a5b886 docs: 更新研1收尾紀錄與下一張審查交接`
- `e8ceb3f74 feat: 完成研1計畫經費匯入與離線驗收`
- `00bbda94f feat: 遷移學生表冊 CLI 並整合共用查詢、正規化與隔離驗收流程 (#323)`
- `5721e8607 <feat>:(調整css路徑&更新單位)</feat> (#322)`
- `32a9d31da 新增一覽表截圖工具 (#321)`
- `0254b0ee1 <feat>:(更新jason)</feat> (#317)`
- `f1ed183ac 資訊查詢清單表格列高調整 (#320)`
- `f37e256de feat: 完成技專校務評鑑第二週期匯入與正式切換治理 (#316)`
- `ab022d227 feat: 新增校務評鑑 CLI 匯入 (#312)`
- `e9326f370 [codex] 初始化治理 scaffold (#310)`

## Verification Summary

Root獨立驗snapshot hashes、每成功輪8004×15/既有rows/reference、七stage及exit0，bulkfailure exit2/before/fail/cleanup快照全等；live24013raw/78view與pure全15相符，且原輸出78校數值獨立比對。Python320及fresh CLI build通過；root本slice完整.NET regression為Unit1269/Functional221/Integration61/Analyzer9/Architecture37，共1597PASS、1formal-reference SKIP、0fail，runner exit0/event20fbbd47-a73d-44ef-a412-2685f79099d8。SQL環境未設定、正式DB未連線；有既有nullable/xUnit warnings，不冒稱全suite0warning。先前freshCLI build0warning是另一證據。本slice未fresh Roslyn，C# runtime無變更；最終closeout/hooks/stage/commit尚未做。

## Retained Issues / Follow-up

- 112/78校profile的4校名稱權威未決；需獨立同時點名冊或使用者決定接受112單一名冊基準，不反填expected、不縮74。
- 105–111教師真分母缺失，契約profile已明列deferred；全667 raw持久化不代表歷史derived完成。
- 正式reference NOT_RUN；UT-key/Current/identity101,3/collation950僅離線fixture。
- 最終完整slice架構/等價closeout、scoped stage/hooks、regression策略審核及commit未完成；不得把pure階段review當最終signoff。

## Governance Delta

Root要求本次handoff，故collect bundle的人工handoff_needed gate由預設false明示true；不修改deterministic git facts。board作進度權威；contract SHA被manifest鎖定，進度只記board/review/handoff。舊pure架構包標歷史切片並補reader/setup/task現況。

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

## 最新研6工作紀錄（2026-10-05）

本輪完成研6Contract鎖版、61項有效RED＋root修正5項RED、67專屬GREEN、Observed32/7/360/0、全.NET1747PASS／1formalSKIP、Python383PASS／28subtests，17來源JSON/兩輪SQL/rollback/retry與root獨立source oracle通過。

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

## 工作紀錄：研2逐年度匯入（2026-10-05）

使用者核准raw匯入範圍：最新113年優先，各年度原件獨立比對；跨年度校名與教師分母不列為匯入阻礙。113高教／技專第三次、105–112各年度，共10 profiles的JSON及SQL雙輪、真bulk rollback/retry已通過；原件與參照資料保持不變。最終44857列／SEQ44856。正式schema/reference未驗證；1R10及歷史缺碼依既有`-`規則且明示限制。

範圍與證據：[修訂](report-migration/research-2-import-scope-amendment.yaml)、[逐年度驗收](report-migration/research-2-annual-import-acceptance.md)、[清單](report-migration/research-migration-checklist.yaml)。CLI build成功（8項CS8602警告），Python435通過；runtime無變更。研2驗收工具、測試、範圍修訂與收尾文件納入本次本地提交，未push；原鎖定contract／歷史收據保留。提交前完整.NET1918通過／1 formal-reference略過，Python435通過。核准的匯入範圍無剩餘阻礙。

舊紀錄與新驗收分開保存，未覆寫原始驗收receipt。
