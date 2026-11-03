"""Replay normalization and Gate 2 RED; write commands, exits, and exact logs."""

import hashlib
import json
import subprocess
from pathlib import Path
from xml.etree import ElementTree as ET


ROOT = Path('/home/cys/core/projects/udb-teacher')
SLICE = ROOT / 'src/cli/docs/teacher/report-migration/teacher-actual-more-than-basic-hours'
EVIDENCE = SLICE / 'evidence'
ARTIFACTS = Path('/tmp/udb-teacher20-1-gate2')
SOURCES = {
    'tvedb': Path('/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/技職司/原始資料/(1階)教19~教21(技職悅音)-回填.xlsx'),
    'moe': Path('/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/第二次/教20-1.專任教師實際授課時數大於規定職級之基本授課時數情形-以「系(所)」統計.xlsx'),
}
PROJECT = ROOT / 'src/cli/tests/IPWeb.AccountingImport.UnitTests/IPWeb.AccountingImport.UnitTests.csproj'
FILTER = 'FullyQualifiedName~TeacherActualMoreThanBasicHoursContractTests'


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def run(name, args):
    (EVIDENCE / f'{name}.command.json').write_text(json.dumps(args, ensure_ascii=False, indent=2) + '\n')
    result = subprocess.run(args, cwd=ROOT, capture_output=True, text=True, check=False)
    (EVIDENCE / f'{name}.stdout.txt').write_text(result.stdout)
    (EVIDENCE / f'{name}.stderr.txt').write_text(result.stderr)
    (EVIDENCE / f'{name}.exit').write_text(f'{result.returncode}\n')
    return result.returncode


def snapshot():
    files = [
        'src/cli/docs/teacher/report-migration/teacher-actual-more-than-basic-hours/contract-candidate.md',
        'src/cli/docs/teacher/report-migration/teacher-actual-more-than-basic-hours/decision-record.md',
        'src/cli/docs/teacher/report-migration/teacher-actual-more-than-basic-hours/expected-graph.md',
        'src/cli/docs/teacher/report-migration/teacher-actual-more-than-basic-hours/normalization-tvedb.json',
        'src/cli/docs/teacher/report-migration/teacher-actual-more-than-basic-hours/normalization-moe.json',
        'src/cli/src/IPWeb.AccountingImport.Cli/Program.cs',
        'src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/TeacherActualMoreThanBasicHoursCommand.cs',
        'src/cli/src/IPWeb.AccountingImport.Cli/Teacher/TeacherActualMoreThanBasicHoursContractBoundary.cs',
        'src/cli/tests/IPWeb.AccountingImport.UnitTests/TeacherActualMoreThanBasicHoursContractTests.cs',
    ]
    return {file: sha(ROOT / file) for file in files}


def main():
    EVIDENCE.mkdir(parents=True, exist_ok=True)
    before = snapshot()
    normalizer = ROOT / 'src/cli/tools/excel/normalize_excel.py'
    for source, path in SOURCES.items():
        code = run(f'normalization-{source}', ['python3', str(normalizer), '--source', str(path),
            '--config', str(SLICE / f'normalization-{source}.json'), '--out', str(ARTIFACTS / source)])
        if code != 0:
            raise RuntimeError(f'{source} normalization failed: {code}')
    code = run('gate2-original-flat-parity', ['python3', str(SLICE / 'oracle/verify_gate2_original_flat.py'),
        '--artifacts', str(ARTIFACTS), '--output', str(EVIDENCE / 'gate2-original-flat-parity.json')])
    if code != 0:
        raise RuntimeError(f'original-flat parity failed: {code}')
    code = run('gate2-red-build', ['dotnet', 'build', str(PROJECT), '--no-restore', '-v:q'])
    if code != 0:
        raise RuntimeError(f'build failed: {code}')
    code = run('gate2-red-discovery', ['dotnet', 'test', str(PROJECT), '--no-build', '--list-tests',
        '--filter', FILTER, '-v:q'])
    if code != 0:
        raise RuntimeError(f'discovery failed: {code}')
    trx = EVIDENCE / 'teacher20-1-gate2-red.trx'
    code = run('gate2-red-test', ['dotnet', 'test', str(PROJECT), '--no-build', '--filter', FILTER,
        '--logger', f'trx;LogFileName={trx.name}', '--results-directory', str(EVIDENCE), '-v:q'])
    if code != 1:
        raise RuntimeError(f'expected failing assertions, test exit {code}')
    after = snapshot()
    if before != after:
        raise RuntimeError('source snapshot changed during RED replay')
    (EVIDENCE / 'gate2-red-source-snapshot.json').write_text(
        json.dumps({'files': before, 'sameAfter': True}, ensure_ascii=False, indent=2) + '\n')
    root = ET.parse(trx).getroot()
    counters = root.find('.//{*}Counters')
    cases = []
    for case in root.findall('.//{*}UnitTestResult'):
        if 'TeacherActualMoreThanBasicHoursContractTests' not in case.get('testName', ''):
            continue
        error = case.find('.//{*}ErrorInfo/{*}Message')
        cases.append({'name': case.get('testName'), 'outcome': case.get('outcome'),
            'error_first_line': (error.text or '').splitlines()[0] if error is not None else ''})
    summary = {'test_process_exit': code, 'trx_sha256': sha(trx),
        'counters': counters.attrib if counters is not None else {}, 'cases': cases}
    (EVIDENCE / 'gate2-red-review-candidate.json').write_text(
        json.dumps(summary, ensure_ascii=False, indent=2) + '\n')
    print(json.dumps({'caseCount': len(cases), 'outcomes': sorted(set(x['outcome'] for x in cases)),
        'trxSha256': summary['trx_sha256']}, ensure_ascii=False))


if __name__ == '__main__':
    main()
