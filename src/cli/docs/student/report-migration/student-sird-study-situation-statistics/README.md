# SirdStudySituationStatistics Migration Slice

Document metadata:
- Version: 1.0.0
- Status: acceptance-complete
- Last updated: 2026-05-29

## Scope

| Field | Value |
| --- | --- |
| Source catalog | `SRC-HEDB-STUDENT-1141201`, `SRC-TVEDB-STUDENT-1141201` |
| Workbook | 校庫 `114【校庫】學生類.xlsx`；技專 `學生類.xlsx` |
| Worksheet | HEDB `學9(上下)`；TVEDB `學6、7、8` |
| Legacy entry | `ImportExcel/OpenData/Student/FrmSirdStudySituationStatistics.cs` |
| Target table | `SIRD_STUDY_SITUATION_STATISTICS` |
| Contract | `../../../contracts/student-sird-study-situation-statistics.contract.yaml` |

## Slice artifacts

| Artifact | Purpose |
| --- | --- |
| `reverse-analysis.md` | Legacy form behavior、三個 public reports flattening、4-row `STUDEY_KIND` expansion 與 workbook quirks。 |
| `test-design.md` | Python normalization、CLI pipeline、TVEDB tail synthetic columns regression 與 dual-source acceptance 驗證設計。 |
| `acceptance-evidence.md` | 真實 raw/normalized/JSON/MSSQL acceptance 證據、`SEQ_RPT` / `RPT_SEQ` facts、grouped parity 與 slice-specific seed hits。 |

## Current implementation

Normalization command:

```bash
python3 src/cli/tools/normalize_student_excel.py \
  --source "<HEDB-or-TVEDB-raw.xlsx>" \
  --config src/cli/config/student-normalization.headers.json \
  --out /tmp/ipweb-student-study-situation-normalized
```

CLI command:

```bash
dotnet src/cli/src/IPWeb.AccountingImport.Cli/bin/Debug/net10.0/IPWeb.AccountingImport.Cli.dll \
  student-sird-study-situation-statistics import \
  --file "<normalized.xlsx>" \
  --sheet "<worksheet>" \
  --target json \
  --output /tmp/ipweb-student-study-situation-artifacts/outcome.json \
  --university-lookup dapper
```

SOP 主路徑是雙方校庫 raw workbook -> Python normalization -> CLI import。這張 slice 已固定兩個真實 workbook family quirks：

1. HEDB `學9(上下)` 的 row 2 真實 merged title 是 `學6、7 、8.校際選課、輔系、雙主修、學分學程人次`，而且在 OpenXML materialization 後會變成 13 個重複 title cells。
2. TVEDB `學6、7、8` 原始來源沒有 `學制代碼` / `單位類別`；normalizer 必須把這兩個 synthetic blank columns 固定 append 到輸出尾端，不能插在 `學制名稱` 與 `性別` 中間，否則 normalized workbook 再讀取時會整體 left-shift。

本 slice 已完成 dual-source normalization、JSON replay、shared bootstrap acceptance DB、sequential MSSQL acceptance、`SEQ_RPT` exact allocation 與 grouped parity 驗證，結果為 HEDB `46152` + TVEDB `17892` = `64044` rows。下一張建議接 `SIRD_DELAY_GRADUATION_STATISTICS`，因為 `學4` / `學26` 的雙來源候選已明確，且可延續同一條雙方校庫 SIRD closeout SOP。
