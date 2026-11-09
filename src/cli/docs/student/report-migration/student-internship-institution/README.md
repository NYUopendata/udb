# StudentInternshipInstitution Migration Slice

2026-11-04當期高教學10-2修正：見[current-details-20261104.md](current-details-20261104.md)。以下2026-05紀錄對應舊版聚合來源。

Document metadata:
- Version: 0.1.0
- Status: acceptance-complete
- Last updated: 2026-05-26

## Scope

| Field | Value |
| --- | --- |
| Source catalog | `SRC-HEDB-INTERNSHIP-20-21`, `SRC-TVEDB-INTERNSHIP-20-21` |
| Workbook | 高教司 `(1階)學20、學21.學生實習(高教)(1141215).xlsx`；技職司 `(1階)學20、學21.學生實習(技職冠華)-回填.xlsx` |
| Worksheet | `學21` |
| Legacy entry | `ImportExcel/OpenData/Student/FrmStudentInternshipInstitution.cs` |
| Target table | `SIRD_STUDENT_INTERNSHIP_INSTITUTION`, `SIRD_STUDENT_INTERNSHIP_EQUITY` |
| Contract | `../../../contracts/student-internship-institution.contract.yaml` |

## Slice artifacts

| Artifact | Purpose |
| --- | --- |
| `reverse-analysis.md` | Legacy behavior, grouped-header source shape, lookup boundary, and persistence hardening notes. |
| `test-design.md` | GWT/AAA test packet for the CLI slice and bootstrap acceptance boundary. |
| `acceptance-evidence.md` | Dual-source normalization evidence, JSON/MSSQL acceptance results, and legacy equivalence notes. |

## Current implementation

Normalization command:

```bash
python3 src/cli/tools/excel/normalize_excel.py \
  --source "<HEDB-or-TVEDB-raw.xlsx>" \
  --config src/cli/config/student-normalization.headers.json \
  --out /tmp/ipweb-student-internship-institution-normalized
```

CLI command:

```bash
dotnet bin/Debug/net10.0/IPWeb.AccountingImport.Cli.dll student-internship-institution import \
  --file "<normalized.xlsx>" \
  --sheet 學21 \
  --target json \
  --output /tmp/ipweb-student-internship-json/outcome.json \
  --university-lookup dapper
```

SOP 主路徑是高教司 / 技職司 raw multi-sheet workbook -> Python normalization -> CLI import。reader 仍保留 raw grouped-header compatibility path，但不再作為本 slice 的簽核主路徑。

本 slice 已完成 dual-source JSON replay、shared bootstrap renderer 建庫、fresh container MSSQL acceptance、source/DB numeric-sum parity，以及 legacy equivalence review。因 repo 未追蹤 production `SYS_SYSTEM_DET` reference data，acceptance DB 使用 deterministic local `SCHOOL_SYSTEM` codes keyed by `SYSTEM_NAME`；contract 已明定 business key 不依賴這些 local codes。
