# STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS Reverse Analysis

Document metadata:
- Version: 0.1.0
- Status: implemented
- Last updated: 2026-06-02
- Changelog:
  - 0.1.0 / 2026-06-02: Added the initial `學12-1` reverse analysis.

## Legacy findings

Legacy entry 是 `ImportExcel/OpenData/Student/FrmStatDepartmentRegistrationRateStatistics.cs`。核心寫入規則很單純：

1. 逐列 map `學12-1`
2. 只在 `Published == "1"` 時進入 `_service.AddRow(create)`
3. 最後 bulk insert 到 `STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS`

這代表 CLI 的第一個核心 business rule 不是重算註冊率，而是 **published filter**。

## Source shape

| Worksheet | Raw header shape | Data start row | Observed rows |
| --- | --- | ---: | ---: |
| `學12-1` | title row + unit row + flat header row | `4` | `8023` |

Observed workbook facts:

- published rows: `8005`
- unpublished rows: `18`
- row 1 / row 2 merged-cell materialization width: `11`
- row 3 header width: `19`

The `註冊率調整規則` worksheet documents upstream A/B/C/D/A1 semantics, including `E=(C+D)/(A-B+D)` and the cap / divide-by-zero rules, but the legacy import does **not** recompute percent at runtime. CLI keeps the same boundary.

## Root-cause matrix

| Gap | Contract / doc action | Test action | Implementation action |
| --- | --- | --- | --- |
| Title/unit rows materialize to `11` cells, not `19` | packet / contract record exact merged width | Python normalization test | `student-normalization.headers.json` remediated to `[title]*11`, `[unit]*11` |
| `是否公布註冊率` normalized header loses the inner whitespace | contract binds canonical header text without the extra space | Python normalization test | normalized output header updated to `是否公布註冊率(1:公布2:不公布)` |
| legacy percent parser stores only 2 decimals | narrative / contract bind legacy rounding explicitly | unit test `ParseRegisterPercent` parity | `ParseRegisterPercent()` rounds away from zero to 2 decimals |
| legacy SQL text path doubles `'` but does not decode named entities | reverse analysis calls out `&reg;` parity requirement | unit / python tests keep `&reg;` and escape `'` | `NormalizeLegacyFeatures()` keeps named entities and replaces `'` with `''` |
| active-school lookup miss should skip, not hard fail | acceptance packet documents the row delta | real-workbook JSON replay | `ApplyBusinessRules` continues when `universityKeyResolver.Resolve()` returns empty |

## Legacy equivalence notes

1. 每筆 published source row 仍對應單一 target row，沒有額外 row expansion。
2. `Published == "2"` rows 直接 skip，與 legacy 一致。
3. `REGISTER_PERCENT` 雖然 target DDL 是 `DECIMAL(10,4)`，但 legacy parser 實際只存到 2 位；CLI 明確沿用這個行為。
4. named entity 例如 `&reg;` 不應被 `WebUtility.HtmlDecode()` 轉成 `®`；legacy numeric-entity helper 不做這件事。
5. 當 active-school lookup miss 時，CLI 和 legacy 一樣不產 issue、直接略過該列。本次真實 replay 中共有 `14` 列、全部來自 `UNIVERSITY_ID = 1085`。
