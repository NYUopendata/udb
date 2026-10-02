# Reverse Analysis: STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS

Document metadata:
- Version: 0.1.0
- Status: implemented
- Last updated: 2026-06-02

## Legacy behavior

Primary legacy source:

- `ImportExcel/OpenData/Student/FrmStatUniversityRegistrationRateStatistics.cs`

Key legacy findings:

| Topic | Binding |
| --- | --- |
| Published filter | **None**. `學12-3` 不能沿用 `學12-1` 的 Published gate。 |
| Website | target DDL 沒有 `WEB_SITE`；12-3 不可沿用 `學12-2` website semantics。 |
| Features normalization | `FEATURES = cellValue.ToString().HtmlDecodeGenerateCorrectWord()`，只 decode numeric HTML entities。 |
| Percent storage | legacy `decimal.Parse(...)` 後交給 `DECIMAL(10,4)`；CLI 明確 round 到 4 位，讓 JSON / MSSQL artifact 收斂一致。 |
| Business keys | target uses `UNIVERSITY_REGISTRATION_KEY` + `UNIVERSITY_REGISTRATION_SERIAL_KEY`。 |
| Period lookup | `RPT_MST_KEY = Public.GetRptMstKey(YEAR, SEMESTER)`；source 沒有學期欄，因此 CLI 維持 default semester=`1`。 |

## Source workbook facts

Workbook:

- `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/統計處/TO平台PART3_114學年公開指標資料_(學生類及其他).xlsx`
- worksheet `學12-3`

Observed raw shape:

| Item | Value |
| --- | --- |
| `max_row` | `149` |
| data rows | `146` |
| `max_col` | `12` |
| row 1 | title |
| row 2 | unit |
| row 3 | headers |
| row 4 | first data row |
| merged title/unit width after OpenXML fill | `6` |

Observed content facts:

- no `學期` source column
- no `日間/進修` source column
- no `學制` source column
- no website source column
- no Published source column
- `distinct_university_ids = 146`
- `rows_1085 = 1`
- `FEATURES max len = 400`
- `percent > 4 decimals rows = 136`
- `percent max = 100`
- raw feature header is `各學制招生特色說明`

## Target DDL facts

Source of truth:

- `Docs/ERD/HEIP_114_PRODUCTION/tables/STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS.md`

Important schema constraints:

| Column | Constraint |
| --- | --- |
| `UNIVERSITY_REGISTRATION_KEY` | business key, generated from `SYS_SEQ.SEQ_RPT` |
| `UNIVERSITY_REGISTRATION_SERIAL_KEY` | fixed `1` |
| `FEATURES` | `NVARCHAR(800)` nullable |
| `FOREIGN_REGISTER_COUNT` | `INT` nullable |
| `REGISTER_PERCENT` | `DECIMAL(10,4)` |
| `WEB_SITE` / `DNS` / `LEVEL` | **absent** |

## Migration decisions

1. 不移植 `學12-2` 的 `WEB_SITE='-'` semantics；12-3 target DDL 沒有此欄位。
2. raw `各學制招生特色說明` 經 normalization 輸出成 canonical `各校招生特色說明`；reader alias 同時接受兩者。
3. reader 明確拒收 `日間/進修` / `學制` headers，避免把 `學12-2` 誤 ingest 成 `學12-3`。
4. `FEATURES` 依 legacy 只 decode numeric HTML entities，再做單引號 doubling；named entities 維持原樣。
5. `REGISTER_PERCENT` 在 CLI 端明確 round 到 4 位，確保 JSON artifact 與 MSSQL persisted value 完全一致。
