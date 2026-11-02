# 研1第二個 Agent Review Prompt

請以 code review 檢查本批，先依嚴重度列 findings（含path:line），再判定 gates；無 findings 也要寫剩餘風險。Reviewer 為 root；未獲准前不得 commit/push。

## 批次

- 新 .NET 研1七階段、純Rules/Shape、ReadSource readonly snapshot、完整15欄plan及JSON/SQL adapters。
- 三來源 original path hash-bound manifests；新增JSON不得overwrite；normalization單一入口metadata additive。
- 研究7身份/17關係盤點；研2derived僅候選，研3至7未實作。
- 獨立原檔oracle、simulated reference／明示identity overlay、同table兩round＋真bulk rollback／retry。

Legacy/current詳見同目錄 `2026-10-03-research-1-mapping-template.md`。

## 精確 staging scope

以下37個檔案已選擇性 stage，並以 `git diff --cached --name-only` 核對。不包含 ignored local artifacts、原始Excel、正式DB資料、其他worktree變更：

```text
.gitignore
src/cli/config/research-normalization-second.headers.json
src/cli/config/research-normalization.headers.json
src/cli/docs/contracts/CHANGELOG.md
src/cli/docs/contracts/accounting-preprocessor.contract.yaml
src/cli/docs/contracts/narratives/accounting-preprocessor.md
src/cli/docs/contracts/narratives/research-industry-cooperative-research-project.md
src/cli/docs/contracts/research-industry-cooperative-research-project.contract.yaml
src/cli/docs/research/report-migration/architecture-facts.json
src/cli/docs/research/report-migration/architecture-review.md
src/cli/docs/research/report-migration/research-1-acceptance-design.md
src/cli/docs/research/report-migration/research-1-acceptance.md
src/cli/docs/research/report-migration/research-1-design-review.md
src/cli/docs/research/report-migration/research-1.contract.candidate.yaml
src/cli/docs/research/report-migration/research-migration-checklist.md
src/cli/docs/research/report-migration/research-migration-checklist.yaml
src/cli/docs/research/report-migration/source-inventory.json
src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/IndustryResearchCommand.cs
src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/IndustryResearchDataTable.cs
src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/JsonIndustryResearchPersistence.cs
src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/SqlIndustryResearchPersistence.cs
src/cli/src/IPWeb.AccountingImport.Cli/Program.cs
src/cli/src/IPWeb.AccountingImport.Cli/Research/IndustryResearchImporter.cs
src/cli/src/IPWeb.AccountingImport.Cli/Research/IndustryResearchPipelineStages.cs
src/cli/src/IPWeb.AccountingImport.Cli/Research/IndustryResearchReadSourceStage.cs
src/cli/src/IPWeb.AccountingImport.Cli/Research/IndustryResearchWriteStages.cs
src/cli/src/IPWeb.AccountingImport.Contracts/Research/IndustryResearchContracts.cs
src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IndustryResearchSourceTests.cs
src/cli/tests/IPWeb.AccountingImport.UnitTests/IndustryResearchPersistenceTests.cs
src/cli/tests/IPWeb.AccountingImport.UnitTests/IndustryResearchTests.cs
src/cli/tests/python/test_research_industry_acceptance.py
src/cli/tests/python/test_research_normalization_profile.py
src/cli/tests/python/test_tools_layout.py
src/cli/tools/acceptance/research_industry_acceptance.py
src/cli/tools/excel/workbook_normalization/orchestrator.py
plan/reviews/migration-batch-closeout/2026-10-03-research-1-mapping-template.md
plan/reviews/migration-batch-closeout/2026-10-03-research-1-second-agent-review-prompt.md
```

## 驗證

- .NET1,597 passed/1formal reference skipped：/tmp/research-1-fullgreen/trx。
- CLI targeted build 0diagnostic：/tmp/build-diagnostics-gjy4u3st.json；freshRoslyn graph與SHA在architecture-facts.json。
- Closeout 重跑 build skill collect→execute（research-cli local catalog）成功，0diagnostics：/tmp/build-diagnostics-wmb9g62a.json，log /tmp/build-log-3l_hjlp0.json；未觸及 NET48。
- 最終Python245 passed：/tmp/research-1-inline-blank-fullgreen。
- InlineStr regression red1failed/23controls：/tmp/research-1-inline-blank-red。
- 三source/schema/JSON15欄/SQL15欄雙輪/bulkfail rollback/retry：.local/research-1-acceptance/replay/receipt.json；SHA 7eeaa3449849361d0d061275f8fa9442d5bb04d535c06a8f2bf9cc08be0de2e0。
- 追加逐cell datatype核查：.local/research-1-acceptance/source-cell-type-audit.json，全部空text／ambiguous／formula零，重算expected相同。
- `git diff --cached --check` PASS；core.hooksPath 未設定，預設 `.git/hooks/pre-commit` 不存在，無可執行 hook；尚未commit。

## 刻意差異／剩餘風險

- Current/non-old shared lookup已由使用者授權；missing '-'沿legacy，duplicate fail；query提早ReadSource可能改錯誤優先序。
- 原始full path以manifest绑定並驗hash；source不可讀fail，無portablefallback。
- 新JSON路徑限定＋CreateNew避免覆寫；dry-run/mssql拒絕。
- Identity(101,3)、UT-參照、Public/Reg fixtures只offline；formal reference NOT_RUN。
- normalizer textblank與legacy physicalblank不宣稱通用等價；oracle空textcell fail-closed，三選定来源已證沒有歧義。
- 無legacyNET48build，無formalDB，研2derived／其餘表冊未結案。

## 必查

1. 七階段model與effects邊界、provider-independent15欄plan，沒有第二executor或Rules query。
2. Signed rounding、12桶T/N、fullpath lastwins、missing '-'等legacy行為。
3. 真bulk錯誤確在Commit且CHECK名稱吻合；全部既有列與SEQ恢復、retry重用未消耗businesskey，identitygap合法。
4. Verifier不信任CLI作expected；每次connection env限定、DB_NAME/loopback/current149碼/schema/collation前置檢查。
5. Root前輪finding空inlineStr邊界已修，無不相關stage／來源artifact。
