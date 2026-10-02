# STAT_DROP_OUT_STUDENT_STATISTICS Migration Slice

Document metadata:
- Version: 0.1.0
- Status: `CLI_DONE`
- Last updated: 2026-06-03

## Scope

| Field | Value |
| --- | --- |
| Source catalog | `SRC-STAT-P2` |
| Workbook | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/統計處/TO平台PART2_114學年公開指標資料_(休退學).xlsx` |
| Worksheet | `學14` |
| Legacy entry | `ImportExcel/OpenData/Student/FrmStatDropOutStudentStatistics.cs` |
| Target tables | `STAT_DROP_OUT_STUDENT_STATISTICS`, `STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS` |
| Contract | `../../../contracts/student-stat-drop-out-student-statistics.contract.yaml` |

## Slice artifacts

| Artifact | Purpose |
| --- | --- |
| `reverse-analysis.md` | Legacy behavior, source shape, dual-table DDL constraints, and `學14`-specific risks. |
| `test-design.md` | Focused unit/integration/functional/python coverage and acceptance gates. |
| `acceptance-evidence.md` | Normalized-workbook provenance, shared bootstrap JSON/MSSQL replay, semantic parity, and final production-equivalent acceptance facts. |

## Current implementation

SOP primary path:

```bash
python3 src/cli/tools/excel/normalize_excel.py \
  --source "/home/cys/mnt/openinfo/.../TO平台PART2_114學年公開指標資料_(休退學).xlsx" \
  --config /tmp/ipweb-stat-drop-out-student-config.json \
  --out /tmp/ipweb-stat-drop-out-student-real && \
IPWEB_MSSQL_CREDENTIAL='***' python3 src/cli/tools/acceptance/bootstrap_acceptance_db.py render \
  --slice-contract src/cli/docs/contracts/student-stat-drop-out-student-statistics.contract.yaml \
  --output-dir /tmp/ipweb-stat-drop-out-student-bootstrap \
  --database IPWEB_STAT_DROP_OUT_STUDENT_IT \
  --university-source-dir /tmp/ipweb-stat-suspend-student-university-source \
  --period 113/1=PERIOD-113-1 \
  --period 113/2=PERIOD-113-2 \
  --connection-string-output /tmp/ipweb-stat-drop-out-student-bootstrap/run/appsettings.local.json
```

CLI replay commands:

```bash
cd /tmp/ipweb-stat-drop-out-student-bootstrap/run
dotnet /home/cys/mnt/e/work/repos/IP_Web.Git-student-report-migration/src/cli/src/IPWeb.AccountingImport.Cli/bin/Debug/net10.0/IPWeb.AccountingImport.Cli.dll \
  student-stat-drop-out-student-statistics import \
  --file "/tmp/ipweb-stat-drop-out-student-real/artifacts/統計處-學生類-學14-退學人數-系所統計-學14-student-stat-drop-out-student-statistics-0a2b4a6b8894.normalized.xlsx" \
  --sheet 學14 \
  --target mssql
```

reader 的 raw grouped-header compatibility path 仍保留，但正式 closeout 已收斂成：

1. raw workbook -> normalized workbook
2. shared bootstrap acceptance DB render
3. normalized workbook JSON replay + MSSQL replay into `IPWEB_STAT_DROP_OUT_STUDENT_IT`
4. same slice derives `STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS`; there is no standalone summary importer

## Acceptance summary

| Item | Result |
| --- | --- |
| Raw rows | `38989` |
| Shared-bootstrap prepared rows | `545896` |
| Detail rows | `506857` |
| University summary rows | `39039` |
| Issues | `0` |
| Acceptance DB | `IPWEB_STAT_DROP_OUT_STUDENT_IT` |
| Distinct `UNIVERSITY_KEY` | `148` |
| Distinct `DEPARTMENT_ID` | `2913` |
| Distinct `RPT_MST_KEY` | `2` (`PERIOD-113-1`, `PERIOD-113-2`) |
| Detail `RPT_SEQ` range | `0..506856` |
| University `RPT_SEQ` range | `0..39038` |
| `SEQ_RPT.NOW_VALUE` | `545896` |
| Detail / university ordered parity | passed |

Production-equivalent acceptance facts:

- school-list seed selected `150` active rows with `UNI-` prefix, including minimal extra-school-list coverage for `1148`, `1195`, `1R04`
- final persisted source coverage is `148` distinct `UNIVERSITY_KEY`
- university summary rows are derived inside the same pipeline from detail rows; `退學(全)` only stays as verification context
- `學期間退學人數總計`、`學生自請退學小計`、`學校勒令退學小計` are verification-only and no pseudo-row is persisted
- raw semantic totals converge in DB: `StudentInitiatedSuspend=29608`, `UniversityOrderedSuspend=53791`, `dropout_total=83399`
- factor coverage is complete for `L001..L012`

此 slice 已升為 student shared docs 的 `CLI_DONE`；下一張新 slice 回到 `SIRD_ACCOMMODATION_STATUS` / `校8`, `校9`。
