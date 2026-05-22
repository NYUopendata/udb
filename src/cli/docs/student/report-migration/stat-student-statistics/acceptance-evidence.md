# STAT_STUDENT_STATISTICS Acceptance Evidence

Document metadata:
- Version: 0.1.0
- Status: partial
- Last updated: 2026-05-22

## Source evidence

| Check | Result |
| --- | --- |
| Workbook exists | Passed |
| SHA-256 | `bea45b2ce8aef7b1c836d563f604c7cde383ae881da007dcd2924cc8cb45d9b1` |
| Worksheet | `學1-1` |
| Data rows | `9642` |
| Numeric sums | `計=1057361`, `男=523821`, `女=533540` |

## Automated validation

| Gate | Command | Result |
| --- | --- | --- |
| Focused unit tests | `dotnet test src/cli/tests/IPWeb.AccountingImport.UnitTests/IPWeb.AccountingImport.UnitTests.csproj --no-restore --filter StatStudentStatistics -v minimal` | Passed |
| Focused integration tests | `dotnet test src/cli/tests/IPWeb.AccountingImport.IntegrationTests/IPWeb.AccountingImport.IntegrationTests.csproj --no-restore --filter StatStudentStatistics -v minimal` | Passed |
| CLI solution regression | `dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore -v minimal` | Passed |
| Analyzer tests | `dotnet test src/cli/tests/IPWeb.AccountingImport.AnalyzerTests/IPWeb.AccountingImport.AnalyzerTests.csproj --no-restore -v minimal` | Passed |
| Contract YAML parse | `python` / `yaml.safe_load` over `src/cli/docs/contracts/*.yaml` | Passed |
| Markdown relative links | local checker over student packet and contract narrative docs | Passed |
| Diff whitespace | `git diff --check` | Passed |

## Remaining gates

| Gate | Status | Reason |
| --- | --- | --- |
| Full real-source JSON replay | Pending | Requires a configured `ConnectionStrings:Opendata` lookup database or seeded local container so current-school filtering can match legacy behavior. |
| Container MSSQL acceptance | Pending | Requires bootstrap-rendered acceptance DB, deterministic school seed, `SYS_B_PERIOD` 114/1 seed, and `SYS_SEQ.SEQ_RPT` reset. |
| Production write sign-off | Blocked | `STAT_STUDENT_STATISTICS.RPT_SEQ` production identity behavior was not directly sampled in this worktree because production connection strings are not present. |

Evidence tier is pending until JSON replay or MSSQL acceptance compares workbook-derived rows and numeric sums to the produced artifact/database rows.
