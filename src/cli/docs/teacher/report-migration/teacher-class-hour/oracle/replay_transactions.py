"""Verify duplicate rejection and isolated SQL rollback/retry without resetting data."""
from __future__ import annotations

import argparse
from hashlib import sha256
import json
from pathlib import Path
import subprocess

from verify_sql import connect


def state(config: Path) -> dict:
    conn = connect(config)
    cursor = conn.cursor()
    cursor.execute("SELECT * FROM dbo.SIRD_TEACHER_STATISTICS ORDER BY RPT_SEQ")
    names = [c[0] for c in cursor.description]
    digest = sha256()
    count = 0
    for row in cursor:
        digest.update(json.dumps([str(v) if v is not None else None for v in row], ensure_ascii=False, separators=(",", ":")).encode())
        digest.update(b"\n")
        count += 1
    cursor.execute("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'")
    sequence = cursor.fetchone()[0]
    conn.close()
    return {"rows": count, "columnCount": len(names), "allRowsSha256": digest.hexdigest(), "sequence": sequence}


def run_cli(cli: Path, config: Path, kind: str, flat: Path, manifest: Path) -> dict:
    assert (config / "appsettings.local.json").exists()
    proc = subprocess.run(["dotnet", str(cli), "teacher-class-hour", "import", "--source", kind,
                           "--file", str(flat), "--manifest", str(manifest), "--target", "mssql"],
                          cwd=config, text=True, capture_output=True, check=False)
    assert not proc.stderr, "Unexpected CLI stderr"
    body = json.loads(proc.stdout)
    return {"exit": proc.returncode, "stdout": body}


def duplicate(cli: Path, config: Path, sources: list[tuple[str, Path, Path]]) -> dict:
    before = state(config / "appsettings.local.json")
    assert before["rows"] == 81682
    trials = []
    for kind, flat, manifest in sources:
        result = run_cli(cli, config, kind, flat, manifest)
        assert result["exit"] == 2 and result["stdout"]["code"] == "TeacherClassHourImportFailed"
        assert "already exists" in result["stdout"]["message"]
        after = state(config / "appsettings.local.json")
        assert after == before
        trials.append({"source": kind, "exit": result["exit"], "errorCode": result["stdout"]["code"],
                       "reason": "existing batch", "previousRowsAndSequenceUnchanged": True})
    return {"schema": "ipweb.teacher.class-hour.duplicate-replay.v1", "before": before,
            "attempts": trials, "after": state(config / "appsettings.local.json"), "resetBetweenAttempts": False}


if __name__ == "__main__":
    p = argparse.ArgumentParser()
    p.add_argument("cli", type=Path)
    p.add_argument("config", type=Path)
    p.add_argument("tvedb_flat", type=Path)
    p.add_argument("tvedb_manifest", type=Path)
    p.add_argument("hedb_flat", type=Path)
    p.add_argument("hedb_manifest", type=Path)
    a = p.parse_args()
    print(json.dumps(duplicate(a.cli, a.config, [("tvedb", a.tvedb_flat, a.tvedb_manifest),
                                              ("hedb", a.hedb_flat, a.hedb_manifest)]), ensure_ascii=False, indent=2))
