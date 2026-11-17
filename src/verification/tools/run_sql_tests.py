"""Run SQL tests only against the existing guarded container; never print credentials."""
import argparse
import os
from pathlib import Path
import subprocess
import sys

ROOT = Path(__file__).resolve().parents[3]
sys.path.insert(0, str(ROOT / 'external/as-is-candidates/verification/local-db'))
import manage


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--results-directory', required=True)
    args = parser.parse_args()
    info = manage.guard(manage.inspect())
    manage.endpoint()
    secret = manage.credentials()
    def quote(value):
        return '"' + value.replace('"', '""') + '"'
    connection = ('Server=127.0.0.1,14339;Database=VerificationMigration;'
                  'User ID=' + quote(secret['username']) + ';Password=' + quote(secret['password']) +
                  ';Encrypt=True;TrustServerCertificate=True;Connect Timeout=5;Application Name=VerificationSqlTests')
    env = dict(os.environ, VERIFICATION_SQL_CONNECTION=connection,
               VERIFICATION_SQL_MACHINE=info['Config']['Hostname'])
    return subprocess.run(['dotnet', 'test', 'src/verification/Verification.Sql.slnx', '--nologo',
                           '--logger', 'trx;LogFileName=sql.trx', '--results-directory', args.results_directory],
                          cwd=ROOT, env=env).returncode


if __name__ == '__main__':
    try:
        sys.exit(main())
    except Exception:
        print('SQL test environment failed before verification; inspect the guarded local container. No credentials emitted.', file=sys.stderr)
        sys.exit(2)
