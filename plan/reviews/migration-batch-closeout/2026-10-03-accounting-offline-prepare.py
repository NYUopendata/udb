"""Prepare reviewed-reference/ERD SQL and normalize original sources; no DB access."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import subprocess
import sys
import yaml

ROOT = Path(__file__).resolve().parents[3]
OUT = None
DB = None
LOG_IDENTITY = False
sys.path.insert(0, str(ROOT / 'src/cli/tools/acceptance'))
from bootstrap_acceptance_db import extract_create_table, render_sys_seq_seed

def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

def main():
    source = ROOT / 'src/cli/.local/accounting-sh01-financial-situation/bootstrap/snapshot.json'
    snap = json.loads(source.read_text())
    assert snap['referenceMode'] == 'real'
    assert sha(source.with_name('bootstrap.sql')) == snap['sqlSha256']
    board = yaml.safe_load((ROOT / 'src/cli/docs/shared-workbook-normalization/migration-checklist.yaml').read_text())
    profiles = [p for p in board['sheets'] if 'CLI_DONE' in p['status']]
    assert len(profiles) == 13
    tables = {name:record for name,record in snap['tables'].items() if not name.startswith('ACCOUNTING_')}
    assert len(tables) == 7 and not tables['SYS_SEQ']['rows']
    targets = sorted({p['target_table'] for p in profiles})
    assert len(targets) == 10
    for name in targets + ['ACCOUNTING_FINANCIAL_SITUATION_LOG']:
        erd = ROOT / 'Docs/ERD/HEIP_114_PRODUCTION/tables' / (name.removesuffix('_LOG') + '.md')
        tables[name] = dict(ddl=extract_create_table(erd, name), rows=[], schemaSource=str(erd.relative_to(ROOT)), schemaSha256=sha(erd))
        identity = not name.endswith('_LOG') or LOG_IDENTITY
        if identity:
            seed, increment = (1001, 7) if name.endswith('_LOG') else (101, 3)
            old = '[RPT_SEQ] INT NOT NULL'
            assert tables[name]['ddl'].count(old) == 1
            tables[name]['ddl'] = tables[name]['ddl'].replace(old, f'[RPT_SEQ] INT IDENTITY({seed},{increment}) NOT NULL')
        tables[name]['offlineIdentity'] = dict(enabled=identity, seed=seed if identity else None,
            increment=increment if identity else None,
            authority='EDMX_identity_flag_only' if name == 'ACCOUNTING_WEB_ADDRESS' else 'explicit_offline_assumption',
            seedIncrementAuthority='test_configuration_not_formal_metadata')
        tables[name]['schemaMode'] = 'offline_reconstructed_not_formal_capture'
    sql = ['USE master;', f"IF DB_ID(N'{DB}') IS NOT NULL THROW 51000, 'Destination already exists', 1;",
           f'CREATE DATABASE [{DB}] COLLATE Chinese_Taiwan_Stroke_CI_AS;', 'GO', f'USE [{DB}];', 'SET XACT_ABORT ON;', 'BEGIN TRANSACTION;']
    for name,record in tables.items():
        sql.append(record['ddl'])
        identity = record['rows'] and any(c['is_identity'] for c in record['columns'])
        if identity: sql.append(f'SET IDENTITY_INSERT dbo.[{name}] ON;')
        for row in record['rows']:
            columns = ','.join('[' + c['name'].replace(']', ']]') + ']' for c in record['columns'])
            sql.append(f'INSERT INTO dbo.[{name}] ({columns}) VALUES ({row});')
        if identity: sql.append(f'SET IDENTITY_INSERT dbo.[{name}] OFF;')
    sql += [render_sys_seq_seed(), 'COMMIT;']
    content = '\n'.join(sql) + '\n'
    os.umask(0o077)
    OUT.mkdir(parents=True, exist_ok=False)
    boot = OUT / 'bootstrap'; boot.mkdir()
    (boot / 'bootstrap.sql').write_text(content)
    manifest = dict(schema=snap['schema'], destination=DB, referenceMode='real',
        referenceSnapshotSha256=sha(source), referenceCapturedAt=snap['referenceCapturedAt'],
        targetSchemaMode='offline_reconstructed_identity_hypothesis', formalReplay='NOT_RUN',
        payloadTrust='existing_locally_reviewed_snapshot_not_sql_hash_parity', tables=tables,
        networkAccess='NONE', logIdentityHypothesis=LOG_IDENTITY,
        contract='plan/reviews/migration-batch-closeout/2026-10-03-accounting-offline-contract.md',
        sqlSha256=hashlib.sha256(content.encode()).hexdigest())
    (boot / 'snapshot.json').write_text(json.dumps(manifest, ensure_ascii=False, indent=2))
    facts = dict(profiles=profiles, sources=[])
    for workbook in board['source_scope']['workbooks']:
        raw = Path('/home/cys/external/plan-work/115/會計處') / workbook['file_name']
        before = sha(raw)
        process = subprocess.run([sys.executable, str(ROOT / 'src/cli/tools/excel/normalize_excel.py'),
            '--source', str(raw), '--config', str(ROOT / 'src/cli/config/accounting-normalization.headers.json'),
            '--out', str(OUT / 'normalized' / workbook['alias'])], capture_output=True, text=True)
        (OUT / (workbook['alias'] + '-normalize.json')).write_text(process.stdout)
        assert process.returncode == 0, process.stderr
        assert sha(raw) == before
        facts['sources'].append(dict(alias=workbook['alias'], path=str(raw), sha256=before, unchanged=True))
    (OUT / 'prepare-facts.json').write_text(json.dumps(facts, ensure_ascii=False, indent=2))
    print(json.dumps(dict(success=True, profiles=len(profiles), tables=len(tables), sourceFiles=len(facts['sources']))))

if __name__ == '__main__':
    if not __debug__: raise SystemExit('Assertions required')
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--log-mode', choices=['plain', 'identity'], required=True)
    args = parser.parse_args()
    LOG_IDENTITY = args.log_mode == 'identity'
    OUT = ROOT / ('src/cli/.local/accounting-offline-20261003-' + args.log_mode)
    DB = 'IPWEB_ACCOUNTING_OFFLINE_20261003_' + args.log_mode.upper()
    main()
