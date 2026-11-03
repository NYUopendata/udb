"""Use a second local DB to inject a real BulkCopy CHECK failure, then retry."""
from __future__ import annotations

from decimal import Decimal
from hashlib import sha256
import json
from pathlib import Path
import re
import subprocess
import sys
import pymssql

from verify_json import COLS

DB = "IPWEB_TEACHER_CLASS_HOUR_ROLLBACK_20261008"
MAIN = "IPWEB_TEACHER_CLASS_HOUR_20261008"


def connect(config: Path):
    text = json.loads(config.read_text())["ConnectionStrings"]["Opendata"]
    values = {k.strip().lower(): v.strip() for k, v in (part.split("=", 1) for part in text.split(";") if "=" in part)}
    host, port = values["server"].split(",", 1)
    assert (host, port, values.get("database", values.get("initial catalog"))) == ("127.0.0.1", "14349", DB)
    return pymssql.connect(server=host, port=int(port), user=values["user id"], password=values["password"], database=DB, autocommit=True)


def rows_state(conn):
    cur = conn.cursor()
    cur.execute("SELECT * FROM dbo.SIRD_TEACHER_STATISTICS ORDER BY RPT_SEQ")
    digest = sha256()
    n = 0
    for row in cur:
        digest.update((json.dumps([str(x) if x is not None else None for x in row], ensure_ascii=False, separators=(",", ":")) + "\n").encode())
        n += 1
    cur.execute("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'")
    return {"rows": n, "rowSha256": digest.hexdigest(), "sequence": cur.fetchone()[0]}


def cli_run(cli: Path, cwd: Path, flat: Path, manifest: Path) -> tuple[int, dict]:
    proc = subprocess.run(["dotnet", str(cli), "teacher-class-hour", "import", "--source", "tvedb",
                           "--file", str(flat), "--manifest", str(manifest), "--target", "mssql"],
                          cwd=cwd, text=True, capture_output=True, check=False)
    assert not proc.stderr
    return proc.returncode, json.loads(proc.stdout)


def main(cli: Path, folder: Path, flat: Path, manifest: Path, preview_path: Path) -> dict:
    conn = connect(folder / "appsettings.local.json")
    cur = conn.cursor()
    cur.execute("SELECT COUNT(*) FROM dbo.SIRD_TEACHER_STATISTICS")
    assert cur.fetchone()[0] == 0, "Refuse to reset an existing rollback run"
    selected = ", ".join(f"[{k}]" for k in COLS if k != "RPT_SEQ")
    values = ", ".join("'FFFFFFFFFFFF'" if k == "TEACHER_KEY" else "'SENTINEL'" if k == "DATA_SOURCE"
                       else "'SOP_SENTINEL'" if k in ("NAME", "EXTERNAL_TEACHER_ID") else f"[{k}]"
                       for k in COLS if k != "RPT_SEQ")
    cur.execute(f"INSERT INTO dbo.SIRD_TEACHER_STATISTICS ({selected}) SELECT TOP 1 {values} FROM [{MAIN}].dbo.SIRD_TEACHER_STATISTICS ORDER BY RPT_SEQ")
    baseline = rows_state(conn)
    assert baseline["rows"] == 1 and baseline["sequence"] == 0
    cur.execute("ALTER TABLE dbo.SIRD_TEACHER_STATISTICS ADD CONSTRAINT CK_TeacherClassHour_InjectFailure CHECK (CLASS_HOUR <= 20)")
    failed_exit, failed = cli_run(cli, folder, flat, manifest)
    assert failed_exit == 2 and failed["code"] == "TeacherClassHourImportFailed"
    assert "CK_TeacherClassHour_InjectFailure" in failed["message"]
    after_failure = rows_state(conn)
    assert after_failure == baseline, "Rows or business sequence changed after failed SQL transaction"
    cur.execute("ALTER TABLE dbo.SIRD_TEACHER_STATISTICS DROP CONSTRAINT CK_TeacherClassHour_InjectFailure")
    retry_exit, retry = cli_run(cli, folder, flat, manifest)
    assert retry_exit == 0 and retry["success"] and retry["writtenRowCount"] == 30429
    after_retry = rows_state(conn)
    assert after_retry["rows"] == 30430 and after_retry["sequence"] == 30429
    cur.execute("SELECT * FROM dbo.SIRD_TEACHER_STATISTICS WHERE DATA_SOURCE='SENTINEL'")
    sentinel = cur.fetchone()
    assert sentinel and sentinel[7] == "SOP_SENTINEL"
    preview = json.loads(preview_path.read_text(), parse_float=Decimal)["rows"]
    cur.execute("SELECT * FROM dbo.SIRD_TEACHER_STATISTICS WHERE DATA_SOURCE='TVEDB' ORDER BY RPT_SEQ")
    assert tuple(c[0] for c in cur.description) == COLS
    n = 0
    gaps = 0
    last_identity = 0
    mismatches = []
    for sql_row in cur:
        row = dict(zip(COLS, sql_row, strict=True))
        expected = preview[n]["columns"]
        for key in COLS:
            if key in ("RPT_SEQ", "TEACHER_KEY", "TRX_DATE"):
                continue
            if row[key] != expected[key] and len(mismatches) < 20:
                mismatches.append({"originalRow": preview[n]["originalRowNumber"], "column": key})
        n += 1
        assert row["TEACHER_KEY"] == f"{n:012X}"
        assert re.fullmatch(r"\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}", row["TRX_DATE"])
        gaps += row["RPT_SEQ"] - last_identity - 1 if last_identity else 0
        last_identity = row["RPT_SEQ"]
    assert n == 30429 and not mismatches
    conn.close()
    return {"schema": "ipweb.teacher.class-hour.rollback-retry.v1", "database": DB,
            "injection": "real SQL CHECK(CLASS_HOUR<=20), first source value >20 at original row 51; SqlBulkCopy checks constraints",
            "baseline": baseline, "failureExit": failed_exit, "failureCode": failed["code"],
            "failureReason": "injected SQL CHECK constraint", "afterFailure": after_failure,
            "retryExit": retry_exit, "retryWrittenRows": retry["writtenRowCount"],
            "afterRetry": after_retry, "sentinelUnchanged": True, "retryStaticMismatchCount": 0,
            "retryStaticComparedCells": n * (len(COLS) - 3), "retryTeacherKeysSequential": True,
            "retryIdentityLast": last_identity, "retryIdentityInternalGaps": gaps,
            "identityGapPolicy": "Database identity values consumed by failed transaction need not be restored.",
            "resetBetweenFailureAndRetry": False, "productionWrites": 0}


if __name__ == "__main__":
    assert len(sys.argv) == 6
    print(json.dumps(main(*[Path(x) for x in sys.argv[1:]]), ensure_ascii=False, indent=2))
