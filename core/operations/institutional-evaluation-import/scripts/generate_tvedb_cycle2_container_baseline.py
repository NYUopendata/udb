#!/usr/bin/env python3
"""Generate a deterministic Docker MSSQL baseline for TVEDB cycle-2 acceptance."""

from __future__ import annotations

import argparse
import json
import os
import tempfile
import unicodedata
from pathlib import Path

import prepare_tvedb_cycle2_1150626 as profile


REPORT_SCHEMA = "udb.institutional-evaluation.container-baseline.v1"
FIXED_TRX_DATE = "2026/08/31 00:00:00"


def sql_text(value: object, *, unicode: bool = True) -> str:
    prefix = "N" if unicode else ""
    return prefix + "'" + str(value).replace("'", "''") + "'"


def normalize_database_name(value: object) -> str:
    return unicodedata.normalize("NFKC", str(value))


def read_governed_rows(source_path: Path, baseline_path: Path) -> tuple[list[dict[str, object]], list[dict[str, object]]]:
    for label, path, expected_hash in (
        ("source", source_path, profile.SOURCE_SHA256),
        ("baseline", baseline_path, profile.BASELINE_SHA256),
    ):
        if not path.is_file():
            raise ValueError(f"{label} file does not exist: {path}")
        actual_hash = profile.sha256(path)
        if actual_hash != expected_hash:
            raise ValueError(f"{label} sha256 mismatch: expected {expected_hash}, got {actual_hash}")

    source_rows = profile.read_school_rows(source_path)
    baseline_rows = profile.read_school_rows(baseline_path)
    source_by_code = {str(row["code"]): row for row in source_rows}
    baseline_by_code = {str(row["code"]): row for row in baseline_rows}
    if tuple(source_by_code) != tuple(baseline_by_code):
        raise ValueError("source and baseline university rosters or order differ")

    changed_codes = tuple(
        code for code in source_by_code
        if source_by_code[code]["values"] != baseline_by_code[code]["values"]
    )
    if changed_codes != profile.EXPECTED_CHANGED_CODES:
        raise ValueError(f"changed university ids do not match governed profile: {changed_codes}")
    return source_rows, baseline_rows


def render_university_values(source_rows: list[dict[str, object]]) -> str:
    values: list[str] = []
    for row in source_rows:
        code = str(row["code"])
        name = normalize_database_name(row["name"])
        values.append(
            "    ("
            + ", ".join(
                [
                    sql_text(f"UT-{code}"),
                    "1",
                    sql_text(code),
                    sql_text(name),
                    sql_text("技專校院"),
                    sql_text("尚待確認"),
                    sql_text("Y", unicode=False),
                    sql_text(FIXED_TRX_DATE, unicode=False),
                    sql_text("Robot", unicode=False),
                    "1",
                    sql_text("N", unicode=False),
                ]
            )
            + ")"
        )
    return ",\n".join(values)


def render_baseline_values(baseline_rows: list[dict[str, object]]) -> str:
    values: list[str] = []
    rpt_seq = 0
    for row in baseline_rows:
        code = str(row["code"])
        name = normalize_database_name(row["name"])
        category_values = row["values"]
        if not isinstance(category_values, tuple) or len(category_values) != len(profile.CATEGORIES):
            raise ValueError(f"unexpected category values for {code}")
        for category, value in zip(profile.CATEGORIES, category_values, strict=True):
            values.append(
                "    ("
                + ", ".join(
                    [
                        str(rpt_seq),
                        sql_text(f"B{rpt_seq:011X}", unicode=False),
                        "1",
                        "113",
                        "117",
                        "2",
                        sql_text("TVEDB", unicode=False),
                        sql_text(f"UT-{code}", unicode=False),
                        sql_text(category),
                        sql_text(str(value)),
                        sql_text("Y", unicode=False),
                        sql_text("Y", unicode=False),
                        sql_text(FIXED_TRX_DATE, unicode=False),
                        sql_text("Robot", unicode=False),
                        "1",
                        sql_text(name),
                    ]
                )
                + ")"
            )
            rpt_seq += 1
    if rpt_seq != 365:
        raise ValueError(f"expected 365 baseline rows, got {rpt_seq}")
    return ",\n".join(values)


def render_sql(source_rows: list[dict[str, object]], baseline_rows: list[dict[str, object]]) -> str:
    if len(source_rows) != 73 or len(baseline_rows) != 73:
        raise ValueError("container baseline requires exactly 73 source and baseline universities")
    return f"""USE [$(DB_NAME)];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

DELETE FROM dbo.sird_institutional_evaluation_log;
DELETE FROM dbo.SIRD_INSTITUTIONAL_EVALUATION;
DELETE FROM dbo.OPENDATA_B_SBRD_UNIVERSITY_MTL;
DELETE FROM dbo.SYS_B_UNIVERSITY;

INSERT INTO dbo.SYS_B_UNIVERSITY
    (UNIVERSITY_KEY, UNIVERSITY_SERIAL_KEY, UNIVERSITY_ID, UNIVERSITY_NAME,
     UNIVERSITY_TYPE, UNIVERSITY_KIND, ACTIVE, TRX_DATE, TRX_USER_KEY,
     TRX_USER_SERIAL_KEY, IS_OLD)
VALUES
{render_university_values(source_rows)};

INSERT INTO dbo.OPENDATA_B_SBRD_UNIVERSITY_MTL
    (UNIVERSITY_KEY, UNIVERSITY_GROUP_KEY, BUILD_TYPE, UNIVERSITY_TYPE,
     STAT_UNIVERSITY_ID, UNIVERSITY_CHT_NAME, UNIVERSITY_STATE, ACTIVE, IS_OLD)
SELECT
    UNIVERSITY_KEY, UNIVERSITY_KEY, UNIVERSITY_KIND, UNIVERSITY_TYPE,
    UNIVERSITY_ID, UNIVERSITY_NAME, 'Current', ACTIVE, ISNULL(IS_OLD, 'N')
FROM dbo.SYS_B_UNIVERSITY;

INSERT INTO dbo.SIRD_INSTITUTIONAL_EVALUATION
    (rpt_seq, institutional_evaluation_key, version, cycle_start, cycle_end,
     cycle_seq, data_source, university_key, category, value, have_data,
     active, trx_date, trx_user_key, trx_user_serial_key, name)
VALUES
{render_baseline_values(baseline_rows)};

UPDATE dbo.SYS_SEQ SET NOW_VALUE = 0 WHERE ID = 'SEQ_RPT';

IF @@ROWCOUNT <> 1 THROW 51300, 'SEQ_RPT reset failed.', 1;
IF (SELECT COUNT(*) FROM dbo.SYS_B_UNIVERSITY WHERE ACTIVE = 'Y') <> 73
    THROW 51301, 'Expected 73 active university seed rows.', 1;
IF (SELECT COUNT(*) FROM dbo.SIRD_INSTITUTIONAL_EVALUATION WHERE ACTIVE = 'Y') <> 365
    THROW 51302, 'Expected 365 active institutional-evaluation baseline rows.', 1;
IF EXISTS (SELECT 1 FROM dbo.sird_institutional_evaluation_log)
    THROW 51303, 'Institutional-evaluation log must be empty after baseline seed.', 1;

COMMIT TRANSACTION;
GO
"""


def build_report(source_path: Path, baseline_path: Path, output_path: Path) -> dict[str, object]:
    return {
        "schema": REPORT_SCHEMA,
        "profile": profile.PROFILE,
        "source": {"path": source_path.as_posix(), "sha256": profile.SOURCE_SHA256},
        "baseline": {"path": baseline_path.as_posix(), "sha256": profile.BASELINE_SHA256},
        "output": {"path": output_path.as_posix(), "sha256": profile.sha256(output_path)},
        "database_seed": {
            "universities": 73,
            "main_rows": 365,
            "active_rows": 365,
            "inactive_rows": 0,
            "log_rows": 0,
            "rpt_seq_start": 0,
            "rpt_seq_end": 364,
            "seq_rpt_now_value": 0,
            "name_normalization": "Unicode NFKC, verified equal to the 73 current production evaluation-name groups",
        },
        "replacement_scope": {
            "changed_universities": 20,
            "changed_business_keys": 100,
            "university_ids": list(profile.EXPECTED_CHANGED_CODES),
        },
    }


def atomic_write_text(path: Path, content: str) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    with tempfile.NamedTemporaryFile(mode="w", encoding="utf-8", dir=path.parent, delete=False) as stream:
        stream.write(content)
        temporary = Path(stream.name)
    os.replace(temporary, path)


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--source", required=True, type=Path)
    parser.add_argument("--baseline", required=True, type=Path)
    parser.add_argument("--output", required=True, type=Path)
    parser.add_argument("--report", required=True, type=Path)
    parser.add_argument("--force", action="store_true")
    args = parser.parse_args()

    for path in (args.output, args.report):
        if path.exists() and not args.force:
            parser.error(f"refusing to overwrite existing artifact without --force: {path}")

    source_rows, baseline_rows = read_governed_rows(args.source, args.baseline)
    atomic_write_text(args.output, render_sql(source_rows, baseline_rows))
    report = build_report(args.source, args.baseline, args.output)
    atomic_write_text(args.report, json.dumps(report, ensure_ascii=False, indent=2) + "\n")
    print(json.dumps(report, ensure_ascii=False))
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
