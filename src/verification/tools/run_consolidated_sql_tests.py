"""Run consolidated SQL guard scenarios with private local credentials."""
import importlib
import json
import os
from pathlib import Path
import subprocess
import sys
import uuid
from consolidated_school_check_fixtures import SchoolCheckFixtures

ROOT=Path(__file__).resolve().parents[3]
sys.path.insert(0,str(ROOT/'external/as-is-candidates/verification/local-db'))
import manage


def main():
    importlib.import_module('legacy-consolidated').verify()
    info=manage.guard(manage.inspect())
    secret=manage.credentials()
    def quote(value): return '"'+value.replace('"','""')+'"'
    connection=('Server=127.0.0.1,14339;Database=VerificationLegacyConsolidated;User ID='
        +quote(secret['username'])+';Password='+quote(secret['password'])
        +';Encrypt=True;TrustServerCertificate=True;Connect Timeout=5')
    run='WI06_RUN_'+uuid.uuid4().hex
    catalog=uuid.uuid4().hex[:12]
    guard_periods={name:uuid.uuid4().hex[:12] for name in ("CLOSED","EXPIRED","MISSING","RACE","MIXED","HTTP_CREATE","HTTP_REVOKED","HTTP_FAULT","DI_READ","DI_DISABLED","DI_CREATE","DI_DUPLICATE","HTTP_EXPIRED","UPDATE_NOOP","UPDATE_RACE","UPDATE_FAULT","UPDATE_BINDING")}
    creation_report=uuid.uuid4().hex[:12]
    http_report=uuid.uuid4().hex[:12]
    concurrent_report=uuid.uuid4().hex[:12]
    fault_report=uuid.uuid4().hex[:12]
    fault_name="WI06_FAULT_"+uuid.uuid4().hex
    fault_resource=fault_name.lower().replace('_','-')
    recovery=Path("/tmp")/("verification-consolidated-"+run+".json")
    sequence="WI06SEQ_"+uuid.uuid4().hex[:12]
    school_checks=SchoolCheckFixtures(catalog)
    env_school=school_checks.environment()
    catalog_created=False
    fault_dropped=False
    database=importlib.import_module('legacy-consolidated')
    env=dict(os.environ,VERIFICATION_CONSOLIDATED_CREATION_REPORT=creation_report,VERIFICATION_CONSOLIDATED_FAULT_RESOURCE=fault_resource,VERIFICATION_CONSOLIDATED_SEQUENCE=sequence,VERIFICATION_CONSOLIDATED_FAULT_REPORT=fault_report,VERIFICATION_CONSOLIDATED_FAULT_REASON=fault_name,VERIFICATION_CONSOLIDATED_CONCURRENT_REPORT=concurrent_report,VERIFICATION_CONSOLIDATED_HTTP_REPORT=http_report,VERIFICATION_CONSOLIDATED_CATALOG=catalog,VERIFICATION_CONSOLIDATED_RUN=run,VERIFICATION_CONSOLIDATED_CONNECTION=connection,
             VERIFICATION_SQL_MACHINE=info['Config']['Hostname'])
    env.update(env_school)
    env.update({"VERIFICATION_CONSOLIDATED_PERIOD_"+name:key for name,key in guard_periods.items()})
    recovery.write_text(json.dumps(dict(database="VerificationLegacyConsolidated",run=run,catalog=catalog,guard_periods=guard_periods,
        reports=[http_report,concurrent_report,fault_report,creation_report],trigger=fault_name,sequence=sequence,owned_fixed_sequence="SEQ_RPT",school_checks=school_checks.cases)))
    try:
        with database.connect() as setup:
            setup.autocommit(False)
            cursor=setup.cursor()
            cursor.execute("INSERT dbo.SYS_B_PERIOD(PERIOD_KEY,PERIOD_SERIAL_KEY,YEAR,SEMESTER,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) VALUES(%s,1,115,1,'Y','2026/11/19 00:00:00','WI06',1)",(catalog,))
            cursor.execute("INSERT dbo.SBR_REPORT_DISPLAY(REPORT_DISPLAY_KEY,REPORT_DISPLAY_SERIAL_KEY,REPORT_NAME,REPORT_DESC,REPORT_SEQ,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) VALUES(%s,1,%s,'fixture',1,'Y','2026/11/19 00:00:00','WI06',1)",(catalog,run))
            cursor.execute("UPDATE dbo.SBR_REPORT_DISPLAY SET DISPLAY_ON_OPENDATA='Current' WHERE REPORT_DISPLAY_KEY=%s",(catalog,))
            cursor.execute("INSERT dbo.SYS_B_USER(USER_KEY,USER_SERIAL_KEY,USER_ID,USER_NAME,JOB_TITLE,PASSWORD,E_MAIL,IP_ADR,FIRST_TIME,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) VALUES(%s,7,%s,'fixture','fixture','not-a-login','fixture@example.invalid','127.0.0.1','N','Y','2026/11/19 00:00:00','WI06',1)",(catalog,catalog))
            cursor.execute("INSERT dbo.SBR_REPORT_DISPLAY(REPORT_DISPLAY_KEY,REPORT_DISPLAY_SERIAL_KEY,REPORT_NAME,REPORT_DESC,REPORT_SEQ,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) VALUES(%s,1,%s,'http fixture',2,'Y','2026/11/19 00:00:00','WI06',1)",(http_report,run))
            cursor.execute("INSERT dbo.SBR_REPORT_DISPLAY(REPORT_DISPLAY_KEY,REPORT_DISPLAY_SERIAL_KEY,REPORT_NAME,REPORT_DESC,REPORT_SEQ,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) VALUES(%s,1,%s,'concurrent fixture',3,'Y','2026/11/19 00:00:00','WI06',1)",(concurrent_report,run))
            cursor.execute("INSERT dbo.SBR_REPORT_DISPLAY(REPORT_DISPLAY_KEY,REPORT_DISPLAY_SERIAL_KEY,REPORT_NAME,REPORT_DESC,REPORT_SEQ,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) VALUES(%s,1,%s,'fault fixture',4,'Y','2026/11/19 00:00:00','WI06',1)",(fault_report,run))
            cursor.execute("INSERT dbo.SBR_REPORT_DISPLAY(REPORT_DISPLAY_KEY,REPORT_DISPLAY_SERIAL_KEY,REPORT_NAME,REPORT_DESC,REPORT_SEQ,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,DISPLAY_ON_OPENDATA) VALUES(%s,1,%s,'creation fixture',5,'Y','2026/11/19 00:00:00','WI06',1,'Current')",(creation_report,run))
            cursor.execute("INSERT dbo.QA_OPENDATA_STAT_AUDIT_STAGE_WINDOW(PERIOD_KEY,SECTION,OPEN_AT_UTC,CLOSE_AT_UTC) VALUES(%s,N'First',DATEADD(day,-1,SYSUTCDATETIME()),DATEADD(day,1,SYSUTCDATETIME()))",(catalog,))
            cursor.execute("SELECT ID FROM dbo.SYS_SEQ WITH(UPDLOCK,HOLDLOCK) WHERE ID='SEQ_RPT'")
            if cursor.fetchone() is not None:
                raise RuntimeError('SEQ_RPT already exists; refusing to adopt or consume an unowned local sequence')
            cursor.execute("INSERT dbo.SYS_SEQ(ID,DESCRIPTION,NOW_VALUE,START_VAL,MAX_VAL,ID_LEN) VALUES('SEQ_RPT',%s,1000000,1,2147483647,12)",(run,))
            cursor.execute("INSERT dbo.SYS_SEQ(ID,DESCRIPTION,NOW_VALUE,START_VAL,MAX_VAL,ID_LEN) VALUES(%s,%s,100,1,2147483647,12)",(sequence,run))
            for name,key in guard_periods.items():
                cursor.execute("INSERT dbo.SYS_B_PERIOD(PERIOD_KEY,PERIOD_SERIAL_KEY,YEAR,SEMESTER,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) VALUES(%s,1,115,1,'Y','2026/11/19 00:00:00','WI06',1)",(key,))
                if name!='MISSING':
                    cursor.execute("INSERT dbo.QA_OPENDATA_STAT_AUDIT_STAGE_WINDOW(PERIOD_KEY,SECTION,OPEN_AT_UTC,CLOSE_AT_UTC,CLOSED_AT_UTC) VALUES(%s,N'First',DATEADD(day,-2,SYSUTCDATETIME()),DATEADD(day,%s,SYSUTCDATETIME()),CASE WHEN %s=1 THEN DATEADD(hour,-1,SYSUTCDATETIME()) END)",(key,-1 if name.endswith('EXPIRED') else 1,1 if name=='CLOSED' else 0))
            # Identifier and literal are generated here from UUID hex, never external input.
            cursor.execute(f"CREATE TRIGGER dbo.[{fault_name}] ON dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG AFTER INSERT AS BEGIN IF EXISTS(SELECT 1 FROM inserted WHERE CLOSE_REASON=N'{fault_name}' OR (TRX_MODE=N'Add' AND RESOURCE_ID=N'{fault_resource}') OR (TRX_MODE=N'Update' AND CLOSE_REASON IS NULL AND PERIOD_KEY=N'{guard_periods['UPDATE_FAULT']}')) BEGIN ;THROW 51036,'wi06-sensitive-fault',1; END; END;")
            school_checks.seed(cursor)
            setup.commit()
            catalog_created=True
        code=subprocess.run(['dotnet','test','src/verification/tests/IP.Verification.Sql.Tests/IP.Verification.Sql.Tests.csproj',
        '--no-build','--filter','FullyQualifiedName~LegacyConsolidated',
        '--logger','console;verbosity=minimal'],cwd=ROOT,env=env).returncode
        # Optional: downgrade/restore rehearsal on the data the product writer just committed, before cleanup.
        target=os.environ.get('VERIFICATION_REHEARSAL_OUTPUT')
        if code==0 and target:
            # Test-only fault triggers are schema objects; remove them first so the schema matches its marker.
            with database.connect() as quiet:
                cursor=quiet.cursor()
                cursor.execute(f"DROP TRIGGER dbo.[{fault_name}]")
                school_checks.drop_trigger(cursor)
            fault_dropped=True
            from result_response_rehearsal import rehearse
            try: outcome=rehearse(database,school_checks.cases)
            except (RuntimeError,AssertionError) as error:  # Messages are composed locally; no driver text.
                outcome={'status':'FAIL','error_type':type(error).__name__,'message':str(error)}; code=1
            except Exception as error:
                outcome={'status':'FAIL','error_type':type(error).__name__}; code=1
            Path(target).write_text(json.dumps(outcome,ensure_ascii=False,indent=2)+'\n')
        return code
    finally:
        database=importlib.import_module('legacy-consolidated')
        with database.connect() as cleanup:
            cleanup.autocommit(False)
            cursor=cleanup.cursor()
            try:
                school_checks.cleanup(cursor)
                if catalog_created and not fault_dropped:
                    cursor.execute(f"DROP TRIGGER dbo.[{fault_name}]")
                cursor.execute('DELETE l FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG l JOIN dbo.QA_OPENDATA_STAT_AUDIT_FORM f ON f.QA_OPENDATA_STAT_KEY=l.QA_OPENDATA_STAT_KEY WHERE (f.FORM_KEY=%s AND f.TRX_USER_KEY=%s) OR (f.PERIOD_KEY=%s AND f.TRX_USER_KEY=%s)',(run,'WI06',catalog,catalog))
                cursor.execute('DELETE dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE (FORM_KEY=%s AND TRX_USER_KEY=%s) OR (PERIOD_KEY=%s AND TRX_USER_KEY=%s)',(run,'WI06',catalog,catalog))
                cursor.execute('SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE FORM_KEY=%s OR (PERIOD_KEY=%s AND TRX_USER_KEY=%s)',(run,catalog,catalog))
                if cursor.fetchone()[0] != 0: raise RuntimeError('Committed test fixture cleanup failed')
                if catalog_created:
                    cursor.execute("DELETE dbo.QA_OPENDATA_STAT_AUDIT_STAGE_WINDOW WHERE PERIOD_KEY=%s",(catalog,))
                    cursor.execute("DELETE dbo.SYS_SEQ WHERE ID=%s AND DESCRIPTION=%s",(sequence,run))
                    cursor.execute("DELETE dbo.SYS_SEQ WHERE ID='SEQ_RPT' AND DESCRIPTION=%s",(run,))
                    cursor.execute("DELETE dbo.SYS_B_USER WHERE USER_KEY=%s AND USER_ID=%s AND TRX_USER_KEY='WI06'",(catalog,catalog))
                    cursor.execute("DELETE dbo.SBR_REPORT_DISPLAY WHERE REPORT_DISPLAY_KEY=%s AND REPORT_NAME=%s AND TRX_USER_KEY='WI06'",(catalog,run))
                    cursor.execute("DELETE dbo.SBR_REPORT_DISPLAY WHERE REPORT_DISPLAY_KEY=%s AND REPORT_NAME=%s AND TRX_USER_KEY='WI06'",(http_report,run))
                    cursor.execute("DELETE dbo.SBR_REPORT_DISPLAY WHERE REPORT_DISPLAY_KEY=%s AND REPORT_NAME=%s AND TRX_USER_KEY='WI06'",(concurrent_report,run))
                    cursor.execute("DELETE dbo.SBR_REPORT_DISPLAY WHERE REPORT_DISPLAY_KEY=%s AND REPORT_NAME=%s AND TRX_USER_KEY='WI06'",(fault_report,run))
                    cursor.execute("DELETE dbo.SBR_REPORT_DISPLAY WHERE REPORT_DISPLAY_KEY=%s AND REPORT_NAME=%s AND TRX_USER_KEY='WI06'",(creation_report,run))
                    cursor.execute("DELETE dbo.SYS_B_PERIOD WHERE PERIOD_KEY=%s AND TRX_USER_KEY='WI06'",(catalog,))
                for key in guard_periods.values():
                    cursor.execute("DELETE l FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG l JOIN dbo.QA_OPENDATA_STAT_AUDIT_FORM f ON f.QA_OPENDATA_STAT_KEY=l.QA_OPENDATA_STAT_KEY WHERE f.PERIOD_KEY=%s AND f.TRX_USER_KEY=%s",(key,catalog))
                    cursor.execute("DELETE dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE PERIOD_KEY=%s AND TRX_USER_KEY=%s",(key,catalog))
                    cursor.execute("DELETE dbo.QA_OPENDATA_STAT_AUDIT_STAGE_WINDOW WHERE PERIOD_KEY=%s",(key,))
                    cursor.execute("DELETE dbo.SYS_B_PERIOD WHERE PERIOD_KEY=%s AND TRX_USER_KEY='WI06'",(key,))
                    cursor.execute("SELECT (SELECT COUNT(*) FROM dbo.SYS_B_PERIOD WHERE PERIOD_KEY=%s)+(SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_STAGE_WINDOW WHERE PERIOD_KEY=%s)+(SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE PERIOD_KEY=%s)+(SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG WHERE PERIOD_KEY=%s)",(key,key,key,key))
                    if cursor.fetchone()[0]!=0: raise RuntimeError('Creation boundary fixture cleanup failed')
                cursor.execute("SELECT (SELECT COUNT(*) FROM dbo.SYS_B_PERIOD WHERE PERIOD_KEY=%s)+(SELECT COUNT(*) FROM dbo.SBR_REPORT_DISPLAY WHERE REPORT_DISPLAY_KEY IN (%s,%s,%s,%s,%s))+(SELECT COUNT(*) FROM dbo.SYS_B_USER WHERE USER_KEY=%s)+(SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_STAGE_WINDOW WHERE PERIOD_KEY=%s)+(SELECT COUNT(*) FROM dbo.SYS_SEQ WHERE ID=%s)",(catalog,catalog,http_report,concurrent_report,fault_report,creation_report,catalog,catalog,sequence))
                if catalog_created and cursor.fetchone()[0] != 0: raise RuntimeError('Catalog fixture cleanup failed')
                cursor.execute("SELECT COUNT(*) FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT' AND DESCRIPTION=%s",(run,))
                if cursor.fetchone()[0]!=0: raise RuntimeError('Owned SEQ_RPT cleanup failed')
                cleanup.commit()
            except Exception:
                cleanup.rollback()
                raise
        database.verify()
        recovery.unlink()
        print('Committed fixtures for this run cleaned; unrelated data untouched.')


if __name__=='__main__':
    try: sys.exit(main())
    except Exception:
        print('Consolidated SQL environment verification failed; credentials omitted.',file=sys.stderr)
        sys.exit(2)
