"""Pinned, local-only PrivateCapitalExpenditure replay; never connects to production."""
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
import verify_private_capital_expenditure_mssql_acceptance as verifier

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--phase', required=True, choices=['before', 'after'])
    parser.add_argument('--reset', action='store_true')
    args = parser.parse_args()
    out = REPO / 'src/cli/.local/accounting-sh01-private-capital-expenditure'
    cfg = json.loads((REPO / 'src/cli/.local/udb-acceptance-accounting-capital/appsettings.local.json').read_text())
    cs = cfg['ConnectionStrings']['HEIP_Conn_Test']
    parts = {k.strip().lower(): v.strip() for t in cs.split(';') if '=' in t for k,v in [t.split('=',1)]}
    if parts['server'] != '127.0.0.1,14340' or parts['database'] != 'IPWEB_ACCOUNTING_SH01_PRIVATE_CAPITAL_EXPENDITURE':
        raise ValueError('Unexpected destination')
    db = pymssql.connect(server='127.0.0.1', port=14340, user=parts['user id'],
                         password=parts['password'], database=parts['database'], as_dict=True)
    cur = db.cursor()
    def query(sql):
        cur.execute(sql)
        return cur.fetchall()
    def state():
        return dict(rows=query('SELECT COUNT(*) n FROM dbo.ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE')[0]['n'],
                    sequence=query("SELECT NOW_VALUE n FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'")[0]['n'])
    if query('SELECT DB_NAME() n')[0]['n'] != parts['database']:
        raise ValueError('Database identity mismatch')
    if args.reset:
        cur.execute("DELETE FROM dbo.ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE; UPDATE dbo.SYS_SEQ SET NOW_VALUE=0 WHERE ID='SEQ_RPT';")
        db.commit()
    initial = state()
    if initial != dict(rows=0, sequence=0):
        raise ValueError('Initial target must be empty; explicit reset required')
    path = next((out / 'normalized').glob('*財2-8*.xlsx'))
    env = dict(os.environ, IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT='Test',
               IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING=cs)
    command = ['dotnet', str((out / 'before-bin' if args.phase == 'before' else REPO / 'src/cli/src/IPWeb.AccountingImport.Cli/bin/Debug/net10.0') / 'IPWeb.AccountingImport.Cli.dll'),
               'private-capital-expenditure', 'import', '--file', str(path), '--sheet', '財2-8']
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
    v_args = argparse.Namespace(container='udb-acceptance-accounting-capital', database=parts['database'],
                                user=parts['user id'], password=parts['password'])
    expected, source_count = verifier.read_expected_rows(path, '財2-8', 0)
    university_map = verifier.base.read_university_map(v_args)
    source_codes = {row.university_id for row in expected}
    reference_codes = {row['code'] for row in query(
        "SELECT DISTINCT RIGHT('00'+CAST(UNIVERSITY_ID AS VARCHAR),4) code FROM dbo.SYS_B_UNIVERSITY")}
    result['referenceCoverage'] = dict(sourceCodes=len(source_codes),
        missingFromReference=sorted(source_codes - reference_codes),
        excludedByCurrentPredicate=sorted(source_codes - university_map.keys()),
        excludedPolicy='preserve_existing_empty_key_no_predicate_or_seed_change')
    if result['referenceCoverage']['missingFromReference']:
        raise ValueError('Source university reference coverage incomplete')
    excluded = result['referenceCoverage']['excludedByCurrentPredicate']
    exclusions = []
    for code in excluded:
        cur.execute("""SELECT u.ACTIVE,u.IS_OLD,
            CASE WHEN EXISTS (SELECT 1 FROM dbo.OPENDATA_B_SBRD_UNIVERSITY_MTL m
              WHERE m.STAT_UNIVERSITY_ID=u.UNIVERSITY_ID AND UPPER(LTRIM(RTRIM(m.UNIVERSITY_STATE)))='CURRENT')
              THEN 1 ELSE 0 END has_current
            FROM dbo.SYS_B_UNIVERSITY u WHERE RIGHT('00'+CAST(u.UNIVERSITY_ID AS VARCHAR),4)=%s""", (code,))
        records = cur.fetchall()
        exclusions.append(dict(code=code, expectedResolvedKey='', predicateRecords=records))
    result['referenceCoverage']['exclusionEvidence'] = exclusions
    def empty_key_evidence(expected_rows, actual_rows):
        details = []
        for code in excluded:
            indexes = [i for i,row in enumerate(expected_rows) if row.university_id == code]
            details.append(dict(code=code, expectedRows=len(indexes),
                matchedRows=sum(i < len(actual_rows) and actual_rows[i]['UNIVERSITY_KEY'] == '' for i in indexes)))
        return details
    result['json'] = run('json', 'json-summary')
    result['afterJson'] = state()
    result['first'] = run('mssql','first-summary')
    result['afterFirst'] = state()
    result['firstParity'] = verifier.compare(expected, source_count, verifier.read_database_rows(v_args),
        verifier.base.read_university_map(v_args), 0, verifier.base.read_sequence_value(v_args))
    result['firstExcludedKeys'] = empty_key_evidence(expected, verifier.read_database_rows(v_args))
    result['second'] = run('mssql','second-summary')
    result['afterSecond'] = state()
    if args.phase == 'after':
        second_expected, second_source_count = verifier.read_expected_rows(path, '財2-8', len(expected))
        result['secondParity'] = verifier.compare(expected + second_expected, source_count + second_source_count, verifier.read_database_rows(v_args),
            verifier.base.read_university_map(v_args), 0, verifier.base.read_sequence_value(v_args))
        result['secondExcludedKeys'] = empty_key_evidence(expected + second_expected, verifier.read_database_rows(v_args))
        before = json.loads((out / 'before-artifact.json').read_text())
        after = json.loads((out / 'after-artifact.json').read_text())
        # The requested output paths differ, but no business or persistence field may differ.
        before['persistence'].pop('artifactPath')
        after['persistence'].pop('artifactPath')
        result['jsonArtifactUnchanged'] = before == after
        result['jsonComparisonExcludedFields'] = ['persistence.artifactPath']
        dates = query("SELECT COUNT(*) n FROM dbo.ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE WHERE LEN(TRX_DATE)<>19 OR TRY_CONVERT(datetime,TRX_DATE,111) IS NULL")
        result['transactionDatesValid'] = dates[0]['n'] == 0
        columns = query("SELECT c.name,t.name type,c.max_length,c.precision,c.scale,c.is_nullable FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id WHERE c.object_id=OBJECT_ID('dbo.ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE') ORDER BY c.column_id")
        expected_columns = [('RPT_SEQ','int',4),('CAPITAL_EXPENDITURE_KEY','varchar',12),('CAPITAL_EXPENDITURE_SERIAL_KEY','int',4),
            ('YEAR','int',4),('YEAR_TYPE','varchar',12),('DATA_SOURCE','varchar',12),('UNIVERSITY_KEY','varchar',12),
            ('CAPITAL_EXPENDITURE_TYPE','varchar',40),('NT','decimal',9),('HAVE_DATA','varchar',1),
            ('ACTIVE','varchar',1),('TRX_DATE','varchar',19),('TRX_USER_KEY','varchar',12),('TRX_USER_SERIAL_KEY','int',4)]
        primary_key = query("SELECT c.name,c.is_identity FROM sys.indexes i JOIN sys.index_columns ic ON i.object_id=ic.object_id AND i.index_id=ic.index_id JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id WHERE i.object_id=OBJECT_ID('dbo.ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE') AND i.is_primary_key=1 ORDER BY ic.key_ordinal")
        result['primaryKeyMatches'] = primary_key == [dict(name='RPT_SEQ', is_identity=False)]
        result['databaseSchema'] = columns
        result['databaseSchemaMatches'] = ([(c['name'],c['type'],c['max_length']) for c in columns] == expected_columns
            and all(not c['is_nullable'] for c in columns)
            and columns[8]['precision'] == 15 and columns[8]['scale'] == 5)
    (out / (args.phase + '-replay.json')).write_text(json.dumps(result, ensure_ascii=False, indent=2))
    print(json.dumps(result, ensure_ascii=False))
    db.rollback()
    db.close()
    if args.phase == 'after' and not all([result['json']['success'], result['first']['success'],
            result['second']['success'], result['firstParity']['success'], result['secondParity']['success'],
            all(d['expectedRows'] == d['matchedRows'] for d in result['firstExcludedKeys'] + result['secondExcludedKeys']),
            result['jsonArtifactUnchanged'], result['primaryKeyMatches'], result['transactionDatesValid'], result['databaseSchemaMatches'], result['afterJson'] == initial]):
        raise SystemExit(2)

if __name__ == '__main__':
    main()
