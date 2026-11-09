from __future__ import annotations

import re
from decimal import Decimal, InvalidOperation, ROUND_HALF_UP

from ._models import MergedCellRange, NormalizationError, NormalizationRule, NormalizedSheet
from ._text import is_blank, is_metadata_row, normalize_header, pad_row, trim_empty_tail


DATA_ROW_TRANSFORM_MATERIALIZE_MERGED_CELLS = "materializeMergedCells"
DATA_ROW_TRANSFORM_MERGE_PAIRED_RESULT_EXPLANATION_ROWS = "mergePairedResultExplanationRows"
DATA_ROW_TRANSFORM_PREPEND_TARGET_YEAR = "prependTargetYear"
DATA_ROW_TRANSFORM_SKIP_BLANK_SPACER_ROWS = "skipBlankSpacerRows"
DATA_ROW_TRANSFORM_SKIP_LEADING_SOURCE_ROWS = "skipLeadingSourceRows"
RESULT_EXPLANATION_SOURCE_INDEX = 7


def normalize_with_rule(
    matrix: list[list[str]],
    rule: NormalizationRule,
    merged_ranges: list[MergedCellRange] | None = None,
    cell_facts: dict | None = None,
    physical_row_numbers: list[int] | None = None,
) -> NormalizedSheet:
    if rule.physical_projection is not None:
        from ._physical_projection import normalize_physical_projection
        return normalize_physical_projection(matrix, rule, cell_facts or {}, merged_ranges or [], physical_row_numbers)
    if rule.unpivot is not None:
        from ._unpivot import normalize_unpivot
        return normalize_unpivot(matrix, rule, cell_facts or {}, merged_ranges or [])
    if rule.projection is not None:
        from ._projection import normalize_projection
        return normalize_projection(matrix, rule, cell_facts or {}, merged_ranges or [], physical_row_numbers)
    header_index = find_header_block(matrix, rule.source_headers)
    header_row_count = len(rule.source_headers)
    data_start_index = header_index + header_row_count
    skipped_source_rows: list[dict] = []
    if rule.skip_leading_source_rows:
        require_allowed_transform(rule, DATA_ROW_TRANSFORM_SKIP_LEADING_SOURCE_ROWS,
                                  set(rule.allowed_data_row_transforms or []))
        if data_start_index + rule.skip_leading_source_rows >= len(matrix):
            raise NormalizationError("DeclaredSkipExceedsSource",
                                     f"Sheet '{rule.sheet_name}' declared skip exceeds available source rows.")
        for row_index in range(data_start_index, data_start_index + rule.skip_leading_source_rows):
            skipped_source_rows.append({"sourceRowNumber": row_index + 1,
                                        "sourceValues": list(matrix[row_index]),
                                        "reason": "mapping 宣告略過表頭後前置說明列"})
        data_start_index += rule.skip_leading_source_rows
    data_rows: list[list[str]] = []
    source_row_numbers: list[list[int]] = []
    source_start = data_start_index + 1
    source_end = source_start - 1
    allows_paired_result_merge = DATA_ROW_TRANSFORM_MERGE_PAIRED_RESULT_EXPLANATION_ROWS in set(
        rule.allowed_data_row_transforms or []
    )
    allows_blank_spacer_skip = DATA_ROW_TRANSFORM_SKIP_BLANK_SPACER_ROWS in set(rule.allowed_data_row_transforms or [])
    skipped_blank_spacer_rows = False
    # Explicit projections validate the source width; implicit mappings retain
    # the established output-width padding for synthetic blanks and paired rows.
    source_width = (max(len(header) for header in rule.source_headers)
                    if rule.column_mapping is not None else len(rule.headers))

    for row_index in range(data_start_index, len(matrix)):
        row = trim_empty_tail(list(matrix[row_index]))
        if is_metadata_row(row, rule.stop_before):
            break
        if is_blank(row):
            if allows_blank_spacer_skip:
                skipped_blank_spacer_rows = True
                continue
            break
        if len(row) > source_width and not allows_paired_result_merge:
            raise NormalizationError(
                "ColumnCountMismatch",
                f"Sheet '{rule.sheet_name}' row {row_index + 1} column count mismatch: expected {source_width}, actual {len(row)}.",
            )
        data_rows.append(pad_row(row, source_width))
        source_row_numbers.append([row_index + 1])
        source_end = row_index + 1

    if not data_rows:
        raise NormalizationError("NoDataRows", f"Sheet '{rule.sheet_name}' has no data rows after the mapped header.")

    allowed_transforms = set(rule.allowed_data_row_transforms or [])
    applied_transforms: list[str] = []
    if skipped_source_rows:
        applied_transforms.append(DATA_ROW_TRANSFORM_SKIP_LEADING_SOURCE_ROWS)
    if data_rows_include_merged_cells(merged_ranges or [], data_start_index, source_end - 1):
        require_allowed_transform(rule, DATA_ROW_TRANSFORM_MATERIALIZE_MERGED_CELLS, allowed_transforms)
        applied_transforms.append(DATA_ROW_TRANSFORM_MATERIALIZE_MERGED_CELLS)

    source_header_rows = list(range(header_index + 1, header_index + header_row_count + 1))
    headers = list(rule.headers)
    source_rows = [list(row) for row in data_rows]
    column_mapping = rule.column_mapping or list(range(1, len(headers) + 1))
    if max((column for column in column_mapping if column is not None), default=0) > len(source_rows[0]):
        raise NormalizationError("ColumnMappingOutOfRange", f"Sheet '{rule.sheet_name}' columnMapping exceeds source width.")
    rows = [[row[index - 1] if index is not None else "" for index in column_mapping] for row in source_rows]
    expected_rows = [list(row) for row in rows]
    value_transformations: list[dict] = []
    value_conversion_issues: list[dict] = []
    for transform in rule.value_transforms or []:
        for output_column in transform["outputColumns"]:
            source_column = column_mapping[output_column - 1]
            for index, row in enumerate(rows):
                source_value = row[output_column - 1]
                if transform["operation"] == "mapText":
                    if source_value not in transform["mapping"]:
                        continue
                    converted, reason = transform["mapping"][source_value], ""
                else:
                    converted, reason = scale_decimal(source_value, transform)
                item = {"sourceRowNumber": source_row_numbers[index][0],
                        "sourceColumn": source_column, "outputColumn": output_column,
                        "sourceValue": source_value}
                if reason:
                    value_conversion_issues.append({**item, "reason": reason})
                    continue
                row[output_column - 1] = converted
                expected_rows[index][output_column - 1] = converted
                value_transformations.append({**item, "outputValue": converted, **({"operation": "mapText", "reason": transform["reason"]} if transform["operation"] == "mapText" else {})})
    if DATA_ROW_TRANSFORM_MERGE_PAIRED_RESULT_EXPLANATION_ROWS in allowed_transforms:
        rows = merge_paired_result_explanation_rows(rows, len(headers), rule.sheet_name)
        expected_rows = rows
        source_row_numbers = [source_row_numbers[index] + source_row_numbers[index + 1]
                              for index in range(0, len(source_row_numbers), 2)]
        applied_transforms.append(DATA_ROW_TRANSFORM_MERGE_PAIRED_RESULT_EXPLANATION_ROWS)
    if skipped_blank_spacer_rows:
        applied_transforms.append(DATA_ROW_TRANSFORM_SKIP_BLANK_SPACER_ROWS)
    if rule.year is not None and "年度" not in headers:
        require_allowed_transform(rule, DATA_ROW_TRANSFORM_PREPEND_TARGET_YEAR, allowed_transforms)
        applied_transforms.append(DATA_ROW_TRANSFORM_PREPEND_TARGET_YEAR)
        headers = ["年度"] + headers
        expected_rows = [[str(rule.year)] + row for row in expected_rows]
        rows = [[str(rule.year)] + row for row in rows]
    return NormalizedSheet(rule.id, headers, rows, source_rows, expected_rows, source_header_rows,
                           source_start, source_end, applied_transforms,
                           source_row_numbers=source_row_numbers, column_mapping=column_mapping,
                           value_transformations=value_transformations,
                           value_conversion_issues=value_conversion_issues,
                           skipped_source_rows=skipped_source_rows)


def scale_decimal(source_value: str, transform: dict) -> tuple[str, str]:
    if not re.fullmatch(r"(?:0|[1-9]\d*)(?:\.\d+)?", source_value):
        return source_value, "欄位須為非負十進位數值"
    try:
        number = Decimal(source_value)
        factor = Decimal(str(transform["factor"]))
        if number == number.to_integral_value():
            result = number * factor
            if transform["integerInputFormat"] == "integer" and result == result.to_integral_value():
                return str(int(result)), ""
        quantizer = Decimal(1).scaleb(-transform["decimalPlaces"])
        result = (number * factor).quantize(quantizer, rounding=ROUND_HALF_UP)
        return f"{result:.{transform['decimalPlaces']}f}", ""
    except (InvalidOperation, OverflowError, ValueError):
        return source_value, "欄位無法依 mapping 轉換為有限十進位數值"


def find_header_block(matrix: list[list[str]], source_headers: list[list[str]]) -> int:
    for start_index in range(0, len(matrix) - len(source_headers) + 1):
        matched = True
        for offset, expected in enumerate(source_headers):
            row = normalize_header_row(matrix[start_index + offset])
            expected_row = normalize_header_row(expected)
            if row != expected_row:
                matched = False
                break
        if matched:
            return start_index
    raise NormalizationError("HeaderRowNotFound", "No row block matched the configured sourceHeaders array.")


def normalize_header_row(row: list[str]) -> list[str]:
    return [normalize_header(value) for value in trim_empty_tail(list(row))]


def data_rows_include_merged_cells(ranges: list[MergedCellRange], data_start_index: int, data_end_index: int) -> bool:
    return any(cell_range.start_row <= data_end_index and cell_range.end_row >= data_start_index for cell_range in ranges)


def require_allowed_transform(rule: NormalizationRule, transform: str, allowed_transforms: set[str]) -> None:
    if transform not in allowed_transforms:
        raise NormalizationError(
            "DataRowTransformNotAllowed",
            f"Sheet '{rule.sheet_name}' requires data row transform '{transform}', but the mapping did not allow it.",
        )


def merge_paired_result_explanation_rows(rows: list[list[str]], width: int, sheet_name: str) -> list[list[str]]:
    if width != 11:
        raise NormalizationError(
            "PairedResultExplanationHeaderMismatch",
            f"Sheet '{sheet_name}' paired result explanation merging requires 11 output headers, actual {width}.",
        )
    if len(rows) % 2:
        raise NormalizationError(
            "PairedResultExplanationRowMismatch",
            f"Sheet '{sheet_name}' requires even data rows for paired result explanation merging, actual {len(rows)}.",
        )

    merged_rows: list[list[str]] = []
    for index in range(0, len(rows), 2):
        primary = pad_row(list(rows[index]), 11)
        explanation = ""
        secondary = rows[index + 1]
        if len(secondary) > RESULT_EXPLANATION_SOURCE_INDEX:
            explanation = secondary[RESULT_EXPLANATION_SOURCE_INDEX]
        merged_rows.append([*primary[:9], primary[10], explanation])
    return merged_rows
