#!/usr/bin/env python3
"""Verify school17 teacher-teaching-ratio MSSQL persistence against a JSON write-plan artifact."""

from __future__ import annotations

import argparse
import json
import os
import subprocess
import sys
from decimal import Decimal, InvalidOperation
from pathlib import Path


SCHEMA = "ipweb.school.teacher-teaching-ratio.mssql-acceptance.v1"

RATIO_COLUMNS = [
    "RPT_SEQ",
    "SERIAL_NUMBER",
    "ID",
    "DATA_SOURCE",
    "PERIOD_KEY",
    "UNIVERSITY_KEY",
    "FULL_TIME_TEACHER_TEACHING_RATIO",
    "PART_TIME_TEACHER_TEACHING_RATIO",
    "ACTIVE",
    "TRX_DATE",
    "TRX_USER",
    "TRX_USER_SERIAL_KEY",
]

ALLOCATION_COLUMNS = [
    "RPT_SEQ",
    "SERIAL_NUMBER",
    "TEACHER_COURSE_ID",
    "TEACHER_TYPE",
    "COURSE_TYPE",
    "ALLOCATION",
    "ACTIVE",
    "TRX_DATE",
    "TRX_USER",
    "TRX_USER_SERIAL_KEY",
]

RATIO_NUMERIC_COLUMNS = [
    "FULL_TIME_TEACHER_TEACHING_RATIO",
    "PART_TIME_TEACHER_TEACHING_RATIO",
]

ALLOCATION_NUMERIC_COLUMNS = [
    "ALLOCATION",
]


class VerificationError(ValueError):
    pass


def main(argv: list[str]) -> int:
    parser = argparse.ArgumentParser(description="Verify school17 teacher-teaching-ratio MSSQL persistence.")
    parser.add_argument("--artifact", required=True, help="JSON artifact path produced by the JSON pipeline.")
    parser.add_argument("--container", default="accounting-import-mssql", help="Docker MSSQL container name.")
    parser.add_argument("--database", default="IPWEB_SCHOOL17_ACCEPTANCE_IT", help="MSSQL database name.")
    parser.add_argument("--user", default="sa", help="MSSQL user.")
    parser.add_argument(
        "--password",
        default=os.environ.get("MSSQL_SA_PASSWORD"),
        help="MSSQL credential value.",
    )
    args = parser.parse_args(argv)

    try:
        if not args.password:
            raise VerificationError("MSSQL credential value requires --password or MSSQL_SA_PASSWORD.")

        artifact_path = Path(args.artifact).expanduser().resolve()
        ratio_expected, allocation_expected = read_expected_rows(artifact_path)
        ratio_actual = read_ratio_rows(args)
        allocation_actual = read_allocation_rows(args)
        result = compare(ratio_expected, allocation_expected, ratio_actual, allocation_actual, str(artifact_path))
    except (
        VerificationError,
        FileNotFoundError,
        json.JSONDecodeError,
        subprocess.CalledProcessError,
        ValueError,
    ) as exc:
        message = str(exc)
        if isinstance(exc, subprocess.CalledProcessError):
            message = (exc.stderr or exc.stdout or str(exc)).strip()
        result = {
            "schema": SCHEMA,
            "success": False,
            "artifactPath": args.artifact,
            "providerOnlyColumns": ["TRX_DATE"],
            "primaryRowCount": {"artifact": 0, "database": 0},
            "detailRowCount": {"artifact": 0, "database": 0},
            "numericSums": {},
            "mismatches": [
                {
                    "scope": "verifier",
                    "message": message,
                }
            ],
        }

    print(json.dumps(result, ensure_ascii=False, indent=2, sort_keys=True))
    return 0 if result["success"] else 2


def read_expected_rows(path: Path) -> tuple[list[dict[str, object]], list[dict[str, object]]]:
    if not path.exists():
        raise FileNotFoundError(f"artifact not found: {path}")

    document = json.loads(path.read_text(encoding="utf-8"))
    write_plan = document.get("writePlan")
    if not isinstance(write_plan, dict):
        raise VerificationError("artifact does not contain writePlan")

    ratio_rows_raw = write_plan.get("ratioRows")
    allocation_rows_raw = write_plan.get("allocationRows")
    if not isinstance(ratio_rows_raw, list) or not isinstance(allocation_rows_raw, list):
        raise VerificationError("artifact writePlan is missing ratioRows or allocationRows")

    ratio_rows = [
        {
            "RPT_SEQ": str(row["rptSeq"]),
            "SERIAL_NUMBER": str(row["serialNumber"]),
            "ID": str(row["id"]),
            "DATA_SOURCE": str(row["dataSource"]),
            "PERIOD_KEY": str(row["periodKey"]),
            "UNIVERSITY_KEY": str(row["universityKey"]),
            "FULL_TIME_TEACHER_TEACHING_RATIO": Decimal(str(row["fullTimeTeacherTeachingRatio"])),
            "PART_TIME_TEACHER_TEACHING_RATIO": Decimal(str(row["partTimeTeacherTeachingRatio"])),
            "ACTIVE": str(row["active"]),
            "TRX_USER": str(row["transactionUser"]),
            "TRX_USER_SERIAL_KEY": str(row["transactionUserSerialKey"]),
        }
        for row in ratio_rows_raw
    ]

    allocation_rows = [
        {
            "RPT_SEQ": str(row["rptSeq"]),
            "SERIAL_NUMBER": str(row["serialNumber"]),
            "TEACHER_COURSE_ID": str(row["teacherCourseId"]),
            "TEACHER_TYPE": str(row["teacherType"]),
            "COURSE_TYPE": str(row["courseType"]),
            "ALLOCATION": Decimal(str(row["allocation"])),
            "ACTIVE": str(row["active"]),
            "TRX_USER": str(row["transactionUser"]),
            "TRX_USER_SERIAL_KEY": str(row["transactionUserSerialKey"]),
        }
        for row in allocation_rows_raw
    ]

    return ratio_rows, allocation_rows


def compare(
    ratio_expected: list[dict[str, object]],
    allocation_expected: list[dict[str, object]],
    ratio_actual: list[dict[str, str]],
    allocation_actual: list[dict[str, str]],
    artifact_path: str,
) -> dict:
    mismatches: list[dict[str, object]] = []

    if len(ratio_actual) != len(ratio_expected):
        mismatches.append(
            {
                "scope": "row_count",
                "table": "SIRD_REGULAR_ADJUNCT_TEACHER_RATIO",
                "expected": len(ratio_expected),
                "actual": len(ratio_actual),
            }
        )

    if len(allocation_actual) != len(allocation_expected):
        mismatches.append(
            {
                "scope": "row_count",
                "table": "SIRD_REGULAR_COURSE_TEACHING_ALLOCATION",
                "expected": len(allocation_expected),
                "actual": len(allocation_actual),
            }
        )

    compare_rows(
        expected_rows=ratio_expected,
        actual_rows=ratio_actual,
        columns=RATIO_COLUMNS,
        numeric_columns=RATIO_NUMERIC_COLUMNS,
        provider_only_columns={"TRX_DATE"},
        table_name="SIRD_REGULAR_ADJUNCT_TEACHER_RATIO",
        mismatches=mismatches,
    )
    compare_rows(
        expected_rows=allocation_expected,
        actual_rows=allocation_actual,
        columns=ALLOCATION_COLUMNS,
        numeric_columns=ALLOCATION_NUMERIC_COLUMNS,
        provider_only_columns={"TRX_DATE"},
        table_name="SIRD_REGULAR_COURSE_TEACHING_ALLOCATION",
        mismatches=mismatches,
    )

    numeric_sums = {
        "SIRD_REGULAR_ADJUNCT_TEACHER_RATIO.FULL_TIME_TEACHER_TEACHING_RATIO": build_numeric_sum(
            ratio_expected,
            ratio_actual,
            "FULL_TIME_TEACHER_TEACHING_RATIO",
        ),
        "SIRD_REGULAR_ADJUNCT_TEACHER_RATIO.PART_TIME_TEACHER_TEACHING_RATIO": build_numeric_sum(
            ratio_expected,
            ratio_actual,
            "PART_TIME_TEACHER_TEACHING_RATIO",
        ),
        "SIRD_REGULAR_COURSE_TEACHING_ALLOCATION.ALLOCATION": build_numeric_sum(
            allocation_expected,
            allocation_actual,
            "ALLOCATION",
        ),
    }

    for key, value in numeric_sums.items():
        if not value["matched"]:
            mismatches.append(
                {
                    "scope": "numeric_sum",
                    "column": key,
                    "expected": value["artifact"],
                    "actual": value["database"],
                }
            )

    return {
        "schema": SCHEMA,
        "success": not mismatches,
        "artifactPath": artifact_path,
        "providerOnlyColumns": ["TRX_DATE"],
        "primaryRowCount": {
            "artifact": len(ratio_expected),
            "database": len(ratio_actual),
        },
        "detailRowCount": {
            "artifact": len(allocation_expected),
            "database": len(allocation_actual),
        },
        "numericSums": numeric_sums,
        "mismatches": mismatches,
    }


def compare_rows(
    expected_rows: list[dict[str, object]],
    actual_rows: list[dict[str, str]],
    columns: list[str],
    numeric_columns: list[str],
    provider_only_columns: set[str],
    table_name: str,
    mismatches: list[dict[str, object]],
) -> None:
    for row_index, expected in enumerate(expected_rows):
        if row_index >= len(actual_rows):
            break

        actual = actual_rows[row_index]
        for column in columns:
            if column in provider_only_columns:
                if not actual.get(column, "").strip():
                    mismatches.append(
                        {
                            "scope": "provider_column",
                            "table": table_name,
                            "rowIndex": row_index,
                            "column": column,
                            "message": "provider-only column is empty",
                        }
                    )
                continue

            if column in numeric_columns:
                expected_decimal = expected[column]
                if not isinstance(expected_decimal, Decimal):
                    raise VerificationError(f"expected Decimal for {table_name}.{column}")
                actual_decimal = parse_database_decimal(actual.get(column, ""), table_name, column, row_index)
                if expected_decimal != actual_decimal:
                    mismatches.append(
                        {
                            "scope": "cell",
                            "table": table_name,
                            "rowIndex": row_index,
                            "column": column,
                            "expected": format_decimal(expected_decimal),
                            "actual": format_decimal(actual_decimal),
                        }
                    )
                continue

            expected_value = str(expected[column])
            actual_value = actual.get(column, "")
            if expected_value != actual_value:
                mismatches.append(
                    {
                        "scope": "cell",
                        "table": table_name,
                        "rowIndex": row_index,
                        "column": column,
                        "expected": expected_value,
                        "actual": actual_value,
                    }
                )


def build_numeric_sum(
    expected_rows: list[dict[str, object]],
    actual_rows: list[dict[str, str]],
    column: str,
) -> dict[str, object]:
    expected_sum = sum((as_decimal(row[column]) for row in expected_rows), Decimal("0"))
    actual_sum = sum((as_decimal(row[column]) for row in actual_rows), Decimal("0"))
    return {
        "artifact": format_decimal(expected_sum),
        "database": format_decimal(actual_sum),
        "matched": expected_sum == actual_sum,
    }


def as_decimal(value: object) -> Decimal:
    if isinstance(value, Decimal):
        return value
    return Decimal(str(value))


def format_decimal(value: Decimal) -> str:
    if value == value.to_integral():
        return str(value.quantize(Decimal("1")))
    return format(value.normalize(), "f")


def parse_database_decimal(value: str, table_name: str, column: str, row_index: int) -> Decimal:
    try:
        return Decimal(value)
    except InvalidOperation as exc:
        raise VerificationError(
            f"invalid database decimal row {row_index} column {table_name}.{column}: {value!r}"
        ) from exc


def read_ratio_rows(args: argparse.Namespace) -> list[dict[str, str]]:
    query = """
SET NOCOUNT ON;
SELECT
  CAST(rpt_seq AS varchar(20)),
  CAST(serial_number AS varchar(20)),
  id,
  data_source,
  period_key,
  university_key,
  CONVERT(varchar(80), CAST(full_time_teacher_teaching_ratio AS decimal(38,2))),
  CONVERT(varchar(80), CAST(part_time_teacher_teaching_ratio AS decimal(38,2))),
  active,
  trx_date,
  trx_user,
  CAST(trx_user_serial_key AS varchar(20))
FROM dbo.SIRD_REGULAR_ADJUNCT_TEACHER_RATIO
ORDER BY rpt_seq, serial_number, id;
""".strip()
    return read_rows(args, query, RATIO_COLUMNS, "ratio")


def read_allocation_rows(args: argparse.Namespace) -> list[dict[str, str]]:
    query = """
SET NOCOUNT ON;
SELECT
  CAST(rpt_seq AS varchar(20)),
  CAST(serial_number AS varchar(20)),
  teacher_course_id,
  teacher_type,
  course_type,
  CAST(allocation AS varchar(20)),
  active,
  trx_date,
  trx_user,
  CAST(trx_user_serial_key AS varchar(20))
FROM dbo.SIRD_REGULAR_COURSE_TEACHING_ALLOCATION
ORDER BY rpt_seq, serial_number, teacher_course_id, teacher_type, course_type;
""".strip()
    return read_rows(args, query, ALLOCATION_COLUMNS, "allocation")


def read_rows(
    args: argparse.Namespace,
    query: str,
    columns: list[str],
    row_type: str,
) -> list[dict[str, str]]:
    rows: list[dict[str, str]] = []
    for line in run_sqlcmd(args, query):
        values = line.split("\t")
        if len(values) != len(columns):
            raise VerificationError(
                f"unexpected {row_type} query column count: {len(values)} in {line!r}"
            )
        rows.append(dict(zip(columns, values, strict=True)))
    return rows


def run_sqlcmd(args: argparse.Namespace, query: str) -> list[str]:
    command = [
        "docker",
        "exec",
        args.container,
        "/opt/mssql-tools18/bin/sqlcmd",
        "-S",
        "localhost",
        "-U",
        args.user,
        "-P",
        args.password,
        "-C",
        "-d",
        args.database,
        "-h",
        "-1",
        "-W",
        "-s",
        "\t",
        "-Q",
        query,
    ]
    completed = subprocess.run(command, check=True, capture_output=True, text=True)
    return [
        line.strip()
        for line in completed.stdout.splitlines()
        if line.strip() and not line.strip().startswith("(")
    ]


if __name__ == "__main__":
    raise SystemExit(main(sys.argv[1:]))
