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
from ._openxml import read_merged_cell_ranges, read_sheet_matrix, read_workbook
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


PROFILES_BY_SCHEMA = {
    profile.config_schema: profile for profile in (ACCOUNTING_PROFILE, STUDENT_PROFILE, TEACHER_PROFILE)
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

    out_dir.mkdir(parents=True, exist_ok=True)
    source_hash_before = sha256_file(source)
    config_hash = sha256_file(config_path)
    matching_rules = find_matching_rules(config, source.name)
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
                    normalized = normalize_with_rule(matrix, rule, merged_ranges)
                    succeeded.append(write_normalized_artifacts(source, out_dir, profile, rule, normalized,
                                                               source_hash_before, config_hash,
                                                               source_conversion=source_conversion))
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
