from __future__ import annotations

import datetime as dt
import json
from pathlib import Path

from ._models import NormalizationError, NormalizationProfile, NormalizationRule, NormalizedSheet
from ._openxml import read_sheet_matrix, read_workbook, write_single_sheet_xlsx
from ._text import checksum_rows, is_metadata_row, pad_row, safe_name, sha256_file, trim_empty_tail


# Python 3.10 compatibility: dt.UTC was added in 3.11.
if not hasattr(dt, "UTC"):
    dt.UTC = dt.timezone.utc  # type: ignore[attr-defined]


def write_normalized_artifacts(
    source: Path,
    out_dir: Path,
    profile: NormalizationProfile,
    rule: NormalizationRule,
    normalized: NormalizedSheet,
    source_hash_before: str,
    provenance: dict | None = None,
    *,
    config_sha256: str,
    source_conversion: dict | None = None,
) -> dict:
    data_checksum = checksum_rows(normalized.data_rows)
    source_data_checksum = checksum_rows(normalized.source_data_rows)
    expected_data_checksum = checksum_rows(normalized.expected_data_rows)

    prefix = safe_name(rule.file_name_prefix)
    raw_base = "-".join(part for part in [rule.report_name, rule.sheet_name, rule.id, data_checksum[:12]] if part)
    base_name = f"{prefix}-{safe_name(raw_base)}" if prefix else safe_name(raw_base)
    output_xlsx = out_dir / f"{base_name}.normalized.xlsx"
    manifest_path = out_dir / f"{base_name}.manifest.json"
    report_path = out_dir / f"{base_name}.validation-report.json"

    if normalized.projection_metadata is not None:
        for artifact in [output_xlsx, manifest_path, report_path]:
            if artifact.exists() or artifact == source or any(part.is_symlink() for part in (artifact, *artifact.parents)):
                raise NormalizationError("OutputAlreadyExists", "Projection artifacts require distinct new non-symlink paths.")
    handles = {}
    try:
        if normalized.projection_metadata is not None:
            for artifact in [output_xlsx, manifest_path, report_path]:
                handles[artifact] = artifact.open("xb")
        write_single_sheet_xlsx(handles.get(output_xlsx, output_xlsx), rule.sheet_name, [normalized.headers, *normalized.data_rows])
        if output_xlsx in handles:
            handles[output_xlsx].flush()
        output_rows = read_sheet_matrix(output_xlsx, read_workbook(output_xlsx)[rule.sheet_name])
        output_data_rows = [pad_row(trim_empty_tail(row), len(normalized.headers)) for row in output_rows[1 : 1 + len(normalized.data_rows)]]
        output_data_checksum = checksum_rows(output_data_rows)
        source_hash_after = sha256_file(source)
        output_hash = sha256_file(output_xlsx)

        checks = validation_checks(
            source_hash_before=source_hash_before,
            source_hash_after=source_hash_after,
            normalized=normalized,
            output_rows=output_rows,
            output_data_rows=output_data_rows,
            data_checksum=data_checksum,
            source_data_checksum=source_data_checksum,
            expected_data_checksum=expected_data_checksum,
            output_data_checksum=output_data_checksum,
        )
        success = all(check["passed"] for check in checks)

        source_row_mapping = row_mapping(normalized)
        column_mapping = [
            {"outputColumn": output_index + len(normalized.headers) - len(rule.headers), "outputHeader": header,
             "sourceColumn": source_index,
             "sourceHeader": rule.source_headers[-1][source_index - 1]
                 if source_index <= len(rule.source_headers[-1]) else ""}
            for output_index, (header, source_index) in enumerate(
                zip(normalized.headers[-len(rule.headers):], normalized.column_mapping or []), start=1)
        ]
        teacher_profile = profile.config_schema == "ipweb.teacher.normalization-config.v1"

        manifest = {
            "schema": profile.manifest_schema,
            "configId": normalized.config_id,
            "generatedUtc": dt.datetime.now(dt.UTC).isoformat(),
            "sourcePath": str(source),
            "sourceSha256": source_hash_after,
            "sourceSheet": rule.sheet_name,
            "sourceHeaderRows": normalized.source_header_rows,
            "sourceDataStartRow": normalized.source_data_start_row,
            "sourceDataEndRow": normalized.source_data_end_row,
            "sourceDataChecksum": source_data_checksum,
            "outputPath": str(output_xlsx),
            "outputSha256": output_hash,
            "outputFileNamePrefix": rule.file_name_prefix,
            "outputReportName": rule.report_name,
            "headers": normalized.headers,
            "dataRowCount": len(normalized.data_rows),
            "dataChecksum": data_checksum,
            "expectedDataChecksum": expected_data_checksum,
            "allowedDataRowTransforms": rule.allowed_data_row_transforms or [],
            "appliedDataRowTransforms": normalized.applied_data_row_transforms,
        }

        if normalized.projection_metadata is not None:
            manifest.update(normalized.projection_metadata)
        if provenance is not None:
            manifest.update(provenance)
            manifest["outputSheet"] = rule.sheet_name

        report = {
            "schema": profile.validation_schema,
            "success": success,
            "checks": checks,
            "manifestPath": str(manifest_path),
        }

        if teacher_profile:
            report.update(sourcePath=str(source), sourceSheet=rule.sheet_name,
                          configSha256=config_sha256, sourceRowMapping=source_row_mapping,
                          columnMappings=column_mapping, isolatedRows=[])
            if (len(normalized.source_data_rows) == len(normalized.source_row_numbers or [])
                    and all(len(rows) == 1 for rows in normalized.source_row_numbers or [])):
                report["sourceDataRows"] = [
                    {"sourceRowNumber": rows[0], "sourceValues": values}
                    for rows, values in zip(normalized.source_row_numbers, normalized.source_data_rows)
                ]
            if rule.skip_leading_source_rows:
                report["skippedRows"] = normalized.skipped_source_rows or []
            if source_conversion is not None:
                report["sourceConversion"] = source_conversion
            if rule.value_transforms:
                report["valueTransformations"] = normalized.value_transformations or []
                report["valueConversionIssues"] = normalized.value_conversion_issues or []

        if normalized.projection_metadata is not None:
            report.update(sourcePath=str(source), sourceSheet=rule.sheet_name,
                          excludedRows=normalized.projection_metadata["excludedRows"])
            if "sourceRowLedger" in normalized.projection_metadata:
                report["sourceRowLedger"] = normalized.projection_metadata["sourceRowLedger"]

        if normalized.projection_metadata is not None:
            for key in ("sourceHeaderLedger", "sourceHeaderMergedRanges"):
                if key in normalized.projection_metadata: report[key] = normalized.projection_metadata[key]

        for artifact, payload in [(report_path, report), (manifest_path, manifest)]:
            if artifact == manifest_path:
                if teacher_profile:
                    manifest.update(configSha256=config_sha256,
                                    validationReportSha256=sha256_file(report_path),
                                    columnMapping=normalized.column_mapping,
                                    sourceRowMapping=source_row_mapping)
                    if rule.skip_leading_source_rows:
                        manifest["declaredLeadingSourceRowsToSkip"] = rule.skip_leading_source_rows
                        manifest["skippedSourceRowCount"] = len(normalized.skipped_source_rows or [])
                    if source_conversion is not None:
                        manifest["sourceConversion"] = source_conversion
                    if rule.value_transforms:
                        manifest["declaredValueTransforms"] = rule.value_transforms
                        manifest["valueTransformationCount"] = len(normalized.value_transformations or [])
                        manifest["valueConversionIssueCount"] = len(normalized.value_conversion_issues or [])
            text = json.dumps(payload, ensure_ascii=False, indent=2)
            if artifact in handles:
                handles[artifact].write(text.encode("utf-8"))
                handles[artifact].flush()
            else:
                artifact.write_text(text, encoding="utf-8")

        if not success:
            raise NormalizationError("ValidationFailed", f"Validation checks failed for sheet '{rule.sheet_name}'.")

        item = {
            "id": rule.id,
            "sheetName": rule.sheet_name,
            "outputPath": str(output_xlsx),
            "manifestPath": str(manifest_path),
            "validationReportPath": str(report_path),
            "dataRowCount": len(normalized.data_rows),
            "dataChecksum": data_checksum,
        }
        if teacher_profile:
            item.update(outputSha256=output_hash, manifestSha256=sha256_file(manifest_path),
                        validationReportSha256=sha256_file(report_path))
        return item

    except FileExistsError as exc:
        raise NormalizationError("OutputAlreadyExists", "Projection artifact was created concurrently; existing bytes preserved.") from exc
    finally:
        for handle in handles.values():
            handle.close()


def row_mapping(normalized: NormalizedSheet) -> dict:
    source_rows = normalized.source_row_numbers or []
    if all(rows == [normalized.source_data_start_row + index]
           for index, rows in enumerate(source_rows)):
        return {"kind": "contiguous", "outputStartRow": 2,
                "sourceStartRow": normalized.source_data_start_row, "count": len(source_rows)}
    return {"kind": "explicit", "rows": [
        {"outputRow": index + 2, "sourceRows": rows}
        for index, rows in enumerate(source_rows)]}


def validation_checks(
    *,
    source_hash_before: str,
    source_hash_after: str,
    normalized: NormalizedSheet,
    output_rows: list[list[str]],
    output_data_rows: list[list[str]],
    data_checksum: str,
    source_data_checksum: str,
    expected_data_checksum: str,
    output_data_checksum: str,
) -> list[dict]:
    return [
        {
            "name": "source_file_unchanged",
            "passed": source_hash_before == source_hash_after,
            "expected": source_hash_before,
            "actual": source_hash_after,
        },
        {
            "name": "data_row_count_preserved",
            "passed": len(normalized.data_rows) == len(output_data_rows),
            "expected": len(normalized.data_rows),
            "actual": len(output_data_rows),
        },
        {
            "name": "data_cell_checksum_preserved",
            "passed": data_checksum == output_data_checksum,
            "expected": data_checksum,
            "actual": output_data_checksum,
        },
        {
            "name": "source_data_rows_match_allowed_transforms",
            "passed": data_checksum == expected_data_checksum,
            "expected": expected_data_checksum,
            "actual": data_checksum,
        },
        {
            "name": "source_data_checksum_recorded",
            "passed": bool(source_data_checksum),
            "expected": True,
            "actual": bool(source_data_checksum),
        },
        {
            "name": "single_header_row",
            "passed": len(output_rows) == len(normalized.data_rows) + 1,
            "expected": len(normalized.data_rows) + 1,
            "actual": len(output_rows),
        },
        {
            "name": "definition_sections_removed",
            "passed": not any(is_metadata_row(row) for row in output_rows),
            "expected": False,
            "actual": any(is_metadata_row(row) for row in output_rows),
        },
    ]


def create_batch_result(
    source: Path,
    source_sha256: str,
    succeeded: list[dict],
    failed: list[dict],
    profile: NormalizationProfile,
) -> dict:
    return {
        "schema": profile.batch_schema,
        "success": bool(succeeded) and not failed,
        "sourcePath": str(source),
        "sourceSha256": source_sha256,
        "succeeded": succeeded,
        "failed": failed,
    }


def failure_item(config_id: str | None, sheet_name: str | None, code: str, message: str) -> dict:
    return {
        "id": config_id,
        "sheetName": sheet_name,
        "code": code,
        "message": message,
    }
