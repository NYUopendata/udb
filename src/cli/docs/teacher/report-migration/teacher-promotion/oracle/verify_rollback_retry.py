"""Exercise a real SQL failure and retry against the disposable 教7 database."""

import argparse
import hashlib
import json
import os
import subprocess
from pathlib import Path

import pymssql

from verify_raw import compare_sql, expected_rows, university_keys


ROOT = Path(__file__).resolve().parents[7]
LOCAL = ROOT / 'src/cli/.local/teacher-promotion-preprocessing-20261008'
DB = 'IPWEB_TEACHER7_ROLLBACK_20261008'
SOURCE_DB = 'IPWEB_TEACHER7_20261008'
TABLE = 'dbo.SIRD_REGULAR_TEACHER_PROMOTION_STATISTICS'
CONSTRAINT = 'CK_Teacher7_ForcedFailure'


def options():
    raw = os.environ['TEACHER7_ACCEPTANCE_CONNECTION_STRING']
    values = {k.strip().lower(): v.strip() for k, v in
              (part.split('=', 1) for part in raw.split(';') if '=' in part)}
    assert values['server'] == '127.0.0.1,14349' and values['database'] == DB
    return values


def connection(values):
    return pymssql.connect(server='127.0.0.1', port=14349,
                           user=values['user id'], password=values['password'], database=DB)


def snapshot(db):
    cur = db.cursor(as_dict=True)
    cur.execute(f'SELECT * FROM {TABLE}')
    rows = cur.fetchall()
    cur.execute("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'")
    seq = int(cur.fetchone()['NOW_VALUE'])
    return rows, seq


def digest(rows):
    lines = sorted(json.dumps(row, ensure_ascii=False, default=str, sort_keys=True) for row in rows)
    return hashlib.sha256('\n'.join(lines).encode()).hexdigest()


def command():
    manifests = {json.loads(path.read_text())['configId']: json.loads(path.read_text())
                 for path in LOCAL.glob('*.manifest.json')}
    tech = manifests['teacher-promotion-113-tvedb-third']
    hedb = manifests['teacher-promotion-113-hedb-third']
    def path(item):
        return item['outputPath'].replace('.normalized.xlsx', '.manifest.json')
    return ['dotnet', 'run', '--no-build', '--project',
            str(ROOT / 'src/cli/src/IPWeb.AccountingImport.Cli/IPWeb.AccountingImport.Cli.csproj'),
            '--', 'teacher-promotion', 'import',
            '--tech-file', tech['outputPath'], '--tech-manifest', path(tech),
            '--hedb-file', hedb['outputPath'], '--hedb-manifest', path(hedb),
            '--config', str(ROOT / 'src/cli/docs/teacher/report-migration/teacher-promotion/normalization.json'),
            '--target', 'mssql']


def invoke(values):
    env = os.environ.copy()
    env['IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT'] = 'Test'
    env['IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING'] = (
        f"Server=127.0.0.1,14349;Database={DB};User Id={values['user id']};"
        f"Password={values['password']};Encrypt=False;TrustServerCertificate=True;")
    result = subprocess.run(command(), cwd=ROOT, env=env,
                            capture_output=True, text=True, check=False)
    return result.returncode, result.stdout, result.stderr


def main():
    global DB, SOURCE_DB
    parser = argparse.ArgumentParser()
    parser.add_argument('--database', default=DB,
                        choices=(DB, 'IPWEB_TEACHER7_ROLLBACK_FINAL_20261008'))
    parser.add_argument('--source-database', default=SOURCE_DB,
                        choices=(SOURCE_DB, 'IPWEB_TEACHER7_FINAL_20261008'))
    args = parser.parse_args()
    DB, SOURCE_DB = args.database, args.source_database
    values = options()
    db = connection(values)
    rows, seq = snapshot(db)
    assert rows == [] and seq == 0, 'Rollback database must be fresh'
    cur = db.cursor()
    columns = ('TEACHER_PROMOTION_KEY', 'TEACHER_PROMOTION_SERIAL_KEY', 'YEAR', 'DATA_SOURCE',
               'UNIVERSITY_KEY', 'MOE_AUTHORIZE', 'PROMOTION_TYPE', 'PROMOTION_STATUS',
               'RANK', 'COUNT', 'HAVE_DATA', 'ACTIVE', 'TRX_DATE', 'TRX_USER_KEY',
               'TRX_USER_SERIAL_KEY')
    names = ','.join(f'[{name}]' for name in columns)
    cur.execute(f'''INSERT INTO {TABLE} ({names})
                    SELECT TOP (1) {names} FROM [{SOURCE_DB}].{TABLE}
                    WHERE DATA_SOURCE='TVEDB' AND TEACHER_PROMOTION_KEY='000000000001' ''')
    assert cur.rowcount == 1
    cur.execute("UPDATE dbo.SYS_SEQ SET NOW_VALUE=1 WHERE ID='SEQ_RPT'")
    cur.execute(f'''ALTER TABLE {TABLE} WITH NOCHECK ADD CONSTRAINT {CONSTRAINT}
                    CHECK ([COUNT] < 0)''')
    db.commit()
    seeded, seq_seeded = snapshot(db)
    assert len(seeded) == 1 and seq_seeded == 1
    digest_seeded = digest(seeded)

    failed_code, failed_stdout, failed_stderr = invoke(values)
    failed_rows, failed_seq = snapshot(db)
    assert failed_code != 0, (failed_code, failed_stdout[-1000:])
    assert 'CK_Teacher7_ForcedFailure' in failed_stderr or 'CK_Teacher7_ForcedFailure' in failed_stdout
    assert len(failed_rows) == 1 and digest(failed_rows) == digest_seeded
    assert failed_seq == seq_seeded, (failed_seq, seq_seeded)

    cur.execute(f'ALTER TABLE {TABLE} DROP CONSTRAINT {CONSTRAINT}')
    db.commit()
    retry_code, retry_stdout, retry_stderr = invoke(values)
    assert retry_code == 0, (retry_stdout[-1000:], retry_stderr[-1000:])
    result = json.loads(retry_stdout)
    final_rows, final_seq = snapshot(db)
    assert result['insertedRows'] == 1247 and result['ignoredRows'] == 1
    assert len(final_rows) == 1248 and final_seq == seq_seeded + 1247
    seed_after = next(row for row in final_rows if row['RPT_SEQ'] == seeded[0]['RPT_SEQ'])
    assert seed_after == seeded[0]
    oracle_rows = compare_sql(expected_rows(university_keys(db))[0], db)
    db.close()
    print(json.dumps({'schema': 'teacher7.rollback-retry-acceptance.v1',
                      'sqlFailure': {'exitNonzero': True, 'checkConstraint': CONSTRAINT,
                                     'existingRowsUnchanged': True, 'sequenceUnchanged': True},
                      'retry': {'inserted': 1247, 'ignored': 1, 'rows': len(final_rows),
                                'originalOracleRows': oracle_rows, 'existingRowUnchanged': True},
                      'result': 'PASS'}, ensure_ascii=False))


if __name__ == '__main__':
    main()
