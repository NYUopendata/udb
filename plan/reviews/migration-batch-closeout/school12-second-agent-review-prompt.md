# 校1-2 commit 前 review

請由監控 root agent 審查此批次，優先列行為回歸、缺漏驗證與越界風險；沒有 findings 也需列剩餘限制。

- 高教與技專校1-2七階段CLI，byte-copy保留實體儲存格presence，target為MOE_TUITION_FEE_STANDARD。
- legacy對照：ImportExcel/OpenData/School/FrmMoeTuitionFeeStandard.cs、IP_Web.DataAccess.IP/IPEntities.cs。
- Intentional差異：actual row count allocator、單批clock、shared lookup v3、NBSP空白、來源profile外fail-closed；契約已核准，Expected鎖定。
- .NET 1989 pass/1 optional SQL test skipped；Python447 pass+28subtests；排版後71 slice tests pass。Fresh Roslyn27types/7bindings/270calls/0drift；token序列未變。
- 本機147個模擬來源school，兩profileJSON/雙輪/各自bulk rollback retry，final4408、SEQ4408、既存sentinel保留。正式schema/identity/reference未驗，無正式連線、未push。

cached diff --check通過，repository無可執行pre-commit hook；build skill成功。完整證據與限制見校1-2packet及root-review。

請核對：每profile列數與資料語意、absence/blank、19mapping、lookup無後繼校替換、Pure/Effect邊界、schema guard在SEQ前、transaction rollback、來源與既有容器保護。root最終核可前不得commit。

## 精確提交範圍

- `plan/reviews/migration-batch-closeout/school12-root-review.md`
- `src/cli/docs/contracts/school-moe-tuition-fee-standard.contract.yaml`
- `src/cli/docs/school/report-migration/README.md`
- `src/cli/docs/school/report-migration/handoff-2026-10-05-school12.md`
- `src/cli/docs/school/report-migration/handoff.md`
- `src/cli/docs/school/report-migration/moe-tuition-fee-standard/README.md`
- `src/cli/docs/school/report-migration/moe-tuition-fee-standard/acceptance-2026-10-05.md`
- `src/cli/docs/school/report-migration/moe-tuition-fee-standard/acceptance-receipt.json`
- `src/cli/docs/school/report-migration/moe-tuition-fee-standard/architecture.py`
- `src/cli/docs/school/report-migration/moe-tuition-fee-standard/behavior-red.md`
- `src/cli/docs/school/report-migration/moe-tuition-fee-standard/evidence/manifest.json`
- `src/cli/docs/school/report-migration/moe-tuition-fee-standard/evidence/school12-evidence.tar.gz`
- `src/cli/docs/school/report-migration/moe-tuition-fee-standard/expected-graph.json`
- `src/cli/docs/school/report-migration/moe-tuition-fee-standard/identity-verification.json`
- `src/cli/docs/school/report-migration/moe-tuition-fee-standard/implementation-review.md`
- `src/cli/docs/school/report-migration/moe-tuition-fee-standard/observed-graph.json`
- `src/cli/docs/school/report-migration/moe-tuition-fee-standard/qa-plan.md`
- `src/cli/docs/school/report-migration/moe-tuition-fee-standard/source-facts.json`
- `src/cli/docs/school/report-migration/school-migration-checklist.md`
- `src/cli/docs/school/report-migration/school-migration-checklist.yaml`
- `src/cli/docs/school/report-migration/worklog.md`
- `src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/MoeTuitionFeeStandardCommand.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/JsonMoeTuitionFeeStandardPersistence.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/MoeTuitionFeeStandardDataModel.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/MoeTuitionFeeStandardDataTable.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/SqlMoeTuitionFeeStandardPersistence.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/Program.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/School/MoeTuitionFeeStandardImporter.cs`
- `src/cli/src/IPWeb.AccountingImport.Cli/School/MoeTuitionFeeStandardStages.cs`
- `src/cli/src/IPWeb.AccountingImport.Contracts/School/MoeTuitionFeeStandardContracts.cs`
- `src/cli/tests/IPWeb.AccountingImport.UnitTests/MoeTuitionFeeStandardTests.cs`
- `src/cli/tests/python/test_normalize_moe_tuition_fee_standard.py`
- `src/cli/tests/python/test_school_moe_tuition_fee_standard_acceptance.py`
- `src/cli/tests/python/test_tools_layout.py`
- `src/cli/tools/README.md`
- `src/cli/tools/acceptance/school_moe_tuition_fee_standard_acceptance.py`
- `src/cli/tools/excel/normalize_moe_tuition_fee_standard.py`
- `plan/reviews/migration-batch-closeout/school12-second-agent-review-prompt.md`
