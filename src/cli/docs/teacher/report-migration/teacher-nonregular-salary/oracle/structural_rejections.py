"""Public CLI rejection probes for tampered 教10 local artifacts; no formal writes."""

import hashlib
import json
import os
import subprocess
from pathlib import Path

import openpyxl

from bootstrap_isolated import DOC, local_options

DB = 'IPWEB_TEACHER10_MAIN_20261008'


def sha(path):
    return hashlib.sha256(Path(path).read_bytes()).hexdigest()


def state():
    program = DOC / 'oracle/read_isolated_state.py'
    return json.loads(subprocess.check_output(['python3', str(program),
        '--database', DB], text=True))


def main():
    evidence = DOC / 'evidence'
    local = DOC / '.local/structural'
    local.mkdir(parents=True, exist_ok=True)
    original_manifest_path = next((evidence / 'normalized-tvedb').glob('*.manifest.json'))
    original_report_path = Path(str(original_manifest_path).replace('.manifest.json', '.validation-report.json'))
    original = json.loads(original_manifest_path.read_text())
    flat = Path(original['outputPath'])
    config = DOC / 'normalization-tvedb.json'
    cli = DOC.parents[3] / 'src/IPWeb.AccountingImport.Cli/bin/Debug/net10.0/IPWeb.AccountingImport.Cli.dll'
    # DOC.parents[3] is src/cli; keep command fixed to this checkout.
    assert cli.exists(), cli
    opts = local_options()
    env = os.environ.copy()
    env['IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT'] = 'Test'
    env['IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING'] = (
        f"Server=127.0.0.1,14349;Database={DB};User Id=sa;"
        f"Password={opts['password']};Encrypt=false;TrustServerCertificate=true")
    before = state()
    outcomes = []
    for case in ('wrongSourceHash', 'wrongSheet', 'wrongFlatHeader'):
        manifest = dict(original)
        case_flat = flat
        if case == 'wrongSourceHash':
            manifest['sourceSha256'] = '0' * 64
        elif case == 'wrongSheet':
            manifest['sourceSheet'] = '錯誤工作表'
        else:
            case_flat = local / 'wrong-header.normalized.xlsx'
            book = openpyxl.load_workbook(flat)
            book[original['sourceSheet']]['A1'] = '錯誤欄名'
            book.save(case_flat)
            book.close()
            manifest['outputPath'] = str(case_flat)
            manifest['outputSha256'] = sha(case_flat)
        manifest_path = local / f'{case}.manifest.json'
        report_path = local / f'{case}.validation-report.json'
        manifest_path.write_text(json.dumps(manifest, ensure_ascii=False, indent=2) + '\n')
        report_path.write_bytes(original_report_path.read_bytes())
        done = subprocess.run(['dotnet', str(cli), 'teacher-nonregular-salary',
            'import', '--file', str(case_flat), '--manifest', str(manifest_path),
            '--config', str(config), '--target', 'json'], env=env,
            capture_output=True, text=True)
        output = local / f'{case}.result.json'
        output.write_text(done.stdout)
        parsed = json.loads(done.stdout)
        assert done.returncode == 2 and not parsed['success'] and not done.stderr
        outcomes.append({'case': case, 'exitCode': done.returncode,
            'failureCode': parsed['code'], 'resultSha256': sha(output),
            'stderrPresent': bool(done.stderr)})
    after = state()
    assert before == after
    print(json.dumps({'schema': 'teacher10.gate4.structural-rejections.v1',
        'database': DB, 'before': before, 'after': after,
        'unchanged': True, 'cases': outcomes, 'formalWrites': 0,
        'result': 'PASS'}, ensure_ascii=False))


if __name__ == '__main__':
    main()
