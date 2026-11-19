"""Rollback-only SQL scenarios for the legacy RESULT plus extension schema.

No API behavior or production data is exercised here. Never print credentials.
"""

import json
from pathlib import Path
import runpy
import sys
import uuid
from contextlib import closing

import pymssql

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
legacy = runpy.run_path(str(HERE / "legacy-enhanced.py"))


def fixture(cursor):
    token = uuid.uuid4().hex[:8].upper()
    period_id, school_id = "wi06p-" + token.lower(), "wi06s-" + token.lower()
    period_key, form_key, school_key = "P" + token, "F" + token, "S" + token
    cursor.execute("""
        INSERT dbo.SYS_B_PERIOD(PERIOD_KEY,PERIOD_SERIAL_KEY,YEAR,SEMESTER,ACTIVE,
            TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
        OUTPUT INSERTED.RPT_SEQ VALUES(%s,1,115,1,'Y','2026-11-19 00:00:00','WI06',1)
        """, (period_key,))
    period_seq = cursor.fetchone()[0]
    cursor.execute("""
        INSERT dbo.QA_OPENDATA_STAT_AUDIT_FORM(QA_OPENDATA_STAT_KEY,
            QA_OPENDATA_STAT_SERIAL_KEY,PERIOD_KEY,SECTION,FORM_KEY,CHECK_STATUS,
            ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
        OUTPUT INSERTED.RPT_SEQ VALUES(%s,1,%s,'First','REPORT1','Processing',
            'Y','2026-11-19 00:00:00','WI06',1)
        """, (form_key, period_key))
    form_seq = cursor.fetchone()[0]
    cursor.execute("""
        INSERT dbo.SBRD_UNIVERSITY_MTL(UNIVERSITY_KEY,UNIVERSITY_SERIAL_KEY,
            STAT_UNIVERSITY_ID,EXTERNAL_UNIVERSITY_ID,UNIVERSITY_GROUP_KEY,
            UNIVERSITY_CHT_NAME,UNIVERSITY_ENG_NAME,BUILD_TYPE,UNIVERSITY_TYPE,
            UNIVERSITY_STATE,UNIVERSITY_VERSION,ACTIVE,TRX_DATE,TRX_USER_KEY,
            TRX_USER_SERIAL_KEY)
        OUTPUT INSERTED.RPT_SEQ VALUES(%s,1,%s,%s,'G','School','School',
            'Public','University','Current',1,'Y','2026-11-19 00:00:00','WI06',1)
        """, (school_key, school_key, school_key))
    school_seq = cursor.fetchone()[0]
    cursor.execute("INSERT verification_ext.PeriodBinding(PeriodId,LegacyPeriodSeq,LegacyPeriodKey) "
                   "VALUES(%s,%s,%s)", (period_id, period_seq, period_key))
    cursor.execute("""
        INSERT verification_ext.ReportBinding(PeriodId,ConfigId,ReportId,Stage,
            LegacyFormSeq,LegacyPeriodKey,LegacySection,LegacyFormKey)
        VALUES(%s,'c1','r1','first',%s,%s,'First',%s)
        """, (period_id, form_seq, period_key, form_key))
    cursor.execute("""
        INSERT verification_ext.SchoolBinding(PeriodId,SchoolId,LegacySchoolSeq,LegacySchoolKey)
        VALUES(%s,%s,%s,%s)
        """, (period_id, school_id, school_seq, school_key))
    cursor.execute("""
        INSERT verification_ext.CheckCurrent(PeriodId,SchoolId,CheckId,ConfigId,DataRevision)
        VALUES(%s,%s,'r1','c1','data-v1')
        """, (period_id, school_id))
    return period_id, school_id, period_key, form_key, school_key, token


def old_result(cursor, form_key, school_key, token, *, comment=None):
    cursor.execute("""
        INSERT dbo.QA_OPENDATA_STAT_AUDIT_RESULT(AUDIT_RESULT_KEY,
            AUDIT_RESULT_SERIAL_KEY,QA_OPENDATA_STAT_KEY,ERROR_ID,COMMENT,
            ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,UNIVERSITY_KEY)
        OUTPUT INSERTED.RPT_SEQ VALUES(%s,1,%s,N'已檢核',%s,
            N'Y',N'2026-11-19 00:00:00',N'WI06',1,%s)
        """, ("R" + token, form_key, comment, school_key))
    return cursor.fetchone()[0]


def respond(cursor, period_id, school_id, form_key, school_key, result_seq, comment):
    cursor.execute("""
        INSERT verification_ext.ResponseHistory(PeriodId,SchoolId,CheckId,
            ResponseRevision,EventKind,LegacyResultSeq,DataRevision,FullComment,
            ActorIssuer,ActorSubject,LegacyUserKey)
        VALUES(%s,%s,'r1',1,'RESPONDED',%s,'data-v1',%s,'fixture-issuer',%s,'WI06')
        """, (period_id, school_id, result_seq, comment,
              "11111111-1111-1111-1111-111111111111"))
    cursor.execute("""
        UPDATE verification_ext.CheckCurrent SET State='COMPLETED',ResponseRevision=1,
            CurrentHistoryRevision=1,CurrentResultSeq=%s,LegacyResultFormKey=%s,
            LegacyResultSchoolKey=%s,LegacyResultActive=N'Y'
        WHERE PeriodId=%s AND SchoolId=%s AND CheckId='r1'
        """, (result_seq, form_key, school_key, period_id, school_id))


def expect_scope_rejection(action):
    try:
        action()
    except pymssql.Error as error:
        if error.args[0] != 51066:
            raise RuntimeError("Unexpected SQL rejection code") from None
    else:
        raise RuntimeError("Cross-scope or missing-school result was accepted")


def check_rollback(period_id, token):
    with closing(legacy["connect"]()) as connection:
        cursor = connection.cursor()
        cursor.execute("SELECT COUNT(*) FROM verification_ext.CheckCurrent WHERE PeriodId=%s", (period_id,))
        if cursor.fetchone()[0] != 0:
            raise RuntimeError("Check fixture survived rollback")
        cursor.execute("SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_RESULT "
                       "WHERE AUDIT_RESULT_KEY=%s", ("R" + token,))
        if cursor.fetchone()[0] != 0:
            raise RuntimeError("Legacy RESULT fixture survived rollback")


def completed_response_preserves_full_comment():
    with closing(legacy["connect"]()) as connection:
        connection.autocommit(False)
        cursor = connection.cursor()
        period_id = token = None
        try:
            period_id, school_id, _, form_key, school_key, token = fixture(cursor)
            full_comment = "資料有疑問；" * 45
            result_seq = old_result(cursor, form_key, school_key, token, comment=None)
            respond(cursor, period_id, school_id, form_key, school_key, result_seq, full_comment)
            cursor.execute("""
                SELECT c.State,h.FullComment,r.ERROR_ID,r.COMMENT
                FROM verification_ext.CheckCurrent c
                JOIN verification_ext.ResponseHistory h ON h.PeriodId=c.PeriodId
                    AND h.SchoolId=c.SchoolId AND h.CheckId=c.CheckId
                    AND h.ResponseRevision=c.CurrentHistoryRevision
                JOIN dbo.QA_OPENDATA_STAT_AUDIT_RESULT r ON r.RPT_SEQ=c.CurrentResultSeq
                WHERE c.PeriodId=%s AND c.SchoolId=%s
                """, (period_id, school_id))
            if cursor.fetchone() != ("COMPLETED", full_comment, "已檢核", None):
                raise RuntimeError("Full response and legacy row were not linked")
        finally:
            connection.rollback()
    check_rollback(period_id, token)


def withdrawal_preserves_history():
    with closing(legacy["connect"]()) as connection:
        connection.autocommit(False)
        cursor = connection.cursor()
        period_id = token = None
        try:
            period_id, school_id, _, form_key, school_key, token = fixture(cursor)
            result_seq = old_result(cursor, form_key, school_key, token)
            respond(cursor, period_id, school_id, form_key, school_key, result_seq, "原回報")
            cursor.execute("""
                INSERT verification_ext.ResponseHistory(PeriodId,SchoolId,CheckId,
                    ResponseRevision,EventKind,LegacyResultSeq,DataRevision,FullComment,
                    ActorIssuer,ActorSubject,LegacyUserKey)
                VALUES(%s,%s,'r1',2,'WITHDRAWN',NULL,'data-v1','',
                    'fixture-issuer',%s,'WI06')
                """, (period_id, school_id, "11111111-1111-1111-1111-111111111111"))
            cursor.execute("""
                UPDATE verification_ext.CheckCurrent SET State='PENDING',ResponseRevision=2,
                    CurrentHistoryRevision=NULL,CurrentResultSeq=NULL,LegacyResultFormKey=NULL,
                    LegacyResultSchoolKey=NULL,LegacyResultActive=NULL
                WHERE PeriodId=%s AND SchoolId=%s AND CheckId='r1'
                """, (period_id, school_id))
            cursor.execute("UPDATE dbo.QA_OPENDATA_STAT_AUDIT_RESULT SET ACTIVE=N'N' WHERE RPT_SEQ=%s",
                           (result_seq,))
            cursor.execute("""
                SELECT c.State,c.CurrentResultSeq,r.ACTIVE,
                    (SELECT COUNT(*) FROM verification_ext.ResponseHistory h
                     WHERE h.PeriodId=c.PeriodId AND h.SchoolId=c.SchoolId AND h.CheckId=c.CheckId)
                FROM verification_ext.CheckCurrent c
                JOIN dbo.QA_OPENDATA_STAT_AUDIT_RESULT r ON r.RPT_SEQ=%s
                WHERE c.PeriodId=%s AND c.SchoolId=%s
                """, (result_seq, period_id, school_id))
            if cursor.fetchone() != ("PENDING", None, "N", 2):
                raise RuntimeError("Withdrawal did not preserve old history and clear current result")
        finally:
            connection.rollback()
    check_rollback(period_id, token)


def wrong_school_rejected():
    with closing(legacy["connect"]()) as connection:
        connection.autocommit(False)
        cursor = connection.cursor()
        period_id = token = None
        try:
            period_id, school_id, _, form_key, school_key, token = fixture(cursor)
            wrong_school = "X" + token
            result_seq = old_result(cursor, form_key, wrong_school, token)
            expect_scope_rejection(lambda: cursor.execute("""
                INSERT verification_ext.ResponseHistory(PeriodId,SchoolId,CheckId,
                    ResponseRevision,EventKind,LegacyResultSeq,DataRevision,FullComment,
                    ActorIssuer,ActorSubject,LegacyUserKey)
                VALUES(%s,%s,'r1',1,'RESPONDED',%s,'data-v1','',
                    'fixture-issuer',%s,'WI06')
                """, (period_id, school_id, result_seq,
                      "11111111-1111-1111-1111-111111111111")))
        finally:
            connection.rollback()
    check_rollback(period_id, token)


def missing_school_rejected():
    with closing(legacy["connect"]()) as connection:
        connection.autocommit(False)
        cursor = connection.cursor()
        period_id = token = None
        try:
            period_id, school_id, _, form_key, school_key, token = fixture(cursor)
            result_seq = old_result(cursor, form_key, None, token)
            expect_scope_rejection(lambda: cursor.execute("""
                INSERT verification_ext.ResponseHistory(PeriodId,SchoolId,CheckId,
                    ResponseRevision,EventKind,LegacyResultSeq,DataRevision,FullComment,
                    ActorIssuer,ActorSubject,LegacyUserKey)
                VALUES(%s,%s,'r1',1,'RESPONDED',%s,'data-v1','',
                    'fixture-issuer',%s,'WI06')
                """, (period_id, school_id, result_seq,
                      "11111111-1111-1111-1111-111111111111")))
        finally:
            connection.rollback()
    check_rollback(period_id, token)


if __name__ == "__main__":
    try:
        legacy["verify_extension"]()
        completed_response_preserves_full_comment()
        withdrawal_preserves_history()
        wrong_school_rejected()
        missing_school_rejected()
        print(json.dumps({"status": "PASS", "full_comment_and_legacy_result": "PASS",
                          "withdrawal_preserves_history": "PASS",
                          "cross_school_rejected": "PASS", "missing_school_rejected": "PASS",
                          "fixture_rollback": "PASS", "live_database": "NOT_ACCESSED",
                          "api_repository_acceptance": "NOT_RUN"}))
    except Exception as error:
        print(json.dumps({"status": "FAIL", "error_type": type(error).__name__,
                          "live_database": "NOT_ACCESSED"}))
        raise SystemExit(1)
