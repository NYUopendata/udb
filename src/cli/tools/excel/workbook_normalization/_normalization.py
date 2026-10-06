from __future__ import annotations

from ._models import MergedCellRange, NormalizationError, NormalizationRule, NormalizedSheet
from ._text import is_blank, is_metadata_row, normalize_header, pad_row, trim_empty_tail


DATA_ROW_TRANSFORM_MATERIALIZE_MERGED_CELLS = "materializeMergedCells"
DATA_ROW_TRANSFORM_MERGE_PAIRED_RESULT_EXPLANATION_ROWS = "mergePairedResultExplanationRows"
DATA_ROW_TRANSFORM_PREPEND_TARGET_YEAR = "prependTargetYear"
DATA_ROW_TRANSFORM_SKIP_BLANK_SPACER_ROWS = "skipBlankSpacerRows"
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
    data_rows: list[list[str]] = []
    source_start = data_start_index + 1
    source_end = source_start - 1
    allows_paired_result_merge = DATA_ROW_TRANSFORM_MERGE_PAIRED_RESULT_EXPLANATION_ROWS in set(
        rule.allowed_data_row_transforms or []
    )
    allows_blank_spacer_skip = DATA_ROW_TRANSFORM_SKIP_BLANK_SPACER_ROWS in set(rule.allowed_data_row_transforms or [])
    skipped_blank_spacer_rows = False

    for row_index in range(data_start_index, len(matrix)):
        row = trim_empty_tail(list(matrix[row_index]))
        if is_metadata_row(row, rule.stop_before):
            break
        if is_blank(row):
            if allows_blank_spacer_skip:
                skipped_blank_spacer_rows = True
                continue
            break
        if len(row) > len(rule.headers) and not allows_paired_result_merge:
            raise NormalizationError(
                "ColumnCountMismatch",
                f"Sheet '{rule.sheet_name}' row {row_index + 1} column count mismatch: expected {len(rule.headers)}, actual {len(row)}.",
            )
        data_rows.append(pad_row(row, len(rule.headers)))
        source_end = row_index + 1

    if not data_rows:
        raise NormalizationError("NoDataRows", f"Sheet '{rule.sheet_name}' has no data rows after the mapped header.")

    allowed_transforms = set(rule.allowed_data_row_transforms or [])
    applied_transforms: list[str] = []
    if data_rows_include_merged_cells(merged_ranges or [], data_start_index, source_end - 1):
        require_allowed_transform(rule, DATA_ROW_TRANSFORM_MATERIALIZE_MERGED_CELLS, allowed_transforms)
        applied_transforms.append(DATA_ROW_TRANSFORM_MATERIALIZE_MERGED_CELLS)

    source_header_rows = list(range(header_index + 1, header_index + header_row_count + 1))
    headers = list(rule.headers)
    source_rows = [list(row) for row in data_rows]
    expected_rows = [list(row) for row in source_rows]
    rows = [list(row) for row in source_rows]
    if DATA_ROW_TRANSFORM_MERGE_PAIRED_RESULT_EXPLANATION_ROWS in allowed_transforms:
        rows = merge_paired_result_explanation_rows(rows, len(headers), rule.sheet_name)
        expected_rows = rows
        applied_transforms.append(DATA_ROW_TRANSFORM_MERGE_PAIRED_RESULT_EXPLANATION_ROWS)
    if skipped_blank_spacer_rows:
        applied_transforms.append(DATA_ROW_TRANSFORM_SKIP_BLANK_SPACER_ROWS)
    if rule.year is not None and "年度" not in headers:
        require_allowed_transform(rule, DATA_ROW_TRANSFORM_PREPEND_TARGET_YEAR, allowed_transforms)
        applied_transforms.append(DATA_ROW_TRANSFORM_PREPEND_TARGET_YEAR)
        headers = ["年度"] + headers
        expected_rows = [[str(rule.year)] + row for row in expected_rows]
        rows = [[str(rule.year)] + row for row in rows]
    return NormalizedSheet(rule.id, headers, rows, source_rows, expected_rows, source_header_rows, source_start, source_end, applied_transforms)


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
