# SirdDelayGraduationStatistics Migration Slice

Document metadata:
- Version: 1.0.0
- Status: acceptance-pending
- Last updated: 2026-05-30

## Scope

| Field | Value |
| --- | --- |
| Source catalog | `SRC-HEDB-STUDENT-1141201`, `SRC-TVEDB-STUDENT-1141201` |
| Workbook | 校庫 `114【校庫】學生類.xlsx`；技專 `學生類.xlsx` |
| Worksheet | HEDB `學26`；TVEDB `學4` |
| Legacy entry | `ImportExcel/OpenData/Student/FrmDelayGraduationReport.cs` |
| Target table | `SIRD_DELAY_GRADUATION_STATISTICS` |
| Contract | `../../../contracts/student-sird-delay-graduation-statistics.contract.yaml` |

## Slice artifacts

| Artifact | Purpose |
| --- | --- |
| `reverse-analysis.md` | Legacy form behavior、5-row HEDB grouped header flattening、10-row `FACTOR` expansion、STATUS 中文對映。 |
| `test-design.md` | Python normalization、CLI pipeline unit/functional 測試設計、STATUS/DELAY_TIME 邊界、10-factor 展開驗證。 |
| `acceptance-evidence.md` | 驗收依據 (pending)。 |

## Current implementation

Normalization command:

```bash
python3 src/cli/tools/normalize_student_excel.py \
  --source "<HEDB-or-TVEDB-raw.xlsx>" \
  --config src/cli/config/student-normalization.headers.json \
  --out /tmp/ipweb-student-delay-graduation-normalized
```

CLI command:

```bash
dotnet src/cli/src/IPWeb.AccountingImport.Cli/bin/Debug/net10.0/IPWeb.AccountingImport.Cli.dll \
  student-sird-delay-graduation-statistics import \
  --file "<normalized.xlsx>" \
  --sheet "<worksheet>" \
  --target json \
  --output /tmp/ipweb-student-delay-graduation-artifacts/outcome.json \
  --university-lookup dapper
```

SOP 主路徑是雙方校庫 raw workbook -> Python normalization -> CLI import。這張 slice 兩個重要 quirks：

1. HEDB `學26` 採用 5-row 複雜 header 結構，其中 row 4 有水平合併的「申請延長修業年限因素」，row 5 透過 `fill_merged_cells` 填入垂直合併後所有 24 個 column 值。sourceHeaders 設定必須完整指定 5 rows。
2. 每筆 source row 展開為 10 筆 target rows（每個 FACTOR 一筆：1–10），SubTotal 欄位讀取後跳過，不寫入 DB。
3. `STATUS` 欄位：TVEDB 為「原住民族學生/非原住民族學生」，HEDB 為「Y/N」，均需在 pipeline 轉換為 DB varchar(1) Y/N 值。
4. `DELAY_TIME` 必填，空白即為錯誤（不可 fallback 為 0）。
5. `COLLEGE_NAME` 為正確欄位名稱（非 legacy 拼寫錯誤 COLLAGE_NAME）。
