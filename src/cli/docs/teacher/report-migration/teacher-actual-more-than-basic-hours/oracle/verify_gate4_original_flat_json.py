"""Independent original XLSX -> flat XLSX -> public CLI JSON full-value oracle.

The formal database is SELECT-only. Full row JSON stays under /tmp.
"""

import hashlib
import json
import os
import subprocess
import xml.etree.ElementTree as ET
from collections import Counter
from pathlib import Path

import pymssql
from openpyxl import load_workbook


ROOT = Path('/home/cys/core/projects/udb-teacher')
DOC = ROOT / 'src/cli/docs/teacher/report-migration/teacher-actual-more-than-basic-hours'
SOURCE = Path('/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部')
LOCAL = Path('/tmp/udb-teacher20-1-gate4')
EVIDENCE = DOC / 'evidence/gate4-original-flat-json-oracle.json'
SPECS = {
    'tvedb': {'path': SOURCE / '技職司/原始資料/(1階)教19~教21(技職悅音)-回填.xlsx',
              'sheet': '教20-1', 'first': 8, 'last': 5463, 'width': 13, 'code': 4,
              'department': 7, 'rank': 8, 'reasons': 9, 'source': 'TVEDB'},
    'moe': {'path': SOURCE / '第二次/教20-1.專任教師實際授課時數大於規定職級之基本授課時數情形-以「系(所)」統計.xlsx',
            'sheet': '工作表3', 'first': 2, 'last': 20498, 'width': 11, 'code': 2,
            'department': 5, 'rank': 6, 'reasons': 7, 'source': 'MOE'},
}
RANKS = {'教授': 'Prof', '副教授': 'Associate Prof',
         '助理教授': 'Assistant Prof', '講師': 'Lecturer'}
PERIODS = {('113', '2'): '00001F02B421', ('114', '1'): '00002090C5F2'}


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def text(value):
    return '' if value is None else str(value)


def connection():
    tree = ET.parse(ROOT / 'ImportExcel/App.config').getroot()
    value = next(x.attrib['connectionString'] for x in tree.findall('.//connectionStrings/add')
                 if x.attrib.get('name') == 'HEIP_Conn')
    fields = dict((key.strip().lower(), val.strip()) for key, val in
                  (part.split('=', 1) for part in value.strip(';').split(';') if '=' in part))
    assert fields['initial catalog'] == 'HEIP_114_PRODUCTION'
    return value, pymssql.connect(server=fields['data source'], user=fields['user id'],
        password=fields['password'], database=fields['initial catalog'], charset='CP950',
        login_timeout=8, timeout=60)


def artifacts(name):
    folder = Path('/tmp/udb-teacher20-1-gate2') / name
    flat, = folder.glob('*.normalized.xlsx')
    manifest, = folder.glob('*.manifest.json')
    return flat, manifest, DOC / f'normalization-{name}.json'


def run_cli(name, conn_string):
    flat, manifest, config = artifacts(name)
    command = ['dotnet', 'run', '--no-build', '--project',
        'src/cli/src/IPWeb.AccountingImport.Cli/IPWeb.AccountingImport.Cli.csproj', '--',
        'teacher-actual-more-than-basic-hours', 'import', '--file', str(flat),
        '--manifest', str(manifest), '--config', str(config), '--target', 'json',
        '--error-output', str(LOCAL / f'{name}-issues.csv')]
    env = os.environ.copy()
    env['IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING'] = (
        conn_string + ';Encrypt=False;TrustServerCertificate=True')
    result = subprocess.run(command, cwd=ROOT, env=env, capture_output=True,
                            text=True, timeout=240, check=False)
    stdout = LOCAL / f'{name}-preview.stdout.json'
    stderr = LOCAL / f'{name}-preview.stderr.txt'
    stdout.write_text(result.stdout)
    stderr.write_text(result.stderr)
    response = json.loads(result.stdout) if result.stdout.strip() else None
    if result.returncode != 0:
        raise RuntimeError(f'{name} CLI JSON failed: exit {result.returncode}; '
                           f'{response.get("message") if response else result.stderr[:200]}')
    return response, {'argv': command, 'processExit': result.returncode,
        'stdoutLocalPath': str(stdout), 'stdoutSha256': sha(stdout),
        'stderrLocalPath': str(stderr), 'stderrSha256': sha(stderr),
        'issueCsvLocalPath': str(LOCAL / f'{name}-issues.csv'),
        'issueCsvSha256': sha(LOCAL / f'{name}-issues.csv'),
        'credentialTransport': 'subprocess environment only; no credential captured'}


def source_rows(name, spec):
    flat, manifest, config = artifacts(name)
    original_book = load_workbook(spec['path'], read_only=True, data_only=True)
    flat_book = load_workbook(flat, read_only=True, data_only=True)
    try:
        original = original_book[spec['sheet']]
        normalized = flat_book[spec['sheet']]
        source = list(original.iter_rows(min_row=spec['first'], max_row=spec['last'],
            max_col=spec['width'], values_only=True))
        flattened = list(normalized.iter_rows(min_row=2, max_row=spec['last'] - spec['first'] + 2,
            max_col=spec['width'], values_only=True))
        assert len(source) == len(flattened) == spec['last'] - spec['first'] + 1
        pairs = []
        for number, (raw, row) in enumerate(zip(source, flattened), spec['first']):
            raw_cells = [text(value) for value in raw]
            flat_cells = [text(value) for value in row]
            assert raw_cells == flat_cells, (name, number, 'original-to-flat mismatch')
            pairs.append((number, raw_cells))
        return pairs, {'sourceSha256': sha(spec['path']), 'flatSha256': sha(flat),
            'manifestSha256': sha(manifest), 'mappingSha256': sha(config),
            'originalRows': len(pairs), 'originalCellsCompared': len(pairs) * spec['width'],
            'originalFlatDifferentCells': 0}
    finally:
        original_book.close()
        flat_book.close()


def school_references(db, codes):
    q = db.cursor(as_dict=True)
    q.execute('SELECT UNIVERSITY_ID, UNIVERSITY_KEY FROM dbo.SYS_B_UNIVERSITY '
              "WHERE ACTIVE='Y' AND ISNULL(IS_OLD,'N')<>'Y' AND UNIVERSITY_ID IN ("+
              ','.join(['%s'] * len(codes))+')', tuple(sorted(codes)))
    rows = q.fetchall()
    refs = {}
    for row in rows:
        refs.setdefault(row['UNIVERSITY_ID'], []).append(row['UNIVERSITY_KEY'])
    assert all(len(refs.get(code, [])) == 1 for code in codes)
    return {code: refs[code][0] for code in codes}


def compare(name, spec, pairs, response, refs):
    assert response['success'] and response['transactionStatus'] == 'preview'
    assert response['existingConflictCheck'] == 'not_run' and response['committable'] is False
    assert response['totals']['original'] == len(pairs) and response['totals']['written'] == 0
    groups = {}
    excluded = []
    for number, row in pairs:
        rank = row[spec['rank']]
        if rank == '助教':
            excluded.append(number)
            continue
        assert rank in RANKS
        key = (row[0], row[1], row[spec['code']], row[spec['code']+1],
               row[spec['code']+2], row[spec['department']].strip(), rank)
        groups.setdefault(key, []).append((number, row))
    assert len(groups) == response['totals']['groups'] == len(response['groups'])
    assert len(pairs) - len(excluded) == sum(len(x) for x in groups.values())
    compared_cells = 0
    compared_target_fields = 0
    reason_totals = Counter()
    for (key, members), actual in zip(groups.items(), response['groups']):
        assert actual['status'] == 'preview'
        assert len(actual['sourceRows']) == len(members)
        for (number, row), rendered in zip(members, actual['sourceRows']):
            assert rendered['sourceRowNumber'] == number
            assert rendered['originalCells'] == row
            compared_cells += len(row)
        assert len(actual['targets']) == 4
        year, semester, code, _school, isced, department, rank = key
        period = PERIODS[(year, {'下': '2', '上': '1'}.get(semester, semester))]
        for reason, target in enumerate(actual['targets'], 1):
            if name == 'tvedb':
                assert len(members) == 1
                count = int(members[0][1][spec['reasons'] + reason - 1])
            else:
                count = sum(row[spec['reasons'] + reason - 1] == '是' for _, row in members)
            expected = {'SerialNumber': 1, 'PeriodKey': period, 'DataSource': spec['source'],
                'UniversityId': code, 'UniversityKey': refs[code], 'IscedId': isced,
                'DepartmentName': department, 'Class': RANKS[rank], 'Reason': reason,
                'Count': count, 'Active': 'N'}
            for field, value in expected.items():
                assert target[field] == value, (name, members[0][0], field, target[field], value)
                compared_target_fields += 1
            reason_totals[str(reason)] += count
    assert response['totals']['excluded'] == len(excluded)
    assert response['totals']['expanded'] == len(groups) * 4
    return {'cliGroupsCompared': len(groups), 'cliOriginalCellsCompared': compared_cells,
        'cliTargetFieldsCompared': compared_target_fields, 'differentCellsOrFields': 0,
        'excludedSourceRows': excluded, 'reasonTotals': dict(reason_totals),
        'source1195Rows': sum(row[spec['code']] == '1195' for _, row in pairs),
        'source1195Groups': sum(key[2] == '1195' for key in groups),
        'source1148Rows': sum(row[spec['code']] == '1148' for _, row in pairs),
        'source1148Groups': sum(key[2] == '1148' for key in groups),
        'source0007Rows': sum(row[spec['code']] == '0007' for _, row in pairs),
        'source0007Groups': sum(key[2] == '0007' for key in groups)}


def main():
    LOCAL.mkdir(exist_ok=True)
    value, db = connection()
    try:
        summary = {'schema': 'teacher20-1.gate4.original-flat-json.v1',
            'mode': 'independent original Excel/openpyxl; formal SELECT-only references; public CLI --target json',
            'formalWrites': 0, 'isolatedWrites': 0, 'sources': {}}
        for name, spec in SPECS.items():
            pairs, source_info = source_rows(name, spec)
            codes = {row[spec['code']] for _, row in pairs if row[spec['rank']] != '助教'}
            refs = school_references(db, codes)
            response, run = run_cli(name, value)
            result = compare(name, spec, pairs, response, refs)
            summary['sources'][name] = source_info | result | {'publicCli': run}
    finally:
        db.rollback()
        db.close()
    EVIDENCE.parent.mkdir(parents=True, exist_ok=True)
    EVIDENCE.write_text(json.dumps(summary, ensure_ascii=False, indent=2) + '\n')
    print(json.dumps({name: {key: data[key] for key in ('originalRows', 'cliGroupsCompared',
        'cliOriginalCellsCompared', 'cliTargetFieldsCompared', 'differentCellsOrFields')}
        for name, data in summary['sources'].items()}, ensure_ascii=False))


if __name__ == '__main__':
    main()
