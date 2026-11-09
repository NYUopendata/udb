from __future__ import annotations

import argparse
import json
import shutil
import subprocess
import sys
import tempfile
import zipfile
from pathlib import Path
from xml.etree import ElementTree as ET

from ._artifacts import create_batch_result, failure_item, write_normalized_artifacts
from ._config import find_matching_rules, load_config
from ._models import NormalizationError, NormalizationProfile
from ._normalization import normalize_with_rule
from ._readiness import evaluate_input_contract
from ._openxml import read_cell_facts, read_merged_cell_ranges, read_sheet_matrix, read_workbook
from ._text import safe_name, sha256_file


ACCOUNTING_PROFILE = NormalizationProfile(
    parser_description="Normalize accounting Excel sheets from JSON header mappings.",
    config_schema="ipweb.accounting.normalization-config.v1",
    batch_schema="ipweb.accounting.normalization-batch-result.v1",
    manifest_schema="ipweb.accounting.normalized-sheet.v2",
    validation_schema="ipweb.accounting.normalization-validation.v1",
)

STUDENT_PROFILE = NormalizationProfile(
    parser_description="Normalize student Excel sheets from JSON header mappings.",
    config_schema="ipweb.student.normalization-config.v1",
    batch_schema="ipweb.student.normalization-batch-result.v1",
    manifest_schema="ipweb.student.normalized-sheet.v1",
    validation_schema="ipweb.student.normalization-validation.v1",
)


TEACHER_PROFILE = NormalizationProfile(
    parser_description="Normalize teacher Excel sheets from JSON header mappings.",
    config_schema="ipweb.teacher.normalization-config.v1",
    batch_schema="ipweb.teacher.normalization-batch-result.v1",
    manifest_schema="ipweb.teacher.normalized-sheet.v1",
    validation_schema="ipweb.teacher.normalization-validation.v1",
)


SCHOOL_PROFILE = NormalizationProfile(
    parser_description="Normalize school Excel sheets from JSON header mappings.",
    config_schema="ipweb.school.normalization-config.v1",
    batch_schema="ipweb.school.normalization-batch-result.v1",
    manifest_schema="ipweb.school.normalized-sheet.v1",
    validation_schema="ipweb.school.normalization-validation.v1",
)

RESEARCH_PROFILE = NormalizationProfile(
    parser_description="Normalize research Excel sheets from JSON header mappings.",
    config_schema="ipweb.research.normalization-config.v1",
    batch_schema="ipweb.research.normalization-batch-result.v1",
    manifest_schema="ipweb.research.normalized-sheet.v1",
    validation_schema="ipweb.research.normalization-validation.v1",
)

PROFILES_BY_SCHEMA = {
    profile.config_schema: profile for profile in (ACCOUNTING_PROFILE, STUDENT_PROFILE, TEACHER_PROFILE, SCHOOL_PROFILE, RESEARCH_PROFILE)
}


def profile_from_config(path: Path) -> NormalizationProfile:
    payload = json.loads(path.read_text(encoding="utf-8"))
    schema = payload.get("schema") if isinstance(payload, dict) else None
    if not isinstance(schema, str) or schema not in PROFILES_BY_SCHEMA:
        raise ValueError("unsupported normalization config schema")
    return PROFILES_BY_SCHEMA[schema]


def main(argv: list[str]) -> int:
    parser = argparse.ArgumentParser(description="Normalize Excel sheets using the contract selected by the JSON config schema.")
    parser.add_argument("--source", required=True, help="Source .xlsx or .xls path.")
    parser.add_argument("--config", required=True, help="Header mapping JSON path.")
    parser.add_argument("--out", required=True, help="External artifact output directory.")
    parser.add_argument("--mapping-id", help="Optional exact mapping ID; required only when matching mappings are ambiguous.")
    parser.add_argument("--require-input-contract", action="store_true",
                        help="Exit non-zero unless every normalized mapping declares and passes targetRequirements.")
    args = parser.parse_args(argv)

    source = Path(args.source).expanduser().resolve()
    config_path = Path(args.config).expanduser().resolve()
    out_dir = Path(args.out).expanduser().resolve()
    if not source.exists():
        print(f"source file not found: {source}", file=sys.stderr)
        return 2
    if not config_path.exists():
        print(f"config file not found: {config_path}", file=sys.stderr)
        return 2

    try:
        profile = profile_from_config(config_path)
        config = load_config(config_path, profile.config_schema)
    except (OSError, KeyError, ValueError, zipfile.BadZipFile, ET.ParseError) as exc:
        print(f"normalization failed: {exc}", file=sys.stderr)
        return 2

    source_hash_before = sha256_file(source)
    config_hash = sha256_file(config_path)
    try:
        matching_rules = find_matching_rules(config, source.name, args.mapping_id)
    except NormalizationError as exc:
        batch = create_batch_result(source, source_hash_before, [],
                                    [failure_item(args.mapping_id, None, exc.code, exc.message)], profile)
        print(json.dumps(batch, ensure_ascii=False))
        return 2
    if not matching_rules:
        batch = create_batch_result(
            source,
            source_hash_before,
            [],
            [
                failure_item(
                    config_id=None,
                    sheet_name=None,
                    code="NoMatchingConfig",
                    message=f"No config mapping matched source file '{source.name}'.",
                )
            ],
            profile,
        )
        print(json.dumps(batch, ensure_ascii=False))
        return 2

    out_dir.mkdir(parents=True, exist_ok=True)
    succeeded: list[dict] = []
    failed: list[dict] = []
    try:
        with tempfile.TemporaryDirectory(prefix="workbook-normalization-") as temporary_directory:
            read_source, source_conversion = prepare_read_source(source, out_dir, Path(temporary_directory))
            sheets = read_workbook(read_source)
            for rule in matching_rules:
                if rule.sheet_name not in sheets:
                    failed.append(failure_item(rule.id, rule.sheet_name, "SheetNotFound", f"Sheet '{rule.sheet_name}' was not found."))
                    continue

                try:
                    matrix = read_sheet_matrix(read_source, sheets[rule.sheet_name])
                    merged_ranges = read_merged_cell_ranges(read_source, sheets[rule.sheet_name])
                    if rule.projection is not None or rule.unpivot is not None or rule.physical_projection is not None:
                        for raw_path in [Path(args.source).expanduser().absolute(), Path(args.config).expanduser().absolute(), Path(args.out).expanduser().absolute()]:
                            if any(part.is_symlink() for part in (raw_path, *raw_path.parents)):
                                raise NormalizationError("SymlinkNotAllowed", "Projection paths must not use symlinks.")
                    from ._openxml import read_physical_row_numbers
                    row_numbers = read_physical_row_numbers(read_source, sheets[rule.sheet_name]) if (rule.physical_projection is not None and rule.physical_projection.get("rowInventoryPolicy") == "physical-rows") or (rule.projection is not None and rule.projection.get("ledgerPolicy") == "all-physical-cells-v1") else None
                    normalized = normalize_with_rule(matrix, rule, merged_ranges, read_cell_facts(read_source, sheets[rule.sheet_name]) if rule.projection is not None or rule.unpivot is not None or rule.physical_projection is not None else None, row_numbers)
                    input_contract = evaluate_input_contract(normalized, rule)
                    if rule.projection is not None and rule.projection.get("ledgerPolicy") == "all-physical-cells-v1":
                        normalized.projection_metadata['scopeExcluded'] = [dict(sheetName=name, sourceSha256=source_hash_before, reason='not-selected-worksheet') for name in sheets if name != rule.sheet_name]
                    provenance = None
                    if profile != ACCOUNTING_PROFILE or normalized.projection_metadata is not None:
                        payload = json.loads(config_path.read_text(encoding="utf-8"))
                        provenance = dict(configPath=str(config_path), configSha256=sha256_file(config_path), configMapping=next(m for m in payload["mappings"] if m["id"] == rule.id))
                    succeeded.append(write_normalized_artifacts(source, out_dir, profile, rule, normalized, source_hash_before, provenance=provenance,
                                                               config_sha256=config_hash, source_conversion=source_conversion,
                                                               input_contract=input_contract))
                except NormalizationError as exc:
                    failed.append(failure_item(rule.id, rule.sheet_name, exc.code, exc.message))
                except (KeyError, ValueError, zipfile.BadZipFile, ET.ParseError) as exc:
                    failed.append(failure_item(rule.id, rule.sheet_name, "NormalizationFailed", str(exc)))
    except (OSError, ValueError, subprocess.TimeoutExpired, zipfile.BadZipFile, ET.ParseError) as exc:
        print(f"normalization failed: {exc}", file=sys.stderr)
        return 2

    batch = create_batch_result(source, sha256_file(source), succeeded, failed, profile)
    print(json.dumps(batch, ensure_ascii=False))
    if failed:
        return 3
    if args.require_input_contract and any(item.get("inputContractStatus") != "passed" for item in succeeded):
        return 4
    return 0


def prepare_read_source(source: Path, out_dir: Path, temporary_directory: Path) -> tuple[Path, dict | None]:
    if source.suffix.lower() == ".xlsx":
        return source, None
    if source.suffix.lower() != ".xls":
        raise ValueError("unsupported source workbook format")
    command = [
        "libreoffice",
        f"-env:UserInstallation={(temporary_directory / 'lo-profile').as_uri()}",
        "--headless", "--convert-to", "xlsx", "--outdir", str(temporary_directory), str(source),
    ]
    result = subprocess.run(command, capture_output=True, text=True, timeout=180, check=False)
    converted = temporary_directory / f"{source.stem}.xlsx"
    if result.returncode != 0 or not converted.is_file():
        raise ValueError("XLS conversion failed")
    version = subprocess.run(["libreoffice", "--version"], capture_output=True, text=True, timeout=15, check=False)
    if version.returncode != 0 or not version.stdout.strip():
        raise ValueError("LibreOffice version unavailable")
    converted_artifact = out_dir / f"{safe_name(source.stem)}-{sha256_file(source)[:12]}.source-converted.xlsx"
    shutil.copyfile(converted, converted_artifact)
    return converted_artifact, {
        "kind": "libreoffice_xls_to_xlsx",
        "toolVersion": version.stdout.strip(),
        "convertedPath": str(converted_artifact),
        "convertedSha256": sha256_file(converted_artifact),
    }
