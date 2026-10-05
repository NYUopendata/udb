# 研5提交前review

## 精確staged名單

```
plan/reviews/migration-batch-closeout/2026-10-05-research-5-mapping-template.md
plan/reviews/migration-batch-closeout/2026-10-05-research-5-second-agent-review-prompt.md
src/cli/IPWeb.AccountingImport.slnx
src/cli/config/research-normalization-teacher-research-sponsor.headers.json
src/cli/docs/contracts/CHANGELOG.md
src/cli/docs/research/handoff.md
src/cli/docs/research/report-migration/research-migration-checklist.md
src/cli/docs/research/report-migration/research-migration-checklist.yaml
src/cli/docs/research/report-migration/teacher-research-sponsor/acceptance.md
src/cli/docs/research/report-migration/teacher-research-sponsor/amendment-1.1.0.md
src/cli/docs/research/report-migration/teacher-research-sponsor/architecture-review.md
src/cli/docs/research/report-migration/teacher-research-sponsor/architecture.py
src/cli/docs/research/report-migration/teacher-research-sponsor/business.feature.md
src/cli/docs/research/report-migration/teacher-research-sponsor/closeout-lineage.json
src/cli/docs/research/report-migration/teacher-research-sponsor/contract-1.1.0.yaml
src/cli/docs/research/report-migration/teacher-research-sponsor/contract.candidate.yaml
src/cli/docs/research/report-migration/teacher-research-sponsor/contract.yaml
src/cli/docs/research/report-migration/teacher-research-sponsor/dependency-inventory.md
src/cli/docs/research/report-migration/teacher-research-sponsor/expected-graph-1.1.0.json
src/cli/docs/research/report-migration/teacher-research-sponsor/expected-graph.json
src/cli/docs/research/report-migration/teacher-research-sponsor/handoff.md
src/cli/docs/research/report-migration/teacher-research-sponsor/lock-review.md
src/cli/docs/research/report-migration/teacher-research-sponsor/observed-graph-1.1.0.json
src/cli/docs/research/report-migration/teacher-research-sponsor/review.md
src/cli/docs/research/report-migration/teacher-research-sponsor/skeleton-graph.json
src/cli/docs/research/report-migration/teacher-research-sponsor/skeleton-red.md
src/cli/docs/research/report-migration/teacher-research-sponsor/source-audit.json
src/cli/docs/research/report-migration/teacher-research-sponsor/source-school-boundary-review.md
src/cli/docs/research/report-migration/teacher-research-sponsor/university-lookup-review.md
src/cli/docs/research/report-migration/teacher-research-sponsor/worklog.md
src/cli/docs/research/worklog.md
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/TeacherResearchSponsorCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/JsonTeacherResearchSponsorPersistence.cs
src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/SqlTeacherResearchSponsorPersistence.cs
src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/TeacherResearchSponsorDataTable.cs
src/cli/src/IPWeb.AccountingImport.Cli/Program.cs
src/cli/src/IPWeb.AccountingImport.Cli/Research/TeacherResearchSponsorImporter.cs
src/cli/src/IPWeb.AccountingImport.Cli/Research/TeacherResearchSponsorStages.cs
src/cli/src/IPWeb.AccountingImport.Contracts/Research/TeacherResearchSponsorContracts.cs
src/cli/tests/IPWeb.ResearchImport.TeacherResearchSponsor.Tests/IPWeb.ResearchImport.TeacherResearchSponsor.Tests.csproj
src/cli/tests/IPWeb.ResearchImport.TeacherResearchSponsor.Tests/TeacherResearchSponsorBehaviorTests.cs
src/cli/tests/IPWeb.ResearchImport.TeacherResearchSponsor.Tests/TeacherResearchSponsorCommandTests.cs
src/cli/tests/IPWeb.ResearchImport.TeacherResearchSponsor.Tests/TeacherResearchSponsorPipelineTests.cs
src/cli/tests/python/test_research_teacher_research_sponsor_acceptance.py
src/cli/tests/python/test_tools_layout.py
src/cli/tools/acceptance/research_teacher_research_sponsor_acceptance.py
```

請以code review檢查研5raw CLI批次；先列按嚴重度findings與檔案行號，無findings時說明殘餘風險。主agent負責最終commit，subagent未commit/push。

## 範圍與等價

參考同目錄 `2026-10-05-research-5-mapping-template.md`；contract 1.1、保留歷史1.0 Expected、七stage、45測試及長期Pythonoracle。重點：missing/ambiguity整批零寫入、第二種既有UniversityQueryService方法不改SQL、警告不阻斷、原校key保留、雙輪及真rollback。

共享檔只stage HEAD加研5：Program、slnx、board、root worklog/handoff。研2進度、研3／AcademicExchange實作未混入。精確待提交名單以本批 `git diff --cached --name-only` 與 `/tmp/research5-staged-paths.txt` 為準（包含本review與mapping文件）；root需提交前重核。

## 獨立提交快照

`/tmp/research5-staged-6Zcaw9` 從git write-tree/archive建立，不含其他dirty檔；git init僅供既有bootstrap root locator辨識，不增加tracked內容。

- build技能collect/execute `/tmp/research5-build-targets.json`、target research5-tests成功；`/tmp/research5-staged-build.json`，8既有nullable diagnostics（非零warning宣稱）。
- test技能完整slnx：1,680 PASS、1正式參照SKIP（原工作目錄1,726包括未stage AcademicExchange46，故本快照少46）。`/tmp/research5-staged-dotnet.log`。
- 初次Python280PASS/2FAIL：archive缺.git造成root locator失败；HEAD tools-layout硬編22但研4+研5共24。前者以snapshot git init處理；後者僅stage 24及研4/研5具名入口assert，逐入口--help仍全驗證，不帶研2dirty變更。
- 修正後Python完整282 PASS，結果 `/tmp/research5-staged-python-final2.log`；不把含研2dirty的357當提交快照測試數。
- `git diff --cached --check`；core.hooksPath未設定，實體 `/home/cys/core/projects/udb/.git/hooks/pre-commit`無可執行hook。

## 未驗範圍

正式identity/collation／今日正式學校參照、其他歷史raw來源、每師平均分母及發布流程皆未驗證。兩profile离線完成不等於整張公開報表歷史全覆蓋。舊驗收與worklog未commit字樣是當時記錄；本次root banner與board為INCLUDED_IN_THIS_COMMIT。
