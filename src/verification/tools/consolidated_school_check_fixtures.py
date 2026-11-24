"""Owned school-check fixtures; used only by the guarded local SQL runner."""
import uuid


class SchoolCheckFixtures:
    def __init__(self, catalog):
        self.cases = {}
        # label: (expected report count, initial check state, legacy signature file present)
        for label, (count, state, signed) in {
                "COMPLETE": (1, "COMPLETED", "N"), "INCOMPLETE": (2, "COMPLETED", "N"),
                "RESPOND": (1, "PENDING", "N"), "REPLAY": (1, "PENDING", "N"), "REUSED": (1, "PENDING", "N"),
                "CONFLICT": (1, "PENDING", "N"), "FAULT": (1, "PENDING", "N"), "FAULTRETRY": (1, "PENDING", "N"),
                "RACE": (1, "PENDING", "N"), "WITHDRAW": (1, "COMPLETED", "N"), "SIGNED": (1, "PENDING", "Y"),
                "CAPACITY": (1, "PENDING", "N"), "HTTP": (1, "PENDING", "N"), "HTTPCONFLICT": (1, "PENDING", "N"),
                "SIGNEDMANAGED": (1, "COMPLETED", "N"), "SIGNEDDANGLING": (1, "COMPLETED", "N"),
                "SUMMARYDONE": (1, "COMPLETED", "N"), "SUMMARYPENDING": (1, "PENDING", "N"),
                "SUMMARYCHANGE": (1, "COMPLETED", "N"), "SUMMARYMISSING": (2, "COMPLETED", "N"),
                **{label: (1, "COMPLETED", "N") for label in (
                    "UPLOADPREP", "UPLOADREPEAT", "UPLOADCONFLICT", "UPLOADREQUEST", "UPLOADREQREPLAY",
                    "UPLOADREQCONFLICT", "UPLOADISSUER", "UPLOADRACE", "UPLOADSTORE", "UPLOADSTOREREPLAY",
                    "UPLOADSTORECONFLICT", "UPLOADDENY", "SUBMITOK", "SUBMITREPLAY", "SUBMITOUTDATED",
                    "SUBMITREUPLOAD", "SUBMITEDIT", "SUBMITBADNAME", "SUBMITEMOJINAME", "SUBMITWITHDRAWFIRST", "SUBMITTHENWITHDRAW",
                    "SUBMITFILEFAIL", "SUBMITFILERETRY", "DELDONE", "DELREPLAY", "DELLAST", "DELNOTCURRENT",
                    "DELCLEANUP", "DELRECONCILE", "DELREUPLOAD", "HISTPAGE", "HISTDELETED", "HISTTAMPER",
                    "HISTUNMANAGED", "HISTPENDING", "HISTCORRUPT", "HISTRACE")},
                "SUBMITINCOMPLETE": (1, "PENDING", "N")}.items():
            self.cases[label] = dict(period=uuid.uuid4().hex[:12], form=uuid.uuid4().hex[:12],
                                     school=uuid.uuid4().hex[:12], user=catalog, count=count,
                                     state=state, signed=signed)
        for label, case in self.cases.items():
            case["resource"] = "l" + case["form"].encode("utf-16-le").hex()
            case["submission"] = str(uuid.uuid4()) if label.startswith("SIGNED") and label != "SIGNED" else None
        # Owned fault switches, one per fault school. The product account may only UPDATE SYS_SEQ, so a test can
        # disarm its own switch; the trigger fails RESULT_LOG inserts for that school while the switch is armed.
        self.trigger = "WI06_RESULT_FAULT_" + uuid.uuid4().hex
        self.toggles = {label: "WI06F_" + uuid.uuid4().hex[:12] for label in ("FAULT", "FAULTRETRY")}

    def environment(self):
        values = {"VERIFICATION_SCHOOL_" + label + "_" + key.upper(): case[key]
                  for label, case in self.cases.items() for key in ("period", "form", "school")}
        values.update({"VERIFICATION_SCHOOL_" + label + "_TOGGLE": toggle for label, toggle in self.toggles.items()})
        return values

    def seed(self, cursor):
        for case in self.cases.values():
            cursor.execute(SEED, case)
            if case["state"] == "COMPLETED":
                cursor.execute(COMPLETED, case)
            if case["submission"] is not None:
                cursor.execute("UPDATE dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE SET CURRENT_SUBMISSION_KEY=%(submission)s WHERE PERIOD_KEY=%(period)s AND UNIVERSITY_KEY=%(school)s", case)
        # A managed submission that signed requirement revision 1; the dangling case has a pointer and no record.
        cursor.execute(SUBMISSION, self.cases["SIGNEDMANAGED"])
        for label, toggle in self.toggles.items():
            cursor.execute("INSERT dbo.SYS_SEQ(ID,DESCRIPTION,NOW_VALUE,START_VAL,MAX_VAL,ID_LEN) VALUES(%s,%s,1,0,1,12)",
                           (toggle, self.cases[label]["school"]))
        # Identifiers come from UUID hex generated here, never external input.
        toggles = ",".join("N'" + t + "'" for t in self.toggles.values())
        cursor.execute(f"""CREATE TRIGGER dbo.[{self.trigger}] ON dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG AFTER INSERT AS
            BEGIN IF EXISTS(SELECT 1 FROM inserted i JOIN dbo.SYS_SEQ q ON q.ID IN ({toggles})
                AND q.DESCRIPTION=i.UNIVERSITY_KEY AND q.NOW_VALUE=1)
              BEGIN ;THROW 51063,'wi06-result-history-fault',1; END; END;""")

    def drop_trigger(self, cursor):
        cursor.execute("SELECT OBJECT_ID(%s)", ("dbo." + self.trigger,))
        if cursor.fetchone()[0] is not None:
            cursor.execute(f"DROP TRIGGER dbo.[{self.trigger}]")

    def cleanup(self, cursor):
        self.drop_trigger(cursor)
        for label, toggle in self.toggles.items():
            cursor.execute("DELETE dbo.SYS_SEQ WHERE ID=%s AND DESCRIPTION=%s", (toggle, self.cases[label]["school"]))
        for case in self.cases.values():
            cursor.execute("DELETE l FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_ATTEMPT_LOG l JOIN dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_ATTEMPT a ON a.ATTEMPT_KEY=l.ATTEMPT_KEY WHERE a.PERIOD_KEY=%(period)s AND a.UNIVERSITY_KEY=%(school)s", case)
            cursor.execute("DELETE dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_ATTEMPT WHERE PERIOD_KEY=%(period)s AND UNIVERSITY_KEY=%(school)s", case)
            cursor.execute("DELETE dbo.SYS_B_FILE_LOG WHERE DATA_KEY=%(form)s AND SIGNATURE_SUBMISSION_KEY IS NOT NULL", case)
            cursor.execute("DELETE dbo.SYS_B_FILE WHERE DATA_KEY=%(form)s AND SIGNATURE_SUBMISSION_KEY IS NOT NULL", case)
            cursor.execute("DELETE dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG WHERE QA_OPENDATA_STAT_KEY=%(form)s AND UNIVERSITY_KEY=%(school)s", case)
            cursor.execute("DELETE dbo.QA_OPENDATA_STAT_AUDIT_RESULT WHERE QA_OPENDATA_STAT_KEY=%(form)s AND UNIVERSITY_KEY=%(school)s", case)
            cursor.execute("DELETE dbo.QA_OPENDATA_STAT_AUDIT_FORM_UNIVERSITY WHERE QA_OPENDATA_STAT_KEY=%(form)s AND UNIVERSITY_KEY=%(school)s", case)
            cursor.execute("DELETE dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_LOG WHERE PERIOD_KEY=%(period)s AND UNIVERSITY_KEY=%(school)s", case)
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
                VALUES(%(form)s,%(school)s,1,%(state)s,N'data-v1',1,CASE WHEN %(state)s='COMPLETED' THEN 1 ELSE 0 END,
                  CASE WHEN %(state)s='COMPLETED' THEN %(form)s END);
                INSERT dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE(AUDIT_SIGNATURE_KEY,AUDIT_SIGNATURE_SERIAL_KEY,PERIOD_KEY,UNIVERSITY_KEY,HAVE_FILE,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,SECTION,REQUIREMENT_REVISION,
                  APPLICABILITY_REVISION,EXPECTED_REPORT_COUNT,APPLICABILITY_SOURCE_REVISION,APPLICABILITY_ESTABLISHED_AT_UTC)
                VALUES(%(form)s,1,%(period)s,%(school)s,%(signed)s,N'Y',N'2026/11/19 00:00:00',%(user)s,7,N'First',1,1,%(count)s,N'fixture-roster-v1',SYSUTCDATETIME());
                """

COMPLETED = """
                INSERT dbo.QA_OPENDATA_STAT_AUDIT_RESULT(AUDIT_RESULT_KEY,AUDIT_RESULT_SERIAL_KEY,QA_OPENDATA_STAT_KEY,ERROR_ID,COMMENT,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,UNIVERSITY_KEY)
                VALUES(%(form)s,1,%(form)s,N'Correct',N'fixture',N'Y',N'2026/11/19 00:00:00',%(user)s,7,%(school)s);
                INSERT dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG(AUDIT_RESULT_KEY,AUDIT_RESULT_SERIAL_KEY,QA_OPENDATA_STAT_KEY,ERROR_ID,COMMENT,ACTIVE,TRX_MODE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,LOCAL_HOST_IP,LOCAL_HOST_NAME,UNIVERSITY_KEY,
                  RESPONSE_REVISION,APPLICABILITY_GENERATION,DATA_REVISION,EVENT_TYPE,ACTOR_ISSUER,ACTOR_SUBJECT,RECORDED_AT_UTC)
                VALUES(%(form)s,1,%(form)s,N'Correct',N'fixture','Y','Add','2026/11/19 00:00:00',%(user)s,7,'','',%(school)s,1,1,N'data-v1','RESPONDED',N'fixture','11111111-1111-4111-8111-111111111111',SYSUTCDATETIME());

                """

SUBMISSION = """
                INSERT dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_LOG(AUDIT_SIGNATURE_KEY,AUDIT_SIGNATURE_SERIAL_KEY,PERIOD_KEY,UNIVERSITY_KEY,HAVE_FILE,ACTIVE,
                  TRX_MODE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,LOCAL_HOST_IP,LOCAL_HOST_NAME,SECTION,
                  SIGNATURE_SUBMISSION_KEY,REQUIREMENT_REVISION,SUMMARY_SHA256,EXPECTED_FILE_COUNT,SUBMITTED_AT_UTC,ACTOR_ISSUER,ACTOR_SUBJECT)
                VALUES(%(form)s,1,%(period)s,%(school)s,N'N','Y','Add','2026/11/19 00:00:00',%(user)s,7,'','',N'First',
                  %(submission)s,1,HASHBYTES('SHA2_256',N'fixture-summary'),1,SYSUTCDATETIME(),N'fixture','11111111-1111-4111-8111-111111111111');
                """

