"""Extract 教5 stage call order from checked-in C# source without executing it."""

import hashlib
import json
import re
from pathlib import Path


ROOT = Path(__file__).resolve().parents[7]
CLI = ROOT / 'src/cli/src/IPWeb.AccountingImport.Cli'
DOC = ROOT / 'src/cli/docs/teacher/report-migration/teacher-student-ratio'
FILES = {
    'program': CLI / 'Program.cs',
    'command': CLI / 'CommandLine/TeacherStudentRatioCommand.cs',
    'importer': CLI / 'Teacher/TeacherStudentRatioImporter.cs',
    'write': CLI / 'Teacher/TeacherStudentRatioWriteStages.cs',
}

STAGES = [
    ('ReadSource', 'importer', r'readSource\.VerifyManifest\(', r'readSource\.VerifyWorkbook\('),
    ('Validate', 'importer', r'var sourceRows = Validate\(flat\);'),
    ('ApplyBusinessRules', 'importer', r'var business = businessRules\.Execute\(sourceRows\);'),
    ('ShapeTarget', 'importer', r'var shaped = business\.ToArray\(\);'),
    ('PrepareWrite', 'importer', r'var plan = new TeacherStudentRatioPrepareWriteStage\(universities\)\.Execute\('),
    ('Commit', 'importer', r'written = \(persistence .*?\)\.Commit\(plan\);'),
    ('ProjectResult', 'importer', r'return new\(true, sourceRows\.Count, written, plan\.SourceSha256'),
]


def location(path, pattern):
    matches = list(re.finditer(pattern, path.read_text(), re.DOTALL))
    assert len(matches) == 1, (path, pattern, len(matches))
    return path.read_text()[:matches[0].start()].count('\n') + 1


def main():
    expected = (DOC / 'expected-graph.md').read_text()
    observed = []
    prior = 0
    for entry in STAGES:
        stage, file_key, *patterns = entry
        assert f'-> {stage}:' in expected, stage
        positions = [location(FILES[file_key], pattern) for pattern in patterns]
        assert positions == sorted(positions) and positions[0] > prior, stage
        prior = positions[-1]
        observed.append({'stage': stage, 'file': str(FILES[file_key].relative_to(ROOT)),
                         'lines': positions})
    checks = {
        'programRouteLine': location(FILES['program'], r'TeacherStudentRatioCommand\.Run\(args, Console\.Out, Console\.Error\)'),
        'targetPolicyLine': location(FILES['command'], r'PersistenceTargetPolicy\.TryValidate\(persistenceTarget'),
        'sqlDuplicateLine': location(FILES['write'], r'table\.AnyExisting\(context, plan\.Rows\)'),
        'sqlSequenceLine': location(FILES['write'], r'sequence\.GetsysKey\(context, "SEQ_RPT", plan\.Rows\.Count\)'),
        'sqlInsertLine': location(FILES['write'], r'table\.Insert\(context, plan\.Rows, keys, date\)'),
        'sqlCommitLine': location(FILES['write'], r'context\.Commit\(\)'),
    }
    assert checks['sqlDuplicateLine'] < checks['sqlSequenceLine'] < checks['sqlInsertLine'] < checks['sqlCommitLine']
    report = {
        'schema': 'teacher5.observed-graph-scan.v1',
        'method': 'Exact source-text call and registration pattern scan with line numbers and SHA-256',
        'expectedGraph': 'expected-graph.md',
        'stageCount': len(observed), 'stages': observed, 'checks': checks,
        'sourceSha256': {str(path.relative_to(ROOT)): hashlib.sha256(path.read_bytes()).hexdigest()
                         for path in FILES.values()},
        'result': 'MATCH',
        'limits': 'Static text scan confirms only listed call order and route/policy patterns. It does not prove runtime branches, dataflow, or transaction effects; unit and isolated SQL acceptance cover those separately.',
    }
    (DOC / 'observed-graph.json').write_text(json.dumps(report, ensure_ascii=False, indent=2) + '\n')
    print(json.dumps({'stageCount': len(observed), 'result': report['result'], 'checks': checks}))


if __name__ == '__main__':
    main()
