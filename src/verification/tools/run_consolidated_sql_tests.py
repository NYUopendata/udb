"""Run consolidated SQL guard scenarios with private local credentials."""
import importlib
import os
from pathlib import Path
import subprocess
import sys
import uuid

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
    http_report=uuid.uuid4().hex[:12]
    concurrent_report=uuid.uuid4().hex[:12]
    catalog_created=False
    database=importlib.import_module('legacy-consolidated')
    env=dict(os.environ,VERIFICATION_CONSOLIDATED_CONCURRENT_REPORT=concurrent_report,VERIFICATION_CONSOLIDATED_HTTP_REPORT=http_report,VERIFICATION_CONSOLIDATED_CATALOG=catalog,VERIFICATION_CONSOLIDATED_RUN=run,VERIFICATION_CONSOLIDATED_CONNECTION=connection,
             VERIFICATION_SQL_MACHINE=info['Config']['Hostname'])
    try:
        with database.connect() as setup:
            setup.autocommit(False)
            cursor=setup.cursor()
            cursor.execute("INSERT dbo.SYS_B_PERIOD(PERIOD_KEY,PERIOD_SERIAL_KEY,YEAR,SEMESTER,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) VALUES(%s,1,115,1,'Y','2026/11/19 00:00:00','WI06',1)",(catalog,))
            cursor.execute("INSERT dbo.SBR_REPORT_DISPLAY(REPORT_DISPLAY_KEY,REPORT_DISPLAY_SERIAL_KEY,REPORT_NAME,REPORT_DESC,REPORT_SEQ,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) VALUES(%s,1,%s,'fixture',1,'Y','2026/11/19 00:00:00','WI06',1)",(catalog,run))
            cursor.execute("INSERT dbo.SYS_B_USER(USER_KEY,USER_SERIAL_KEY,USER_ID,USER_NAME,JOB_TITLE,PASSWORD,E_MAIL,IP_ADR,FIRST_TIME,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) VALUES(%s,7,%s,'fixture','fixture','not-a-login','fixture@example.invalid','127.0.0.1','N','Y','2026/11/19 00:00:00','WI06',1)",(catalog,catalog))
            cursor.execute("INSERT dbo.SBR_REPORT_DISPLAY(REPORT_DISPLAY_KEY,REPORT_DISPLAY_SERIAL_KEY,REPORT_NAME,REPORT_DESC,REPORT_SEQ,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) VALUES(%s,1,%s,'http fixture',2,'Y','2026/11/19 00:00:00','WI06',1)",(http_report,run))
            cursor.execute("INSERT dbo.SBR_REPORT_DISPLAY(REPORT_DISPLAY_KEY,REPORT_DISPLAY_SERIAL_KEY,REPORT_NAME,REPORT_DESC,REPORT_SEQ,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) VALUES(%s,1,%s,'concurrent fixture',3,'Y','2026/11/19 00:00:00','WI06',1)",(concurrent_report,run))
            setup.commit()
            catalog_created=True
        return subprocess.run(['dotnet','test','src/verification/tests/IP.Verification.Sql.Tests/IP.Verification.Sql.Tests.csproj',
        '--no-build','--filter','FullyQualifiedName~LegacyConsolidated',
        '--logger','console;verbosity=minimal'],cwd=ROOT,env=env).returncode
    finally:
        database=importlib.import_module('legacy-consolidated')
        with database.connect() as cleanup:
            cleanup.autocommit(False)
            cursor=cleanup.cursor()
            try:
                cursor.execute('DELETE l FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG l JOIN dbo.QA_OPENDATA_STAT_AUDIT_FORM f ON f.QA_OPENDATA_STAT_KEY=l.QA_OPENDATA_STAT_KEY WHERE (f.FORM_KEY=%s AND f.TRX_USER_KEY=%s) OR (f.PERIOD_KEY=%s AND f.TRX_USER_KEY=%s)',(run,'WI06',catalog,catalog))
                cursor.execute('DELETE dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE (FORM_KEY=%s AND TRX_USER_KEY=%s) OR (PERIOD_KEY=%s AND TRX_USER_KEY=%s)',(run,'WI06',catalog,catalog))
                cursor.execute('SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE FORM_KEY=%s OR (PERIOD_KEY=%s AND TRX_USER_KEY=%s)',(run,catalog,catalog))
                if cursor.fetchone()[0] != 0: raise RuntimeError('Committed test fixture cleanup failed')
                if catalog_created:
                    cursor.execute("DELETE dbo.QA_OPENDATA_STAT_AUDIT_STAGE_WINDOW WHERE PERIOD_KEY=%s",(catalog,))
                    cursor.execute("DELETE dbo.SYS_B_USER WHERE USER_KEY=%s AND USER_ID=%s AND TRX_USER_KEY='WI06'",(catalog,catalog))
                    cursor.execute("DELETE dbo.SBR_REPORT_DISPLAY WHERE REPORT_DISPLAY_KEY=%s AND REPORT_NAME=%s AND TRX_USER_KEY='WI06'",(catalog,run))
                    cursor.execute("DELETE dbo.SBR_REPORT_DISPLAY WHERE REPORT_DISPLAY_KEY=%s AND REPORT_NAME=%s AND TRX_USER_KEY='WI06'",(http_report,run))
                    cursor.execute("DELETE dbo.SBR_REPORT_DISPLAY WHERE REPORT_DISPLAY_KEY=%s AND REPORT_NAME=%s AND TRX_USER_KEY='WI06'",(concurrent_report,run))
                    cursor.execute("DELETE dbo.SYS_B_PERIOD WHERE PERIOD_KEY=%s AND TRX_USER_KEY='WI06'",(catalog,))
                cursor.execute("SELECT (SELECT COUNT(*) FROM dbo.SYS_B_PERIOD WHERE PERIOD_KEY=%s)+(SELECT COUNT(*) FROM dbo.SBR_REPORT_DISPLAY WHERE REPORT_DISPLAY_KEY IN (%s,%s,%s))+(SELECT COUNT(*) FROM dbo.SYS_B_USER WHERE USER_KEY=%s)+(SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_STAGE_WINDOW WHERE PERIOD_KEY=%s)",(catalog,catalog,http_report,concurrent_report,catalog,catalog))
                if catalog_created and cursor.fetchone()[0] != 0: raise RuntimeError('Catalog fixture cleanup failed')
                cleanup.commit()
            except Exception:
                cleanup.rollback()
                raise
        print('Committed fixtures for this run cleaned; unrelated data untouched.')


if __name__=='__main__':
    try: sys.exit(main())
    except Exception:
        print('Consolidated SQL environment verification failed; credentials omitted.',file=sys.stderr)
        sys.exit(2)
