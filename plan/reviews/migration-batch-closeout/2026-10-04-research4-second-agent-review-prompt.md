# 研4提交前獨立review交接

請以code review角度檢查本批的行為回歸、legacy差異、stage邊界及驗收缺口。這是交接prompt，不代表已取得第二個agent的review結果。

## 批次摘要

研4七階段CLI、report-local非阻斷warnings、兩份來源離線SQL雙輪及rollback/retry。既有kernal definition/executor不改；原始numeric相容讀取後全程decimal；原始文字不經double。

## 新舊對照與刻意差異

舊：ImportExcel/OpenData/Research/FrmSirdIntellectualProperty.cs、Service/Research/IP_Web.Domain.Research/FileOperation/SridIntellectualProperty/IntellectualPropertyOperationFileMapping.cs 與同domain handler。新：下列IntellectualProperty系列。

D01完整年度/學校/單位配對，避免舊順序與跨年交叉；D02缺列/重複/未知方式明確拒絕；D04警告每次import隔離且後段失敗保留。已核准numeric-only binary64/G15對應舊讀取，後段decimal；原始raw/type/hash核對不一致先拒絕。RPT_SEQ由DB identity產生，SEQ_RPT同交易配置。正式參照未驗證，離線fixture明示101/3及CP950；非18歷史來源全完成。

## 精確staged範圍

- `src/cli/IPWeb.AccountingImport.slnx`
- `src/cli/config/research-normalization-intellectual-property.headers.json`
- `src/cli/docs/research/handoff.md`
- `src/cli/docs/research/report-migration/intellectual-property/acceptance.md`
- `src/cli/docs/research/report-migration/intellectual-property/architecture-review.md`
- `src/cli/docs/research/report-migration/intellectual-property/architecture.py`
- `src/cli/docs/research/report-migration/intellectual-property/business.feature.md`
- `src/cli/docs/research/report-migration/intellectual-property/contract-1.1.0.yaml`
- `src/cli/docs/research/report-migration/intellectual-property/contract.yaml`
- `src/cli/docs/research/report-migration/intellectual-property/evidence-index.json`
- `src/cli/docs/research/report-migration/intellectual-property/expected-graph-1.1.0.json`
- `src/cli/docs/research/report-migration/intellectual-property/expected-graph.json`
- `src/cli/docs/research/report-migration/intellectual-property/handoff.md`
- `src/cli/docs/research/report-migration/intellectual-property/lock-review.md`
- `src/cli/docs/research/report-migration/intellectual-property/narrative.md`
- `src/cli/docs/research/report-migration/intellectual-property/numeric-source-review.md`
- `src/cli/docs/research/report-migration/intellectual-property/observed-graph-1.1.0-complete.json`
- `src/cli/docs/research/report-migration/intellectual-property/observed-graph-1.1.0.json`
- `src/cli/docs/research/report-migration/intellectual-property/observed-graph.json`
- `src/cli/docs/research/report-migration/intellectual-property/offline-bootstrap-review.md`
- `src/cli/docs/research/report-migration/intellectual-property/review.md`
- `src/cli/docs/research/report-migration/intellectual-property/skeleton-graph.json`
- `src/cli/docs/research/report-migration/intellectual-property/skeleton-red.md`
- `src/cli/docs/research/report-migration/intellectual-property/worklog.md`
- `src/cli/docs/research/report-migration/research-migration-checklist.md`
- `src/cli/docs/research/report-migration/research-migration-checklist.yaml`
- `src/cli/docs/research/worklog.md`
- `src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/IntellectualPropertyCommand.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/IntellectualPropertyDataTable.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/JsonIntellectualPropertyPersistence.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/SqlIntellectualPropertyPersistence.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/Program.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/Research/IntellectualPropertyImporter.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/Research/IntellectualPropertyStages.cs`
- `src/cli/src/IPWeb.AccountingImport.Contracts/Research/IntellectualPropertyContracts.cs`
- `src/cli/tests/IPWeb.ResearchImport.IntellectualProperty.Tests/IPWeb.ResearchImport.IntellectualProperty.Tests.csproj`
- `src/cli/tests/IPWeb.ResearchImport.IntellectualProperty.Tests/IntellectualPropertyBehaviorTests.cs`
- `src/cli/tests/IPWeb.ResearchImport.IntellectualProperty.Tests/IntellectualPropertyCommandTests.cs`
- `src/cli/tests/IPWeb.ResearchImport.IntellectualProperty.Tests/IntellectualPropertyPipelineTests.cs`
- `src/cli/tests/python/test_research_intellectual_property_acceptance.py`
- `src/cli/tools/acceptance/research_intellectual_property_acceptance.py`

本review prompt亦納入提交。研2、AcademicExchange及source-inventory未stage。Program/slnx與進度文件只stage研4差異。

## 驗證

git diff --cached --check；core.hooksPath未設定，預設無可執行pre-commit。staged tree匯出乾淨快照後build skill成功（event c31447a6-36d6-4c04-b0c4-e11119ed5258），不靠其他dirty C#。完整工作目錄.NET1681PASS/1formalSKIP、Python338PASS；快照測試結果見commit-closeout.md。真實資料及rollback證據見intellectual-property/acceptance.md。

## Review要求

先依嚴重度列findings並附具體檔案行號；確認配對、警告、參照、數值讀取、identity/sequence/transaction及raw provenance。特別區分已核准差異與未證實正式環境等價。若無finding請註明殘餘風險，勿把此prompt當review signoff。
