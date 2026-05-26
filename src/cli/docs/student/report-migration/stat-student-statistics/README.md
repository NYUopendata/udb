# STAT_STUDENT_STATISTICS Migration Slice

Document metadata:
- Version: 0.3.0
- Status: acceptance-complete
- Last updated: 2026-05-26
- Changelog:
  - 0.3.0 / 2026-05-26: Remediated `學1-1` to use Python normalized workbook artifacts as the SOP primary path.
  - 0.2.0 / 2026-05-25: Marked the slice acceptance complete.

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
| `acceptance-evidence.md` | Final validation evidence, production-equivalent acceptance DB sign-off, and legacy equivalence result. |

## Current implementation

Normalization command:

```bash
python3 src/cli/tools/normalize_student_excel.py \
  --source "/home/cys/mnt/openinfo/.../TO平台PART3_114學年公開指標資料_(學生類及其他).xlsx" \
  --config src/cli/config/student-normalization.headers.json \
  --out /tmp/ipweb-stat-student-normalized
```

CLI command:

```bash
dotnet run --project src/cli/src/IPWeb.AccountingImport.Cli/IPWeb.AccountingImport.Cli.csproj -- \
  student-stat-student-statistics import \
  --file "<normalized.xlsx>" \
  --sheet 學1-1 \
  --target json \
  --output src/cli/.local/stat-student-statistics/outcome.json
```

SOP 主路徑是以 156 統計處 raw multi-sheet workbook 作為 source of truth，先由 Python preprocessor 將 `學1-1` 的 title / unit / header block 扁平成單列 flat headers workbook，再交給 CLI importer。CLI 仍保留 raw header-block reader 作為相容路徑，但不再作為本 slice 的簽核主路徑。

The importer validates `計=男+女`, expands male/female into separate target rows, and writes `DATA_SOURCE=STAT`, `STATUS=Normal`, `GRADE=0`, `HAVE_DATA=Y`, `ACTIVE=N`. This slice has completed normalized-workbook JSON replay, normalized-workbook container MSSQL acceptance, artifact/DB parity baseline, and legacy equivalence review with Tier B evidence.
