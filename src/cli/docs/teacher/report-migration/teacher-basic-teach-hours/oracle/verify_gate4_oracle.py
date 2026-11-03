"""教19 original XLSX -> flat -> public JSON independent cell oracle."""
import hashlib
import json
import os
import subprocess
import sys
from collections import Counter
from decimal import Decimal
from pathlib import Path

from openpyxl import load_workbook

from bootstrap_gate4 import ROOT, DOC, TVEDB, MOE, DB, isolated, digest

LOCAL = Path('/tmp/udb-teacher19-gate4')
LOCAL.mkdir(exist_ok=True)
CASES = {
    'tvedb': (TVEDB, '教19', 6, 152, 4, 6, 'TVEDB', '下'),
    'moe': (MOE, '工作表2', 2, 150, 2, 4, 'MOE', '2'),
}
CLASSES = ('Prof', 'Associate Prof', 'Assistant Prof', 'Lecturer')


def text(value):
    return '' if value is None else str(value)


def artifacts(source):
    base = Path('/tmp/udb-teacher19-gate2') / source
    flat, = base.glob('*.normalized.xlsx')
    manifest, = base.glob('*.manifest.json')
    return flat, manifest, DOC / f'normalization-{source}.json'


def connection_string(database):
    from bootstrap_gate4 import ALLOWED, CONTAINER, PORT
    assert database in ALLOWED
    item = json.loads(subprocess.check_output(['docker', 'inspect', CONTAINER]))[0]
    password = next(x.split('=', 1)[1] for x in item['Config']['Env']
                    if x.startswith('MSSQL_SA_PASSWORD='))
    return (f'Server=127.0.0.1,{PORT};Database={database};User Id=sa;'
            f'Password={password};Encrypt=False;TrustServerCertificate=True')


def cli(source, database, target, label):
    flat, manifest, config = artifacts(source)
    command = ['dotnet', 'run', '--no-build', '--project',
               'src/cli/src/IPWeb.AccountingImport.Cli/IPWeb.AccountingImport.Cli.csproj',
               '--', 'teacher-basic-teach-hours', 'import', '--file', str(flat),
               '--manifest', str(manifest), '--config', str(config), '--target', target,
               '--error-output', str(LOCAL / f'{label}.issues.csv')]
    env = os.environ.copy()
    env['IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING'] = connection_string(database)
    result = subprocess.run(command, cwd=ROOT, env=env, capture_output=True, text=True, timeout=240)
    (LOCAL / f'{label}.stdout.json').write_text(result.stdout)
    (LOCAL / f'{label}.stderr.txt').write_text(result.stderr)
    response = json.loads(result.stdout) if result.stdout.strip() else None
    return {'label': label, 'target': target, 'database': database,
            'command': command, 'exit': result.returncode,
            'stdoutSha256': hashlib.sha256(result.stdout.encode()).hexdigest(),
            'stderrSha256': hashlib.sha256(result.stderr.encode()).hexdigest(),
            'issueCsvSha256': hashlib.sha256((LOCAL / f'{label}.issues.csv').read_bytes()).hexdigest(),
            'response': response}


def references(database):
    db = isolated(database)
    try:
        q = db.cursor(as_dict=True)
        q.execute("SELECT UNIVERSITY_ID,UNIVERSITY_KEY FROM dbo.SYS_B_UNIVERSITY "
                  "WHERE ACTIVE='Y' AND ISNULL(IS_OLD,'N')<>'Y'")
        schools = q.fetchall()
        by_code = {}
        for item in schools:
            by_code.setdefault(item['UNIVERSITY_ID'], []).append(item['UNIVERSITY_KEY'])
        q.execute("SELECT [YEAR],SEMESTER,RPT_MST_KEY FROM dbo.SYS_RPT_MST WHERE ACTIVE='Y'")
        periods = {(int(x['YEAR']), int(x['SEMESTER'])): x['RPT_MST_KEY'] for x in q.fetchall()}
        assert periods == {(113, 2): '00001F02B421', (114, 1): '00002090C5F2'}
        return by_code, periods
    finally:
        db.close()


def oracle(source, database):
    path, sheet, first, last, code_index, hour_index, data_source, _ = CASES[source]
    flat, manifest, config = artifacts(source)
    refs, periods = references(database)
    raw_ws = load_workbook(path, read_only=True, data_only=True)[sheet]
    flat_ws = load_workbook(flat, read_only=True, data_only=True)[sheet]
    flat_rows = list(flat_ws.values)
    assert len(flat_rows) == last - first + 2
    records = []
    compared = 0
    for number in range(first, last + 1):
        raw = [text(x) for x in next(raw_ws.iter_rows(min_row=number, max_row=number,
                        max_col=hour_index+4, values_only=True))]
        normalized = [text(x) for x in flat_rows[number-first+1]]
        assert raw == normalized, (source, number, 'flat differs from raw original')
        compared += len(raw)
        year = int(raw[0]); semester = {'下':2,'上':1}.get(raw[1], int(raw[1]) if raw[1].isdigit() else -1)
        code = raw[code_index]
        assert len(refs.get(code, [])) == 1, (source, number, 'reference not unique')
        targets = []
        for i, rank in enumerate(CLASSES):
            targets.append({'SerialNumber':1, 'PeriodKey':periods[(year, semester)],
                'DataSource':data_source, 'UniversityId':code,
                'UniversityKey':refs[code][0], 'Class':rank,
                'Hours':Decimal(raw[hour_index+i]), 'Active':'N'})
        records.append((number, raw, targets))
    assert len(records) == last-first+1
    return records, {'source':source, 'sourceSha256':hashlib.sha256(path.read_bytes()).hexdigest(),
        'flatSha256':hashlib.sha256(flat.read_bytes()).hexdigest(),
        'manifestSha256':hashlib.sha256(manifest.read_bytes()).hexdigest(),
        'mappingSha256':hashlib.sha256(config.read_bytes()).hexdigest(),
        'originalRows':len(records), 'originalCellsCompared':compared,
        'flatDifferences':0, 'targetRowsExpected':len(records)*4,
        'periodCounts':dict(Counter(str(x[2][0]['PeriodKey']) for x in records)),
        'originalValueDigest':digest([[x[0],x[1]] for x in records])}


def compare_preview(source, records, response):
    assert response['success'] and response['transactionStatus']=='preview'
    assert response['existingConflictCheck']=='not_run' and response['committable'] is False
    assert response['totals']['written']==0
    rows = response['rows']
    assert len(rows)==len(records)*4
    compared = 0
    target_compared = 0
    for index, (number, original, targets) in enumerate(records):
        for rank in range(4):
            actual = rows[index*4+rank]
            assert actual['sourceRowNumber']==number
            assert actual['dataSource']==source.upper()
            assert actual['originalCells']==original
            compared += len(original)
            actual_target = actual['target']
            for key, expected in targets[rank].items():
                observed = Decimal(str(actual_target[key])) if key=='Hours' else actual_target[key]
                assert observed == expected, (source, number, key, observed, expected)
                target_compared += 1
            assert actual['status']=='preview'
    return {'source':source,'cliRowsCompared':len(rows),'cliOriginalCellsCompared':compared,
            'cliTargetFieldsCompared':target_compared,'differentCells':0,
            'previewRowsSha256':digest(rows)}


def main():
    database = DB['MAIN']
    summary = {'schema':'teacher19.gate4.oracle.v1','database':database,
               'mode':'independent original XLSX; no mapping or normalizer import',
               'formalWrites':0,'sources':{}}
    for source in CASES:
        records, raw_summary = oracle(source, database)
        run = cli(source, database, 'json', 'oracle-'+source)
        assert run['exit']==0, (source, run['response'])
        result = compare_preview(source, records, run['response'])
        summary['sources'][source] = raw_summary | result | {
            'command':run['command'], 'processExit':run['exit'],
            'stdoutSha256':run['stdoutSha256'],'stderrSha256':run['stderrSha256'],
            'issueCsvSha256':run['issueCsvSha256']}
    print(json.dumps(summary, ensure_ascii=False, indent=2))


if __name__=='__main__':
    main()
