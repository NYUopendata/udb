"""Accept 教7 partial import from a pre-seeded, never-cleared target database."""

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
DB = 'IPWEB_TEACHER7_PARTIAL_20261008'
SOURCE_DB = 'IPWEB_TEACHER7_ROLLBACK_20261008'
TABLE = 'dbo.SIRD_REGULAR_TEACHER_PROMOTION_STATISTICS'


def options():
    raw = os.environ['TEACHER7_ACCEPTANCE_CONNECTION_STRING']
    values = {k.strip().lower(): v.strip() for k, v in
              (part.split('=', 1) for part in raw.split(';') if '=' in part)}
    assert values['server'] == '127.0.0.1,14349' and values['database'] == DB
    return values


def connect(values, database):
    return pymssql.connect(server='127.0.0.1', port=14349,
                           user=values['user id'], password=values['password'], database=database)


def snapshot(db):
    cursor = db.cursor(as_dict=True)
    cursor.execute(f'SELECT * FROM {TABLE}')
    rows = cursor.fetchall()
    cursor.execute("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'")
    return rows, int(cursor.fetchone()['NOW_VALUE'])


def digest(rows):
    values = sorted(json.dumps(row, ensure_ascii=False, default=str, sort_keys=True) for row in rows)
    return hashlib.sha256('\n'.join(values).encode()).hexdigest()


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
                        choices=(DB, 'IPWEB_TEACHER7_PARTIAL_FINAL_20261008'))
    parser.add_argument('--source-database', default=SOURCE_DB,
                        choices=(SOURCE_DB, 'IPWEB_TEACHER7_FINAL_20261008'))
    args = parser.parse_args()
    DB, SOURCE_DB = args.database, args.source_database
    values = options()
    target = connect(values, DB)
    source = connect(values, SOURCE_DB)
    source_rows, source_seq = snapshot(source)
    assert len(source_rows) == 1248
    assert compare_sql(expected_rows(university_keys(source))[0], source) == 1248
    initial_rows, initial_seq = snapshot(target)
    assert initial_rows == [] and initial_seq == 0, 'Target must be a fresh isolated DB'
    excluded = [next(row for row in source_rows if row['DATA_SOURCE'] == ds
                     and row['PROMOTION_STATUS'] == 'B' and row['RANK'] == 'Asst.Prof.')
                for ds in ('TVEDB', 'HEDB')]
    columns = ('TEACHER_PROMOTION_KEY', 'TEACHER_PROMOTION_SERIAL_KEY', 'YEAR', 'DATA_SOURCE',
               'UNIVERSITY_KEY', 'MOE_AUTHORIZE', 'PROMOTION_TYPE', 'PROMOTION_STATUS',
               'RANK', 'COUNT', 'HAVE_DATA', 'ACTIVE', 'TRX_DATE', 'TRX_USER_KEY',
               'TRX_USER_SERIAL_KEY')
    names = ','.join(f'[{name}]' for name in columns)
    cursor = target.cursor()
    cursor.execute(f'''INSERT INTO {TABLE} ({names})
                      SELECT {names} FROM [{SOURCE_DB}].{TABLE}
                      WHERE RPT_SEQ NOT IN (%s,%s)''',
                   (excluded[0]['RPT_SEQ'], excluded[1]['RPT_SEQ']))
    assert cursor.rowcount == 1246
    cursor.execute("UPDATE dbo.SYS_SEQ SET NOW_VALUE=%s WHERE ID='SEQ_RPT'", (source_seq,))
    target.commit()
    seeded, seq_seeded = snapshot(target)
    assert len(seeded) == 1246 and seq_seeded == source_seq
    seed_digest = digest(seeded)
    retained_ids = {row['RPT_SEQ'] for row in seeded}

    code, stdout, stderr = invoke(values)
    assert code == 0, (stdout[-1000:], stderr[-1000:])
    result = json.loads(stdout)
    final_rows, final_seq = snapshot(target)
    assert result['insertedRows'] == 2 and result['ignoredRows'] == 1246
    assert len(final_rows) == 1248 and final_seq == seq_seeded + 2
    retained_after = [row for row in final_rows if row['RPT_SEQ'] in retained_ids]
    assert len(retained_after) == 1246 and digest(retained_after) == seed_digest
    oracle_rows = compare_sql(expected_rows(university_keys(target))[0], target)
    target.close()
    source.close()
    print(json.dumps({'schema': 'teacher7.seeded-partial-acceptance.v1',
                      'sourceDatabase': SOURCE_DB, 'sourceOracleRows': 1248,
                      'seededRows': 1246, 'seedDigest': seed_digest,
                      'seedSequence': seq_seeded, 'inserted': 2, 'ignored': 1246,
                      'seededRowsUnchanged': True, 'finalSequence': final_seq,
                      'finalRows': len(final_rows), 'originalOracleRows': oracle_rows,
                      'result': 'PASS'}, ensure_ascii=False))


if __name__ == '__main__':
    main()
