"""Record Gate 3 build, teacher20-1 unit GREEN, and architecture checks."""

import hashlib
import json
import subprocess
from pathlib import Path
from xml.etree import ElementTree as ET


ROOT = Path('/home/cys/core/projects/udb-teacher')
EVIDENCE = ROOT / 'src/cli/docs/teacher/report-migration/teacher-actual-more-than-basic-hours/evidence'
UNIT = ROOT / 'src/cli/tests/IPWeb.AccountingImport.UnitTests/IPWeb.AccountingImport.UnitTests.csproj'
ARCH = ROOT / 'src/cli/tests/IPWeb.AccountingImport.ArchitectureTests/IPWeb.AccountingImport.ArchitectureTests.csproj'
FILES = [
    'src/cli/src/IPWeb.AccountingImport.Cli/Program.cs',
    'src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/TeacherActualMoreThanBasicHoursCommand.cs',
    'src/cli/src/IPWeb.AccountingImport.Cli/Teacher/TeacherActualMoreThanBasicHoursContractBoundary.cs',
    'src/cli/src/IPWeb.AccountingImport.Cli/Teacher/TeacherActualMoreThanBasicHoursImporter.cs',
    'src/cli/src/IPWeb.AccountingImport.Cli/Teacher/TeacherActualMoreThanBasicHoursWriteStages.cs',
    'src/cli/tests/IPWeb.AccountingImport.UnitTests/TeacherActualMoreThanBasicHoursContractTests.cs',
    'src/cli/tests/IPWeb.AccountingImport.UnitTests/TeacherActualMoreThanBasicHoursPersistenceTests.cs',
]


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def run(name, args):
    (EVIDENCE / f'{name}.command.json').write_text(json.dumps(args, ensure_ascii=False, indent=2) + '\n')
    result = subprocess.run(args, cwd=ROOT, capture_output=True, text=True, check=False)
    (EVIDENCE / f'{name}.stdout.txt').write_text(result.stdout)
    (EVIDENCE / f'{name}.stderr.txt').write_text(result.stderr)
    (EVIDENCE / f'{name}.exit').write_text(f'{result.returncode}\n')
    if result.returncode:
        raise RuntimeError(f'{name} failed: {result.returncode}')


def counters(path):
    root = ET.parse(path).getroot()
    value = root.find('.//{*}Counters')
    return value.attrib if value is not None else {}


def main():
    EVIDENCE.mkdir(parents=True, exist_ok=True)
    before = {file: sha(ROOT / file) for file in FILES}
    run('gate3-build', ['dotnet', 'build', str(UNIT), '--no-restore', '-v:q'])
    run('gate3-unit', ['dotnet', 'test', str(UNIT), '--no-build',
        '--filter', 'FullyQualifiedName~TeacherActualMoreThanBasicHours',
        '--logger', 'trx;LogFileName=teacher20-1-gate3-unit.trx',
        '--results-directory', str(EVIDENCE), '-v:q'])
    run('gate3-architecture', ['dotnet', 'test', str(ARCH),
        '--logger', 'trx;LogFileName=teacher20-1-gate3-architecture.trx',
        '--results-directory', str(EVIDENCE), '-v:q'])
    after = {file: sha(ROOT / file) for file in FILES}
    if before != after:
        raise RuntimeError('Gate3 source snapshot changed during verification')
    result = {'files': before, 'sameAfter': True,
        'unit': counters(EVIDENCE / 'teacher20-1-gate3-unit.trx'),
        'architecture': counters(EVIDENCE / 'teacher20-1-gate3-architecture.trx'),
        'unitTrxSha256': sha(EVIDENCE / 'teacher20-1-gate3-unit.trx'),
        'architectureTrxSha256': sha(EVIDENCE / 'teacher20-1-gate3-architecture.trx')}
    (EVIDENCE / 'gate3-green-review-candidate.json').write_text(
        json.dumps(result, ensure_ascii=False, indent=2) + '\n')
    print(json.dumps({k: result[k] for k in ('unit', 'architecture')}, ensure_ascii=False))


if __name__ == '__main__':
    main()
