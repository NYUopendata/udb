from __future__ import annotations

import json
import re
from decimal import Decimal, InvalidOperation
from pathlib import Path

from ._models import NormalizationError, NormalizationRule
from ._text import normalize_header


KNOWN_DATA_ROW_TRANSFORMS = {"materializeMergedCells", "mergePairedResultExplanationRows", "prependTargetYear", "skipBlankSpacerRows", "skipLeadingSourceRows"}


def load_config(path: Path, expected_schema: str) -> list[NormalizationRule]:
    payload = json.loads(path.read_text(encoding="utf-8"))
    if payload.get("schema") != expected_schema:
        raise ValueError("unsupported normalization config schema")

    mappings = payload.get("mappings")
    if not isinstance(mappings, list) or not mappings:
        raise ValueError("normalization config requires non-empty mappings")

    rules: list[NormalizationRule] = []
    ids: set[str] = set()
    for index, mapping in enumerate(mappings):
        config_id = str(mapping.get("id") or "").strip()
        file_name_pattern = str(mapping.get("fileNamePattern") or "").strip()
        sheet_name = str(mapping.get("sheetName") or "")
        source_headers = mapping.get("sourceHeaders")
        headers = mapping.get("headers")
        column_mapping = mapping.get("columnMapping")
        target_requirements = mapping.get("targetRequirements")
        required_non_empty_fields = None
        stop_before = mapping.get("stopBefore", ["統計說明", "備註", "資料來源"])

        if not config_id:
            raise ValueError(f"mapping[{index}] requires id")
        if config_id in ids:
            raise ValueError(f"duplicate mapping id: {config_id}")
        ids.add(config_id)
        exclusive_group = mapping.get("exclusiveGroup")
        if "exclusiveGroup" in mapping and (not isinstance(exclusive_group, str) or not exclusive_group.strip()):
            raise ValueError(f"mapping[{index}] exclusiveGroup must be a non-empty string")
        if not file_name_pattern:
            raise ValueError(f"mapping[{index}] requires fileNamePattern")
        if not sheet_name.strip():
            raise ValueError(f"mapping[{index}] requires sheetName")
        if not isinstance(source_headers, list) or not source_headers:
            raise ValueError(f"mapping[{index}] requires non-empty sourceHeaders")
        if not all(is_valid_header_row(row) for row in source_headers) or not any(header.strip() for row in source_headers for header in row):
            raise ValueError(f"mapping[{index}] sourceHeaders must be non-empty string arrays")
        if not isinstance(headers, list) or not headers or not all(isinstance(header, str) and header.strip() for header in headers):
            raise ValueError(f"mapping[{index}] requires non-empty string headers")
        if "targetRequirements" in mapping:
            if not isinstance(target_requirements, dict) or set(target_requirements) != {"requiredNonEmptyFields"}:
                raise ValueError(f"mapping[{index}] targetRequirements must declare requiredNonEmptyFields")
            declared_fields = target_requirements.get("requiredNonEmptyFields")
            if (not isinstance(declared_fields, list) or not declared_fields
                    or not all(isinstance(field, str) and field.strip() for field in declared_fields)):
                raise ValueError(f"mapping[{index}] targetRequirements.requiredNonEmptyFields must be a non-empty string array")
            required_non_empty_fields = [normalize_header(field) for field in declared_fields]
            if len(set(required_non_empty_fields)) != len(required_non_empty_fields):
                raise ValueError(f"mapping[{index}] targetRequirements.requiredNonEmptyFields must be unique")
        missing_columns = mapping.get("missingColumns", [])
        if column_mapping is not None and (
            not isinstance(column_mapping, list) or len(column_mapping) != len(headers)
            or any(value is not None and (type(value) is not int or value < 1) for value in column_mapping)
            or len(set(value for value in column_mapping if value is not None)) != sum(value is not None for value in column_mapping)
        ):
            raise ValueError(f"mapping[{index}] columnMapping requires distinct positive source columns or declared nulls")
        if not isinstance(missing_columns, list) or any(
            not isinstance(item, dict) or set(item) != {"outputColumn", "reason"}
            or type(item["outputColumn"]) is not int or not 1 <= item["outputColumn"] <= len(headers)
            or not isinstance(item["reason"], str) or not item["reason"].strip() for item in missing_columns
        ):
            raise ValueError(f"mapping[{index}] missingColumns requires outputColumn and reason only")
        missing_numbers = [item["outputColumn"] for item in missing_columns]
        if len(set(missing_numbers)) != len(missing_numbers) or set(missing_numbers) != {
            position for position, value in enumerate(column_mapping or [], 1) if value is None
        }:
            raise ValueError(f"mapping[{index}] missingColumns must exactly declare every null mapping")
        if (column_mapping is not None or missing_columns or mapping.get("valueTransforms")) and any(
            mapping.get(key) is not None for key in ("projection", "unpivot", "physicalProjection")
        ):
            raise ValueError("Plain column/value mapping cannot be combined with another projection mode")
        if not isinstance(stop_before, list) or not all(isinstance(value, str) and value.strip() for value in stop_before):
            raise ValueError(f"mapping[{index}] stopBefore must be string array")

        target = mapping.get("target") or {}
        year_type = str(target.get("yearType") or "N/A").strip()
        data_source = str(target.get("dataSource") or "N/A").strip()
        raw_year = target.get("year")
        year = int(raw_year) if raw_year is not None else None
        output = mapping.get("output") or {}
        if not isinstance(output, dict):
            raise ValueError(f"mapping[{index}] output must be object")
        data_row_policy = mapping.get("dataRowPolicy") or {}
        if not isinstance(data_row_policy, dict):
            raise ValueError(f"mapping[{index}] dataRowPolicy must be object")
        value_transforms = mapping.get("valueTransforms", [])
        if not isinstance(value_transforms, list):
            raise ValueError(f"mapping[{index}] valueTransforms must be array")
        assigned_columns: set[int] = set()
        for transform in value_transforms:
            if not isinstance(transform, dict) or transform.get("operation") not in {"scaleDecimal", "mapText"}:
                raise ValueError(f"mapping[{index}] unsupported value transform")
            columns = transform.get("outputColumns")
            if not isinstance(columns, list) or not columns or any(
                type(column) is not int or column < 1 or column > len(headers) for column in columns
            ) or len(set(columns)) != len(columns) or assigned_columns.intersection(columns):
                raise ValueError(f"mapping[{index}] value transform columns must be distinct valid output columns")
            assigned_columns.update(columns)
            if transform["operation"] == "mapText":
                aliases = transform.get("mapping")
                if set(transform) != {"operation", "outputColumns", "mapping", "unmapped", "reason"} \
                        or not isinstance(aliases, dict) or not aliases \
                        or any(not isinstance(key, str) or not key or not isinstance(value, str)
                               or re.fullmatch(r"[+-]?[0-9]+(?:[.,][0-9]+)?", value) for key, value in aliases.items()) \
                        or transform.get("unmapped") != "preserve" \
                        or not isinstance(transform.get("reason"), str) or not transform["reason"].strip():
                    raise ValueError(f"mapping[{index}] mapText requires explicit textual aliases, preserve and reason; numeric defaults are forbidden")
                if any((column_mapping or list(range(1, len(headers) + 1)))[column - 1] is None for column in columns):
                    raise ValueError("Missing source columns cannot have value transforms")
                continue
            if not isinstance(transform.get("sourceScale"), str) or not transform["sourceScale"].strip() \
                    or not isinstance(transform.get("targetScale"), str) or not transform["targetScale"].strip():
                raise ValueError(f"mapping[{index}] value transform requires explicit source and target scales")
            try:
                factor = Decimal(str(transform["factor"]))
            except (KeyError, InvalidOperation):
                raise ValueError(f"mapping[{index}] value transform factor must be decimal") from None
            if not factor.is_finite() or factor <= 0:
                raise ValueError(f"mapping[{index}] value transform factor must be positive finite decimal")
            if type(transform.get("decimalPlaces")) is not int or not 0 <= transform["decimalPlaces"] <= 8 \
                    or transform.get("rounding") != "halfAwayFromZero" \
                    or transform.get("integerInputFormat") != "integer" \
                    or transform.get("fractionalInputFormat") != "fixedScale" \
                    or transform.get("invalid") != "preserveAndReport":
                raise ValueError(f"mapping[{index}] value transform formatting policy unsupported")

        file_name_prefix = str(output.get("fileNamePrefix") or default_file_name_prefix(year_type, data_source)).strip()
        report_name = str(output.get("reportName") or target.get("titleZh") or sheet_name or config_id).strip()
        allowed_data_row_transforms = data_row_policy.get("allowedTransforms", [])
        skip_leading_source_rows = data_row_policy.get("skipLeadingRows", 0)
        if type(skip_leading_source_rows) is not int or skip_leading_source_rows < 0:
            raise ValueError(f"mapping[{index}] dataRowPolicy.skipLeadingRows must be nonnegative integer")

        if not report_name:
            raise ValueError(f"mapping[{index}] output.reportName must be non-empty")
        if not isinstance(allowed_data_row_transforms, list) or not all(
            isinstance(value, str) and value.strip() for value in allowed_data_row_transforms
        ):
            raise ValueError(f"mapping[{index}] dataRowPolicy.allowedTransforms must be string array")
        unknown_transforms = sorted(set(allowed_data_row_transforms) - KNOWN_DATA_ROW_TRANSFORMS)
        if unknown_transforms:
            raise ValueError(f"mapping[{index}] dataRowPolicy.allowedTransforms contains unsupported transforms: {unknown_transforms}")

        if sum(mapping.get(k) is not None for k in ("projection", "unpivot", "physicalProjection")) > 1:
            raise ValueError("projection, unpivot and physicalProjection are mutually exclusive")
        re.compile(file_name_pattern)
        rules.append(
            NormalizationRule(
                config_id,
                file_name_pattern,
                sheet_name,
                [[normalize_header(header) for header in row] for row in source_headers],
                [normalize_header(header) for header in headers],
                [value.strip() for value in stop_before],
                file_name_prefix,
                report_name,
                [value.strip() for value in allowed_data_row_transforms],
                year_type,
                data_source,
                year,
                projection=mapping.get("projection"),
                unpivot=mapping.get("unpivot"),
                physical_projection=mapping.get("physicalProjection"),
                exclusive_group=exclusive_group.strip() if exclusive_group is not None else None,
                column_mapping=column_mapping,
                value_transforms=value_transforms,
                skip_leading_source_rows=skip_leading_source_rows,
                required_non_empty_fields=required_non_empty_fields,
                target_table=str(target.get("table") or "").strip() or None,
                missing_columns=missing_columns,
            )
        )

    return rules


def find_matching_rules(config: list[NormalizationRule], source_file_name: str,
                        mapping_id: str | None = None) -> list[NormalizationRule]:
    if mapping_id is not None:
        selected = next((rule for rule in config if rule.id == mapping_id), None)
        if selected is None:
            raise NormalizationError("UnknownMappingId", f"Unknown mapping ID '{mapping_id}'.")
        if not re.search(selected.file_name_pattern, source_file_name):
            raise NormalizationError("MappingFileNameMismatch", f"Mapping '{mapping_id}' does not match source file '{source_file_name}'.")
        return [selected]

    matching = [rule for rule in config if re.search(rule.file_name_pattern, source_file_name)]
    groups: dict[tuple[str, str], list[str]] = {}
    for rule in matching:
        groups.setdefault(("sheet", rule.sheet_name), []).append(rule.id)
        if rule.exclusive_group is not None:
            groups.setdefault(("exclusive", rule.exclusive_group), []).append(rule.id)
    conflicts = {id for ids in groups.values() if len(ids) > 1 for id in ids}
    if conflicts:
        candidates = ", ".join(rule.id for rule in matching if rule.id in conflicts)
        raise NormalizationError("AmbiguousMapping", f"Source '{source_file_name}' has mutually exclusive mappings; specify --mapping-id: {candidates}")
    return matching


def is_valid_header_row(row: object) -> bool:
    return (
        isinstance(row, list)
        and bool(row)
        and all(isinstance(header, str) for header in row)
    )


def default_file_name_prefix(year_type: str, data_source: str) -> str:
    year_type_prefix = {"SY": "私立學校", "FY": "公立學校"}.get(year_type, "")
    data_source_prefix = {"ACCOUNTING": "會計處"}.get(data_source, "")
    return "-".join(part for part in [year_type_prefix, data_source_prefix] if part)
