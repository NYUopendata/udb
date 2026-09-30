# SirdContinuingEducationAndExchangeStudentsStatistics Migration Slice

Document metadata:
- Version: 1.0.0
- Status: acceptance-complete
- Last updated: 2026-05-28

## Scope

| Field | Value |
| --- | --- |
| Source catalog | `SRC-HEDB-STUDENT-1141201`, `SRC-TVEDB-STUDENT-1141201` |
| Workbook | 校庫 `114【校庫】學生類.xlsx`；技專 `學生類.xlsx` |
| Worksheet | HEDB `學8(上下)`；TVEDB `學5` |
| Legacy entry | `ImportExcel/OpenData/Student/FrmSirdContinuingEducationAndExchangeStudentStatistics.cs` |
| Target table | `SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS` |
| Contract | `../../../contracts/student-sird-continuing-education-and-exchange-students-statistics.contract.yaml` |

## Slice artifacts

| Artifact | Purpose |
| --- | --- |
| `reverse-analysis.md` | Legacy form behavior、dual-source workbook shape、lookup dependency 與 synthetic blank column constraint。 |
| `test-design.md` | Python normalization、CLI pipeline、normalized-workbook regression 與 acceptance 驗證設計。 |
| `acceptance-evidence.md` | 真實 raw/normalized/JSON/MSSQL acceptance 證據、`SEQ_RPT` / `RPT_SEQ` facts、以及 TVEDB synthetic blank 修正證據。 |

## Current implementation

Normalization command:

```bash
python3 src/cli/tools/normalize_student_excel.py \
  --source "<HEDB-or-TVEDB-raw.xlsx>" \
  --config src/cli/config/student-normalization.headers.json \
  --out /tmp/ipweb-student-contedu-normalized
```

CLI command:

```bash
dotnet src/cli/src/IPWeb.AccountingImport.Cli/bin/Debug/net10.0/IPWeb.AccountingImport.Cli.dll \
  student-sird-continuing-education-and-exchange-students-statistics import \
  --file "<normalized.xlsx>" \
  --sheet "<worksheet>" \
  --target json \
  --output /tmp/ipweb-student-contedu-artifacts/outcome.json \
  --university-lookup dapper
```

SOP 主路徑是雙方校庫 raw workbook -> Python normalization -> CLI import。HEDB normalized workbook 維持 `學制代碼 -> 學制名稱` 的 code-first canonical 順序；TVEDB 因 raw source 沒有 `學制代碼` / `單位類別`，normalized workbook 會把這兩個 blank provenance-only 欄位 append 在尾端，避免重新用 CLI/OpenXML reader 讀回時把 `女` 欄 left-shift。

本 slice 已完成 dual-source normalization、JSON replay、shared bootstrap acceptance DB、sequential MSSQL acceptance、`SEQ_RPT` exact allocation、single-table `RPT_SEQ` continuity，以及 HEDB code-first / TVEDB name-only lookup parity。下一張建議接 `SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS`，因為 `學9、10` / `學6(上下)` 的雙來源候選已明確，且可延續同一條雙方校庫 SIRD closeout SOP。
