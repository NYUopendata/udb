# STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS Migration Slice

Document metadata:
- Version: 0.2.0
- Status: `CLI_DONE`
- Last updated: 2026-06-02
- Changelog:
  - 0.2.0 / 2026-06-02: Closed the slice with shared bootstrap acceptance, full write-plan/DB parity, and `UNI-1085` lookup restoration.
  - 0.1.0 / 2026-06-02: Added the initial `學12-1` packet after CLI implementation, normalization alignment, and real-workbook JSON replay.

## Scope

| Field | Value |
| --- | --- |
| Source catalog | `SRC-STAT-P3` |
| Workbook | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/統計處/TO平台PART3_114學年公開指標資料_(學生類及其他).xlsx` |
| Worksheet | `學12-1` |
| Legacy entry | `ImportExcel/OpenData/Student/FrmStatDepartmentRegistrationRateStatistics.cs` |
| Target table | `STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS` |
| Contract | `../../../contracts/student-stat-department-registration-rate-statistics.contract.yaml` |

## Slice artifacts

| Artifact | Purpose |
| --- | --- |
| `reverse-analysis.md` | Legacy behavior, source shape, normalization quirks, and skip rules. |
| `test-design.md` | Focused unit/integration/functional/python coverage and acceptance gates. |
| `acceptance-evidence.md` | Normalized-workbook provenance, shared bootstrap JSON/MSSQL replay, and final production-equivalent acceptance facts. |

## Current implementation

SOP primary path:

```bash
python3 src/cli/tools/excel/normalize_excel.py \
  --source "/home/cys/mnt/openinfo/.../TO平台PART3_114學年公開指標資料_(學生類及其他).xlsx" \
  --config src/cli/config/student-normalization.headers.json \
  --out /tmp/ipweb-stat-department-registration-rate-final/normalized && \
python3 src/cli/tools/acceptance/bootstrap_acceptance_db.py render \
  --slice-contract src/cli/docs/contracts/student-stat-department-registration-rate-statistics.contract.yaml \
  --output-dir /tmp/ipweb-stat-dept-reg-rate-bootstrap \
  --database IPWEB_STAT_DEPT_REG_RATE_IT \
  --university-source-dir /tmp/ipweb-stat-dept-reg-rate-university-source \
  --period 114/1=PERIOD-114-1 \
  --connection-string-output /tmp/ipweb-stat-dept-reg-rate-bootstrap/run/appsettings.local.json
```

CLI MSSQL replay command:

```bash
cd /tmp/ipweb-stat-dept-reg-rate-bootstrap/run
dotnet /home/cys/mnt/e/work/repos/IP_Web.Git-student-report-migration/src/cli/src/IPWeb.AccountingImport.Cli/bin/Debug/net10.0/IPWeb.AccountingImport.Cli.dll \
  student-stat-department-registration-rate-statistics import \
  --file "/tmp/ipweb-stat-department-registration-rate-final/normalized/統計處-學生類-學12-1-新生含境外生註冊率-系所統計-學12-1-student-stat-department-registration-rate-statistics-42e6c0851843.normalized.xlsx" \
  --sheet 學12-1 \
  --target mssql
```

reader 的 raw title/unit/header compatibility path 仍保留，但正式 closeout 已收斂成：

1. raw workbook -> normalized workbook
2. shared bootstrap acceptance DB render
3. normalized workbook JSON replay + MSSQL replay into `IPWEB_STAT_DEPT_REG_RATE_IT`

## Acceptance summary

| Item | Result |
| --- | --- |
| Raw rows | `8023` |
| Published rows | `8005` |
| Unpublished rows | `18` |
| Shared-bootstrap prepared / committed rows | `8005` |
| Issues | `0` |
| Acceptance DB | `IPWEB_STAT_DEPT_REG_RATE_IT` |
| Distinct `UNIVERSITY_KEY` | `146` |
| Distinct `RPT_MST_KEY` | `1` (`PERIOD-114-1`) |
| `UNI-1085` restored rows | `14` |
| `RPT_SEQ` range | `0..8004` |
| `SEQ_RPT.NOW_VALUE` | `8005` |
| Write-plan / DB parity | passed |

Production-equivalent acceptance facts:

- school-list seed selected `147` active universities with `UNI-` prefix
- `DEPARTMENT_REGISTRATION_KEY` values are unique `12`-char uppercase hex strings
- `DATA_SOURCE` 全部為 `STAT`
- `ACTIVE` 全部為 `N`
- shared bootstrap 讓先前 local scratch 漏掉的 `UNIVERSITY_ID = 1085` 十四筆 published rows 全部回到最終結果

此 slice 已升為 student shared docs 的 `CLI_DONE`；下一張新 slice 回到 `SIRD_ACCOMMODATION_STATUS` / `校8`, `校9`。
