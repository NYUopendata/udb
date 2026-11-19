"""Rollback-only proof of the candidate legacy-first schema in the fixed local sandbox.

The current database is never connected. This does not install a migration or validate
the HTTP repository; it proves key shape and a few representative business transitions.
"""

from contextlib import closing
import importlib
import json
from pathlib import Path
import re
import statistics
import time
import uuid

import pymssql


legacy = importlib.import_module("legacy-enhanced")
SQL = Path(__file__).with_name("legacy-minimal-core-candidate.sql")
EXPECTED_BASE = "8540a3dfb75a43da9276a67d6fc3e5d5ec294f49cba5f210adb4544f587f7df1"


def seed_period(cursor, period):
    cursor.execute("""
        INSERT dbo.SYS_B_PERIOD(PERIOD_KEY,PERIOD_SERIAL_KEY,YEAR,SEMESTER,ACTIVE,
            TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
        VALUES(%s,1,115,1,'Y','2026-11-19 00:00:00','WI06',1)
        """, (period,))


def seed_form(cursor, period, key, status="Processing", active="Y", name="FORM1"):
    cursor.execute("""
        INSERT dbo.QA_OPENDATA_STAT_AUDIT_FORM(QA_OPENDATA_STAT_KEY,
            QA_OPENDATA_STAT_SERIAL_KEY,PERIOD_KEY,SECTION,FORM_KEY,CHECK_STATUS,
            ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
        VALUES(%s,1,%s,'First',%s,%s,%s,'2026-11-19 00:00:00','WI06',1)
        """, (key, period, name, status, active))


def seed_school(cursor, school):
    cursor.execute("""
        INSERT dbo.SBRD_UNIVERSITY_MTL
            (UNIVERSITY_KEY,UNIVERSITY_SERIAL_KEY,STAT_UNIVERSITY_ID,
             EXTERNAL_UNIVERSITY_ID,UNIVERSITY_GROUP_KEY,UNIVERSITY_CHT_NAME,
             UNIVERSITY_ENG_NAME,BUILD_TYPE,UNIVERSITY_TYPE,
             UNIVERSITY_STATE,UNIVERSITY_VERSION,ACTIVE,TRX_DATE,
             TRX_USER_KEY,TRX_USER_SERIAL_KEY)
        VALUES(%s,1,%s,%s,'G',N'測試學校','Fixture','B','Reg',
               'Current',1,'Y','2026-11-19 00:00:00','WI06',1)
        """, (school, school, school))


def expect_sql_rejection(cursor, sql, args=()):
    try:
        cursor.execute(sql, args)
    except pymssql.Error as error:
        if error.args[0] not in (1505, 2601, 2627, 547):
            raise RuntimeError("Unexpected SQL rejection category") from None
        return error.args[0]
    raise RuntimeError("Duplicate or invalid record was accepted")


def duplicate_gate():
    prefix = "W" + uuid.uuid4().hex[:9].upper()
    period = prefix + "P"
    with closing(legacy.connect()) as connection:
        connection.autocommit(False)
        cursor = connection.cursor()
        try:
            seed_period(cursor, period)
            seed_form(cursor, period, prefix + "A")
            seed_form(cursor, period, prefix + "B", "Finished")
            code = expect_sql_rejection(cursor, """
                CREATE UNIQUE INDEX UK_QA_OPENDATA_STAT_AUDIT_FORM_ACTIVE_SCOPE
                ON dbo.QA_OPENDATA_STAT_AUDIT_FORM(PERIOD_KEY,SECTION,FORM_KEY)
                WHERE ACTIVE=N'Y'
                """)
            return {"old_uk_allows_duplicate_active_scope": True,
                    "new_uk_rejects_existing_duplicate": code in (1505, 2601, 2627)}
        finally:
            connection.rollback()


def progress_scenario(cursor):
    """One period, ten forms, 150 schools; one query over FORM and its child."""
    prefix = "P" + uuid.uuid4().hex[:6].upper()
    period = prefix + "P"
    schools = [prefix + f"S{i:03}" for i in range(150)]
    no_need_school = prefix + "N000"
    forms = [prefix + f"F{i:02}" for i in range(10)]
    seed_period(cursor, period)
    for index, form in enumerate(forms):
        seed_form(cursor, period, form, name=f"FORM{index:02}")
    for school in [*schools, no_need_school]:
        seed_school(cursor, school)
    cursor.execute("""
        INSERT dbo.QA_OPENDATA_STAT_AUDIT_FORM_UNIVERSITY
            (QA_OPENDATA_STAT_KEY,UNIVERSITY_KEY,IS_APPLICABLE,CHECK_STATUS)
        SELECT f.QA_OPENDATA_STAT_KEY,u.UNIVERSITY_KEY,1,'PENDING'
        FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM f
        CROSS JOIN dbo.SBRD_UNIVERSITY_MTL u
        WHERE f.PERIOD_KEY=%s AND f.SECTION=N'First' AND f.ACTIVE=N'Y'
          AND u.UNIVERSITY_KEY LIKE %s
        """, (period, prefix + "S%"))
    result_key = prefix + "R"
    cursor.execute("""
        INSERT dbo.QA_OPENDATA_STAT_AUDIT_RESULT
            (AUDIT_RESULT_KEY,AUDIT_RESULT_SERIAL_KEY,QA_OPENDATA_STAT_KEY,
             ERROR_ID,COMMENT,ACTIVE,TRX_DATE,TRX_USER_KEY,
             TRX_USER_SERIAL_KEY,UNIVERSITY_KEY)
        VALUES(%s,1,%s,N'已檢核',N'probe','Y',
               '2026-11-19 00:00:00','WI06',1,%s)
        """, (result_key, forms[0], schools[0]))
    cursor.execute("""
        UPDATE dbo.QA_OPENDATA_STAT_AUDIT_FORM_UNIVERSITY
        SET CHECK_STATUS='COMPLETED',DATA_REVISION=N'rev-1',
            RESPONSE_REVISION=1,CURRENT_RESULT_KEY=%s
        WHERE QA_OPENDATA_STAT_KEY=%s AND UNIVERSITY_KEY=%s
        """, (result_key, forms[0], schools[0]))
    query = """
        WITH PROGRESS AS (
            SELECT a.UNIVERSITY_KEY,COUNT_BIG(*) AS EXPECTED_COUNT,
                SUM(CONVERT(bigint,CASE WHEN a.CHECK_STATUS='COMPLETED' THEN 1 ELSE 0 END)) AS COMPLETED_COUNT
            FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM f
            JOIN dbo.QA_OPENDATA_STAT_AUDIT_FORM_UNIVERSITY a
              ON a.QA_OPENDATA_STAT_KEY=f.QA_OPENDATA_STAT_KEY
            WHERE f.PERIOD_KEY=%s AND f.SECTION=N'First' AND f.ACTIVE=N'Y'
              AND a.IS_APPLICABLE=1
            GROUP BY a.UNIVERSITY_KEY
        )
        SELECT u.UNIVERSITY_KEY,ISNULL(p.EXPECTED_COUNT,0),ISNULL(p.COMPLETED_COUNT,0)
        FROM dbo.SBRD_UNIVERSITY_MTL u
        LEFT JOIN PROGRESS p ON p.UNIVERSITY_KEY=u.UNIVERSITY_KEY
        WHERE u.UNIVERSITY_KEY LIKE %s AND u.ACTIVE='Y'
        ORDER BY u.UNIVERSITY_KEY
        """
    durations = []
    for _ in range(5):
        started = time.perf_counter()
        cursor.execute(query, (period, prefix + "%"))
        rows = cursor.fetchall()
        durations.append((time.perf_counter() - started) * 1000)
    by_school = {row[0]: row[1:] for row in rows}
    correct = len(rows) == 151 and by_school.get(no_need_school) == (0, 0) \
        and by_school.get(schools[0]) == (10, 1) \
        and all(by_school.get(school) == (10, 0) for school in schools[1:])
    cursor.execute("""
        SELECT COUNT(*) FROM sys.indexes
        WHERE object_id=OBJECT_ID('dbo.QA_OPENDATA_STAT_AUDIT_FORM_UNIVERSITY')
          AND name='UK_QA_OPENDATA_STAT_AUDIT_FORM_UNIVERSITY'
          AND is_unique=1 AND has_filter=0 AND is_disabled=0
        """)
    return {"progress_150_schools_10_forms_correct": correct,
            "progress_covering_uk_present": cursor.fetchone()[0] == 1,
            "progress_query_median_ms_isolated": round(statistics.median(durations), 3)}


def clean_scenario():
    prefix = "W" + uuid.uuid4().hex[:9].upper()
    period, form, school_a, school_b = (prefix + suffix for suffix in "PFAB")
    with closing(legacy.connect()) as connection:
        connection.autocommit(False)
        cursor = connection.cursor()
        try:
            for batch in re.split(r"(?im)^GO\s*$", SQL.read_text()):
                if batch.strip():
                    cursor.execute(batch)
            cursor.execute("""
                SELECT COUNT(*) FROM sys.foreign_keys
                WHERE parent_object_id IN
                    (OBJECT_ID('dbo.QA_OPENDATA_STAT_AUDIT_STAGE_WINDOW'),
                     OBJECT_ID('dbo.QA_OPENDATA_STAT_AUDIT_FORM_UNIVERSITY'))
                """)
            no_candidate_fk = cursor.fetchone()[0] == 0
            seed_period(cursor, period)
            seed_form(cursor, period, form)
            cursor.execute("""
                INSERT dbo.QA_OPENDATA_STAT_AUDIT_STAGE_WINDOW
                    (PERIOD_KEY,SECTION,OPEN_AT_UTC,CLOSE_AT_UTC)
                VALUES(%s,N'First','2026-11-19','2026-12-19')
                """, (period,))
            cursor.execute("""
                INSERT dbo.QA_OPENDATA_STAT_AUDIT_STAGE_WINDOW
                    (PERIOD_KEY,SECTION,OPEN_AT_UTC,CLOSE_AT_UTC)
                VALUES(%s,N'Second','2026-12-20','2027-01-20')
                """, (period,))
            for school in (school_a, school_b):
                seed_school(cursor, school)
            for school, result in ((school_a, prefix + "R"), (school_b, prefix + "S")):
                cursor.execute("""
                    INSERT dbo.QA_OPENDATA_STAT_AUDIT_RESULT
                        (AUDIT_RESULT_KEY,AUDIT_RESULT_SERIAL_KEY,QA_OPENDATA_STAT_KEY,
                         ERROR_ID,COMMENT,ACTIVE,TRX_DATE,TRX_USER_KEY,
                         TRX_USER_SERIAL_KEY,UNIVERSITY_KEY)
                    VALUES(%s,1,%s,N'已檢核',N'probe','Y',
                           '2026-11-19 00:00:00','WI06',1,%s)
                    """, (result, form, school))
                cursor.execute("""
                    INSERT dbo.QA_OPENDATA_STAT_AUDIT_FORM_UNIVERSITY
                        (QA_OPENDATA_STAT_KEY,UNIVERSITY_KEY,
                         IS_APPLICABLE,CHECK_STATUS,DATA_REVISION,RESPONSE_REVISION,CURRENT_RESULT_KEY)
                    VALUES(%s,%s,1,'COMPLETED',N'rev-1',1,%s)
                    """, (form, school, result))
            duplicate_status_code = expect_sql_rejection(cursor, """
                INSERT dbo.QA_OPENDATA_STAT_AUDIT_FORM(QA_OPENDATA_STAT_KEY,
                    QA_OPENDATA_STAT_SERIAL_KEY,PERIOD_KEY,SECTION,FORM_KEY,CHECK_STATUS,
                    ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
                VALUES(%s,1,%s,N'First',N'FORM1',N'Finished','Y',
                    '2026-11-19 00:00:00','WI06',1)
                """, (prefix + "X", period))
            duplicate_school_code = expect_sql_rejection(cursor, """
                INSERT dbo.QA_OPENDATA_STAT_AUDIT_FORM_UNIVERSITY
                    (QA_OPENDATA_STAT_KEY,UNIVERSITY_KEY,
                     IS_APPLICABLE,CHECK_STATUS)
                VALUES(%s,%s,1,'PENDING')
                """, (form, school_a))
            cursor.execute("""
                UPDATE dbo.QA_OPENDATA_STAT_AUDIT_FORM_UNIVERSITY
                SET CHECK_STATUS='PENDING',CURRENT_RESULT_KEY=NULL,DATA_REVISION=N'rev-2',
                    RESPONSE_REVISION=RESPONSE_REVISION+1
                WHERE UNIVERSITY_KEY=%s AND QA_OPENDATA_STAT_KEY=%s
                """, (school_a, form))
            cursor.execute("""
                SELECT a.UNIVERSITY_KEY,a.CHECK_STATUS,a.DATA_REVISION
                FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM f
                JOIN dbo.QA_OPENDATA_STAT_AUDIT_FORM_UNIVERSITY a
                  ON a.QA_OPENDATA_STAT_KEY=f.QA_OPENDATA_STAT_KEY
                WHERE f.PERIOD_KEY=%s AND f.SECTION=N'First' AND f.ACTIVE=N'Y'
                  AND a.IS_APPLICABLE=1
                ORDER BY a.UNIVERSITY_KEY
                """, (period,))
            actual = cursor.fetchall()
            expected = [(school_a, "PENDING", "rev-2"), (school_b, "COMPLETED", "rev-1")]
            progress = progress_scenario(cursor)
            return {"candidate_tables_have_no_fk": no_candidate_fk,
                    "different_stage_windows_allowed": True,
                    "active_form_duplicate_rejected": duplicate_status_code in (2601, 2627),
                    "school_form_duplicate_rejected": duplicate_school_code in (2601, 2627),
                    "only_changed_school_reopened": actual == expected,
                    **progress}
        finally:
            connection.rollback()


def main():
    base = legacy.verify_extension()["extension_schema_hash"]
    if base != EXPECTED_BASE:
        raise RuntimeError("Unexpected local v5 sandbox schema")
    result = {**duplicate_gate(), **clean_scenario()}
    result["sandbox_restored"] = legacy.verify_extension()["extension_schema_hash"] == base
    if not all(value for key, value in result.items() if key != "progress_query_median_ms_isolated"):
        raise RuntimeError("Candidate schema scenario did not meet expectations")
    print(json.dumps({"status": "PASS", **result, "live_database": "NOT_ACCESSED",
                      "http_api_acceptance": "NOT_RUN"}))


if __name__ == "__main__":
    main()
