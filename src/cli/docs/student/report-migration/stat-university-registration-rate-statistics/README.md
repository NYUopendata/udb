# STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS Migration Slice

Document metadata:
- Version: 0.1.0
- Status: `CLI_DONE`
- Last updated: 2026-06-02

## Scope

| Field | Value |
| --- | --- |
| Source catalog | `SRC-STAT-P3` |
| Workbook | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/統計處/TO平台PART3_114學年公開指標資料_(學生類及其他).xlsx` |
| Worksheet | `學12-3` |
| Legacy entry | `ImportExcel/OpenData/Student/FrmStatUniversityRegistrationRateStatistics.cs` |
| Target table | `STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS` |
| Contract | `../../../contracts/student-stat-university-registration-rate-statistics.contract.yaml` |

## Slice artifacts

| Artifact | Purpose |
| --- | --- |
| `reverse-analysis.md` | Legacy behavior, source shape, DDL constraints, and 12-3-specific risks. |
| `test-design.md` | Focused unit/integration/functional/python coverage and acceptance gates. |
| `acceptance-evidence.md` | Normalized-workbook provenance, shared bootstrap JSON/MSSQL replay, and final production-equivalent acceptance facts. |

## Current implementation

SOP primary path:

```bash
python3 src/cli/tools/excel/normalize_excel.py \
  --source "/home/cys/mnt/openinfo/.../TO平台PART3_114學年公開指標資料_(學生類及其他).xlsx" \
  --config /tmp/ipweb-stat-university-reg-rate-config.json \
  --out /tmp/ipweb-stat-university-reg-rate-real && \
IPWEB_MSSQL_CREDENTIAL='***' python3 src/cli/tools/acceptance/bootstrap_acceptance_db.py render \
  --slice-contract /tmp/ipweb-stat-university-reg-rate-bootstrap/student-stat-university-registration-rate-statistics.contract.yaml \
  --output-dir /tmp/ipweb-stat-university-reg-rate-bootstrap \
  --database IPWEB_STAT_UNIVERSITY_REG_RATE_IT \
  --university-source-dir /tmp/ipweb-stat-dept-reg-rate-university-source \
  --period 114/1=PERIOD-114-1 \
  --connection-string-output /tmp/ipweb-stat-university-reg-rate-bootstrap/run/appsettings.local.json
```

CLI replay commands:

```bash
cd /tmp/ipweb-stat-university-reg-rate-bootstrap/run
dotnet /home/cys/mnt/e/work/repos/IP_Web.Git-student-report-migration/src/cli/src/IPWeb.AccountingImport.Cli/bin/Debug/net10.0/IPWeb.AccountingImport.Cli.dll \
  student-stat-university-registration-rate-statistics import \
  --file "/tmp/ipweb-stat-university-reg-rate-real/統計處-學生類-學12-3-新生含境外生註冊率-校統計-學12-3-student-stat-university-registration-rate-statistics-17dfacc4c97c.normalized.xlsx" \
  --sheet 學12-3 \
  --target mssql
```

reader 的 raw title/unit/header compatibility path 仍保留，但正式 closeout 已收斂成：

1. raw workbook -> normalized workbook
2. shared bootstrap acceptance DB render
3. normalized workbook JSON replay + MSSQL replay into `IPWEB_STAT_UNIVERSITY_REG_RATE_IT`

## Acceptance summary

| Item | Result |
| --- | --- |
| Raw rows | `146` |
| Shared-bootstrap prepared / committed rows | `146` |
| Issues | `0` |
| Acceptance DB | `IPWEB_STAT_UNIVERSITY_REG_RATE_IT` |
| Distinct `UNIVERSITY_KEY` | `146` |
| Distinct `RPT_MST_KEY` | `1` (`PERIOD-114-1`) |
| `UNI-1085` rows | `1` |
| `RPT_SEQ` range | `0..145` |
| `SEQ_RPT.NOW_VALUE` | `146` |
| Write-plan / DB parity | passed |

Production-equivalent acceptance facts:

- school-list seed selected `147` active universities with `UNI-` prefix
- `UNIVERSITY_REGISTRATION_KEY` values are unique `12`-char uppercase hex strings
- `DATA_SOURCE` 全部為 `STAT`
- `ACTIVE` 全部為 `N`
- workbook 沒有 `學期` / `日間/進修` / `學制` / `WEB_SITE` source 欄；final persisted semantics 維持 legacy `semester=1 + no Published filter`

此 slice 已升為 student shared docs 的 `CLI_DONE`；下一張新 slice 回到 `SIRD_ACCOMMODATION_STATUS` / `校8`, `校9`。
