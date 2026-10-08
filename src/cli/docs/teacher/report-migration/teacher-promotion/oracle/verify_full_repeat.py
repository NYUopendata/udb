"""Verify a completed 教7 database remains byte-equivalent on full reimport."""

import hashlib
import json
import os
import subprocess
from pathlib import Path

import pymssql

from verify_raw import compare_sql, expected_rows, university_keys


ROOT = Path(__file__).resolve().parents[7]
DB = 'IPWEB_TEACHER7_FINAL_20261008'
LOCAL = ROOT / 'src/cli/.local/teacher-promotion-preprocessing-20261008'


def main():
    raw = os.environ['TEACHER7_ACCEPTANCE_CONNECTION_STRING']
    values = {k.strip().lower(): v.strip() for k, v in
              (part.split('=', 1) for part in raw.split(';') if '=' in part)}
    assert values['server'] == '127.0.0.1,14349' and values['database'] == DB
    db = pymssql.connect(server='127.0.0.1', port=14349, database=DB,
                         user=values['user id'], password=values['password'])
    def snapshot():
        cursor = db.cursor(as_dict=True)
        cursor.execute('SELECT * FROM dbo.SIRD_REGULAR_TEACHER_PROMOTION_STATISTICS')
        rows = cursor.fetchall()
        cursor.execute("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'")
        rendered = sorted(json.dumps(row, ensure_ascii=False, sort_keys=True, default=str)
                          for row in rows)
        return len(rows), hashlib.sha256('\n'.join(rendered).encode()).hexdigest(), int(cursor.fetchone()['NOW_VALUE'])
    before = snapshot()
    assert before[0] == 1248
    manifests = {json.loads(path.read_text())['configId']: json.loads(path.read_text())
                 for path in LOCAL.glob('*.manifest.json')}
    tech = manifests['teacher-promotion-113-tvedb-third']
    hedb = manifests['teacher-promotion-113-hedb-third']
    def manifest(item):
        return item['outputPath'].replace('.normalized.xlsx', '.manifest.json')
    command = ['dotnet', 'run', '--no-build', '--project',
               str(ROOT / 'src/cli/src/IPWeb.AccountingImport.Cli/IPWeb.AccountingImport.Cli.csproj'),
               '--', 'teacher-promotion', 'import',
               '--tech-file', tech['outputPath'], '--tech-manifest', manifest(tech),
               '--hedb-file', hedb['outputPath'], '--hedb-manifest', manifest(hedb),
               '--config', str(ROOT / 'src/cli/docs/teacher/report-migration/teacher-promotion/normalization.json'),
               '--target', 'mssql']
    env = os.environ.copy()
    env['IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT'] = 'Test'
    env['IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING'] = (
        f"Server=127.0.0.1,14349;Database={DB};User Id={values['user id']};"
        f"Password={values['password']};Encrypt=False;TrustServerCertificate=True;")
    result = subprocess.run(command, cwd=ROOT, env=env, text=True, capture_output=True)
    assert result.returncode == 0, (result.stdout[-1000:], result.stderr[-1000:])
    actual = json.loads(result.stdout)
    assert actual['insertedRows'] == 0 and actual['ignoredRows'] == 1248
    assert actual['ignoredCountDifferences'] == 0
    after = snapshot()
    assert after == before
    oracle_rows = compare_sql(expected_rows(university_keys(db))[0], db)
    db.close()
    print(json.dumps({'schema': 'teacher7.full-repeat-acceptance.v1',
                      'database': DB, 'rows': before[0], 'digestSha256': before[1],
                      'sequence': before[2], 'inserted': 0, 'ignored': 1248,
                      'existingRowsUnchanged': True, 'sequenceUnchanged': True,
                      'originalOracleRows': oracle_rows, 'result': 'PASS'}, ensure_ascii=False))


if __name__ == '__main__':
    main()
