# STAT_STUDENT_STATISTICS Migration Slice

Document metadata:
- Version: 0.1.0
- Status: implemented-json-ready
- Last updated: 2026-05-22

## Scope

| Field | Value |
| --- | --- |
| Source catalog | `SRC-STAT-P3` |
| Workbook | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/統計處/TO平台PART3_114學年公開指標資料_(學生類及其他).xlsx` |
| Worksheet | `學1-1` |
| Legacy entry | `ImportExcel/OpenData/Student/FrmStatStudentStatistics.cs` |
| Target table | `STAT_STUDENT_STATISTICS` |
| Contract | `../../../contracts/student-stat-student-statistics.contract.yaml` |

## Slice artifacts

| Artifact | Purpose |
| --- | --- |
| `reverse-analysis.md` | Legacy behavior, source shape, root-cause matrix, and normalization decisions. |
| `test-design.md` | GWT/AAA test packet used before implementation. |
| `acceptance-evidence.md` | Current validation evidence and remaining MSSQL gate. |

## Current implementation

CLI command:

```bash
dotnet run --project src/cli/src/IPWeb.AccountingImport.Cli/IPWeb.AccountingImport.Cli.csproj -- \
  student-stat-student-statistics import \
  --file "<source.xlsx>" \
  --sheet 學1-1 \
  --target json \
  --output src/cli/.local/stat-student-statistics/outcome.json
```

The importer accepts the raw STAT P3 header block directly, preserves source data cells, validates `計=男+女`, expands male/female into separate target rows, and writes `DATA_SOURCE=STAT`, `STATUS=Normal`, `GRADE=0`, `HAVE_DATA=Y`, `ACTIVE=N`.
