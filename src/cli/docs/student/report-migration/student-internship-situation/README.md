# StudentInternshipSituation Migration Slice

Document metadata:
- Version: 0.2.0
- Status: production-equivalent acceptance DB sign-off completed
- Last updated: 2026-05-26

## Scope

| Field | Value |
| --- | --- |
| Source catalog | `SRC-HEDB-INTERNSHIP-20-21`, `SRC-TVEDB-INTERNSHIP-20-21` |
| Workbook | 高教司 `(1階)學20、學21.學生實習(高教)(1141215).xlsx`；技職司 `(1階)學20、學21.學生實習(技職冠華)-回填.xlsx` |
| Worksheet | `學20` |
| Legacy entry | `ImportExcel/OpenData/Student/FrmStudentInternshipSituation.cs` |
| Target table | `SIRD_STUDENT_INTERNSHIP_SITUATION`, `SIRD_STUDENT_INTERNSHIP_PERIOD_STATS`, `SIRD_STUDENT_INTERNSHIP_PERIOD_HOURS` |
| Contract | `../../../contracts/student-internship-situation.contract.yaml` |

## Slice artifacts

| Artifact | Purpose |
| --- | --- |
| `reverse-analysis.md` | Legacy behavior, raw 4-row header shape, alias decisions, and parent/detail expansion notes. |
| `test-design.md` | GWT/AAA test packet for the CLI slice and acceptance bootstrap boundary. |
| `acceptance-evidence.md` | Real-source normalization, JSON/MSSQL acceptance, and legacy equivalence notes. |

## Current implementation

Normalization command:

```bash
python3 src/cli/tools/normalize_student_excel.py \
  --source "<HEDB-or-TVEDB-raw.xlsx>" \
  --config src/cli/config/student-normalization.headers.json \
  --out /tmp/ipweb-student-internship-situation-normalized
```

CLI command:

```bash
dotnet bin/Debug/net10.0/IPWeb.AccountingImport.Cli.dll student-internship-situation import \
  --file "<normalized.xlsx>" \
  --sheet 學20 \
  --target json \
  --output /tmp/ipweb-student-internship-situation-json/outcome.json \
  --university-lookup dapper
```

SOP 主路徑是高教司 / 技職司 raw multi-sheet workbook -> Python normalization -> CLI import。reader 仍保留 raw grouped-header compatibility path，但不再作為本 slice 的簽核主路徑。

## Acceptance summary

- HEDB JSON / MSSQL：`1512 -> 24192`
- TVEDB JSON / MSSQL：`1449 -> 23184`
- Combined MSSQL：`2961` situation rows、`29610` stats rows、`14805` hours rows
- Numeric parity：`stats_sum=169770`、`hours_sum=78117039.29`
