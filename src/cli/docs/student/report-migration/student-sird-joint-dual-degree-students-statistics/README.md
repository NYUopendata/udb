# SirdJointDualDegreeStudentsStatistics Migration Slice

Document metadata:
- Version: 1.0.0
- Status: acceptance-complete
- Last updated: 2026-05-28

## Scope

| Field | Value |
| --- | --- |
| Source catalog | `SRC-HEDB-STUDENT-1141201`, `SRC-TVEDB-STUDENT-1141201` |
| Workbook | 校庫 `114【校庫】學生類.xlsx`；技專 `學生類.xlsx` |
| Worksheet | HEDB `學6(上下)`；TVEDB `學9、10` |
| Legacy entry | `ImportExcel/OpenData/Student/FrmSirdJointDualDegreeStudentsStatistics.cs` |
| Target table | `SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS` |
| Contract | `../../../contracts/student-sird-joint-dual-degree-students-statistics.contract.yaml` |

## Slice artifacts

| Artifact | Purpose |
| --- | --- |
| `reverse-analysis.md` | Legacy form behavior、base-table 同時供 `學9`/`學10` view 使用的語義、以及 blank fallback 對齊規則。 |
| `test-design.md` | Python normalization、CLI pipeline、legacy blank fallback regression 與 dual-source acceptance 驗證設計。 |
| `acceptance-evidence.md` | 真實 raw/normalized/JSON/MSSQL acceptance 證據、`SEQ_RPT` / `RPT_SEQ` facts，以及 `DepartmentId='N/A'` / `CooperationName='無'` parity 證據。 |

## Current implementation

Normalization command:

```bash
python3 src/cli/tools/normalize_student_excel.py \
  --source "<HEDB-or-TVEDB-raw.xlsx>" \
  --config src/cli/config/student-normalization.headers.json \
  --out /tmp/ipweb-student-joint-dual-normalized
```

CLI command:

```bash
dotnet src/cli/src/IPWeb.AccountingImport.Cli/bin/Debug/net10.0/IPWeb.AccountingImport.Cli.dll \
  student-sird-joint-dual-degree-students-statistics import \
  --file "<normalized.xlsx>" \
  --sheet "<worksheet>" \
  --target json \
  --output /tmp/ipweb-student-joint-dual-artifacts/outcome.json \
  --university-lookup dapper
```

SOP 主路徑是雙方校庫 raw workbook -> Python normalization -> CLI import。HEDB `學6(上下)` 的 `sourceHeaders` 必須對齊 merged-cell materialization 後的 `1 / 22 / 23 / 23 / 23` header block；TVEDB `學9、10` 則必須保留 raw row 的 `國別名稱 -> 國別代碼` 順序，且 blank `學制代碼` / `單位類別` 只能留在 normalized workbook 尾端。

本 slice 已完成 dual-source normalization、JSON replay、shared bootstrap acceptance DB、sequential MSSQL acceptance、`SEQ_RPT` exact allocation、single-table `RPT_SEQ` continuity，以及兩個關鍵 legacy fallback：HEDB blank `DepartmentId` 會落成 `N/A`，blank `CooperationName` 會落成 `無`。下一張建議接 `SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION`，因為 `學11` / `研8` 的雙來源候選已明確，且可直接延續同一條雙方校庫 SIRD closeout SOP。
