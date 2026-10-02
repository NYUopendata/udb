# Reverse Analysis: STAT_SYSTEM_REGISTRATION_RATE_STATISTICS

Document metadata:
- Version: 0.1.0
- Status: implemented
- Last updated: 2026-06-02

## Legacy behavior

Primary legacy source:

- `ImportExcel/OpenData/Student/FrmStatSystemRegistrationRateStatistics.cs`

Key legacy findings:

| Topic | Binding |
| --- | --- |
| Published filter | **None**. `學12-2` 不能沿用 `學12-1` 的 Published gate。 |
| Website | legacy 在 row parse 後直接寫死 `WEB_SITE = "-"`。 |
| Percent storage | `REGISTER_PERCENT` 以 `Math.Round(..., 4, MidpointRounding.AwayFromZero)` 寫入。 |
| Business keys | target uses `SYSTEM_REGISTRATION_KEY` + `SYSTEM_REGISTRATION_SERIAL_KEY`。 |
| Period lookup | `RPT_MST_KEY = Public.GetRptMstKey(YEAR, SEMESTER)`；source 沒有學期欄，因此 CLI 維持 default semester=`1`。 |

## Source workbook facts

Workbook:

- `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/統計處/TO平台PART3_114學年公開指標資料_(學生類及其他).xlsx`
- worksheet `學12-2`

Observed raw shape:

| Item | Value |
| --- | --- |
| `max_row` | `723` |
| data rows | `720` |
| `max_col` | `14` |
| row 1 | title |
| row 2 | unit |
| row 3 | headers |
| row 4 | first data row |
| merged title/unit width after OpenXML fill | `8` |

Observed content facts:

- no website source column
- no Published source column
- no semester source column
- `distinct_university_ids = 146`
- `rows_1085 = 5`
- `dns = D/N/P/V`
- `level = 2/5/B/C/D/M/X`
- `FEATURES max len = 400`
- `percent > 4 decimals rows = 527`
- `percent max = 100`

## Target DDL facts

Source of truth:

- `Docs/ERD/HEIP_114_PRODUCTION/tables/STAT_SYSTEM_REGISTRATION_RATE_STATISTICS.md`

Important schema constraints:

| Column | Constraint |
| --- | --- |
| `SYSTEM_REGISTRATION_KEY` | business key, generated from `SYS_SEQ.SEQ_RPT` |
| `SYSTEM_REGISTRATION_SERIAL_KEY` | fixed `1` |
| `FEATURES` | `NVARCHAR(600) NOT NULL` |
| `WEB_SITE` | `NVARCHAR(400) NOT NULL` |
| `REGISTER_PERCENT` | `DECIMAL(10,4)` |
| department columns | **absent** |

## Migration decisions

1. 不移植 `學12-1` Published gate；否則 `preparedRowCount` 會錯誤地掉成 `0`。
2. `WEB_SITE` 不從 workbook 取值，直接落 `"-"`，與 legacy 保持一致。
3. `FEATURES` / `WEB_SITE` 在 CLI persistence 層改成 required/non-null，對齊 12-2 DDL。
4. 所有 key 與 persistence column names 改成 `SYSTEM_REGISTRATION_*`，移除 `DEPARTMENT_*` 殘留。
5. normalization config 需對齊真實 title `...新生註冊率 (含境外生)` 與 wrapped header `境外新生實\n際註冊人數`。
