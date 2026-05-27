# SirdCollegeGrandPeopleStatisticsAndDegreeInfo Migration Slice

Document metadata:
- Version: 1.1.0
- Status: acceptance-complete
- Last updated: 2026-05-27

## Scope

| Field | Value |
| --- | --- |
| Source catalog | `SRC-HEDB-STUDENT-1141201`, `SRC-TVEDB-STUDENT-1141201` |
| Workbook | 校庫 `114【校庫】學生類.xlsx`；技專 `學生類.xlsx` |
| Worksheet | HEDB `學20-2(含停辦)`；TVEDB `學2-3(大漢也要匯)` |
| Legacy entry | `ImportExcel/OpenData/Student/FrmSirdCollegeGrandPeopleStatisticsAndDegreeInfo.cs` |
| Target table | `SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO` |
| Contract | `../../../contracts/student-sird-college-grand-people-statistics-and-degree-info.contract.yaml` |

## Slice artifacts

| Artifact | Purpose |
| --- | --- |
| `reverse-analysis.md` | Legacy form behavior, source shape, lookup dependencies, and intentional non-preserved side-channels. |
| `test-design.md` | GWT/AAA test packet for normalization, CLI pipeline, and acceptance verification. |
| `acceptance-evidence.md` | Real normalization / JSON / MSSQL acceptance evidence and dual-source parity notes. |

## Current implementation

Normalization command:

```bash
python3 src/cli/tools/normalize_student_excel.py \
  --source "<HEDB-or-TVEDB-raw.xlsx>" \
  --config src/cli/config/student-normalization.headers.json \
  --out /tmp/ipweb-student-college-grand-normalized
```

CLI command:

```bash
dotnet src/cli/src/IPWeb.AccountingImport.Cli/bin/Debug/net10.0/IPWeb.AccountingImport.Cli.dll \
  student-sird-college-grand-people-statistics-and-degree-info import \
  --file "<normalized.xlsx>" \
  --sheet "<worksheet>" \
  --target json \
  --output /tmp/ipweb-student-college-grand-artifacts/outcome.json \
  --university-lookup dapper
```

SOP 主路徑是雙方校庫 raw workbook -> Python normalization -> CLI import。HEDB raw workbook 會保留 `備註` / `單位類別` 到 normalized workbook，但 persistence 階段只使用 target table 需要的欄位。

本 slice 已完成 dual-source normalization、JSON replay、shared bootstrap renderer acceptance DB、sequential MSSQL acceptance、`RPT_SEQ` continuity、male/female parity 與 legacy equivalence review。下一張建議接 `SirdGraudatedMasterAndDoctorateThesis`，因為 `學2-4` / `學20-3` 的雙來源候選已明確，且使用者已明示兩者必須視為同一張非統計處 student slice。
