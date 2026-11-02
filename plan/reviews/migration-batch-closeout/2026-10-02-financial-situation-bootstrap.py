"""Compose an isolated accounting DB from reviewed formal references and ERD DDL.

Does not connect to or mutate any database. Run the core operation separately.
The snapshot envelope is the existing operation format, not a claim that the
accounting target schema was captured by the student snapshot tool.
"""
import hashlib
import json
import os
from pathlib import Path
import sys

REPO = Path(__file__).resolve().parents[3]
sys.path.insert(0, str(REPO / 'src/cli/tools/acceptance'))
from bootstrap_acceptance_db import extract_create_table, render_sys_seq_seed

def main():
    source = REPO / 'src/cli/.local/student-current-school-20261002/snapshot.json'
    erd = REPO / 'Docs/ERD/HEIP_114_PRODUCTION/tables/ACCOUNTING_FINANCIAL_SITUATION.md'
    output = REPO / 'src/cli/.local/accounting-sh01-financial-situation/bootstrap'
    db = 'IPWEB_ACCOUNTING_SH01_FINANCIAL_SITUATION'
    snapshot = json.loads(source.read_text())
    if snapshot.get('referenceMode') != 'real':
        raise ValueError('Formal reference provenance required')
    original_sql = source.with_name('bootstrap.sql').read_bytes()
    if hashlib.sha256(original_sql).hexdigest() != snapshot['sqlSha256']:
        raise ValueError('Formal snapshot SQL integrity mismatch')
    tables = {name: record for name, record in snapshot['tables'].items()
              if name in ('SYS_B_UNIVERSITY', 'SYS_B_PERIOD', 'SYS_RPT_MST',
                          'SSYS_COMBOBOX_LIST', 'SYS_SYSTEM_DET',
                          'OPENDATA_B_SBRD_UNIVERSITY_MTL', 'SYS_SEQ')}
    if len(tables) != 7 or any('ddl' not in r or 'rows' not in r or 'columns' not in r for r in tables.values()):
        raise ValueError('Seven complete reference/sequence records required')
    tables['ACCOUNTING_FINANCIAL_SITUATION'] = dict(
        ddl=extract_create_table(erd, 'ACCOUNTING_FINANCIAL_SITUATION'), rows=[],
        schemaSource=str(erd.relative_to(REPO)), schemaSha256=hashlib.sha256(erd.read_bytes()).hexdigest())
    tables['ACCOUNTING_FINANCIAL_SITUATION_LOG'] = dict(ddl=extract_create_table(erd, 'ACCOUNTING_FINANCIAL_SITUATION_LOG'), rows=[], schemaSource=str(erd.relative_to(REPO)), schemaSha256=hashlib.sha256(erd.read_bytes()).hexdigest())
    sql = ['USE master;',
           f"IF DB_ID(N'{db}') IS NOT NULL THROW 51000, 'Destination already exists', 1;",
           f'CREATE DATABASE [{db}] COLLATE Chinese_Taiwan_Stroke_CI_AS;',
           'GO', f'USE [{db}];', 'SET XACT_ABORT ON;', 'BEGIN TRANSACTION;']
    for name, record in tables.items():
        sql.append(record['ddl'])
        rows = record['rows'] if name != 'SYS_SEQ' else []
        identity = rows and any(c['is_identity'] for c in record['columns'])
        if identity:
            sql.append(f'SET IDENTITY_INSERT dbo.[{name}] ON;')
        for row in rows:
            columns = ','.join('[' + c['name'].replace(']', ']]') + ']' for c in record['columns'])
            sql.append(f'INSERT INTO dbo.[{name}] ({columns}) VALUES ({row});')
        if identity:
            sql.append(f'SET IDENTITY_INSERT dbo.[{name}] OFF;')
    sql.extend([render_sys_seq_seed(), 'COMMIT;'])
    content = '\n'.join(sql) + '\n'
    os.umask(0o077)
    output.mkdir(parents=True, exist_ok=False)
    (output / 'bootstrap.sql').write_text(content)
    result = dict(schema=snapshot['schema'], destination=db, referenceMode='real',
                  referenceSnapshotSha256=hashlib.sha256(source.read_bytes()).hexdigest(),
                  referenceCapturedAt=snapshot['capturedAt'], targetSchemaMode='documented_erd',
                  payloadTrust='existing_locally_reviewed_snapshot_not_sql_hash_parity',
                  formalReplay='NOT_RUN', tables=tables,
                  sqlSha256=hashlib.sha256(content.encode()).hexdigest())
    (output / 'snapshot.json').write_text(json.dumps(result, ensure_ascii=False, indent=2))
    print(json.dumps(dict(output=str(output), database=db, tableCount=len(tables),
                          targetSchemaMode='documented_erd', success=True)))

if __name__ == '__main__':
    main()
