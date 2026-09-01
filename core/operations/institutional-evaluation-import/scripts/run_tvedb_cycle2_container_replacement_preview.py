#!/usr/bin/env python3
"""Deploy the governed replacement procedure to Docker, execute it, and prove rollback."""

from __future__ import annotations

import argparse
import hashlib
import json
import os
import subprocess
import tempfile
from pathlib import Path


SCHEMA = "udb.institutional-evaluation.container-replacement-rollback.v1"
EXPECTED = {
    "total": 465,
    "active": 365,
    "inactive": 100,
    "new_active": 0,
    "new_inactive": 100,
    "old_active": 365,
    "old_inactive": 0,
    "log": 0,
    "version_sum": 465,
    "serial_sum": 465,
}
INSIDE_EXPECTED = {
    "total": 465,
    "active": 365,
    "inactive": 100,
    "new_active": 100,
    "new_inactive": 0,
    "old_active": 265,
    "old_inactive": 100,
    "log": 200,
    "version_sum": 665,
    "serial_sum": 665,
}


def sqlcmd_base(args: argparse.Namespace) -> list[str]:
    return [
        "docker",
        "exec",
        "-i",
        args.container,
        "/bin/bash",
        "-lc",
        'exec /opt/mssql-tools18/bin/sqlcmd -S localhost -U "$1" '
        '-P "$MSSQL_SA_PASSWORD" -C -d "$2" -b "${@:3}"',
        "sqlcmd",
        args.user,
        args.database,
    ]


def invoke_sqlcmd(command: list[str], *, input_text: str | None = None) -> str:
    completed = subprocess.run(
        command,
        input=input_text,
        check=False,
        capture_output=True,
        text=True,
    )
    if completed.returncode != 0:
        details = "\n".join(
            part.strip()
            for part in (completed.stdout, completed.stderr)
            if part.strip()
        )
        raise RuntimeError(f"container sqlcmd failed with exit code {completed.returncode}:\n{details}")
    return completed.stdout


def run_sql(args: argparse.Namespace, query: str) -> str:
    return invoke_sqlcmd([*sqlcmd_base(args), "-Q", query])


def deploy_procedure(args: argparse.Namespace, procedure_path: Path) -> str:
    return invoke_sqlcmd(
        [*sqlcmd_base(args), "-i", "/dev/stdin"],
        input_text=procedure_path.read_text(encoding="utf-8"),
    )


def marker_query(marker: str) -> str:
    prefix = "@" + marker.lower()
    return f"""
DECLARE {prefix}_total int, {prefix}_active int, {prefix}_inactive int,
        {prefix}_new_active int, {prefix}_new_inactive int,
        {prefix}_old_active int, {prefix}_old_inactive int, {prefix}_log int,
        {prefix}_version_sum int, {prefix}_serial_sum int;
SELECT
    {prefix}_total = COUNT(*),
    {prefix}_active = SUM(CASE WHEN active='Y' THEN 1 ELSE 0 END),
    {prefix}_inactive = SUM(CASE WHEN active='N' THEN 1 ELSE 0 END),
    {prefix}_new_active = SUM(CASE WHEN rpt_seq BETWEEN 365 AND 464 AND active='Y' THEN 1 ELSE 0 END),
    {prefix}_new_inactive = SUM(CASE WHEN rpt_seq BETWEEN 365 AND 464 AND active='N' THEN 1 ELSE 0 END),
    {prefix}_old_active = SUM(CASE WHEN rpt_seq BETWEEN 0 AND 364 AND active='Y' THEN 1 ELSE 0 END),
    {prefix}_old_inactive = SUM(CASE WHEN rpt_seq BETWEEN 0 AND 364 AND active='N' THEN 1 ELSE 0 END),
    {prefix}_version_sum = SUM(version),
    {prefix}_serial_sum = SUM(trx_user_serial_key)
FROM dbo.SIRD_INSTITUTIONAL_EVALUATION;
SELECT {prefix}_log = COUNT(*) FROM dbo.sird_institutional_evaluation_log;
PRINT CONCAT('{marker}|', {prefix}_total, '|', {prefix}_active, '|', {prefix}_inactive, '|',
             {prefix}_new_active, '|', {prefix}_new_inactive, '|', {prefix}_old_active, '|',
             {prefix}_old_inactive, '|', {prefix}_log, '|', {prefix}_version_sum, '|',
             {prefix}_serial_sum);
""".strip()


def parse_marker(stdout: str, marker: str) -> dict[str, int]:
    names = tuple(EXPECTED)
    for raw_line in stdout.splitlines():
        line = raw_line.strip()
        if not line.startswith(marker + "|"):
            continue
        values = line.split("|")[1:]
        if len(values) != len(names):
            raise ValueError(f"unexpected {marker} marker: {line}")
        return {name: int(value) for name, value in zip(names, values, strict=True)}
    raise ValueError(f"marker not found: {marker}")


def atomic_write(path: Path, content: str) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    with tempfile.NamedTemporaryFile(mode="w", encoding="utf-8", dir=path.parent, delete=False) as stream:
        stream.write(content)
        temporary = Path(stream.name)
    os.replace(temporary, path)


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--container", default="accounting-import-mssql")
    parser.add_argument("--database", default="IPWEB_ACCOUNTING_IT")
    parser.add_argument("--user", default="sa")
    parser.add_argument("--procedure", required=True, type=Path)
    parser.add_argument("--receipt", required=True, type=Path)
    parser.add_argument("--raw-output", required=True, type=Path)
    parser.add_argument("--run-label", required=True)
    args = parser.parse_args()

    if not args.procedure.is_file():
        parser.error(f"procedure file does not exist: {args.procedure}")

    deploy_stdout = deploy_procedure(args, args.procedure)
    before_stdout = run_sql(args, "SET NOCOUNT ON; " + marker_query("IE_PREVIEW_BEFORE"))
    before = parse_marker(before_stdout, "IE_PREVIEW_BEFORE")
    if before != EXPECTED:
        raise SystemExit(f"unexpected pre-preview state: {before}")

    preview_query = """
SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;
EXEC dbo.usp_SirdInstitutionalEvaluationReplaceActiveBatch
    @cnt = 100,
    @new_rpt_seq = 365,
    @cyc_seq = 2,
    @cycle_start = 113,
    @cycle_end = 117,
    @data_source = 'TVEDB',
    @patch_id = 'IE-20260831-1150626-TVEDB-CYCLE2-01-container-preview',
    @trx_user_key = 'Robot';
""" + marker_query("IE_PREVIEW_INSIDE") + """
ROLLBACK TRANSACTION;
""" + marker_query("IE_PREVIEW_AFTER")
    preview_stdout = run_sql(args, preview_query)
    inside = parse_marker(preview_stdout, "IE_PREVIEW_INSIDE")
    after = parse_marker(preview_stdout, "IE_PREVIEW_AFTER")
    success = inside == INSIDE_EXPECTED and after == EXPECTED and before == after

    raw_payload = deploy_stdout + before_stdout + preview_stdout
    atomic_write(args.raw_output, raw_payload)
    receipt = {
        "schema": SCHEMA,
        "success": success,
        "run_label": args.run_label,
        "environment": "Test",
        "container": args.container,
        "database": args.database,
        "procedure": {
            "path": args.procedure.as_posix(),
            "sha256": hashlib.sha256(args.procedure.read_bytes()).hexdigest(),
            "deployed_to_container_only": True,
        },
        "transaction": "explicit BEGIN TRANSACTION and ROLLBACK TRANSACTION",
        "before": before,
        "inside_transaction": inside,
        "after_rollback": after,
        "expected_inside_transaction": INSIDE_EXPECTED,
        "state_after_rollback_equals_before": before == after,
        "raw_output": {
            "path": args.raw_output.as_posix(),
            "size_bytes": len(raw_payload.encode("utf-8")),
            "sha256": hashlib.sha256(raw_payload.encode("utf-8")).hexdigest(),
        },
    }
    atomic_write(args.receipt, json.dumps(receipt, ensure_ascii=False, indent=2) + "\n")
    print(json.dumps(receipt, ensure_ascii=False, indent=2))
    return 0 if success else 2


if __name__ == "__main__":
    raise SystemExit(main())
