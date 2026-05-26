# MoePartTimeStudentAssistant Migration Slice

Document metadata:
- Version: 0.1.0
- Status: acceptance-complete
- Last updated: 2026-05-26

## Scope

| Field | Value |
| --- | --- |
| Source catalog | `SRC-HEDB-MOE-ASSISTANT-17`, `SRC-TVEDB-MOE-ASSISTANT-17` |
| Workbook | 高教司 `(1階)【學17】兼任助理-4.xlsx`；技職司 `(1階)學17、學18、學19.兼任助理(技職沛妤)-回填.xlsx` |
| Worksheet | `學17` |
| Legacy entry | `ImportExcel/OpenData/Student/FrmMoePartTimeStudentAssistant.cs` |
| Target table | `MOE_PART_TIME_STUDENT_ASSISTANT` |
| Contract | `../../../contracts/student-moe-part-time-student-assistant.contract.yaml` |

## Slice artifacts

| Artifact | Purpose |
| --- | --- |
| `reverse-analysis.md` | Legacy behavior, source shape, lookup boundary, and assistant-type expansion notes. |
| `test-design.md` | GWT/AAA test packet for normalization, CLI import, and MSSQL acceptance. |
| `acceptance-evidence.md` | Dual-source normalization evidence, JSON/MSSQL acceptance results, and legacy equivalence notes. |

## Current implementation

Normalization command:

```bash
python3 src/cli/tools/normalize_student_excel.py \
  --source "<HEDB-or-TVEDB-raw.xlsx>" \
  --config src/cli/config/student-normalization.headers.json \
  --out /tmp/ipweb-student-moe-assistant-normalized
```

CLI command:

```bash
dotnet bin/Debug/net10.0/IPWeb.AccountingImport.Cli.dll student-moe-part-time-student-assistant import \
  --file "<normalized.xlsx>" \
  --sheet 學17 \
  --target json \
  --output /tmp/ipweb-student-moe-assistant-json/outcome.json \
  --university-lookup dapper
```

SOP 主路徑是高教司 / 技職司 raw workbook -> Python normalization -> CLI import。reader 仍保留 raw title/header compatibility path，但不再作為本 slice 的簽核主路徑。

本 slice 已完成 dual-source normalization、JSON replay、shared bootstrap renderer 建庫、fresh container MSSQL acceptance、assistant-type / numeric-sum parity，以及 legacy equivalence review。下一張建議直接接 `學18 / MoePartTimeStudentAssistantImplementation`。
