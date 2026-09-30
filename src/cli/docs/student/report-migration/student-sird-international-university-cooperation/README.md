# SirdInternationalUniversityCooperation Migration Slice

Document metadata:
- Version: 1.0.0
- Status: acceptance-complete
- Last updated: 2026-05-28

## Scope

| Field | Value |
| --- | --- |
| Source catalog | `SRC-HEDB-STUDENT-1141201`, `SRC-TVEDB-STUDENT-1141201` |
| Workbook | 校庫 `114【校庫】學生類.xlsx`；技專 `學生類.xlsx` |
| Worksheet | HEDB `研8`；TVEDB `學11` |
| Legacy entry | `ImportExcel/OpenData/Student/FrmSirdInterNationalUniversityCooperation.cs` |
| Target table | `SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION` |
| Contract | `../../../contracts/student-sird-international-university-cooperation.contract.yaml` |

## Slice artifacts

| Artifact | Purpose |
| --- | --- |
| `reverse-analysis.md` | Legacy form behavior、4-row item expansion、以及 legacy under-allocation bug 修正。 |
| `test-design.md` | Python normalization、CLI pipeline、decimal-string parsing 與 JSON/MSSQL acceptance 驗證設計。 |
| `acceptance-evidence.md` | 真實 raw/normalized/JSON/MSSQL acceptance 證據、`SEQ_RPT` / `RPT_SEQ` facts，以及 by-source/item parity。 |

## Current implementation

Normalization command:

```bash
python3 src/cli/tools/normalize_student_excel.py \
  --source "<HEDB-or-TVEDB-raw.xlsx>" \
  --config src/cli/config/student-normalization.headers.json \
  --out /tmp/ipweb-student-intlcoop-normalized
```

CLI command:

```bash
dotnet src/cli/src/IPWeb.AccountingImport.Cli/bin/Debug/net10.0/IPWeb.AccountingImport.Cli.dll \
  student-sird-international-university-cooperation import \
  --file "<normalized.xlsx>" \
  --sheet "<worksheet>" \
  --target json \
  --output /tmp/ipweb-student-intlcoop-artifacts/outcome.json \
  --university-lookup dapper
```

SOP 主路徑是雙方校庫 raw workbook -> Python normalization -> CLI import。HEDB `研8` 的 grouped-header raw 相容路徑已鎖住 row 2 exchange header 僅出現一次的 merged-cell quirk；TVEDB `學11` 則已鎖住 `交流計畫金額` decimal-like string 需先做 invariant decimal parse，再向零截斷成整數。

本 slice 已完成 dual-source normalization、JSON replay、shared bootstrap acceptance DB、sequential MSSQL acceptance、`SEQ_RPT` exact allocation 與單表 `RPT_SEQ` continuity，結果為 HEDB `7432` + TVEDB `1392` = `8824` rows。下一張建議接 `SIRD_STUDY_SITUATION_STATISTICS`，因為 `學6、7、8` / `學9(上下)` 的雙來源候選已明確，且可直接延續同一條雙方校庫 SIRD closeout SOP。
