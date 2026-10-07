# School Report Migration Worklog

## 目前狀態

校1-1至校17共18項核准離線profiles均已完成。校3依2026-10-07決議將 CLI SQL 目標欄改為 `RPT_MST_KEY` 並保留來源 YEAR 字串，隔離 SQL 雙輪、原件逐欄對帳與 rollback/retry 通過；正式仍維持舊匯入。詳見[校3驗收收據](graduate-credit-structure/acceptance-2026-10-07-rptmstkey.md)。

校17七原件746列／13754原格→固定9欄，596保留、150明示排除；原校碼1195、公式cache原文字及完整原列保留。JSON11／9與SQL12／10原件全欄核對、兩輪追加及7次明細表lateCHECK雙表回滾／重試通過；歷史1789／7153→3577／14305，SEQ0、identity3312／10245→5696／19781，缺號不重設。首baseline float／Decimal比較harness誤判及identity歷史漂移均保留，後者原因UNKNOWN，兩次完整live狀態相同後核准續驗。

3425.NET PASS＋1既有未執行、Python701＋28subtests、3原件loss controls；Roslyn46／7／681 errors=[]及runtime/assembly SHA gate在SQL前。[校17完整證據](teacher-teaching-ratio/normalization/README.md)。校17已覆核並提交 `6a293d6f7d2e7c2b59e6c5be3b1aee2e25d967f7`，18項總清單已核對；正式資料庫零連線、零寫入。

## 歷史紀錄

以下「目前」「完成」與下一表指示均為原批次當時紀錄，不代表新版SOP下的當前完成狀態。

校17已補齊3原始檔與4平面表的JSON mapping→共用Python flatten→CLI離線驗收；兩問題列精確隔離留完整原列／原因，1195原碼保留。七來源獨立append，每輪596主列／2384明細；正式結構與參照未驗。詳見[本輪驗收](teacher-teaching-ratio/flatten-acceptance-2026-10-06.md)及[Python逐表盤點](python-layer-inventory-2026-10-06.md)。以下校17原始檔deferred描述屬歷史範圍。

目前校14 HTTP／報表已補齊，完整原列與14欄URL明細、commit後獨立報表失敗狀態；受控localhost與雙輪SQL／rollback驗收見[目前紀錄](sird-opendata-website-list/http-report-acceptance-2026-10-06.md)。外部147校及正式schema／reference仍未驗，校3維持legacy／CLI_PENDING。以下舊校14 deferred描述是歷史範圍。

目前校3核准114來源的離線 CLI migration 已驗收完成；來源 YEAR 字串寫入 `RPT_MST_KEY`，不查主檔。正式匯入維持舊程式；[Issue #327](https://github.com/NYUopendata/udb/issues/327) 追蹤正式參照、切換與部署；詳見[驗收收據](graduate-credit-structure/acceptance-2026-10-07-rptmstkey.md)及[目前清單](school-migration-checklist.md)。以下為歷史紀錄。

目前校16成果：[交接](handoff-2026-10-06-school16.md)、[工作紀錄](worklog-2026-10-06-school16.md)。43/60兩原件全欄及雙輪/真rollback/root PASS，final310rows／identity413／SEQ0。Synthetic identity1_1與nonidentity不支援／正式schema-ref未驗明示；rollbackgap保留不reseed。下一張校17只讀audit現source/SOP gaps、保existing importer。以下歷史紀錄。

目前校15成果：[交接](handoff-2026-10-06-school15.md)、[工作紀錄](worklog-2026-10-06-school15.md)。兩原件268/168，雙輪/2rollback与root PASS，final1309/SEQ1309。HEDB row139兩字CP950投影與Framework未驗明示，不稱Unicode全等價；nonidentity技術差異/formal schema-ref未驗保留。下一張校16只讀Gate A。以下歷史紀錄。

目前校14成果：[交接](handoff-2026-10-06-school14.md)、[工作紀錄](worklog-2026-10-06-school14.md)。兩原件74/73→222/219，雙輪/2rollback及root獨立PASS，final1324/SEQ1324。HTTP/問題xlsx deferred並明示未跑，不宣稱UI完整等價；nonidentity技術差異與正式metadata/reference未驗保留。下一張校15只讀Gate A。以下歷史紀錄。

目前校13成果：[交接](handoff-2026-10-06-school13.md)、[工作紀錄](worklog-2026-10-06-school13.md)。114第三次兩原件623／727→623／689，雙輪／2rollback及emptySQL與root獨立PASS，final3937／SEQ3937。nonidentity技術差異明示、正式metadata/reference未驗；下一張校14只讀Gate A。以下為歷史紀錄。

目前校12成果：[交接](handoff-2026-10-06-school12.md)、[工作紀錄](worklog-2026-10-06-school12.md)。113兩期兩flat原件，2JSON／6SQL／2rollback與root獨立逐欄PASS，final4351／SEQ4351。正式metadata/reference未驗；下一張校13只讀Gate A。以下為歷史紀錄。

目前校10／11成果：[交接](handoff-2026-10-06-school1011.md)、[工作紀錄](worklog-2026-10-06-school1011.md)。三核准113/1 flat profiles，3JSON／9SQL／3rollback與root獨立PASS，final4465／SEQ4465；兩技專校10來源排除。正式metadata/reference未驗，歷史RED補救與setup錯DLL後同庫resume均保留。下一張校12等root指派。以下為歷史紀錄。

目前校8／9成果：[交接](handoff-2026-10-06-school89.md)、[工作紀錄](worklog-2026-10-06-school89.md)。既有共用boundary補新版SOP：329列、3JSON／5SQL／3rollback、root獨立PASS，final1317／SEQ1317。歷史sequence gap與本輪remediation分開，nonidentity overlay／synthetic refs。下一張校10等root派發。以下為歷史紀錄。

目前校7成果：[交接](handoff-2026-10-05-school7.md)、[工作紀錄](worklog-2026-10-05-school7.md)。指定114原件217×6／147校22縣市、JSON／雙輪／真CHECKrollback-retry與root獨立PASS，final3907／SEQ3907；下一張校8等待root派發。限定identity overlay及synthetic refs。以下為歷史紀錄。

目前校6成果：[交接](handoff-2026-10-05-school6.md)、[工作紀錄](worklog-2026-10-05-school6.md)。指定114原件147列、21欄JSON／雙輪／rollback/retry及root獨立PASS，final442／SEQ442，下一張校7由root交新writer。限定identity離線overlay及synthetic refs。以下為歷史紀錄。

目前校5成果：[交接](handoff-2026-10-05-school5.md)、[工作紀錄](worklog-2026-10-05-school5.md)。指定114原件147×23項、JSON／雙輪／真rollback/retry與root獨立PASS，final10,144／SEQ10,144，下一張校6。限定identity離線overlay及synthetic refs。以下為歷史紀錄。

目前校4紀錄：[2026-10-05 校4](worklog-2026-10-05-school4.md)。四profiles離線4JSON／雙輪／各回滾重試與root獨立重算PASS，下一張校5。以下為歷史紀錄。

目前校3成果：[交接](handoff-2026-10-05-school3.md)、[工作紀錄](worklog-2026-10-05-school3.md)。114兩來源離線驗收完成，下一張校4；YEAR overlay及正式schema衝突限制保留。下列校2及其他slice內容為歷史紀錄。

目前校2成果：[校2交接](handoff-2026-10-05-school2.md)、[校2工作紀錄](worklog-2026-10-05-school2.md)。school worktree內113兩來源離線驗收完成，下一張校3。以下舊slice內容保留供歷史追溯。

校1-2已由誤置的research分支移回school，見[目前交接](handoff-2026-10-05-school12.md)；原驗收證據保留，未push。

最新結果：[2026-10-05校1-1隔離驗收完成](school11-acceptance-2026-10-05.md)。契約0.6、完整.NET 1589 passed／1 skipped、Python322 passed；兩來源各兩輪與各自bulk失敗回滾／retry PASS。離線作業，禁止正式DB連線。


目前紀錄：[2026-10-03 worklog](worklog-2026-10-03.md)（refactor/school，18張盤點及校1-1，尚未SQL驗收）。以下保留2026-05校17歷史，不能當新版SOP通過證據。

Document metadata:
- Version: 0.6.0
- Status: active
- Last updated: 2026-05-21
- Owner: School report CLI migration
- Branch: `migration/student-report-migration`
- Worktree: `/home/cys/mnt/e/work/repos/IP_Web.Git-student-report-migration`
- Base: `github1/master` at `ea9334d91`
- Changelog:
  - 0.6.0 / 2026-05-21: Moved the school17 worklog to `school/report-migration/`; student-only inventory remains under `student/report-migration/`.
  - 0.5.0 / 2026-05-21: Implemented the shared acceptance DB bootstrap renderer and recorded 校17 renderer validation.
  - 0.4.0 / 2026-05-20: Recorded pilot findings that promoted acceptance DB dependency inventory, shared bootstrap contract planning, and evidence tier governance into the shared SOP.
  - 0.3.0 / 2026-05-20: Closed the school17 container MSSQL acceptance gate with an isolated DB, parity verifier, and checklist promotion to `CLI_DONE`.
  - 0.2.0 / 2026-05-20: Backfilled school rollout checklist, contract-review/test-plan packet, contract sync, and schema/provider guard tests for 校17 under the shared SOP.
  - 0.1.0 / 2026-05-19: Created the separate student migration branch/worktree and recorded the first inventory pass.

## Classification Note

本工作樹最初以 `migration/student-report-migration` 建立，因此部分歷史驗證輸出仍保留該分支名稱。2026-05-20 依使用者指定實作的校17 teacher teaching ratio 實際屬於 `ImportExcel/OpenData/School` 與 school / 課程網報表，文件已歸入 `src/cli/docs/school/report-migration/`。

## 2026-05-20 校17 Teacher Teaching Ratio Slice

本輪依使用者指定先處理校17「學校課程數由專兼任教師授課數及其比率-以『校』統計」，此報表實際位於 `ImportExcel/OpenData/School` 與 `OpenDataInputModel/School/StatTeacherCourseRatios`，不是 kickoff inventory 中的 student 表冊。

完成事項：
- 反查 legacy 入口：`AgentMain.button14_Click_1 -> StatTeacherTeachingRatioProcessor -> FrmStatTeacherTeachingRatio`。
- 從 `BatchInsertTeacherTeachingRatioCommand` 解析 DataTable 目的表：`sird_regular_adjunct_teacher_ratio` 與 `sird_regular_course_teaching_allocation`。
- 從 ERD 取得 DDL：`Docs/ERD/HEIP_114_PRODUCTION/tables/sird_regular_adjunct_teacher_ratio.md` 與 `Docs/ERD/HEIP_114_PRODUCTION/tables/sird_regular_course_teaching_allocation.md`。
- 156 source search：找到 11410 原始驗收檔 `/home/cys/掛載/wd_data/windows_backup/E/計畫業務/匯入資料/11410/資訊公開/教育部/技職司/原始資料/(1階)校17-大專校院-專兼任教師授課比率表(技職子瑜)-回填1205修.xlsx`。
- 建立 contract：`src/cli/docs/contracts/school-teacher-teaching-ratio.contract.yaml` 與 `school-teacher-teaching-ratio-persistence.contract.yaml`。
- shared SOP backfill：建立 `school-migration-checklist.yaml` / `.md`、`school-teacher-teaching-ratio-migration-contract-review.md`、`school-teacher-teaching-ratio-test-plan.md`。
- contract sync：將 CLI 已支援的 `--university-lookup legacy|dapper` 補回 machine-readable contract，並更新 contract changelog `1.52.1`。
- 實作 CLI：`teacher-teaching-ratio import`，支援 legacy 單列 header 與校17課程網多列表頭壓平。
- 實作 JSON 與 MSSQL persistence seam；MSSQL DataTable 欄位使用 ERD 實際 `trx_user`，避免 legacy `TRX_USER_KEY` ordinal bulk 行為在 CLI name mapping 下失效。
- schema/provider guard：新增 `TeacherTeachingRatioPersistenceTests`，覆蓋雙表 data model、DataTable column order / string max length / non-nullability、JSON artifact provider、dual-table commit 與 detail bulk insert fail-stop。

驗證：
- Red-first：新增 functional tests 後，implementation 前 build 失敗於缺少 `IPWeb.AccountingImport.Cli.School` / `IPWeb.AccountingImport.Contracts.School` 型別。
- SOP redo baseline：`dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore --filter TeacherTeachingRatio -v minimal` 與 `dotnet test src/cli/tests/IPWeb.AccountingImport.UnitTests/IPWeb.AccountingImport.UnitTests.csproj --no-restore -v minimal` 均通過，確認本輪缺口是流程/coverage 而非現成功能失敗。
- `dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --no-restore --filter TeacherTeachingRatio -v minimal`：6 passed。
- `dotnet test src/cli/tests/IPWeb.AccountingImport.UnitTests/IPWeb.AccountingImport.UnitTests.csproj --no-restore --filter TeacherTeachingRatio -v minimal`：7 passed。
- `dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore -v minimal`：Unit 114 passed、Functional 51 passed、Architecture 8 passed、Integration 4 passed、Analyzer 9 passed。
- `dotnet test src/cli/tests/IPWeb.AccountingImport.IntegrationTests/IPWeb.AccountingImport.IntegrationTests.csproj --no-restore -v minimal`：4 passed。
- `dotnet test src/cli/tests/IPWeb.AccountingImport.AnalyzerTests/IPWeb.AccountingImport.AnalyzerTests.csproj --no-restore -v minimal`：9 passed。
- 156 原始檔 JSON pipeline acceptance：source rows 148，current-school filtering 後 146 rows，prepared rows 730，artifact `/tmp/ipweb-school17-acceptance/school17-artifact.json`，database side effects false。
- container MSSQL acceptance：重用 `accounting-import-mssql` 容器，但改在其中建立 isolated DB `IPWEB_SCHOOL17_ACCEPTANCE_IT`，並以 ERD `CREATE TABLE` DDL 建立 `SYS_B_UNIVERSITY`、`SYS_B_PERIOD`、`SIRD_REGULAR_ADJUNCT_TEACHER_RATIO`、`SIRD_REGULAR_COURSE_TEACHING_ALLOCATION`。
- 本次 runtime 無法存取先前記錄的 mounted 11410 原始 156 檔，因此以 `/tmp/ipweb-school17-acceptance/school17-artifact.json` materialize 等價 legacy 9 欄 workbook `/tmp/ipweb-school17-mssql-acceptance/school17-legacy-equivalent.xlsx` 來關閉 persistence gate；156 多列表頭 normalization 仍以原 JSON acceptance 為權威。
- JSON replay：`/tmp/ipweb-school17-mssql-acceptance/school17-generated-artifact.json`，`sourceRowCount = 146`、`preparedRowCount = 730`，與既有 parity baseline 等價（忽略 `universityResolutionMode` trace token）。
- MSSQL import：`/tmp/ipweb-school17-mssql-acceptance/school17-mssql-outcome.json`，`sourceRowCount = 146`、`preparedRowCount = 730`、`committedRowCount = 730`。
- verifier：`src/cli/tools/verify_teacher_teaching_ratio_mssql_acceptance.py`，輸出 `/tmp/ipweb-school17-mssql-acceptance/school17-mssql-verification.json`，結果 `146` 主表 rows、`584` 明細 rows、`10446.36 / 4153.64 / 209731` numeric sums 全部 matched。
- `school-migration-checklist` 已將 校17 升為 `CLI_DONE`。
- pilot finding：container DB bootstrap 不能只靠 ad hoc DDL。已新增 shared acceptance DB bootstrap contract plan，將 `SYS_B_UNIVERSITY`、`SYS_B_PERIOD`、`SYS_SEQ`、`SSYS_COMBOBOX_LIST`、`OPENDATA_B_SBRD_UNIVERSITY_MTL`、`SYS_SYSTEM_DET` 規劃為 shared baseline，並要求每個 slice 記錄 call-site dependency inventory。
- pilot finding：school17 目前實際 call-site 只需要 `SYS_B_UNIVERSITY`、`SYS_B_PERIOD` 與兩張 SIRD target tables；其他 baseline objects 屬 readiness，不應誤寫成 school17 business path 依賴。
- pilot finding：原始 mounted source path 不可作為唯一證據。shared SOP 已規劃 evidence tier；school17 目前記為 Tier B（source copy replay artifact -> DB），mounted original direct compare 目前不可得。
- 2026-05-21 follow-up：已實作 shared MSSQL bootstrap renderer `src/cli/tools/bootstrap_acceptance_db.py`，並抽出 `src/cli/tools/acceptance_db/university_seed.py` 供 renderer 與 accounting first-adopter seed wrapper 共用。校17 renderer dry-run 已產出 shared baseline schema、兩張 SIRD target schema、reference seed、reset、verify SQL 與 checksum summary；正式 DB re-acceptance 仍需在後續有 live container credential 時執行。
- 2026-05-21 acceptance rerun：使用 shared bootstrap renderer 重建 isolated DB `IPWEB_SCHOOL17_ACCEPTANCE_IT` 並重跑校17 MSSQL import。初次 rerun 發現 accounting 預設 `UT-` key prefix 與校17 artifact 的 `UNI-` expectation 不一致，已在校17 contract 綁定 `acceptance_db.university_key_prefix: UNI-` 後重建重跑；最終 verifier `146/146` 主表、`584/584` 明細、numeric sums `10446.36 / 4153.64 / 209731`，`mismatches = []`。

限制 / 備註：
- 本次 closeout 使用 temp local config `/tmp/ipweb-school17-mssql-acceptance/appsettings.local.json` 與等價 workbook fixture，不污染 repo tracked settings，也不需要真實 Opendata DB。

## Next Steps

1. 後續若再開 school / 課程網 slice，可直接重用校17的 checklist、review packet、schema guard 與 MSSQL verifier pattern。
2. 後續若要升級 school17 Tier A direct source-to-DB acceptance，需使用 `src/cli/tools/bootstrap_acceptance_db.py` 產生的 SQL bundle 初始化 container，再以 mounted raw source 直接重跑 MSSQL import 與 verifier。

## 2026-10-05 校1-2

於refactor/research完成高教與技專兩來源校1-2 migration；Gate A契約/Expected由root核定，Gate B 53.NET+5Python有效assertion RED後fill，Gate C fresh Roslyn/測試通過，Gate D專屬loopback環境先核guard，Gate E兩JSON/雙輪/各自rollback及retry通過。進度限114兩平面原件與模擬reference的離線驗收，不代表正式匯入。詳 [驗收紀錄](moe-tuition-fee-standard/acceptance-2026-10-05.md) 與 [交接](handoff-2026-10-05-school12.md)。
