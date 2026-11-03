"""Record 教7 source locations for the seven contract stages and write boundary."""

import hashlib
import json
import re
from pathlib import Path


ROOT = Path(__file__).resolve().parents[7]
CLI = ROOT / 'src/cli/src/IPWeb.AccountingImport.Cli'
DOC = ROOT / 'src/cli/docs/teacher/report-migration/teacher-promotion'
FILES = {
    'program': CLI / 'Program.cs',
    'command': CLI / 'CommandLine/TeacherPromotionCommand.cs',
    'importer': CLI / 'Teacher/TeacherPromotionImporter.cs',
    'batch': CLI / 'Teacher/TeacherPromotionBatchBoundary.cs',
    'boundary': CLI / 'Teacher/TeacherPromotionContractBoundary.cs',
    'write': CLI / 'Teacher/TeacherPromotionWriteStages.cs',
}


def line(name, pattern):
    source = FILES[name].read_text()
    matches = list(re.finditer(pattern, source, re.DOTALL))
    assert len(matches) == 1, (name, pattern, len(matches))
    return source[:matches[0].start()].count('\n') + 1


def stage(name, file, *patterns):
    return {'stage': name, 'file': str(FILES[file].relative_to(ROOT)),
            'lines': [line(file, pattern) for pattern in patterns]}


def main():
    expected = (DOC / 'expected-graph.md').read_text()
    stages = [
        stage('ReadSource', 'importer', r'var technical = ReadSource\(', r'var higher = ReadSource\('),
        stage('Validate', 'importer', r'boundary\.VerifyNormalizedContract\(',
              r'if \(!boundary\.HasExpectedHeaders\(original\.Headers\)'),
        stage('ApplyBusinessRules', 'boundary', r'public IReadOnlyList<TeacherPromotionTargetRow> Expand\(',
              r'private static bool TryCount\('),
        stage('ShapeTarget', 'boundary', r'"A", "-", applied\)\)'),
        stage('PrepareWrite', 'importer', r'var prepared = Prepare\(expanded\);',
              r'universities\.GetUniversityKey\(row\.UniversityId\)'),
        stage('Commit', 'importer', r'\.Commit\(prepared\);'),
        stage('ProjectResult', 'importer', r'return new\(true, sourceRows\.Length, prepared\.Length, result\.InsertedRows'),
    ]
    assert all(name in expected for name in (stage['stage'] for stage in stages))
    checks = {
        'programRouteLine': line('program', r'TeacherPromotionCommand\.Run\(args, Console\.Out, Console\.Error\)'),
        'targetPolicyLine': line('command', r'PersistenceTargetPolicy\.TryValidate\(persistenceTarget'),
        'bothSourcesLine': line('batch', r'rows\.Expand\(technical\.Concat\(higherEducation\)\.ToArray\(\)\)'),
        'preparedCollisionLine': line('importer', r'boundary\.ValidatePreparedNaturalKeys\(prepared\);'),
        'sqlReadExistingLine': line('write', r'var existing = table\.ReadExisting\(context, rows\);'),
        'sqlSequenceLine': line('write', r'sequence\.GetsysKey\(context, "SEQ_RPT", inserts\.Length\)'),
        'sqlInsertLine': line('write', r'table\.Insert\(context, inserts, keys, date\);'),
        'sqlCommitLine': line('write', r'context\.Commit\(\);'),
        'exclusiveLockLine': line('write', r'WITH \(TABLOCKX, HOLDLOCK\)'),
        'naturalKeyLine': line('boundary', r'PlanAgainstExisting\('),
    }
    assert checks['sqlReadExistingLine'] < checks['sqlSequenceLine'] < checks['sqlInsertLine'] < checks['sqlCommitLine']
    assert stages[0]['lines'][0] < stages[0]['lines'][1] < stages[4]['lines'][0] < stages[5]['lines'][0] < stages[6]['lines'][0]
    assert stages[4]['lines'][0] < checks['preparedCollisionLine'] < stages[5]['lines'][0]
    report = {
        'schema': 'teacher7.observed-graph-scan.v1',
        'method': 'Exact source-text call and boundary pattern scan with line numbers and SHA-256',
        'expectedGraph': 'expected-graph.md', 'stageCount': 7,
        'stages': stages, 'checks': checks,
        'sourceSha256': {str(path.relative_to(ROOT)): hashlib.sha256(path.read_bytes()).hexdigest()
                         for path in FILES.values()},
        'result': 'MATCH',
        'limits': 'Static source locations establish registration and call/write order only; isolated SQL and original-oracle acceptance establish effects.',
    }
    (DOC / 'observed-graph.json').write_text(json.dumps(report, ensure_ascii=False, indent=2) + '\n')
    print(json.dumps({'stageCount': 7, 'result': 'MATCH', 'checks': checks}))


if __name__ == '__main__':
    main()
