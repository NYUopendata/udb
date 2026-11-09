from __future__ import annotations

from ._models import NormalizationRule, NormalizedSheet


def evaluate_input_contract(normalized: NormalizedSheet, rule: NormalizationRule) -> dict:
    """Check declared required non-empty output fields without claiming import readiness."""
    required_fields = rule.required_non_empty_fields
    if required_fields is None:
        return {
            "status": "unchecked",
            "declared": False,
            "requiredNonEmptyFields": [],
            "reason": "Mapping does not declare targetRequirements.",
            "fieldChecks": [],
            "issues": [],
        }

    header_indexes = {header: index for index, header in enumerate(normalized.headers)}
    source_rows_by_output, source_row_trace = _source_rows_by_output(normalized)
    all_source_rows = sorted({
        source_row
        for source_rows in source_rows_by_output
        for source_row in source_rows
    })
    checks: list[dict] = []
    issues: list[dict] = []

    for field in required_fields:
        output_rows = list(range(2, len(normalized.data_rows) + 2))
        if field not in header_indexes:
            checks.append({
                "field": field,
                "status": "absent",
                "checkedOutputRowCount": 0,
                "nonEmptyOutputRowCount": 0,
                "blankOutputRows": [],
                "blankSourceRowNumbers": [],
                "literalZeroOutputRows": [],
                "literalZeroSourceRowNumbers": [],
                "absentSourceRowNumbers": all_source_rows,
                "sourceRowTrace": source_row_trace,
            })
            issues.append({
                "code": "RequiredFieldAbsent",
                "field": field,
                "reason": f"Required field '{field}' is absent from normalized headers.",
                "outputRows": output_rows,
                "sourceRowNumbers": all_source_rows,
                "sourceRowTrace": source_row_trace,
            })
            continue

        column = header_indexes[field]
        blank_output_rows: list[int] = []
        blank_source_rows: set[int] = set()
        absent_output_rows: list[int] = []
        absent_source_rows: set[int] = set()
        zero_output_rows: list[int] = []
        zero_source_rows: set[int] = set()
        non_empty_count = 0

        for index, row in enumerate(normalized.data_rows):
            output_row = index + 2
            source_rows = source_rows_by_output[index]
            if column >= len(row):
                absent_output_rows.append(output_row)
                absent_source_rows.update(source_rows)
                continue
            value = "" if row[column] is None else str(row[column])
            if not value.strip():
                blank_output_rows.append(output_row)
                blank_source_rows.update(source_rows)
                continue
            non_empty_count += 1
            # A literal zero is a present value for a non-empty requirement.
            if value.strip() == "0":
                zero_output_rows.append(output_row)
                zero_source_rows.update(source_rows)

        status = "absent" if absent_output_rows else "blank" if blank_output_rows else "present"
        checks.append({
            "field": field,
            "status": status,
            "checkedOutputRowCount": len(normalized.data_rows),
            "nonEmptyOutputRowCount": non_empty_count,
            "blankOutputRows": blank_output_rows,
            "blankSourceRowNumbers": sorted(blank_source_rows),
            "literalZeroOutputRows": zero_output_rows,
            "literalZeroSourceRowNumbers": sorted(zero_source_rows),
            "absentOutputRows": absent_output_rows,
            "absentSourceRowNumbers": sorted(absent_source_rows),
            "sourceRowTrace": source_row_trace,
        })
        if absent_output_rows:
            issues.append({
                "code": "RequiredFieldAbsent",
                "field": field,
                "reason": f"Required field '{field}' has output rows without a corresponding normalized cell.",
                "outputRows": absent_output_rows,
                "sourceRowNumbers": sorted(absent_source_rows),
                "sourceRowTrace": source_row_trace,
            })
        if blank_output_rows:
            issues.append({
                "code": "RequiredValueBlank",
                "field": field,
                "reason": f"Required field '{field}' is blank on one or more source rows.",
                "outputRows": blank_output_rows,
                "sourceRowNumbers": sorted(blank_source_rows),
                "sourceRowTrace": source_row_trace,
            })

    status = "blocked" if issues else "passed"
    reason = (
        "One or more declared required fields are absent or blank."
        if issues else "All declared required fields are present and non-empty."
    )
    return {
        "status": status,
        "declared": True,
        "requiredNonEmptyFields": list(required_fields),
        "reason": reason,
        "fieldChecks": checks,
        "issues": issues,
    }


def _source_rows_by_output(normalized: NormalizedSheet) -> tuple[list[list[int]], str]:
    count = len(normalized.data_rows)
    if normalized.source_row_numbers is not None and len(normalized.source_row_numbers) == count:
        result = []
        for value in normalized.source_row_numbers:
            rows = value if isinstance(value, (list, tuple)) else [value]
            result.append([row for row in rows if type(row) is int])
        return result, "complete" if all(result) else "unknown"

    metadata = normalized.projection_metadata or {}
    rows = metadata.get("sourceRowNumbers")
    if isinstance(rows, list) and len(rows) == count:
        result = [[row] if type(row) is int else [item for item in row if type(item) is int]
                  if isinstance(row, (list, tuple)) else [] for row in rows]
        return result, "complete" if all(result) else "unknown"

    return [[] for _ in range(count)], "unknown"
