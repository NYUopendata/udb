#!/usr/bin/env python3
"""Verify institutional-evaluation MSSQL persistence in the disposable Docker database."""

from __future__ import annotations

import argparse
import hashlib
import json
import os
import re
import subprocess
import sys
import tempfile
import unicodedata
from pathlib import Path

from openpyxl import load_workbook


REPO_ROOT = Path(__file__).resolve().parents[4]
PROFILE_SCRIPTS = REPO_ROOT / "core" / "operations" / "institutional-evaluation-import" / "scripts"
if str(PROFILE_SCRIPTS) not in sys.path:
    sys.path.insert(0, str(PROFILE_SCRIPTS))

import prepare_tvedb_cycle2_1150626 as profile  # noqa: E402


SCHEMA = "udb.institutional-evaluation.container-mssql-acceptance.v1"
OUTPUT_COLUMNS = (
    "RPT_SEQ",
    "INSTITUTIONAL_EVALUATION_KEY",
    "VERSION",
    "CYCLE_START",
    "CYCLE_END",
    "CYCLE_SEQ",
    "DATA_SOURCE",
    "UNIVERSITY_KEY",
    "CATEGORY",
    "VALUE",
    "HAVE_DATA",
    "ACTIVE",
    "TRX_DATE",
    "TRX_USER_KEY",
    "TRX_USER_SERIAL_KEY",
    "NAME",
)
SEMANTIC_COLUMNS = tuple(column for column in OUTPUT_COLUMNS if column != "TRX_DATE")


class VerificationError(ValueError):
    pass


def evidence_path(path: Path) -> str:
    try:
        return path.relative_to(REPO_ROOT).as_posix()
    except ValueError:
        return path.as_posix()


def run_sqlcmd(args: argparse.Namespace, query: str) -> list[str]:
    command = [
        "docker",
        "exec",
        args.container,
        "/bin/bash",
        "-lc",
        'exec /opt/mssql-tools18/bin/sqlcmd -S localhost -U "$1" '
        '-P "$MSSQL_SA_PASSWORD" -C -d "$2" -b "${@:3}"',
        "sqlcmd",
        args.user,
        args.database,
        "-h",
        "-1",
        "-W",
        "-s",
        "\t",
        "-Q",
        query,
    ]
    completed = subprocess.run(command, check=False, capture_output=True, text=True)
    if completed.returncode != 0:
        details = "\n".join(
            part.strip()
            for part in (completed.stdout, completed.stderr)
            if part.strip()
        )
        raise VerificationError(
            f"container sqlcmd failed with exit code {completed.returncode}:\n{details}"
        )
    return [
        line.strip()
        for line in completed.stdout.splitlines()
        if line.strip() and not line.strip().startswith("(")
    ]


def parse_rows(lines: list[str], columns: tuple[str, ...], scope: str) -> list[dict[str, str]]:
    result: list[dict[str, str]] = []
    for line in lines:
        values = line.split("\t")
        if len(values) != len(columns):
            raise VerificationError(f"unexpected {scope} column count: {len(values)} in {line!r}")
        result.append(dict(zip(columns, values, strict=True)))
    return result


def read_import_rows(path: Path, sheet_name: str) -> list[dict[str, str]]:
    if not path.is_file():
        raise VerificationError(f"import workbook not found: {path}")
    workbook = load_workbook(path, read_only=True, data_only=True)
    if sheet_name not in workbook.sheetnames:
        raise VerificationError(f"worksheet not found: {sheet_name}")
    worksheet = workbook[sheet_name]
    rows = list(worksheet.iter_rows(values_only=True))
    if not rows:
        raise VerificationError("import worksheet is empty")
    headers = tuple(str(value or "").strip() for value in rows[0])
    expected_headers = ("週期", "起", "迄", "學校代碼", "學校名稱", "項目", "值")
    if headers[: len(expected_headers)] != expected_headers:
        raise VerificationError(f"unexpected import headers: {headers}")

    result: list[dict[str, str]] = []
    for row_number, values in enumerate(rows[1:], start=2):
        cells = ["" if value is None else str(value).strip() for value in values[:7]]
        if not any(cells):
            continue
        if len(cells) != 7 or any(not value for value in cells):
            raise VerificationError(f"incomplete import row {row_number}: {cells}")
        code = profile.normalized_code(cells[3])
        result.append(
            {
                "cycle_seq": cells[0],
                "cycle_start": cells[1],
                "cycle_end": cells[2],
                "university_id": code,
                "name": cells[4],
                "category": cells[5],
                "value": cells[6],
                "source_row_number": str(row_number),
            }
        )
    if len(result) != 100:
        raise VerificationError(f"expected 100 import rows, got {len(result)}")
    return result


def read_university_map(args: argparse.Namespace) -> dict[str, str]:
    query = """
SET NOCOUNT ON;
SELECT UNIVERSITY_ID, UNIVERSITY_KEY
FROM dbo.SYS_B_UNIVERSITY
WHERE ACTIVE = 'Y' AND ISNULL(IS_OLD, 'N') <> 'Y'
ORDER BY UNIVERSITY_ID;
""".strip()
    rows = parse_rows(run_sqlcmd(args, query), ("UNIVERSITY_ID", "UNIVERSITY_KEY"), "university-map")
    return {row["UNIVERSITY_ID"]: row["UNIVERSITY_KEY"] for row in rows}


def expected_new_rows(
    import_rows: list[dict[str, str]],
    university_map: dict[str, str],
    first_rpt_seq: int,
    sequence_start: int,
) -> list[dict[str, str]]:
    result: list[dict[str, str]] = []
    for index, source in enumerate(import_rows):
        university_key = university_map.get(source["university_id"], "")
        if not university_key:
            raise VerificationError(f"university id not resolved in container: {source['university_id']}")
        result.append(
            {
                "RPT_SEQ": str(first_rpt_seq + index),
                "INSTITUTIONAL_EVALUATION_KEY": f"{sequence_start + index + 1:012X}",
                "VERSION": "1",
                "CYCLE_START": source["cycle_start"],
                "CYCLE_END": source["cycle_end"],
                "CYCLE_SEQ": source["cycle_seq"],
                "DATA_SOURCE": "TVEDB",
                "UNIVERSITY_KEY": university_key,
                "CATEGORY": source["category"],
                "VALUE": source["value"],
                "HAVE_DATA": "Y",
                "ACTIVE": "N",
                "TRX_DATE": "<runtime>",
                "TRX_USER_KEY": "Robot",
                "TRX_USER_SERIAL_KEY": "1",
                "NAME": source["name"],
                "SOURCE_ROW_NUMBER": source["source_row_number"],
            }
        )
    return result


def expected_baseline_rows(path: Path) -> list[dict[str, str]]:
    if profile.sha256(path) != profile.BASELINE_SHA256:
        raise VerificationError("baseline workbook SHA-256 does not match governed profile")
    schools = profile.read_school_rows(path)
    result: list[dict[str, str]] = []
    rpt_seq = 0
    for school in schools:
        values = school["values"]
        if not isinstance(values, tuple):
            raise VerificationError(f"unexpected baseline values for {school['code']}")
        for category, value in zip(profile.CATEGORIES, values, strict=True):
            result.append(
                {
                    "RPT_SEQ": str(rpt_seq),
                    "INSTITUTIONAL_EVALUATION_KEY": f"B{rpt_seq:011X}",
                    "VERSION": "1",
                    "CYCLE_START": "113",
                    "CYCLE_END": "117",
                    "CYCLE_SEQ": "2",
                    "DATA_SOURCE": "TVEDB",
                    "UNIVERSITY_KEY": f"UT-{school['code']}",
                    "CATEGORY": category,
                    "VALUE": str(value),
                    "HAVE_DATA": "Y",
                    "ACTIVE": "Y",
                    "TRX_DATE": "2026/08/31 00:00:00",
                    "TRX_USER_KEY": "Robot",
                    "TRX_USER_SERIAL_KEY": "1",
                    "NAME": unicodedata.normalize("NFKC", str(school["name"])),
                }
            )
            rpt_seq += 1
    return result


def read_database_rows(args: argparse.Namespace, first_rpt_seq: int, last_rpt_seq: int) -> list[dict[str, str]]:
    query = f"""
SET NOCOUNT ON;
SELECT
  CONVERT(varchar(20), rpt_seq), institutional_evaluation_key,
  CONVERT(varchar(20), version), CONVERT(varchar(20), cycle_start),
  CONVERT(varchar(20), cycle_end), CONVERT(varchar(20), cycle_seq),
  data_source, university_key, category, value, have_data, active,
  trx_date, trx_user_key, CONVERT(varchar(20), trx_user_serial_key), ISNULL(name, '')
FROM dbo.SIRD_INSTITUTIONAL_EVALUATION
WHERE rpt_seq BETWEEN {first_rpt_seq} AND {last_rpt_seq}
ORDER BY rpt_seq;
""".strip()
    return parse_rows(run_sqlcmd(args, query), OUTPUT_COLUMNS, "institutional-evaluation")


def read_stats(args: argparse.Namespace) -> dict[str, int]:
    query = """
SET NOCOUNT ON;
SELECT
  COUNT(*),
  SUM(CASE WHEN active='Y' THEN 1 ELSE 0 END),
  SUM(CASE WHEN active='N' THEN 1 ELSE 0 END),
  COUNT(DISTINCT university_key),
  ISNULL(MIN(rpt_seq), -1),
  ISNULL(MAX(rpt_seq), -1),
  (SELECT COUNT(*) FROM dbo.sird_institutional_evaluation_log),
  (SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT')
FROM dbo.SIRD_INSTITUTIONAL_EVALUATION;
""".strip()
    rows = parse_rows(
        run_sqlcmd(args, query),
        ("total", "active", "inactive", "universities", "min_rpt", "max_rpt", "log", "sequence"),
        "aggregate",
    )
    if len(rows) != 1:
        raise VerificationError(f"expected one aggregate row, got {len(rows)}")
    return {key: int(value) for key, value in rows[0].items()}


def read_identity(args: argparse.Namespace) -> dict[str, str]:
    query = """
SET NOCOUNT ON;
SELECT CONVERT(nvarchar(128), SERVERPROPERTY('ServerName')), DB_NAME(),
       CONVERT(nvarchar(128), DATABASEPROPERTYEX(DB_NAME(), 'Collation')),
       CONVERT(nvarchar(128), SERVERPROPERTY('ProductVersion'));
""".strip()
    rows = parse_rows(run_sqlcmd(args, query), ("server", "database", "collation", "product_version"), "identity")
    if len(rows) != 1:
        raise VerificationError(f"expected one identity row, got {len(rows)}")
    return rows[0]


def row_digest(rows: list[dict[str, str]]) -> str:
    projected = [{column: row[column] for column in SEMANTIC_COLUMNS} for row in rows]
    canonical = json.dumps(projected, ensure_ascii=False, sort_keys=True, separators=(",", ":"))
    return hashlib.sha256(canonical.encode("utf-8")).hexdigest()


def compare_rows(
    scope: str,
    expected: list[dict[str, str]],
    actual: list[dict[str, str]],
    mismatches: list[dict[str, object]],
) -> None:
    if len(expected) != len(actual):
        mismatches.append({"scope": scope, "kind": "row_count", "expected": len(expected), "actual": len(actual)})
    for index, expected_row in enumerate(expected):
        if index >= len(actual):
            break
        actual_row = actual[index]
        for column in SEMANTIC_COLUMNS:
            if expected_row[column] != actual_row[column]:
                mismatches.append(
                    {
                        "scope": scope,
                        "kind": "cell",
                        "row_index": index,
                        "column": column,
                        "expected": expected_row[column],
                        "actual": actual_row[column],
                    }
                )
        if not re.fullmatch(r"\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}", actual_row["TRX_DATE"]):
            mismatches.append(
                {"scope": scope, "kind": "trx_date_format", "row_index": index, "actual": actual_row["TRX_DATE"]}
            )


def verify(args: argparse.Namespace) -> dict[str, object]:
    source_path = Path(args.xlsx).resolve()
    baseline_path = Path(args.baseline_xlsx).resolve()
    if profile.sha256(source_path) != args.expected_xlsx_sha256:
        raise VerificationError("import workbook SHA-256 does not match the acceptance request")

    import_rows = read_import_rows(source_path, args.sheet)
    university_map = read_university_map(args)
    expected_new = expected_new_rows(import_rows, university_map, args.first_rpt_seq, args.sequence_start)
    expected_old = expected_baseline_rows(baseline_path)
    actual_old = read_database_rows(args, 0, args.first_rpt_seq - 1)
    actual_new = read_database_rows(args, args.first_rpt_seq, args.first_rpt_seq + len(expected_new) - 1)
    stats = read_stats(args)
    identity = read_identity(args)
    mismatches: list[dict[str, object]] = []

    compare_rows("baseline", expected_old, actual_old, mismatches)
    compare_rows("inserted", expected_new, actual_new, mismatches)

    expected_stats = {
        "total": 465,
        "active": 365,
        "inactive": 100,
        "universities": 73,
        "min_rpt": 0,
        "max_rpt": 464,
        "log": 0,
        "sequence": args.sequence_start + 100,
    }
    for key, expected_value in expected_stats.items():
        if stats[key] != expected_value:
            mismatches.append(
                {"scope": "aggregate", "field": key, "expected": expected_value, "actual": stats[key]}
            )

    if identity["database"] != args.database:
        mismatches.append(
            {"scope": "identity", "field": "database", "expected": args.database, "actual": identity["database"]}
        )
    if identity["collation"] != "Chinese_Taiwan_Stroke_CI_AS":
        mismatches.append(
            {
                "scope": "identity",
                "field": "collation",
                "expected": "Chinese_Taiwan_Stroke_CI_AS",
                "actual": identity["collation"],
            }
        )

    return {
        "schema": SCHEMA,
        "success": not mismatches,
        "environment": "Test",
        "container": args.container,
        "database_identity": identity,
        "source": {
            "path": evidence_path(source_path),
            "sha256": args.expected_xlsx_sha256,
            "rows": len(import_rows),
        },
        "baseline": {
            "path": evidence_path(baseline_path),
            "sha256": profile.BASELINE_SHA256,
            "expected_rows": len(expected_old),
            "database_rows": len(actual_old),
            "semantic_sha256": row_digest(actual_old),
        },
        "inserted": {
            "expected_rows": len(expected_new),
            "database_rows": len(actual_new),
            "rpt_seq_start": args.first_rpt_seq,
            "rpt_seq_end": args.first_rpt_seq + len(expected_new) - 1,
            "semantic_sha256": row_digest(actual_new),
        },
        "database_stats": stats,
        "mismatches": mismatches,
    }


def main(argv: list[str] | None = None) -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--xlsx", required=True)
    parser.add_argument("--baseline-xlsx", required=True)
    parser.add_argument("--expected-xlsx-sha256", required=True)
    parser.add_argument("--sheet", default="校務評鑑")
    parser.add_argument("--container", default="accounting-import-mssql")
    parser.add_argument("--database", default="IPWEB_ACCOUNTING_IT")
    parser.add_argument("--user", default="sa")
    parser.add_argument("--first-rpt-seq", type=int, default=365)
    parser.add_argument("--sequence-start", type=int, default=0)
    parser.add_argument("--output", help="Optional JSON receipt path.")
    args = parser.parse_args(argv)

    try:
        result = verify(args)
    except (VerificationError, ValueError, OSError, subprocess.CalledProcessError) as exc:
        message = str(exc)
        if isinstance(exc, subprocess.CalledProcessError):
            message = (exc.stderr or exc.stdout or str(exc)).strip()
        result = {
            "schema": SCHEMA,
            "success": False,
            "environment": "Test",
            "container": args.container,
            "database": args.database,
            "mismatches": [{"scope": "verifier", "message": message}],
        }

    payload = json.dumps(result, ensure_ascii=False, indent=2, sort_keys=True) + "\n"
    if args.output:
        output_path = Path(args.output)
        output_path.parent.mkdir(parents=True, exist_ok=True)
        with tempfile.NamedTemporaryFile(mode="w", encoding="utf-8", dir=output_path.parent, delete=False) as stream:
            stream.write(payload)
            temporary = Path(stream.name)
        os.replace(temporary, output_path)
    print(payload, end="")
    return 0 if result["success"] else 2


if __name__ == "__main__":
    raise SystemExit(main())
