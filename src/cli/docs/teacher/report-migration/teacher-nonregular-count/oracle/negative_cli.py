"""Synthetic invalid flat packages to exercise public 教11 CLI business rejection."""

import hashlib
import json
import os
import shutil
import subprocess
from pathlib import Path

import openpyxl

from verify_original import DOC, LOCAL, ROOT, local_options

DATABASE = 'IPWEB_TEACHER11_DIFF_20261008'


def prepare(label, change):
    directory = LOCAL / 'gate4' / label
    directory.mkdir(parents=True, exist_ok=False)
    paths = {}
    for source in ('tvedb', 'hedb-main', 'hedb-correction'):
        original = LOCAL / source
        xlsx = next(original.glob('*.normalized.xlsx'))
        manifest = next(original.glob('*.manifest.json'))
        report = next(original.glob('*.validation-report.json'))
        flat = directory / xlsx.name
        target_manifest = directory / manifest.name
        target_report = directory / report.name
        shutil.copyfile(xlsx, flat)
        shutil.copyfile(report, target_report)
        if source == 'tvedb':
            workbook = openpyxl.load_workbook(flat)
            sheet = workbook['工作表1']
            if change == 'value':
                sheet['G2'] = 'bad-integer'
            elif change == 'collision':
                sheet['F3'] = sheet['F2'].value
            else:
                raise ValueError(change)
            workbook.save(flat)
            workbook.close()
        data = json.loads(manifest.read_text())
        data['outputPath'] = str(flat)
        data['outputSha256'] = hashlib.sha256(flat.read_bytes()).hexdigest()
        target_manifest.write_text(json.dumps(data, ensure_ascii=False, indent=2) + '\n')
        paths[source] = (flat, target_manifest, DOC / f'normalization-{source}.json')
    return paths


def run(label, change):
    paths = prepare(label, change)
    opts = local_options()
    connection = (f"Server={opts['server']},{opts['port']};Database={DATABASE};"
                  f"User Id={opts['user']};Password={opts['password']};"
                  'Encrypt=False;TrustServerCertificate=True')
    env = os.environ.copy()
    env['IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING'] = connection
    argv = ['dotnet', 'run', '--no-build', '--project',
            str(ROOT / 'src/cli/src/IPWeb.AccountingImport.Cli/IPWeb.AccountingImport.Cli.csproj'),
            '--', 'teacher-nonregular-count', 'import']
    for source, (flat, manifest, config) in paths.items():
        argv += [f'--{source}-file', str(flat), f'--{source}-manifest', str(manifest),
                 f'--{source}-config', str(config)]
    argv += ['--target', 'json']
    result = subprocess.run(argv, cwd=ROOT / 'src/cli', env=env,
                            capture_output=True, text=True)
    payload = json.loads(result.stdout)
    issues = payload.get('issues', [])
    assert result.returncode == 2 and payload['success'] is False
    assert payload['code'] == 'TeacherNonRegularCountValidationFailed'
    assert all(x['source'] == 'tvedb' and len(x['originalCells']) == 13 for x in issues)
    expected_rows = [2] if change == 'value' else [2, 3]
    assert sorted(x['sourceRowNumber'] for x in issues) == expected_rows
    if change == 'value':
        assert issues[0]['originalCells'][6] == 'bad-integer'
    else:
        assert all(x['originalCells'][5] == issues[0]['originalCells'][5] for x in issues)
    return {'schema': 'teacher11.gate4.synthetic-negative.v1', 'case': change,
            'source': 'tvedb', 'issueRows': expected_rows,
            'issueOriginalCellCounts': [len(x['originalCells']) for x in issues],
            'exit': result.returncode, 'target': 'json', 'formalWrites': 0,
            'result': 'PASS'}


if __name__ == '__main__':
    import argparse
    parser = argparse.ArgumentParser()
    parser.add_argument('--case', choices=['value', 'collision'], required=True)
    args = parser.parse_args()
    print(json.dumps(run('synthetic-' + args.case, args.case), ensure_ascii=False))
