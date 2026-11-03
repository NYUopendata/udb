"""Check isolated SQL rows against independently checked CLI JSON, in identity order."""
from __future__ import annotations

import argparse
from decimal import Decimal
from hashlib import sha256
import json
from pathlib import Path
import re
import pymssql

from verify_json import COLS

DB = "IPWEB_TEACHER_CLASS_HOUR_20261008"
ROW_COUNTS = {"TVEDB": 30429, "HEDB": 51253}


def connect(config: Path):
    text = json.loads(config.read_text())["ConnectionStrings"]["Opendata"]
    values = {k.strip().lower(): v.strip() for k, v in (part.split("=", 1) for part in text.split(";") if "=" in part)}
    host, port = values["server"].split(",", 1)
    assert (host, port, values.get("database", values.get("initial catalog"))) == ("127.0.0.1", "14349", DB)
    return pymssql.connect(server=host, port=int(port), user=values["user id"], password=values["password"], database=DB)


def verify(config: Path, previews: list[Path]) -> dict:
    expected = {json.loads(p.read_text(), parse_float=Decimal)["dataSource"]: json.loads(p.read_text(), parse_float=Decimal)["rows"] for p in previews}
    assert set(expected) == set(ROW_COUNTS)
    assert {k: len(v) for k, v in expected.items()} == ROW_COUNTS
    conn = connect(config)
    cursor = conn.cursor()
    cursor.execute("SELECT DB_NAME(), COUNT(*) FROM dbo.SIRD_TEACHER_STATISTICS")
    catalog, total = cursor.fetchone()
    assert catalog == DB and total == sum(ROW_COUNTS.values())
    cursor.execute("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'")
    sequence = cursor.fetchone()[0]
    assert sequence == total
    cursor.execute("SELECT * FROM dbo.SIRD_TEACHER_STATISTICS ORDER BY RPT_SEQ")
    assert tuple(c[0] for c in cursor.description) == COLS
    counts = {key: 0 for key in ROW_COUNTS}
    mismatches = []
    expected_digest, actual_digest = sha256(), sha256()
    dates = {key: set() for key in ROW_COUNTS}
    previous = 0
    for row in cursor:
        actual = dict(zip(COLS, row, strict=True))
        source = actual["DATA_SOURCE"]
        assert source in counts and counts[source] < ROW_COUNTS[source]
        index = counts[source]
        preview = expected[source][index]
        counts[source] += 1
        identity = actual["RPT_SEQ"]
        assert identity == previous + 1, (identity, previous)
        previous = identity
        assert actual["TEACHER_KEY"] == f"{identity:012X}"
        date = actual["TRX_DATE"]
        assert isinstance(date, str) and re.fullmatch(r"\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}", date)
        dates[source].add(date)
        for key in COLS:
            if key in ("RPT_SEQ", "TEACHER_KEY", "TRX_DATE"):
                continue
            a, b = actual[key], preview["columns"][key]
            if a != b and len(mismatches) < 20:
                mismatches.append({"source": source, "originalRow": preview["originalRowNumber"], "column": key})
        def canonical(key: str, value):
            return str(Decimal(value).normalize()) if key == "CLASS_HOUR" else str(value)
        expected_line = json.dumps([source, preview["originalRowNumber"], *[canonical(k, preview["columns"][k]) for k in COLS if k not in ("RPT_SEQ", "TEACHER_KEY", "TRX_DATE")]], ensure_ascii=False, separators=(",", ":"))
        actual_line = json.dumps([source, preview["originalRowNumber"], *[canonical(k, actual[k]) for k in COLS if k not in ("RPT_SEQ", "TEACHER_KEY", "TRX_DATE")]], ensure_ascii=False, separators=(",", ":"))
        expected_digest.update((expected_line + "\n").encode())
        actual_digest.update((actual_line + "\n").encode())
    assert counts == ROW_COUNTS
    assert not mismatches, mismatches
    assert expected_digest.hexdigest() == actual_digest.hexdigest()
    conn.close()
    return {"schema": "ipweb.teacher.class-hour.isolated-sql-parity.v1", "catalog": catalog,
            "counts": counts, "total": total, "staticComparedCells": total * (len(COLS) - 3),
            "mismatchCount": 0, "identityFirst": 1, "identityLast": previous, "identityGapCount": 0,
            "teacherKeySequenceValue": sequence, "teacherKeysMatchIdentityOrdinal": True,
            "trxDateFormatsValid": True, "trxDateDistinctPerSource": {k: len(v) for k, v in dates.items()},
            "expectedStaticDigest": expected_digest.hexdigest(), "actualStaticDigest": actual_digest.hexdigest(),
            "databaseScope": "isolated local copy; no production writes"}


if __name__ == "__main__":
    p = argparse.ArgumentParser()
    p.add_argument("config", type=Path)
    p.add_argument("tvedb_preview", type=Path)
    p.add_argument("hedb_preview", type=Path)
    a = p.parse_args()
    print(json.dumps(verify(a.config, [a.tvedb_preview, a.hedb_preview]), ensure_ascii=False, indent=2))
