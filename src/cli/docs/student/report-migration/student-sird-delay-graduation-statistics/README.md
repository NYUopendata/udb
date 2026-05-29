# SirdDelayGraduationStatistics Migration Slice

Document metadata:
- Version: 1.1.0
- Status: production-equivalent acceptance DB sign-off completed
- Last updated: 2026-05-30

## Scope

| Field | Value |
| --- | --- |
| Source catalog | `SRC-HEDB-STUDENT-1141201`, `SRC-TVEDB-STUDENT-1141201` |
| Workbook | 校庫 `114【校庫】學生類.xlsx`；技專 `學生類.xlsx` |
| Worksheet | HEDB `學26`；TVEDB `學4` |
| Legacy entry | `ImportExcel/OpenData/Student/FrmSirdDelayGraduation.cs` |
| Target table | `SIRD_DELAY_GRADUATION_STATISTICS` |
| Contract | `../../../contracts/student-sird-delay-graduation-statistics.contract.yaml` |

## Slice artifacts

| Artifact | Purpose |
| --- | --- |
| `reverse-analysis.md` | Legacy form behavior、5-row HEDB grouped header flattening、10-row `FACTOR` expansion、STATUS 中文對映。 |
| `test-design.md` | Python normalization、CLI pipeline unit/functional 測試設計、STATUS/DELAY_TIME 邊界、10-factor 展開驗證。 |
| `acceptance-evidence.md` | 真實雙來源 normalization、JSON replay、sequential MSSQL acceptance 與 `(DATA_SOURCE, FACTOR)` grouped parity 證據。 |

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

1. HEDB `學26` 採用 5-row 複雜 header 結構；row 1 是研究學院註記、row 2 真實 title 是 `學4.日間學士班以下申請延長修業年限之延修生數-以「系(所)」統計` 換行補充，且在 OpenXML `fill_merged_cells` 後會 materialize 成 23 個重複 title cells；row 4 的 factor group 與 row 5 的前 12 欄也會被 merged-fill 展開。
2. 每筆 source row 展開為 10 筆 target rows（每個 FACTOR 一筆：1–10），SubTotal 欄位讀取後跳過，不寫入 DB。
3. `STATUS` 欄位：TVEDB 為「原住民族學生/非原住民族學生」，HEDB 為「Y/N」，均需在 pipeline 轉換為 DB varchar(1) Y/N 值。
4. `DELAY_TIME` 必填，空白即為錯誤（不可 fallback 為 0）。
5. `COLLEGE_NAME` 為正確欄位名稱（非 legacy 拼寫錯誤 COLLAGE_NAME）。

## Acceptance summary

- HEDB normalized workbook：`6730` rows，JSON replay `67300` rows，MSSQL committed `67300` rows。
- TVEDB normalized workbook：`6051` rows，JSON replay `60510` rows，MSSQL committed `60510` rows。
- combined MSSQL acceptance：`127810` rows，`RPT_SEQ=0..127809`，`SEQ_RPT.NOW_VALUE=127810`。
- grouped parity：DB `(DATA_SOURCE, FACTOR)` grouped `SUM(COUNT)` 與 JSON write plan 完全一致。
