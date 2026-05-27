# SirdParticipationStatistics Migration Slice

Document metadata:
- Version: 1.1.0
- Status: acceptance-complete
- Last updated: 2026-05-27

## Scope

| Field | Value |
| --- | --- |
| Source catalog | `SRC-HEDB-STUDENT-1141201`, `SRC-TVEDB-STUDENT-1141201` |
| Workbook | 校庫 `114【校庫】學生類.xlsx`；技專 `學生類.xlsx` |
| Worksheet | HEDB `學19`；TVEDB `學15` |
| Legacy entry | `ImportExcel/OpenData/Student/FrmSirdParticipation.cs` |
| Target table | `SIRD_PARTICIPATION_STATISTICS` |
| Contract | `../../../contracts/student-sird-participation-statistics.contract.yaml` |

## Slice artifacts

| Artifact | Purpose |
| --- | --- |
| `reverse-analysis.md` | Legacy form behavior, workbook shape, header mismatches, and lookup dependencies. |
| `test-design.md` | GWT/AAA test packet for normalization, import pipeline, bootstrap, and MSSQL acceptance. |
| `acceptance-evidence.md` | Real normalization / JSON / MSSQL acceptance evidence and grouped-sum parity. |

## Current implementation

Normalization command:

```bash
python3 src/cli/tools/normalize_student_excel.py \
  --source "<HEDB-or-TVEDB-raw.xlsx>" \
  --config src/cli/config/student-normalization.headers.json \
  --out /tmp/ipweb-student-sird-participation-normalized
```

CLI command:

```bash
dotnet bin/Debug/net10.0/IPWeb.AccountingImport.Cli.dll student-sird-participation-statistics import \
  --file "<normalized.xlsx>" \
  --sheet 學19 \
  --target json \
  --output /tmp/ipweb-student-sird-participation/outcome.json \
  --university-lookup dapper
```

SOP 主路徑是雙方校庫 raw workbook -> Python normalization -> CLI import。HEDB raw workbook 雖然 worksheet 名稱是 `學19`，title row `A1` 仍寫 `學15-在學學生參與競賽、論文出版等成效-校學制統計`；本 slice 已在 `acceptance-evidence.md` 固定記錄這個命名碰撞。

本 slice 已完成 dual-source normalization、JSON replay、shared bootstrap renderer 建庫、fresh container MSSQL acceptance、grouped-sum parity，以及 legacy equivalence review。下一張建議接 `SirdCollegeGrandPeopleStatisticsAndDegreeInfo`，因為雙來源候選已明確，且仍是 single-table student workbook slice。
