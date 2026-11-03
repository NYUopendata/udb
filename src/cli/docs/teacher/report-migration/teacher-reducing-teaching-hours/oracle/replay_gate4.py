"""Public CLI runner against allowlisted local SQL only; never puts credentials in artifacts."""
from __future__ import annotations
import hashlib
import json
import os
from pathlib import Path
import subprocess
import sys
from bootstrap_gate4 import DB, ROOT, TABLE, isolated

ARTIFACTS = Path('/tmp/udb-teacher21-gate3')
DOC = ROOT/'src/cli/docs/teacher/report-migration/teacher-reducing-teaching-hours'


def sha(path):
    return hashlib.sha256(Path(path).read_bytes()).hexdigest()


def guard_dsn(connection_string, allowed_database):
    fields = dict(part.split('=', 1) for part in connection_string.strip(';').split(';') if '=' in part)
    assert fields.get('Server') == '127.0.0.1,14352', 'Only local acceptance SQL is permitted'
    assert allowed_database in DB.values() and fields.get('Database') == allowed_database
    assert fields['Database'] != 'HEIP_114_PRODUCTION'
    return {'host': fields['Server'], 'catalog': fields['Database']}


def run(source, name, label):
    assert source in ('tvedb', 'moe') and name in DB
    dbname = DB[name]
    source_dir = ARTIFACTS/source
    base = str(next(source_dir.glob('*.manifest.json')))[:-len('.manifest.json')]
    out = ARTIFACTS/('gate4-'+label+'.json')
    err = ARTIFACTS/('gate4-'+label+'.stderr.log')
    issues = ARTIFACTS/('gate4-'+label+'.issues.csv')
    container = json.loads(subprocess.check_output(['docker', 'inspect',
        'udb-acceptance-teacher12-20261012']))[0]
    assert container['State']['Running']
    password = next(x.split('=', 1)[1] for x in container['Config']['Env']
                    if x.startswith('MSSQL_SA_PASSWORD='))
    env = os.environ.copy()
    env['IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING'] = (
        f'Server=127.0.0.1,14352;Database={dbname};User ID=sa;Password={password};'
        'Encrypt=False;TrustServerCertificate=True;')
    dsn = guard_dsn(env['IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING'], dbname)
    cmd = ['dotnet', 'run', '--no-build', '--project',
        'src/cli/src/IPWeb.AccountingImport.Cli/IPWeb.AccountingImport.Cli.csproj', '--',
        'teacher-reducing-teaching-hours', 'import', '--file', base+'.normalized.xlsx',
        '--manifest', base+'.manifest.json', '--config', str(DOC/f'normalization-{source}.json'),
        '--target', 'mssql', '--error-output', str(issues)]
    process = subprocess.run(cmd, cwd=ROOT, env=env, capture_output=True, text=True, timeout=600)
    out.write_text(process.stdout)
    err.write_text(process.stderr)
    try:
        payload = json.loads(process.stdout)
    except Exception:
        payload = {'unparsedStdoutHead': process.stdout[:400]}
    db = isolated(dbname)
    try:
        q = db.cursor(as_dict=True)
        q.execute(f'SELECT COUNT(*) AS n,SUM(hours) AS total FROM dbo.[{TABLE}]')
        row = q.fetchone()
        q.execute(f"SELECT active,COUNT(*) n FROM dbo.[{TABLE}] GROUP BY active")
        actives = {x['active']: x['n'] for x in q.fetchall()}
    finally:
        db.close()
    return {'label': label, 'source': source, 'database': dbname, 'dsn': dsn,
            'exit': process.returncode,
            'success': payload.get('success'), 'totals': payload.get('totals'),
            'errorCode': payload.get('code'), 'message': payload.get('message'),
            'tableRows': row['n'], 'tableHours': str(row['total']), 'active': actives,
            'stdoutSha256': sha(out), 'issuesSha256': sha(issues),
            'stderrSha256': sha(err), 'stdoutPath': str(out), 'issuesPath': str(issues)}


if __name__ == '__main__':
    print(json.dumps(run(sys.argv[1], sys.argv[2], sys.argv[3]), ensure_ascii=False, indent=2))
