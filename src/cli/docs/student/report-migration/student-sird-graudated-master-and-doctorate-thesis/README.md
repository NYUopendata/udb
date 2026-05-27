# SirdGraudatedMasterAndDoctorateThesis Migration Slice

Document metadata:
- Version: 1.0.0
- Status: acceptance-complete
- Last updated: 2026-05-27

## Scope

| Field | Value |
| --- | --- |
| Source catalog | `SRC-HEDB-STUDENT-1141201`, `SRC-TVEDB-STUDENT-1141201` |
| Workbook | 校庫 `114【校庫】學生類.xlsx`；技專 `學生類.xlsx` |
| Worksheet | HEDB `學20-3`；TVEDB `學2-4` |
| Legacy entry | `ImportExcel/OpenData/Student/FrmSirdGraudatedMasterAndDoctorateThesis.cs` |
| Target tables | `GRAUDATEDMASTERANDDOCTORATETHESISMASTER`, `GRAUDATEDMASTERANDDOCTORATETHESISDETAIL` |
| Contract | `../../../contracts/student-sird-graudated-master-and-doctorate-thesis.contract.yaml` |

## Slice artifacts

| Artifact | Purpose |
| --- | --- |
| `reverse-analysis.md` | Legacy form behavior, source shape, dual-table expansion, and intentionally non-preserved console warnings. |
| `test-design.md` | GWT/AAA test packet for normalization, CLI pipeline, and dual-table acceptance verification. |
| `acceptance-evidence.md` | Real normalization / JSON / MSSQL acceptance evidence, `SEQ_RPT` facts, and ordered spot checks. |

## Current implementation

Normalization command:

```bash
python3 src/cli/tools/normalize_student_excel.py \
  --source "<HEDB-or-TVEDB-raw.xlsx>" \
  --config src/cli/config/student-normalization.headers.json \
  --out /tmp/ipweb-student-thesis-normalized
```

CLI command:

```bash
dotnet src/cli/src/IPWeb.AccountingImport.Cli/bin/Debug/net10.0/IPWeb.AccountingImport.Cli.dll \
  student-sird-graudated-master-and-doctorate-thesis import \
  --file "<normalized.xlsx>" \
  --sheet "<worksheet>" \
  --target json \
  --output /tmp/ipweb-student-thesis-artifacts/outcome.json \
  --university-lookup dapper
```

SOP 主路徑是雙方校庫 raw workbook -> Python normalization -> CLI import。TVEDB `學2-4` 原始 workbook 沒有 `學籍分組` 欄，所以 normalizer 會在輸出 workbook 尾端補一個 blank canonical 欄位，後續 importer 再把它 fallback 成 `"-"`。

本 slice 已完成 dual-source normalization、JSON replay、shared bootstrap renderer acceptance DB、sequential MSSQL acceptance、`SEQ_RPT` exact allocation、master/detail `RptSeq` continuity，以及 HEDB blank-rate / TVEDB percent-literal spot checks。下一張建議接 `SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS`，因為 `學5` / `學8(上下)` 的雙來源候選已明確，且可直接延續同一條雙方校庫 acceptance SOP。
