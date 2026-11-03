"""Real isolated SQL replay of duplicate batch after report-master key rotation."""
from __future__ import annotations

import argparse
import json
from pathlib import Path

from replay_transactions import run_cli, state
from verify_sql import connect


def verify(cli: Path, config_folder: Path, flat: Path, manifest: Path) -> dict:
    config = config_folder / "appsettings.local.json"
    before = state(config)
    assert before["rows"] == 81682
    conn = connect(config)
    cursor = conn.cursor()
    cursor.execute("SELECT RPT_MST_KEY FROM SYS_RPT_MST WHERE [YEAR]='114' AND SEMESTER='1' AND ACTIVE='Y'")
    masters = [r[0] for r in cursor.fetchall()]
    assert len(masters) == 1
    old = masters[0]
    rotated = "ZZ0000000001"
    cursor.execute("SELECT COUNT(*) FROM SYS_RPT_MST WHERE RPT_MST_KEY=%s", (rotated,))
    assert cursor.fetchone()[0] == 0
    columns = ("RPT_MST_KEY", "RPT_MST_SERIAL_KEY", "YEAR", "SEMESTER", "ACTIVE", "TRX_DATE", "TRX_USER_KEY", "TRX_USER_SERIAL_KEY")
    selected = ",".join(f"[{c}]" for c in columns)
    cloned = ",".join("%s" if c == "RPT_MST_KEY" else "'Y'" if c == "ACTIVE" else f"[{c}]" for c in columns)
    try:
        cursor.execute(f"INSERT INTO SYS_RPT_MST ({selected}) SELECT {cloned} FROM SYS_RPT_MST WHERE RPT_MST_KEY=%s", (rotated, old))
        cursor.execute("UPDATE SYS_RPT_MST SET ACTIVE='N' WHERE RPT_MST_KEY=%s", (old,))
        conn.commit()
        cursor.execute("SELECT COUNT(*) FROM SIRD_TEACHER_STATISTICS WHERE RPT_MST_KEY=%s AND DATA_SOURCE='TVEDB'", (rotated,))
        old_key_guard_matches = cursor.fetchone()[0]
        cursor.execute("""SELECT COUNT(*) FROM SIRD_TEACHER_STATISTICS AS detail
                       JOIN SYS_RPT_MST AS master ON master.RPT_MST_KEY=detail.RPT_MST_KEY
                       WHERE master.[YEAR]='114' AND master.SEMESTER='1' AND detail.DATA_SOURCE='TVEDB'""")
        period_guard_matches = cursor.fetchone()[0]
        assert old_key_guard_matches == 0 and period_guard_matches == 30429
        result = run_cli(cli, config_folder, "tvedb", flat, manifest)
        assert result["exit"] == 2 and result["stdout"]["code"] == "TeacherClassHourImportFailed"
        assert "already exists" in result["stdout"]["message"]
        after = state(config)
        assert after == before
    finally:
        cursor.execute("DELETE FROM SYS_RPT_MST WHERE RPT_MST_KEY=%s", (rotated,))
        cursor.execute("UPDATE SYS_RPT_MST SET ACTIVE='Y' WHERE RPT_MST_KEY=%s", (old,))
        conn.commit()
        conn.close()
    return {"schema": "ipweb.teacher.class-hour.key-switch-replay.v1", "database": "IPWEB_TEACHER_CLASS_HOUR_20261008",
            "oldKeyGuardMatches": old_key_guard_matches, "periodGuardMatches": period_guard_matches,
            "inactiveOldMasterIncluded": True, "cliExit": result["exit"], "cliErrorCode": result["stdout"]["code"],
            "targetAndSequenceBefore": before, "targetAndSequenceAfter": after, "rotatedReferenceRestored": True,
            "productionWrites": 0}


if __name__ == "__main__":
    p = argparse.ArgumentParser()
    p.add_argument("cli", type=Path)
    p.add_argument("config_folder", type=Path)
    p.add_argument("flat", type=Path)
    p.add_argument("manifest", type=Path)
    a = p.parse_args()
    print(json.dumps(verify(a.cli, a.config_folder, a.flat, a.manifest), ensure_ascii=False, indent=2))
