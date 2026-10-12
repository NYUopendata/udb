"""Post-replay SQL assertions for every target column, including technical fields."""

import json
import re

from bootstrap_gate4 import TABLE
from replay_gate4 import connect, scan


DATABASES = {
    "IPWEB_TEACHER13_MAIN_20261012": (792, 0),
    "IPWEB_TEACHER13_PARTIAL_20261012": (792, 2),
    "IPWEB_TEACHER13_FAULT_20261012": (792, 0),
}


def check(database, expected_count, expected_active_y):
    state, rows = scan(database)
    assert state["count"] == expected_count
    assert state["activeY"] == expected_active_y
    assert state["activeN"] == expected_count - expected_active_y
    conn = connect(database)
    q = conn.cursor(as_dict=True)
    q.execute("""SELECT c.name,c.is_identity,c.is_nullable,t.name type_name,c.max_length
               FROM sys.columns c JOIN sys.types t ON t.user_type_id=c.user_type_id
               WHERE c.object_id=OBJECT_ID(%s) ORDER BY c.column_id""", ("dbo." + TABLE,))
    columns = q.fetchall()
    conn.close()
    assert len(columns) == 16
    assert columns[0]["name"] == "RptSeq" and columns[0]["is_identity"]
    assert all(not c["is_nullable"] for c in columns)
    expected_names = {"RptSeq", "PartTimeTeacherHourlyFareKey", "PartTimeTeacherHourlyFareSerialKey",
                      "PeriodKey", "DataSource", "UniversityKey", "Timings",
                      "SameAsPublicUniversity", "Date", "Rank", "Salary", "HAVE_DATA", "ACTIVE",
                      "TRX_DATE", "TRX_USER_KEY", "TRX_USER_SERIAL_KEY"}
    assert {x["name"] for x in columns} == expected_names
    assert len({x["RptSeq"] for x in rows}) == expected_count
    assert len({x["PartTimeTeacherHourlyFareKey"] for x in rows}) == expected_count
    assert all(isinstance(x["RptSeq"], int) and x["RptSeq"] > 0 for x in rows)
    assert all(len(x["PartTimeTeacherHourlyFareKey"]) == 12 for x in rows)
    assert all(re.fullmatch(r"[0-9A-F]{12}", x["PartTimeTeacherHourlyFareKey"])
               for x in rows if x["ACTIVE"] == "N")
    assert all(x["PartTimeTeacherHourlyFareSerialKey"] == 1 for x in rows)
    assert all(len(x["PeriodKey"]) == 12 and len(x["UniversityKey"]) == 12 for x in rows)
    assert all(x["HAVE_DATA"] == "Y" for x in rows)
    assert all(re.fullmatch(r"\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}", x["TRX_DATE"])
               for x in rows)
    assert all(x["TRX_USER_KEY"] == "Robot" and x["TRX_USER_SERIAL_KEY"] == 1 for x in rows)
    assert all(x["ACTIVE"] in ("Y", "N") for x in rows)
    return {"database": database, "count": expected_count, "activeY": expected_active_y,
            "all16ColumnsAsserted": True, "identityUnique": True, "recordKeyUnique": True,
            "recordKeyLength12": True, "insertedKeyHex12": True, "trxDateFormat19": True,
            "trxUserRobotSerial1": True, "rowDigestSha256": state["digestSha256"],
            "formalWrites": 0}


if __name__ == "__main__":
    results = [check(db, *expected) for db, expected in DATABASES.items()]
    print(json.dumps({"schema": "teacher13.gate4.sql-invariants.v1", "results": results,
                      "result": "PASS", "formalWrites": 0}, ensure_ascii=False, indent=2))
