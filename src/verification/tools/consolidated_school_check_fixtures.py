"""Owned school-check fixtures; used only by the guarded local SQL runner."""
import uuid


class SchoolCheckFixtures:
    def __init__(self, catalog):
        self.cases = {}
        for label, count in (("COMPLETE", 1), ("INCOMPLETE", 2)):
            self.cases[label] = dict(period=uuid.uuid4().hex[:12], form=uuid.uuid4().hex[:12],
                                     school=uuid.uuid4().hex[:12], user=catalog, count=count)
        for case in self.cases.values():
            case["resource"] = "l" + case["form"].encode("utf-16-le").hex()

    def environment(self):
        return {"VERIFICATION_SCHOOL_" + label + "_" + key.upper(): case[key]
                for label, case in self.cases.items() for key in ("period", "form", "school")}

    def seed(self, cursor):
        for case in self.cases.values():
            cursor.execute(SEED, case)

    def cleanup(self, cursor):
        for case in self.cases.values():
            cursor.execute("DELETE dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG WHERE QA_OPENDATA_STAT_KEY=%(form)s AND UNIVERSITY_KEY=%(school)s", case)
            cursor.execute("DELETE dbo.QA_OPENDATA_STAT_AUDIT_RESULT WHERE QA_OPENDATA_STAT_KEY=%(form)s AND UNIVERSITY_KEY=%(school)s", case)
            cursor.execute("DELETE dbo.QA_OPENDATA_STAT_AUDIT_FORM_UNIVERSITY WHERE QA_OPENDATA_STAT_KEY=%(form)s AND UNIVERSITY_KEY=%(school)s", case)
            cursor.execute("DELETE dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE WHERE PERIOD_KEY=%(period)s AND UNIVERSITY_KEY=%(school)s", case)
            cursor.execute("DELETE dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE QA_OPENDATA_STAT_KEY=%(form)s AND PERIOD_KEY=%(period)s AND TRX_USER_KEY=%(user)s", case)
            cursor.execute("DELETE dbo.QA_OPENDATA_STAT_AUDIT_STAGE_WINDOW WHERE PERIOD_KEY=%(period)s", case)
            cursor.execute("DELETE dbo.SYS_B_PERIOD WHERE PERIOD_KEY=%(period)s AND TRX_USER_KEY=%(user)s", case)
            cursor.execute("SELECT (SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG WHERE QA_OPENDATA_STAT_KEY=%(form)s)+(SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE QA_OPENDATA_STAT_KEY=%(form)s)+(SELECT COUNT(*) FROM dbo.SYS_B_PERIOD WHERE PERIOD_KEY=%(period)s)", case)
            if cursor.fetchone()[0] != 0:
                raise RuntimeError("School check fixture cleanup failed")


SEED = """


                INSERT dbo.SYS_B_PERIOD(PERIOD_KEY,PERIOD_SERIAL_KEY,YEAR,SEMESTER,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
                VALUES(%(period)s,1,115,1,'Y','2026/11/19 00:00:00',%(user)s,7);
                INSERT dbo.QA_OPENDATA_STAT_AUDIT_STAGE_WINDOW(PERIOD_KEY,SECTION,OPEN_AT_UTC,CLOSE_AT_UTC)
                VALUES(%(period)s,N'First',DATEADD(day,-1,SYSUTCDATETIME()),DATEADD(day,1,SYSUTCDATETIME()));
                INSERT dbo.QA_OPENDATA_STAT_AUDIT_FORM(QA_OPENDATA_STAT_KEY,QA_OPENDATA_STAT_SERIAL_KEY,PERIOD_KEY,SECTION,FORM_KEY,CHECK_STATUS,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,RESOURCE_ID)
                VALUES(%(form)s,1,%(period)s,N'First',%(user)s,N'Processing',N'Y',N'2026/11/19 00:00:00',%(user)s,7,%(resource)s);
                INSERT dbo.QA_OPENDATA_STAT_AUDIT_FORM_UNIVERSITY(QA_OPENDATA_STAT_KEY,UNIVERSITY_KEY,IS_APPLICABLE,CHECK_STATUS,DATA_REVISION,APPLICABILITY_GENERATION,RESPONSE_REVISION,CURRENT_RESULT_KEY)
                VALUES(%(form)s,%(school)s,1,'COMPLETED',N'data-v1',1,1,%(form)s);
                INSERT dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE(AUDIT_SIGNATURE_KEY,AUDIT_SIGNATURE_SERIAL_KEY,PERIOD_KEY,UNIVERSITY_KEY,HAVE_FILE,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,SECTION,REQUIREMENT_REVISION,
                  APPLICABILITY_REVISION,EXPECTED_REPORT_COUNT,APPLICABILITY_SOURCE_REVISION,APPLICABILITY_ESTABLISHED_AT_UTC)
                VALUES(%(form)s,1,%(period)s,%(school)s,N'N',N'Y',N'2026/11/19 00:00:00',%(user)s,7,N'First',1,1,%(count)s,N'fixture-roster-v1',SYSUTCDATETIME());
                INSERT dbo.QA_OPENDATA_STAT_AUDIT_RESULT(AUDIT_RESULT_KEY,AUDIT_RESULT_SERIAL_KEY,QA_OPENDATA_STAT_KEY,ERROR_ID,COMMENT,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,UNIVERSITY_KEY)
                VALUES(%(form)s,1,%(form)s,N'Correct',N'fixture',N'Y',N'2026/11/19 00:00:00',%(user)s,7,%(school)s);
                INSERT dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG(AUDIT_RESULT_KEY,AUDIT_RESULT_SERIAL_KEY,QA_OPENDATA_STAT_KEY,ERROR_ID,COMMENT,ACTIVE,TRX_MODE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,LOCAL_HOST_IP,LOCAL_HOST_NAME,UNIVERSITY_KEY,
                  RESPONSE_REVISION,APPLICABILITY_GENERATION,DATA_REVISION,EVENT_TYPE,ACTOR_ISSUER,ACTOR_SUBJECT,RECORDED_AT_UTC)
                VALUES(%(form)s,1,%(form)s,N'Correct',N'fixture','Y','Add','2026/11/19 00:00:00',%(user)s,7,'','',%(school)s,1,1,N'data-v1','RESPONDED',N'fixture','11111111-1111-4111-8111-111111111111',SYSUTCDATETIME());

                """
