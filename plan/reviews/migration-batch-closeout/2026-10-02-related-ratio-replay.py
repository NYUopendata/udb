"""Pinned, local-only RelatedRatio replay; never connects to production."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import subprocess
import sys
import pymssql

REPO = Path(__file__).resolve().parents[3]
sys.path.insert(0, str(REPO / 'src/cli/tools/acceptance'))
import verify_related_ratio_mssql_acceptance as verifier

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--phase', required=True, choices=['before', 'after'])
    parser.add_argument('--reset', action='store_true')
    args = parser.parse_args()
    out = REPO / 'src/cli/.local/accounting-sh01-related-ratio'
    cfg = json.loads((REPO / 'src/cli/.local/udb-acceptance-accounting-sh01/appsettings.local.json').read_text())
    cs = cfg['ConnectionStrings']['HEIP_Conn_Test']
    parts = {k.strip().lower(): v.strip() for t in cs.split(';') if '=' in t for k,v in [t.split('=',1)]}
    if parts['server'] != '127.0.0.1,14337' or parts['database'] != 'IPWEB_ACCOUNTING_SH01_RELATED_RATIO':
        raise ValueError('Unexpected destination')
    db = pymssql.connect(server='127.0.0.1', port=14337, user=parts['user id'],
                         password=parts['password'], database=parts['database'], as_dict=True)
    cur = db.cursor()
    def query(sql):
        cur.execute(sql)
        return cur.fetchall()
    def state():
        return dict(rows=query('SELECT COUNT(*) n FROM dbo.ACCOUNTING_RELATED_RATIO')[0]['n'],
                    sequence=query("SELECT NOW_VALUE n FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'")[0]['n'])
    if query('SELECT DB_NAME() n')[0]['n'] != parts['database']:
        raise ValueError('Database identity mismatch')
    if args.reset:
        cur.execute("DELETE FROM dbo.ACCOUNTING_RELATED_RATIO; UPDATE dbo.SYS_SEQ SET NOW_VALUE=0 WHERE ID='SEQ_RPT';")
        db.commit()
    initial = state()
    if initial != dict(rows=0, sequence=0):
        raise ValueError('Initial target must be empty; explicit reset required')
    path = next((out / 'normalized').glob('*財1-5*.xlsx'))
    env = dict(os.environ, IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT='Test',
               IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING=cs)
    command = ['dotnet', str(REPO / 'src/cli/src/IPWeb.AccountingImport.Cli/bin/Debug/net10.0/IPWeb.AccountingImport.Cli.dll'),
               'related-ratio', 'import', '--file', str(path), '--sheet', '財1-5']
    def run(target, suffix):
        cmd = command + ['--target',target]
        if target == 'json':
            cmd += ['--output', str(out / (args.phase + '-artifact.json'))]
        result = subprocess.run(cmd, env=env, cwd=out, capture_output=True, text=True)
        outcome = json.loads(result.stdout)
        (out / (args.phase + '-' + suffix + '.json')).write_text(json.dumps(outcome, ensure_ascii=False, indent=2))
        return dict(exitCode=result.returncode, success=outcome['success'],
                    source=outcome['sourceRowCount'], prepared=outcome['preparedRowCount'],
                    traces=outcome['stageTraces'], issueCodes=[i['code'] for i in outcome['issues']])
    result = dict(phase=args.phase, workbookSha256=hashlib.sha256(path.read_bytes()).hexdigest(), initial=initial)
    result['json'] = run('json', 'json-summary')
    result['afterJson'] = state()
    result['first'] = run('mssql','first-summary')
    result['afterFirst'] = state()
    v_args = argparse.Namespace(container='udb-acceptance-accounting-sh01', database=parts['database'],
                                user=parts['user id'], password=parts['password'])
    expected = verifier.read_expected_rows(path, '財1-5', 0)
    result['firstParity'] = verifier.compare(expected, verifier.read_database_rows(v_args),
        verifier.base.read_university_map(v_args), 0, verifier.base.read_sequence_value(v_args))
    result['second'] = run('mssql','second-summary')
    result['afterSecond'] = state()
    if args.phase == 'after':
        second_expected = verifier.read_expected_rows(path, '財1-5', len(expected))
        result['secondParity'] = verifier.compare(expected + second_expected, verifier.read_database_rows(v_args),
            verifier.base.read_university_map(v_args), 0, verifier.base.read_sequence_value(v_args))
        before = json.loads((out / 'before-artifact.json').read_text())
        after = json.loads((out / 'after-artifact.json').read_text())
        # The requested output paths differ, but no business or persistence field may differ.
        before['persistence'].pop('artifactPath')
        after['persistence'].pop('artifactPath')
        result['jsonArtifactUnchanged'] = before == after
        result['jsonComparisonExcludedFields'] = ['persistence.artifactPath']
        dates = query("SELECT COUNT(*) n FROM dbo.ACCOUNTING_RELATED_RATIO WHERE LEN(TRX_DATE)<>19 OR TRY_CONVERT(datetime,TRX_DATE,111) IS NULL")
        result['transactionDatesValid'] = dates[0]['n'] == 0
        columns = query("SELECT c.name,t.name type,c.max_length,c.precision,c.scale,c.is_nullable FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id WHERE c.object_id=OBJECT_ID('dbo.ACCOUNTING_RELATED_RATIO') ORDER BY c.column_id")
        expected_columns = [('RPT_SEQ','int',4),('RELATED_RATIO_KEY','varchar',12),('RELATED_RATIO_SERIAL_KEY','int',4),
            ('YEAR','int',4),('DATA_SOURCE','varchar',12),('UNIVERSITY_KEY','varchar',12),('RATIO_TYPE','varchar',40),
            ('ACCOUNTING_PERCENT','decimal',9),('HAVE_DATA','varchar',1),('ACTIVE','varchar',1),('TRX_DATE','varchar',19),
            ('TRX_USER_KEY','varchar',12),('TRX_USER_SERIAL_KEY','int',4)]
        result['databaseSchema'] = columns
        result['databaseSchemaMatches'] = ([(c['name'],c['type'],c['max_length']) for c in columns] == expected_columns
            and all(not c['is_nullable'] for c in columns)
            and columns[7]['precision'] == 15 and columns[7]['scale'] == 5)
    (out / (args.phase + '-replay.json')).write_text(json.dumps(result, ensure_ascii=False, indent=2))
    print(json.dumps(result, ensure_ascii=False))
    db.rollback()
    db.close()
    if args.phase == 'after' and not all([result['json']['success'], result['first']['success'],
            result['second']['success'], result['firstParity']['success'], result['secondParity']['success'],
            result['jsonArtifactUnchanged'], result['transactionDatesValid'], result['databaseSchemaMatches'], result['afterJson'] == initial]):
        raise SystemExit(2)

if __name__ == '__main__':
    main()
