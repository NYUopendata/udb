"""Run consolidated SQL guard scenarios with private local credentials."""
import importlib
import os
from pathlib import Path
import subprocess
import sys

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
    env=dict(os.environ,VERIFICATION_CONSOLIDATED_CONNECTION=connection,
             VERIFICATION_SQL_MACHINE=info['Config']['Hostname'])
    return subprocess.run(['dotnet','test','src/verification/tests/IP.Verification.Sql.Tests/IP.Verification.Sql.Tests.csproj',
        '--no-build','--filter','FullyQualifiedName~LegacyConsolidatedSqlDatabaseTests',
        '--logger','console;verbosity=minimal'],cwd=ROOT,env=env).returncode


if __name__=='__main__':
    try: sys.exit(main())
    except Exception:
        print('Consolidated SQL environment verification failed; credentials omitted.',file=sys.stderr)
        sys.exit(2)
