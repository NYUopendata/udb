"""Task-local school-only replay capture; execute only after reviewer gate."""
from datetime import datetime
import hashlib
import importlib.util
import json
import os
from pathlib import Path
import re
import subprocess
from zoneinfo import ZoneInfo

REPO = Path('/home/cys/core/projects/udb-school')
ROOT = REPO / 'src/cli/.local/school11/latest-sop-acceptance-20261006'
CONTAINER = 'udb-acceptance-school-20261003'
DATABASE = 'IPWEB_SCHOOL11_ACCEPTANCE_20261003'
PORT = 14345
CONTAINER_ID = '2bbef7ac775fa58c9d608f0c077c096fa580496690949e69f1d48da5f747c073'
CONSTRAINT = 'CK_ACCEPTANCE_SCHOOL11_REPLAY_HEDB'
spec = importlib.util.spec_from_file_location('school_oracle_run', REPO / 'src/cli/tools/acceptance/verify_school_fees_mssql_acceptance.py')
oracle = importlib.util.module_from_spec(spec)
spec.loader.exec_module(oracle)


def main():
    global CONSTRAINT
    ROOT.mkdir(exist_ok=False)
    config = json.loads((REPO / f'src/cli/.local/{CONTAINER}/appsettings.local.json').read_text())
    connection = config['ConnectionStrings']['HEIP_Conn_Test']
    assert f'Server=127.0.0.1,{PORT};' in connection and f'Database={DATABASE};' in connection
    password = re.search(r'Password=([^;]+)', connection).group(1)
    env = dict(os.environ, SQLCMDPASSWORD=password, TZ='Asia/Taipei',
               IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT='Test',
               IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING=connection)
    profile = json.loads((REPO / 'src/cli/.local/school11/acceptance-profile.json').read_text())
    def snapshot():
        identity = subprocess.run(['docker', '--host', 'unix:///var/run/docker.sock', 'inspect', '--format', '{{.Id}}', CONTAINER],
                                  env=env, capture_output=True, text=True, timeout=30)
        assert identity.returncode == 0 and identity.stdout.strip() == CONTAINER_ID, 'Container identity changed; stop'
        result = oracle.read_database(CONTAINER, PORT, DATABASE, env, subprocess.run)
        assert not result['errors'], result['errors']
        data = result['data']
        assert not oracle.verify_schema(data['columns'], data['identity'][0], data['collation'][0], expected_profile=profile)
        assert data['primary_key'] == [{'name': 'RPT_SEQ', 'ordinal': 1}]
        return {'rows': data['rows'], 'sequence': data['sequence'][0]['NOW_VALUE']}, data
    def artifact(folder, name, value, raw=False):
        path = folder / name
        with path.open('x') as stream:
            stream.write(value if raw else json.dumps(value, ensure_ascii=False, indent=2))
        return {'path': str(path), 'sha256': hashlib.sha256(path.read_bytes()).hexdigest()}
    sql_operations = []
    def sql(label, query):
        snapshot()  # Read-only endpoint/schema guard before every scoped fixture write.
        argv = ['docker', '--host', 'unix:///var/run/docker.sock', 'exec', '--env', 'SQLCMDPASSWORD', CONTAINER,
                '/opt/mssql-tools18/bin/sqlcmd', '-S', 'tcp:127.0.0.1,1433', '-U', 'sa', '-d', DATABASE, '-C', '-b',
                '-Q', query]
        result = subprocess.run(argv, env=env, capture_output=True, text=True, timeout=60)
        sql_operations.append({'label': label, 'argv': argv, 'exit': result.returncode,
            'stdout': artifact(ROOT, f'{label}.stdout', result.stdout, True),
            'stderr': artifact(ROOT, f'{label}.stderr', result.stderr, True)})
        assert result.returncode == 0, f'Isolated SQL operation failed: {label}; see private evidence'
    before, data = snapshot()
    artifact(ROOT, 'initial-live.json', data)
    definitions = []
    for name in ('hedb', 'tvedb'):
        observations = json.loads((REPO / 'src/cli/docs/school/report-migration/school11-source-observations-2026-10-03.json').read_text())["results"]
        original = observations[0 if name == 'hedb' else 1]
        assert hashlib.sha256(Path(original['path']).read_bytes()).hexdigest() == original['sha256']
        out = ROOT / 'normalized' / name
        argv = ['/tmp/udb-school12-relocate-venv/bin/python', str(REPO / 'src/cli/tools/excel/normalize_excel.py'), '--source', original['path'], '--config', str(REPO / 'src/cli/config/school-normalization.headers.json'), '--out', str(out)]
        process = subprocess.run(argv, cwd=REPO, capture_output=True, text=True)
        artifact(ROOT, 'normalization-' + name + '.json', {'argv': argv, 'exit': process.returncode, 'stdout': process.stdout, 'stderr': process.stderr})
        assert process.returncode == 0
        batch = json.loads(process.stdout)
        assert len(batch['succeeded']) == 1
        manifest_path = Path(batch['succeeded'][0]['manifestPath'])
        metadata = json.loads(manifest_path.read_text())
        from jsonschema import Draft202012Validator
        schema = json.loads((REPO / 'src/cli/docs/contracts/schemas/school-normalized-sheet-manifest.schema.json').read_text())
        assert not list(Draft202012Validator(schema).iter_errors(metadata))
        definitions.append({'id': name, 'source': metadata['sourcePath'], 'normalized': metadata['outputPath'], 'manifest': str(manifest_path)})
        original_cells = oracle.read_source(metadata['sourcePath'], metadata['outputPath'], manifest_path)
        ledger = oracle.project_rows_with_ledger(original_cells['headers'], original_cells['rows'], metadata['sourcePath'], oracle.select_references(data), data['systems'])
        assert len(ledger['sourceRowLedger']) == len(original_cells['rows'])
        assert len({row['sourceRow'] for row in ledger['sourceRowLedger']}) == len(original_cells['rows'])
        artifact(ROOT, 'original-oracle-' + name + '.json', ledger)
    definitions_by_id = {definition['id']: definition for definition in definitions}
    receipts = []
    def run(kind, name, round_number):
        definition = definitions_by_id[name]
        folder = ROOT / f'{len(receipts):02}-{kind}-{name}-{round_number}'
        folder.mkdir(exist_ok=False)
        before, before_live = snapshot()
        schema_before = artifact(folder, 'schema-before.json', {key: before_live[key] for key in ('columns','identity','collation','primary_key')})
        before_artifact = artifact(folder, 'before.json', before)
        argv = ['dotnet', str(REPO / 'src/cli/src/IPWeb.AccountingImport.Cli/bin/Debug/net10.0/IPWeb.AccountingImport.Cli.dll'),
                'school-fees-charges-standards', 'import', '--file', definition['normalized'], '--manifest', definition['manifest'],
                '--target', 'json' if kind == 'json' else 'mssql']
        if kind == 'json':
            argv += ['--output', str(folder / 'write-plan.json')]
        started = datetime.now(ZoneInfo('Asia/Taipei')).strftime('%Y/%m/%d %H:%M:%S')
        try:
            result = subprocess.run(argv, cwd=REPO, env=env, capture_output=True, text=True, timeout=180)
        except subprocess.TimeoutExpired as error:
            def decode(value):
                return value.decode('utf-8', errors='replace') if isinstance(value, bytes) else value or ''
            result = subprocess.CompletedProcess(argv, 124, decode(error.stdout), decode(error.stderr))
        finished = datetime.now(ZoneInfo('Asia/Taipei')).strftime('%Y/%m/%d %H:%M:%S')
        stdout = artifact(folder, 'stdout.log', result.stdout, True)
        stderr = artifact(folder, 'stderr.log', result.stderr, True)
        after, after_live = snapshot()
        schema_after = artifact(folder, 'schema-after.json', {key: after_live[key] for key in ('columns','identity','collation','primary_key')})
        assert schema_before['sha256'] == schema_after['sha256']
        after_artifact = artifact(folder, 'after.json', after)
        try:
            outcome = json.loads(result.stdout)
        except ValueError:
            artifact(folder, 'invalid-process.json', {'argv': argv, 'exit': result.returncode,
                'started': started, 'finished': finished, 'stdout': stdout, 'stderr': stderr,
                'before': before_artifact, 'after': after_artifact, 'reason': 'non_json_process_output'})
            raise RuntimeError('Process did not emit JSON; preserve snapshots and stop') from None
        receipt = {'kind': kind, 'profile': name, 'round': round_number, 'argv': argv, 'exit': result.returncode,
                   'timezone': 'Asia/Taipei', 'started': started, 'finished': finished,
                   'stdout': stdout, 'stderr': stderr, 'outcome': artifact(folder, 'outcome.json', outcome),
                   'before': before_artifact, 'after': after_artifact, 'schemaBefore': schema_before, 'schemaAfter': schema_after}
        if kind == 'failure':
            receipt['constraint'] = CONSTRAINT
        if kind == 'json':
            path = folder / 'write-plan.json'
            if path.is_file():
                receipt['json_artifact'] = {'path': str(path), 'sha256': hashlib.sha256(path.read_bytes()).hexdigest()}
            else:
                receipt['jsonArtifactMissing'] = True
        artifact(folder, 'receipt.json', receipt)
        receipts.append(receipt)
        errors = oracle.verify_process(receipt)
        assert not errors, errors
        if kind == 'failure':
            assert after == before, 'Rollback changed existing rows/sequence'
        elif kind == 'json':
            assert after == before, 'JSON altered database'
        print(json.dumps({'kind': kind, 'profile': name, 'exit': result.returncode,
                          'beforeCount': len(before['rows']), 'afterCount': len(after['rows']),
                          'sequence': after['sequence']}), flush=True)
    run('json', 'hedb', 0)
    run('json', 'tvedb', 0)
    for round_number in (1, 2):
        run('sql', 'hedb', round_number)
        run('sql', 'tvedb', round_number)
    for name in ('hedb', 'tvedb'):
        CONSTRAINT = 'CK_ACCEPTANCE_SCHOOL11_NORMALIZED_20261006_' + name.upper()
        sql('add-constraint-' + name, f"ALTER TABLE dbo.{oracle.TABLE} WITH NOCHECK ADD CONSTRAINT {CONSTRAINT} CHECK (DATA_SOURCE <> '{name.upper()}')")
        run('failure', name, 3)
        sql('drop-constraint-' + name, f'ALTER TABLE dbo.{oracle.TABLE} DROP CONSTRAINT {CONSTRAINT}')
        run('retry', name, 3)
    manifest = {'profiles': definitions, 'receipts': receipts, 'expectedProfile': profile,
                'referenceMode': 'simulated', 'fixtureOperations': sql_operations}
    artifact(ROOT, 'run-manifest.json', manifest)
    _, final_live = snapshot()
    artifact(ROOT, 'final-live.json', final_live)
    assert all(data[key] == final_live[key] for key in ('columns','identity','collation','primary_key')), 'Schema changed during replay'
    errors = oracle.verify_manifest(manifest, final_live)
    artifact(ROOT, 'verification.json', {'errors': errors, 'status': 'PASS' if not errors else 'FAIL'})
    assert not errors, errors
    print('Replay verified; formal reference/schema remain NOT_VERIFIED.')


if __name__ == '__main__':
    main()
