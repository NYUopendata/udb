# STAT_SUSPEND_STUDENT_STATISTICS Migration Slice

Document metadata:
- Version: 0.1.0
- Status: `CLI_DONE`
- Last updated: 2026-06-03

## Scope

| Field | Value |
| --- | --- |
| Source catalog | `SRC-STAT-P2` |
| Workbook | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/統計處/TO平台PART2_114學年公開指標資料_(休退學).xlsx` |
| Worksheet | `學13` |
| Legacy entry | `ImportExcel/OpenData/Student/FrmStatSuspendStudentStatistics.cs` |
| Target tables | `STAT_SUSPEND_STUDENT_STATISTICS`, `STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS` |
| Contract | `../../../contracts/student-stat-suspend-student-statistics.contract.yaml` |

## Slice artifacts

| Artifact | Purpose |
| --- | --- |
| `reverse-analysis.md` | Legacy behavior, source shape, dual-table DDL constraints, and `學13`-specific risks. |
| `test-design.md` | Focused unit/integration/functional/python coverage and acceptance gates. |
| `acceptance-evidence.md` | Normalized-workbook provenance, shared bootstrap JSON/MSSQL replay, and final production-equivalent acceptance facts. |

## Current implementation

SOP primary path:

```bash
python3 src/cli/tools/excel/normalize_excel.py \
  --source "/home/cys/mnt/openinfo/.../TO平台PART2_114學年公開指標資料_(休退學).xlsx" \
  --config /tmp/ipweb-stat-suspend-student-config.json \
  --out /tmp/ipweb-stat-suspend-student-real && \
IPWEB_MSSQL_CREDENTIAL='***' python3 src/cli/tools/acceptance/bootstrap_acceptance_db.py render \
  --slice-contract src/cli/docs/contracts/student-stat-suspend-student-statistics.contract.yaml \
  --output-dir /tmp/ipweb-stat-suspend-student-bootstrap \
  --database IPWEB_STAT_SUSPEND_STUDENT_IT \
  --university-source-dir /tmp/ipweb-stat-suspend-student-university-source \
  --period 113/2=PERIOD-113-2 \
  --connection-string-output /tmp/ipweb-stat-suspend-student-bootstrap/run/appsettings.local.json
```

CLI replay commands:

```bash
cd /tmp/ipweb-stat-suspend-student-bootstrap/run
dotnet /home/cys/mnt/e/work/repos/IP_Web.Git-student-report-migration/src/cli/src/IPWeb.AccountingImport.Cli/bin/Debug/net10.0/IPWeb.AccountingImport.Cli.dll \
  student-stat-suspend-student-statistics import \
  --file "/tmp/ipweb-stat-suspend-student-real/統計處-學生類-學13-休學人數-系所統計-學13-student-stat-suspend-student-statistics-4f140f0c3c84.normalized.xlsx" \
  --sheet 學13 \
  --target mssql
```

reader 的 raw grouped-header compatibility path 仍保留，但正式 closeout 已收斂成：

1. raw workbook -> normalized workbook
2. shared bootstrap acceptance DB render
3. normalized workbook JSON replay + MSSQL replay into `IPWEB_STAT_SUSPEND_STUDENT_IT`
4. same slice derives `STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS`; there is no standalone summary importer

## Acceptance summary

| Item | Result |
| --- | --- |
| Raw rows | `18986` |
| Shared-bootstrap prepared rows | `348092` |
| Detail rows | `322762` |
| University summary rows | `25330` |
| Issues | `0` |
| Acceptance DB | `IPWEB_STAT_SUSPEND_STUDENT_IT` |
| Distinct `UNIVERSITY_KEY` | `148` |
| Distinct `RPT_MST_KEY` | `1` (`PERIOD-113-2`) |
| Detail `RPT_SEQ` range | `0..322761` |
| University `RPT_SEQ` range | `0..25329` |
| `SEQ_RPT.NOW_VALUE` | `348092` |
| Detail / university ordered parity | passed |

Production-equivalent acceptance facts:

- school-list seed selected `150` active rows with `UNI-` prefix, including minimal extra-school-list coverage for `1148`, `1195`, `1R04`
- final persisted source coverage is `148` distinct `UNIVERSITY_KEY`
- university summary rows are derived inside the same pipeline from detail rows; `休學(全)` only stays as verification context
- `於學期底處於休學狀態之人數總計` is verification-only and no suspend-total pseudo-row is persisted
- alphanumeric school ids are preserved through `UniversityCode.FromText`, so `1R04` does not collapse to `0104`

此 slice 已升為 student shared docs 的 `CLI_DONE`；下一張新 slice 回到 `SIRD_ACCOMMODATION_STATUS` / `校8`, `校9`。
