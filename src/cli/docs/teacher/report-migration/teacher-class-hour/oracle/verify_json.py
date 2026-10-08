"""Compare every CLI JSON target cell with an independently read original workbook."""
from __future__ import annotations

import argparse
from decimal import Decimal
from hashlib import sha256
import json
from pathlib import Path
import pymssql

from verify_raw_flat import SOURCES, raw_rows

COLS = (
    "RPT_SEQ", "TEACHER_KEY", "TEACHER_SERIAL_KEY", "RPT_MST_KEY", "DATA_SOURCE", "UNIVERSITY_KEY",
    "EXTERNAL_TEACHER_ID", "NAME", "GENDER", "BIRTH_DATE", "NATION", "POSITION", "ISCED_ID",
    "EXTERNAL_DEPARTMENT_ID", "HOST_HIRES_ID", "HOST_HIRES", "GATHERS_HIRES_ID", "GATHERS_HIRES",
    "TEACHER_KIND", "SUBJECT_CLASSIFICATION", "CONTRACT_RANK", "CONTRACT_ID", "EDU_RANK", "IN_OUT",
    "TEMPORARILY", "HIGHEST_BACKGROUND", "HIGHEST_DEPARTMENT", "HIGHEST_DEGREE", "CLASS_HOUR",
    "ELASTICITY_PAY", "STATUS", "ADJUNT_TEACHER_APPOINTMENT_STATUS", "LANGUAGE_OF_TEACHING", "QUALIFY",
    "IS_BOOK", "IS_MANAGER", "ONLY_TEACHING_DCE", "FIRST_FULL_A", "HAVE_PERMANENT_JOB", "IS_NATIVE",
    "HAVE_DATA", "ACTIVE", "TRX_DATE", "TRX_USER_KEY", "TRX_USER_SERIAL_KEY",
)


def refs(config: Path) -> tuple[dict[str, str], str]:
    conn = json.loads(config.read_text())["ConnectionStrings"]["Opendata"]
    parts = {k.strip().lower(): v.strip() for k, v in (part.split("=", 1) for part in conn.split(";") if "=" in part)}
    host, port = parts["server"].split(",", 1)
    assert host == "127.0.0.1" and port == "14349"
    db = parts.get("database", parts.get("initial catalog"))
    assert db == "IPWEB_TEACHER_CLASS_HOUR_20261008"
    connection = pymssql.connect(server=host, port=int(port), user=parts["user id"], password=parts["password"], database=db)
    cursor = connection.cursor()
    cursor.execute("SELECT UNIVERSITY_ID, UNIVERSITY_KEY, ACTIVE, IS_OLD FROM dbo.SYS_B_UNIVERSITY")
    schools = {}
    for uid, key, active, is_old in cursor.fetchall():
        if active == "Y" and is_old != "Y":
            schools.setdefault(uid.zfill(4), set()).add(key)
    assert all(len(keys) == 1 for keys in schools.values())
    lookup = {uid: next(iter(keys)) for uid, keys in schools.items()}
    cursor.execute("SELECT RPT_MST_KEY FROM dbo.SYS_RPT_MST WHERE [YEAR]='114' AND SEMESTER='1' AND ACTIVE='Y'")
    masters = [row[0] for row in cursor.fetchall()]
    assert len(masters) == 1
    connection.close()
    return lookup, masters[0]


def target(kind: str, raw: tuple[str, ...], school_key: str, master_key: str) -> dict:
    status = raw[18]
    if status in ("新任", "續聘", "續聘/再聘"):
        status = "001"
    elif status in ("留職停薪_因育嬰", "留職停薪_因進修、研究、學術交流", "留職停薪_其他因素", "留職停薪_因侍親"):
        status = "003"
    elif status in ("帶職帶薪_因進修、研究、學術交流", "帶職帶薪_其他因素"):
        status = "002"
    else:
        status = status.zfill(3)
    appointment = "-"
    if kind == "hedb":
        appointment = {"續聘/再聘": "Rehire", "再聘": "Rehire", "新聘": "Newhire"}.get(raw[19], raw[19])
    return {
        "RPT_SEQ": None, "TEACHER_KEY": None, "TEACHER_SERIAL_KEY": 1,
        "RPT_MST_KEY": master_key, "DATA_SOURCE": kind.upper(), "UNIVERSITY_KEY": school_key,
        "EXTERNAL_TEACHER_ID": raw[19] if kind == "tvedb" else "N", "NAME": raw[4],
        "GENDER": {"男": "Male", "女": "Female"}.get(raw[5], raw[5]),
        "BIRTH_DATE": "-", "NATION": raw[6],
        "POSITION": {"專任": "Full", "兼任": "Part"}.get(raw[9], raw[9]),
        "ISCED_ID": raw[10], "EXTERNAL_DEPARTMENT_ID": "N", "HOST_HIRES_ID": None,
        "HOST_HIRES": raw[11], "GATHERS_HIRES_ID": raw[12], "GATHERS_HIRES": raw[13],
        "TEACHER_KIND": raw[14], "SUBJECT_CLASSIFICATION": "-", "CONTRACT_RANK": raw[16],
        "CONTRACT_ID": "-", "EDU_RANK": "-", "IN_OUT": {"編制內": "IN", "編制外": "OUT"}[raw[8]],
        "TEMPORARILY": raw[15], "HIGHEST_BACKGROUND": "-", "HIGHEST_DEPARTMENT": "-",
        "HIGHEST_DEGREE": "-", "CLASS_HOUR": Decimal(raw[17]), "ELASTICITY_PAY": "-",
        "STATUS": status, "ADJUNT_TEACHER_APPOINTMENT_STATUS": appointment,
        "LANGUAGE_OF_TEACHING": "-", "QUALIFY": "-", "IS_BOOK": "-", "IS_MANAGER": "-",
        "ONLY_TEACHING_DCE": "-", "FIRST_FULL_A": "-", "HAVE_PERMANENT_JOB": "-", "IS_NATIVE": "-",
        "HAVE_DATA": "Y", "ACTIVE": "N", "TRX_DATE": None, "TRX_USER_KEY": "Robot", "TRX_USER_SERIAL_KEY": 1,
    }


def verify(kind: str, source: Path, preview_path: Path, config: Path) -> dict:
    source_sha = sha256(source.read_bytes()).hexdigest()
    assert source_sha == SOURCES[kind]["sha"]
    preview = json.loads(preview_path.read_text(), parse_float=Decimal)
    assert preview["sourceSha256"].lower() == source_sha
    assert preview["tableName"] == "SIRD_TEACHER_STATISTICS"
    assert preview["year"] == "114" and preview["semester"] == "1"
    assert preview["dataSource"] == kind.upper() and preview["sourceSheet"] == SOURCES[kind]["sheet"]
    rows = preview["rows"]
    assert len(rows) == SOURCES[kind]["count"]
    schools, master_key = refs(config)
    original = raw_rows(kind, source)
    for _ in range(SOURCES[kind]["first"] - 1):
        next(original)
    mismatches = []
    compared = 0
    expected_digest, actual_digest = sha256(), sha256()
    for index, (raw, row) in enumerate(zip(original, rows, strict=True)):
        number = SOURCES[kind]["first"] + index
        uid = raw[2].zfill(4)
        assert uid in schools
        expected = target(kind, raw, schools[uid], master_key)
        assert set(expected) == set(COLS) == set(row["columns"])
        assert row["originalRowNumber"] == number
        wrapper = {"universityId": uid, "universityKey": schools[uid], "rptMstKey": master_key,
                   "classHour": Decimal(raw[17]), "active": "N"}
        for key, value in wrapper.items():
            compared += 1
            if row[key] != value and len(mismatches) < 20:
                mismatches.append({"sourceRow": number, "column": key})
        for key in COLS:
            compared += 1
            if row["columns"][key] != expected[key] and len(mismatches) < 20:
                mismatches.append({"sourceRow": number, "column": key})
        stable_expected = json.dumps([number, *[str(expected[k]) for k in COLS]], ensure_ascii=False, separators=(",", ":"))
        stable_actual = json.dumps([number, *[str(row["columns"][k]) for k in COLS]], ensure_ascii=False, separators=(",", ":"))
        expected_digest.update((stable_expected + "\n").encode())
        actual_digest.update((stable_actual + "\n").encode())
    assert not mismatches, mismatches
    assert expected_digest.hexdigest() == actual_digest.hexdigest()
    return {"sourceKind": kind, "sourceSha256": source_sha, "previewSha256": sha256(preview_path.read_bytes()).hexdigest(),
            "rows": len(rows), "targetColumns": len(COLS), "comparedCells": compared, "mismatchCount": 0,
            "expectedTargetDigest": expected_digest.hexdigest(), "jsonTargetDigest": actual_digest.hexdigest(),
            "referenceSchools": len(schools), "activeReportMasterMatches": 1,
            "excludedDynamicCells": ["RPT_SEQ", "TEACHER_KEY", "TRX_DATE"],
            "oracleMethod": "Direct raw workbook parser plus independently coded contract projection; no normalization mapping/code imported."}


if __name__ == "__main__":
    p = argparse.ArgumentParser()
    p.add_argument("kind", choices=SOURCES)
    p.add_argument("source", type=Path)
    p.add_argument("preview", type=Path)
    p.add_argument("config", type=Path)
    a = p.parse_args()
    print(json.dumps(verify(a.kind, a.source, a.preview, a.config), ensure_ascii=False, indent=2))
