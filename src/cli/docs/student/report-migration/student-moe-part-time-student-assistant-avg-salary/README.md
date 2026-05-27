# MoePartTimeStudentAssistantAvgSalary Migration Slice

Document metadata:
- Version: 1.0.0
- Status: acceptance-complete
- Last updated: 2026-05-27

## Scope

| Field | Value |
| --- | --- |
| Source catalog | `SRC-HEDB-MOE-ASSISTANT-18-19`, `SRC-TVEDB-MOE-ASSISTANT-17-19` |
| Workbook | 高教司 `(1階)【學18、學19】兼任助理-3.xlsx`；技職司 `(1階)學17、學18、學19.兼任助理(技職沛妤)-回填.xlsx` |
| Worksheet | `學19` |
| Legacy entry | `ImportExcel/OpenData/Student/FrmMoePartTimeStudentAssistantAvgSalary.cs` |
| Target table | `MOE_PART_TIME_STUDENT_ASSISTANT_AVG_SALARY` |
| Contract | `../../../contracts/student-moe-part-time-student-assistant-avg-salary.contract.yaml` |

## Slice artifacts

| Artifact | Purpose |
| --- | --- |
| `reverse-analysis.md` | Legacy behavior, grouped-header shape, month canonicalization, and sequence-allocation decisions. |
| `test-design.md` | GWT/AAA test packet for normalization, CLI import, and MSSQL acceptance. |
| `acceptance-evidence.md` | Dual-source normalization evidence, JSON/MSSQL acceptance results, and legacy equivalence notes. |

## Current implementation

Normalization command:

```bash
python3 src/cli/tools/normalize_student_excel.py \
  --source "<HEDB-or-TVEDB-raw.xlsx>" \
  --config src/cli/config/student-normalization.headers.json \
  --out /tmp/ipweb-student-moe-assistant-avg-salary-normalized
```

CLI command:

```bash
dotnet bin/Debug/net10.0/IPWeb.AccountingImport.Cli.dll student-moe-part-time-student-assistant-avg-salary import \
  --file "<normalized.xlsx>" \
  --sheet 學19 \
  --target json \
  --output /tmp/ipweb-student-moe-assistant-avg-salary-json/outcome.json \
  --university-lookup dapper
```

SOP 主路徑是高教司 / 技職司 raw workbook -> Python normalization -> CLI import。reader 仍保留 raw grouped-header compatibility path，但不作為本 slice 的簽核主路徑。

本 slice 已完成 dual-source normalization、JSON replay、shared bootstrap renderer 建庫、fresh container MSSQL acceptance、assistant/salary/month parity，以及 legacy equivalence review。assistant family 已全部收斂完成；下一張建議回到 `SirdParticipationStatisticscs`，但要注意它的 HEDB `學19` 來自 `114【校庫】學生類.xlsx`，不是本 slice 的 assistant workbook。
