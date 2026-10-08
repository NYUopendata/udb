"""Continuous local 教7 full/partial reimport and COUNT mismatch acceptance."""

import hashlib
import json
import os
import subprocess
from pathlib import Path

import pymssql
from verify_raw import compare_sql, expected_rows, university_keys


ROOT = Path(__file__).resolve().parents[7]
LOCAL = ROOT / 'src/cli/.local/teacher-promotion-preprocessing-20261008'
DB = 'IPWEB_TEACHER7_20261008'
TABLE = 'dbo.SIRD_REGULAR_TEACHER_PROMOTION_STATISTICS'


def options():
    raw = os.environ['TEACHER7_ACCEPTANCE_CONNECTION_STRING']
    values = {k.strip().lower(): v.strip() for k, v in
              (part.split('=', 1) for part in raw.split(';') if '=' in part)}
    assert values['server'] == '127.0.0.1,14349' and values['database'] == DB
    return values


def cli_command():
    mapping = {json.loads(p.read_text())['configId']: json.loads(p.read_text())
               for p in LOCAL.glob('*.manifest.json')}
    tech = mapping['teacher-promotion-113-tvedb-third']
    hedb = mapping['teacher-promotion-113-hedb-third']
    def manifest(item):
        return item['outputPath'].replace('.normalized.xlsx', '.manifest.json')
    return ['dotnet', 'run', '--no-build', '--project',
            str(ROOT / 'src/cli/src/IPWeb.AccountingImport.Cli/IPWeb.AccountingImport.Cli.csproj'),
            '--', 'teacher-promotion', 'import',
            '--tech-file', tech['outputPath'], '--tech-manifest', manifest(tech),
            '--hedb-file', hedb['outputPath'], '--hedb-manifest', manifest(hedb),
            '--config', str(ROOT / 'src/cli/docs/teacher/report-migration/teacher-promotion/normalization.json'),
            '--target', 'mssql']


def invoke(values):
    env = os.environ.copy()
    env['IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT'] = 'Test'
    env['IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING'] = (
        f"Server=127.0.0.1,14349;Database={DB};User Id={values['user id']};"
        f"Password={values['password']};Encrypt=False;TrustServerCertificate=True;")
    result = subprocess.run(cli_command(), cwd=ROOT, env=env,
                            capture_output=True, text=True, check=False)
    return result.returncode, json.loads(result.stdout)


def digest(rows):
    text = '\n'.join(sorted(json.dumps(row, ensure_ascii=False, default=str, sort_keys=True)
                            for row in rows))
    return hashlib.sha256(text.encode()).hexdigest()


def snapshot(connection):
    cur = connection.cursor(as_dict=True)
    cur.execute(f'SELECT * FROM {TABLE}')
    rows = cur.fetchall()
    cur.execute("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'")
    sequence = int(cur.fetchone()['NOW_VALUE'])
    return rows, sequence


def main():
    values = options()
    db = pymssql.connect(server='127.0.0.1', port=14349,
                         user=values['user id'], password=values['password'], database=DB)
    before, seq_before = snapshot(db)
    assert len(before) == 1248
    full_exit, full = invoke(values)
    after_full, seq_full = snapshot(db)
    assert full_exit == 0 and full['insertedRows'] == 0 and full['ignoredRows'] == 1248
    assert digest(before) == digest(after_full) and seq_before == seq_full

    selected = []
    for source in ('TVEDB', 'HEDB'):
        row = next(row for row in before if row['DATA_SOURCE'] == source
                   and row['PROMOTION_STATUS'] == 'B' and row['RANK'] == 'Asst.Prof.')
        selected.append(row)
    cur = db.cursor()
    for row in selected:
        cur.execute(f'DELETE FROM {TABLE} WHERE RPT_SEQ=%s', (row['RPT_SEQ'],))
    db.commit()
    after_delete, seq_delete = snapshot(db)
    assert len(after_delete) == 1246 and seq_delete == seq_full
    existing_digest = digest(after_delete)
    partial_exit, partial = invoke(values)
    after_partial, seq_partial = snapshot(db)
    retained_ids = {row['RPT_SEQ'] for row in after_delete}
    retained_after = [r for r in after_partial if r['RPT_SEQ'] in retained_ids]
    assert partial_exit == 0 and partial['insertedRows'] == 2 and partial['ignoredRows'] == 1246
    assert len(after_partial) == 1248 and seq_partial == seq_delete + 2
    if digest(retained_after) != existing_digest:
        before_by_id = {r['RPT_SEQ']: r for r in after_delete}
        after_by_id = {r['RPT_SEQ']: r for r in retained_after}
        differences = [(key, before_by_id.get(key), after_by_id.get(key))
                       for key in sorted(set(before_by_id) | set(after_by_id))
                       if before_by_id.get(key) != after_by_id.get(key)]
        raise AssertionError(('retained row drift', len(differences), differences[:1]))
    restored_rows = compare_sql(expected_rows(university_keys(db))[0], db)
    assert restored_rows == 1248

    changed = next(row for row in after_partial if row['DATA_SOURCE'] == 'HEDB'
                   and row['PROMOTION_STATUS'] == 'A')
    cur.execute(f'UPDATE {TABLE} SET [COUNT]=[COUNT]+1 WHERE RPT_SEQ=%s', (changed['RPT_SEQ'],))
    db.commit()
    after_change, seq_change = snapshot(db)
    change_digest = digest(after_change)
    mismatch_exit, mismatch = invoke(values)
    after_mismatch, seq_mismatch = snapshot(db)
    assert mismatch_exit == 0 and mismatch['insertedRows'] == 0
    assert mismatch['ignoredRows'] == 1248 and mismatch['ignoredCountDifferences'] == 1
    assert digest(after_mismatch) == change_digest and seq_mismatch == seq_change
    db.close()
    print(json.dumps({'schema': 'teacher7.reimport-acceptance.v1',
                      'fullReimport': {'inserted': 0, 'ignored': 1248,
                                       'existingUnchanged': True, 'sequenceUnchanged': True},
                      'partialReimport': {'retainedRows': 1246, 'inserted': 2,
                                          'ignored': 1246, 'retainedUnchanged': True,
                                          'sequenceAdded': 2, 'originalOracleRows': restored_rows},
                      'differentExistingCount': {'inserted': 0, 'ignored': 1248,
                                                  'countDifferences': 1,
                                                  'existingUnchanged': True,
                                                  'sequenceUnchanged': True},
                      'result': 'PASS'}, ensure_ascii=False))


if __name__ == '__main__':
    main()
