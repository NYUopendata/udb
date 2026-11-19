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
    env=dict(os.environ,VERIFICATION_CONSOLIDATED_RUN=run,VERIFICATION_CONSOLIDATED_CONNECTION=connection,
             VERIFICATION_SQL_MACHINE=info['Config']['Hostname'])
    try:
        return subprocess.run(['dotnet','test','src/verification/tests/IP.Verification.Sql.Tests/IP.Verification.Sql.Tests.csproj',
        '--no-build','--filter','FullyQualifiedName~LegacyConsolidated',
        '--logger','console;verbosity=minimal'],cwd=ROOT,env=env).returncode
    finally:
        database=importlib.import_module('legacy-consolidated')
        with database.connect() as cleanup:
            cleanup.autocommit(False)
            cursor=cleanup.cursor()
            try:
                cursor.execute('DELETE l FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG l JOIN dbo.QA_OPENDATA_STAT_AUDIT_FORM f ON f.QA_OPENDATA_STAT_KEY=l.QA_OPENDATA_STAT_KEY WHERE f.FORM_KEY=%s AND f.TRX_USER_KEY=%s',(run,'WI06'))
                cursor.execute('DELETE dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE FORM_KEY=%s AND TRX_USER_KEY=%s',(run,'WI06'))
                cursor.execute('SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE FORM_KEY=%s',(run,))
                if cursor.fetchone()[0] != 0: raise RuntimeError('Committed test fixture cleanup failed')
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
