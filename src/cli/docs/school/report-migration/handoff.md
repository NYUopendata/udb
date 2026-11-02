# School Report Migration Handoff

## 目前狀態

校1-1至校17共18項核准離線profiles均已完成。校3依2026-10-07決議將 CLI SQL 目標欄改為 `RPT_MST_KEY` 並保留來源 YEAR 字串，隔離 SQL 雙輪、原件逐欄對帳與 rollback/retry 通過；正式仍維持舊匯入。詳見[校3驗收收據](graduate-credit-structure/acceptance-2026-10-07-rptmstkey.md)。

校17七原件746列／13754原格→固定9欄，596保留、150明示排除；原校碼1195、公式cache原文字及完整原列保留。JSON11／9與SQL12／10原件全欄核對、兩輪追加及7次明細表lateCHECK雙表回滾／重試通過；歷史1789／7153→3577／14305，SEQ0、identity3312／10245→5696／19781，缺號不重設。首baseline float／Decimal比較harness誤判及identity歷史漂移均保留，後者原因UNKNOWN，兩次完整live狀態相同後核准續驗。

3425.NET PASS＋1既有未執行、Python701＋28subtests、3原件loss controls；Roslyn46／7／681 errors=[]及runtime/assembly SHA gate在SQL前。[校17完整證據](teacher-teaching-ratio/normalization/README.md)。校17已覆核並提交 `6a293d6f7d2e7c2b59e6c5be3b1aee2e25d967f7`，18項總清單已核對；正式資料庫零連線、零寫入。

## 歷史紀錄

以下「目前」「完成」與下一表指示均為原批次當時紀錄，不代表新版SOP下的當前完成狀態。

校17已補齊3原始檔與4平面表的JSON mapping→共用Python flatten→CLI離線驗收；兩問題列精確隔離留完整原列／原因，1195原碼保留。七來源獨立append，每輪596主列／2384明細；正式結構與參照未驗。詳見[本輪驗收](teacher-teaching-ratio/flatten-acceptance-2026-10-06.md)及[Python逐表盤點](python-layer-inventory-2026-10-06.md)。以下校17原始檔deferred描述屬歷史範圍。

校15依目前決議維持既有資料匯入，已知兩字 CP950 轉換列為已接受相容性限制，不再安排修字或結構調整；正式環境未驗證限制仍保留。詳見[校15說明](foreign-language-teacher-and-student/README.md)。

目前校14 HTTP／報表已補齊，完整原列與14欄URL明細、commit後獨立報表失敗狀態；受控localhost與雙輪SQL／rollback驗收見[目前紀錄](sird-opendata-website-list/http-report-acceptance-2026-10-06.md)。外部147校及正式schema／reference仍未驗；以下舊校14 deferred描述是歷史範圍。

目前校3核准114來源的離線 CLI migration 已驗收完成：來源 YEAR 字串直接寫入 `RPT_MST_KEY`，隔離 SQL 雙輪、逐欄對帳與 rollback/retry 通過。正式匯入維持舊程式；[Issue #327](https://github.com/NYUopendata/udb/issues/327) 持續追蹤正式參照、切換與部署；詳見[驗收收據](graduate-credit-structure/acceptance-2026-10-07-rptmstkey.md)及[目前清單](school-migration-checklist.md)。以下為歷史紀錄。

目前校10／11修訂成果：[四來源驗收](sird-assistances-for-student/correction-acceptance-2026-10-06.md)、[工作紀錄](worklog-2026-10-06-school1011-correction.md)。113/1 的 A 類取高教司／技職司，非 A 取高教／技專資料庫；四 profile 合計 1,700 筆，系所／學制明細已按校與類別加總。正式 identity／唯一約束結構已唯讀確認並用於離線驗收，參照資料仍為 synthetic；重複匯入整批拒絕，回滾／重試／空集合 no-op 與主 agent 獨立逐欄覆核通過。未部署或寫入正式庫。以下校10／11三來源及其他歷程均為歷史紀錄。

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

目前校4成果：[交接](handoff-2026-10-05-school4.md)、[工作紀錄](worklog-2026-10-05-school4.md)。四個113/2、114/1來源離線驗收與root獨立重算PASS，下一張校5；僅CP950/identity overlay及synthetic refs。以下為歷史紀錄。

目前校3成果：[交接](handoff-2026-10-05-school3.md)、[工作紀錄](worklog-2026-10-05-school3.md)。114兩來源離線驗收完成，下一張校4；YEAR overlay及正式schema衝突限制保留。下列校2及其他slice內容為歷史紀錄。

目前校2成果：[校2交接](handoff-2026-10-05-school2.md)、[校2工作紀錄](worklog-2026-10-05-school2.md)。school worktree內113兩來源離線驗收完成，下一張校3。以下舊slice內容保留供歷史追溯。

校1-2已由誤置的research分支移回school，見[目前交接](handoff-2026-10-05-school12.md)；原驗收證據保留，未push。

目前交接：[2026-10-05 校1-1驗收完成](school11-acceptance-2026-10-05.md)。校1-1為CLI_DONE（限定真來源、隔離庫與synthetic reference）；NBSP轉空白，CLI保留相容字、SQL沿用既有轉換。2JSON／雙輪／兩profile各回滾及retry均PASS，最終9057業務列＋1sentinel、SEQ9057。正式schema/reference未驗。校1-2亦已完成；此段為校2前歷史狀態。以下為2026-05校17歷史交接，舊分支／mount／完成狀態不可直接沿用。

Document metadata:
- Version: 0.6.0
- Status: active
- Last updated: 2026-05-21
- Owner: School report CLI migration
- Branch: `migration/student-report-migration`
- Worktree: `/home/cys/mnt/e/work/repos/IP_Web.Git-student-report-migration`
- Base: `github1/master` at `ea9334d91`
- Changelog:
  - 0.6.0 / 2026-05-21: Moved the school17 handoff to `school/report-migration/`; student-only handoff remains under `student/report-migration/`.
  - 0.5.0 / 2026-05-21: Added the implemented shared acceptance DB bootstrap renderer and the 校17 renderer validation path.
  - 0.4.0 / 2026-05-20: Added shared acceptance DB bootstrap follow-up and evidence tier notes from the school17 pilot review.
  - 0.3.0 / 2026-05-20: Closed school17 container MSSQL acceptance, added the verifier, and removed the last pending gate from the pilot slice.
  - 0.2.0 / 2026-05-20: Backfilled the school rollout checklist and 校17 SOP review/test-plan artifacts; remaining school gate is now isolated to container MSSQL acceptance.
  - 0.1.0 / 2026-05-19: Recorded the separate branch/worktree handoff for student report migration.

## Current State

2026-10-05現行校1-2交接：[handoff-2026-10-05-school12.md](handoff-2026-10-05-school12.md)。下列校17工作樹與驗收資訊為歷史紀錄，不作為校1-2接續環境。

## Historical School17 State

School migration 已從乾淨的 `github1/master` 建立獨立工作樹。分支名稱仍保留最初的 `migration/student-report-migration` 歷史名稱，但本 packet 的文件分類與內容歸屬為 school / 課程網。

目前已依使用者指定完成第一個校務/課程網 slice：校17 teacher teaching ratio CLI migration，並補齊 shared SOP 所需的 school rollout checklist、contract review、test plan、schema guard 與 container MSSQL acceptance。既有 `ImportExcel` 行為未修改。

## Worktree

使用此工作目錄繼續 school 線：

```bash
cd /home/cys/mnt/e/work/repos/IP_Web.Git-student-report-migration
git status --short --branch
```

預期分支：

```text
migration/student-report-migration...github1/master
```

## Initial Evidence

第一輪已確認的主要來源：
- `ImportExcel/OpenData/School/*.cs`：school WinForms 匯入入口。
- `ImportExcel/OpenDataInputModel/School/StatTeacherCourseRatios`：校17 input model、command、DTO 與 read model。
- `ImportExcel/Procedure.cs`：school / course-network 表冊代碼常數。
- `src/cli/docs`：既有 accounting CLI 文件慣例，可作為 school 文件結構參考。

## Gate

School 表冊進入 CLI migration 前，至少需要完成：
- legacy form pipeline 反查。
- 目標資料表與 business key 確認。
- source workbook 樣本確認。
- header flattening / normalization 規則確認。
- dry-run 或 normalized output 驗證。
- persistence 等價驗證；若涉及資料庫寫入，需有 container 或正式測試庫證據。

## Completed Slice

校17 teacher teaching ratio：
- Rollout checklist：`src/cli/docs/school/report-migration/school-migration-checklist.yaml`
- Review packet：`src/cli/docs/school/report-migration/school-teacher-teaching-ratio-migration-contract-review.md`
- Test plan：`src/cli/docs/school/report-migration/school-teacher-teaching-ratio-test-plan.md`
- Command：`teacher-teaching-ratio import`
- Contract：`src/cli/docs/contracts/school-teacher-teaching-ratio.contract.yaml`
- Persistence contract：`src/cli/docs/contracts/school-teacher-teaching-ratio-persistence.contract.yaml`
- Detail doc：`src/cli/docs/school/report-migration/school-teacher-teaching-ratio.md`
- Source acceptance file：`/home/cys/掛載/wd_data/windows_backup/E/計畫業務/匯入資料/11410/資訊公開/教育部/技職司/原始資料/(1階)校17-大專校院-專兼任教師授課比率表(技職子瑜)-回填1205修.xlsx`
- Container closeout：重用 `accounting-import-mssql` 容器，isolated DB `IPWEB_SCHOOL17_ACCEPTANCE_IT`
- Temp fixture：`/tmp/ipweb-school17-mssql-acceptance/school17-legacy-equivalent.xlsx`
- Temp config：`/tmp/ipweb-school17-mssql-acceptance/appsettings.local.json`
- JSON replay artifact：`/tmp/ipweb-school17-mssql-acceptance/school17-generated-artifact.json`
- MSSQL outcome：`/tmp/ipweb-school17-mssql-acceptance/school17-mssql-outcome.json`
- Verifier：`src/cli/tools/verify_teacher_teaching_ratio_mssql_acceptance.py`
- Verification output：`/tmp/ipweb-school17-mssql-acceptance/school17-mssql-verification.json`

校17 closeout notes：
- 本次 runtime 沒有看到先前記錄的 mounted 11410 156 原始檔，因此 persistence gate 使用從既有 156 JSON write-plan materialize 的等價 legacy workbook。
- 156 多列表頭 normalization 證據仍以 `/tmp/ipweb-school17-acceptance/school17-artifact.json` 為權威；DB parity gate 已於 container 中關閉。
- `school-migration-checklist` 已將 校17 標記為 `CLI_DONE`；目前沒有額外的 school17 remaining gate。
- Evidence tier：目前為 Tier B（source copy replay artifact -> DB）。若 mounted 11410 原始檔重新可得，可升級為 Tier A direct source-to-DB verification。
- Shared bootstrap tooling：已新增 `src/cli/tools/bootstrap_acceptance_db.py`，可依 shared contract 與 slice contract 產生 MSSQL bootstrap SQL bundle；university seed parser 已抽為 `src/cli/tools/acceptance_db/university_seed.py`。
- Baseline DB objects：shared baseline 規劃包含 `SYS_B_UNIVERSITY`、`SYS_B_PERIOD`、`SYS_SEQ`、`SSYS_COMBOBOX_LIST`、`OPENDATA_B_SBRD_UNIVERSITY_MTL`、`SYS_SYSTEM_DET`；但每個 slice 仍要分開記錄 actual call-site dependencies。

本輪已跑綠的 shared-SOP closeout 驗證：
- `TeacherTeachingRatio` functional tests：6 passed。
- `TeacherTeachingRatio` unit tests：7 passed。
- `src/cli/IPWeb.AccountingImport.slnx`：Unit 114、Functional 51、Architecture 8、Integration 4、Analyzer 9 全部通過。

Shared bootstrap renderer validation：
- `python3 -m py_compile src/cli/tools/bootstrap_acceptance_db.py src/cli/tools/acceptance_db/university_seed.py docker/accounting-import-mssql/scripts/generate-university-seed.py`
- 使用 `/tmp/ipweb-school17-acceptance` 與 periods `113/2=PERIOD-113-2`、`114/1=PERIOD-114-1` 產生校17 bootstrap SQL bundle，確認 shared baseline objects、兩張 target tables、period seed、`SYS_SYSTEM_DET` seed 與 `SEQ_RPT` 均出現在生成 artifact。
- accounting seed wrapper 已改用 shared university seed module，並以同一 source dir 驗證 selected row count 與 report 一致。
- 2026-05-21 已用 shared renderer 重建 `IPWEB_SCHOOL17_ACCEPTANCE_IT` 並重跑校17 MSSQL acceptance；校17需使用 `acceptance_db.university_key_prefix: UNI-`，最終 verifier 結果為 primary `146/146`、detail `584/584`、numeric sums matched、`mismatches = []`。

## Do Not Mix

不要把 accounting branch 的未提交檔案搬進此 worktree。若需要重用 accounting CLI runtime pattern，應以文件或已合併的 `github1/master` 內容為準，必要時再明確 cherry-pick 或重建。
