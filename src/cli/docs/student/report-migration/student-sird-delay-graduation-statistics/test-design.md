# Test Design: SirdDelayGraduationStatistics

Document metadata:
- Version: 1.0.0
- Last updated: 2026-05-30

## Unit Tests (`SirdDelayGraduationStatisticsTests.cs`)

| Test | Behavior |
| --- | --- |
| `Header_map_accepts_tvedb_raw_headers_without_optional_fields` | TVEDB flat header (22 cols, no `學制代碼`/`單位類別`) 可建立完整 header map |
| `Header_map_accepts_hedb_donotpass_tiaojian_alias` | HEDB `因未通過畢業門檻(條件)因素` 別名可被識別 |
| `ParseStatus_converts_identity_to_yn` (Theory) | 原住民族學生→Y, 非原住民族學生→N, Y→Y, N→N |
| `ParseStatus_throws_on_blank` | 空值拋出 `MissingCellValue` |
| `ParseDelayTime_throws_on_blank_not_zero_fallback` | 空值拋出錯誤 (不同於 factor count 的 blank→0 行為) |
| `ParseDelayTime_parses_valid_integer` | 正常整數正確解析 |
| `Apply_business_rules_normalizes_tvedb_row` | TVEDB 一筆資料列完整驗證所有 domain rules |
| `Shape_target_expands_single_source_row_into_ten_factors` | 1 source row → 10 factor rows，順序 1–10 |
| `Prepare_write_uses_fixed_serial_key_and_defaults` | DELAY_GRADUATION_SERIAL_KEY=1, HAVE_DATA=Y, ACTIVE=N, TRX_USER_KEY=Robot |
| `DataTable_has_correct_college_name_column` | 確認 `COLLEGE_NAME` 非 legacy 錯誤拼寫 `COLLAGE_NAME` |
| `Sql_persistence_allocates_sequence_keys_for_all_rows` | SEQ_RPT 分配 10 個 keys，BulkInsert 正確 |

## Functional Tests - Command (`SirdDelayGraduationStatisticsCommandTests.cs`)

| Test | Behavior |
| --- | --- |
| `Invalid_university_lookup_mode_returns_structured_failure` | 非法 `--university-lookup` 模式回傳 `InvalidUniversityLookupMode` |
| `Dry_run_rejects_mssql_target_to_prevent_database_side_effects` | `--dry-run --target mssql` 回傳 `DryRunTargetConflict` |
| `Json_target_without_output_returns_structured_failure` | `--target json` 沒有 `--output` 回傳 `MissingOutputPath` |

## Functional Tests - Importer (`SirdDelayGraduationStatisticsImporterFunctionalTests.cs`)

| Test | Behavior |
| --- | --- |
| `Importer_reads_tvedb_flat_headers_and_expands_ten_factors` | TVEDB flat-header workbook 1 source row → 10 factor rows，所有欄位正確 |
| `Importer_reads_hedb_normalized_headers_and_recognizes_tiaojian_alias` | HEDB normalized workbook 含 `條件` 別名，factor counts 正確 |
| `Importer_returns_missing_header_failure_when_delay_time_column_absent` | 缺少 `延長修業學期數` header 回傳 `MissingRequiredHeader` |

## Python Normalization Tests (`test_normalize_student_excel.py`)

| Test | Behavior |
| --- | --- |
| `test_gwt_sird_delay_graduation_hedb_sheet_is_flattened_from_grouped_headers` | 5-row grouped HEDB header 正確 flatten 為 1-row 標準 header，data rows 正確 |
| `test_gwt_sird_delay_graduation_tvedb_sheet_canonicalizes_flat_headers_and_adds_synthetic_columns` | TVEDB flat header 別名規正，末尾加 synthetic `學制代碼`/`單位類別` columns |

## Key Boundary Conditions

1. `DELAY_TIME` 空白 → `MissingCellValue` error (NOT 0 fallback)
2. `STATUS` TVEDB 中文值 → DB Y/N (never send Chinese to varchar(1))
3. SubTotal column (col 12) → read but discarded, not written to DB
4. Factor "Other" has code `7` but appears at column 22 (last); output row order is by code (7 comes after 6, before 8)
5. HEDB `DoNotPass` alias is `(條件)`, TVEDB alias is `(修件)` — both handled by single field alias set
