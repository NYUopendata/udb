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



DATA_SOURCE_TAGS = {"HEDB": "高教", "TVEDB": "技專", "STAT": "統計處", "ACCOUNTING": "會計處", "MOE": "教育部"}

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
    input_contract: dict | None = None,
) -> dict:
    shared_provenance = profile.config_schema != "ipweb.accounting.normalization-config.v1"
    data_checksum = checksum_rows(normalized.data_rows)
    source_data_checksum = checksum_rows(normalized.source_data_rows)
    expected_data_checksum = checksum_rows(normalized.expected_data_rows)

    prefix = safe_name(rule.file_name_prefix)
    raw_base = "-".join(part for part in [rule.report_name, rule.sheet_name, rule.id, data_checksum[:12]] if part)
    base_name = f"{prefix}-{safe_name(raw_base)}" if prefix else safe_name(raw_base)
    # 契約 shared.data_source_resolution：設定 target.dataSource 時，檔名以來源標記開頭（已以該標記開頭則不重複），CLI 據以判斷來源。
    tag = DATA_SOURCE_TAGS.get(rule.data_source)
    if tag and not base_name.startswith(tag):
        base_name = f"{tag}-{base_name}"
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
        input_contract = input_contract or {
            "status": "unchecked",
            "declared": False,
            "requiredNonEmptyFields": [],
            "reason": "Mapping does not declare targetRequirements.",
            "fieldChecks": [],
            "issues": [],
        }
        input_contract_status = input_contract["status"]
        import_readiness = "blocked" if input_contract_status == "blocked" else "requires_cli_validation"

        source_row_mapping = row_mapping(normalized)
        column_mapping = [
            {"outputColumn": output_index + len(normalized.headers) - len(rule.headers), "outputHeader": header,
             "sourceColumn": source_index,
             "sourceHeader": rule.source_headers[-1][source_index - 1]
                 if source_index is not None and source_index <= len(rule.source_headers[-1]) else ""}
            for output_index, (header, source_index) in enumerate(
                zip(normalized.headers[-len(rule.headers):], normalized.column_mapping or []), start=1)
        ]
        for item in column_mapping:
            if item["sourceColumn"] is None:
                item["reason"] = next(entry["reason"] for entry in rule.missing_columns or [] if entry["outputColumn"] == item["outputColumn"])
        # Existing projection ledgers remain authoritative for their specialized output columns.
        if rule.physical_projection is not None:
            column_mapping = [{"outputColumn": normalized.headers.index(item["targetHeader"]) + 1,
                               "outputHeader": item["targetHeader"], "sourceColumn": item["sourceColumn"],
                               "sourceHeader": rule.source_headers[-1][item["sourceColumn"] - 1]}
                              for item in rule.physical_projection["columns"]]
        raw_source = Path(source_conversion["convertedPath"]) if source_conversion else source
        raw_matrix = read_sheet_matrix(raw_source, read_workbook(raw_source)[rule.sheet_name], materialize_merged=False)
        source_numbers = normalized.source_row_numbers or [[number] for number in (normalized.projection_metadata or {}).get("sourceRowNumbers", [])]
        width = max(len(row) for row in rule.source_headers)
        retained_numbers = sorted({number for numbers in source_numbers for number in numbers})
        original_rows = [{"sourceRowNumber": number, "sourceValues": pad_row(list(raw_matrix[number - 1]), max(width, len(raw_matrix[number - 1])))}
                         for number in retained_numbers]
        output_ledger = [{"outputRowNumber": index + 2, "sourceRows": numbers, "outputValues": values}
                         for index, (numbers, values) in enumerate(zip(source_numbers, normalized.data_rows))]


        manifest = {
            "schema": profile.manifest_schema,
            "configId": normalized.config_id,
            "configSha256": config_sha256,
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
            "outputSheet": rule.sheet_name,
            "outputFileNamePrefix": rule.file_name_prefix,
            **({"dataSource": rule.data_source} if rule.data_source in DATA_SOURCE_TAGS else {}),
            "outputReportName": rule.report_name,
            "headers": normalized.headers,
            "dataRowCount": len(normalized.data_rows),
            "dataChecksum": data_checksum,
            "expectedDataChecksum": expected_data_checksum,
            "allowedDataRowTransforms": rule.allowed_data_row_transforms or [],
            "appliedDataRowTransforms": normalized.applied_data_row_transforms,
            "sourceRowMapping": source_row_mapping,
            "normalizationSuccess": success,
            "inputContractStatus": input_contract_status,
            "inputContract": input_contract,
            "importReadiness": import_readiness,
        }
        if rule.target_table is not None:
            manifest["targetTable"] = rule.target_table

        if normalized.projection_metadata is not None:
            manifest.update(normalized.projection_metadata)
        if provenance is not None:
            manifest.update(provenance)

        report = {
            "schema": profile.validation_schema,
            "success": success,
            "normalizationSuccess": success,
            "inputContractStatus": input_contract_status,
            "inputContract": input_contract,
            "importReadiness": import_readiness,
            "checks": checks,
            "manifestPath": str(manifest_path),
        }

        if shared_provenance:
            report.update(sourcePath=str(source), sourceSha256=source_hash_after, sourceSheet=rule.sheet_name,
                      outputPath=str(output_xlsx), outputSha256=output_hash,
                      configSha256=config_sha256, sourceRowMapping=source_row_mapping,
                      columnMappings=column_mapping, isolatedRows=[], sourceDataRows=original_rows,
                      normalizedDataRows=output_ledger, valueTransformations=normalized.value_transformations or [],
                      valueConversionIssues=normalized.value_conversion_issues or [])
        if rule.skip_leading_source_rows:
            report["skippedRows"] = normalized.skipped_source_rows or []
        if source_conversion is not None:
            report["sourceConversion"] = source_conversion

        if normalized.projection_metadata is not None:
            report.update(sourcePath=str(source), sourceSheet=rule.sheet_name,
                          excludedRows=normalized.projection_metadata["excludedRows"])
            if "sourceRowLedger" in normalized.projection_metadata:
                report["sourceRowLedger"] = normalized.projection_metadata["sourceRowLedger"]

        if normalized.projection_metadata is not None:
            for key in ("sourceHeaderLedger", "sourceHeaderMergedRanges"):
                if key in normalized.projection_metadata: report[key] = normalized.projection_metadata[key]

        for artifact, payload in [(report_path, report), (manifest_path, manifest)]:
            if artifact == manifest_path and shared_provenance:
                manifest.update(validationReportPath=str(report_path), validationReportSha256=sha256_file(report_path))
                if normalized.column_mapping is not None:
                    manifest["columnMapping"] = normalized.column_mapping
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
            "normalizationSuccess": success,
            "inputContractStatus": input_contract_status,
            "importReadiness": import_readiness,
        }
        if shared_provenance:
            item.update(outputSha256=output_hash, manifestSha256=sha256_file(manifest_path),
                    validationReportSha256=sha256_file(report_path))
        return item

    except FileExistsError as exc:
        raise NormalizationError("OutputAlreadyExists", "Projection artifact was created concurrently; existing bytes preserved.") from exc
    finally:
        for handle in handles.values():
            handle.close()


def row_mapping(normalized: NormalizedSheet) -> dict:
    source_rows = normalized.source_row_numbers or [[number] for number in (normalized.projection_metadata or {}).get("sourceRowNumbers", [])]
    if len(source_rows) != len(normalized.data_rows) or not source_rows or any(
            not rows or any(not isinstance(row, int) or row < 1 for row in rows)
            for rows in source_rows):
        return {"kind": "unknown"}
    if all(rows == [source_rows[0][0] + index]
           for index, rows in enumerate(source_rows)):
        return {"kind": "contiguous", "outputStartRow": 2,
                "sourceStartRow": source_rows[0][0], "count": len(source_rows)}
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
