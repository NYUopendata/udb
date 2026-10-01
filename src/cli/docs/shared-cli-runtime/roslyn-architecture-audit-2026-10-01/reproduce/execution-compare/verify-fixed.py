"""Verify post-fix Roslyn execution bindings and the independent empty-source probe."""
import json
import sys
from pathlib import Path

raw, comparison, probe = [json.loads(Path(path).read_text()) for path in sys.argv[1:]]
assert not raw['diagnostics']
student = comparison['student']
assert student['importerCount'] == student['executorPathCount'] == 32
assert student['flaggedImporterCount'] == 0
assert comparison['main']['importerCount'] == comparison['main']['executorPathCount'] == 11
foreign = next(row for row in student['importers'] if row['importer'].endswith('.StatForeignStudentStatisticsImporter'))
assert foreign['executorPathFound'] and not foreign['rules']
assert not foreign['directRoleBypasses'] and not foreign['manualTraceSites']
assert len(foreign['roleBindings']) == 7
assert 'IReadOnlyList' in foreign['roleBindings'][0]['outputType']
assert 'IReadOnlyList' in foreign['roleBindings'][1]['outputType']
for snapshot in comparison.values():
    assert all(check['sevenRolesInOrder'] and check['typedTransitionsMatch'] for check in snapshot['definitionChecks'])
    for row in snapshot['importers']:
        assert row['executorPathFound']
        assert row['resolvedExecutorDefinitions']
        assert set(row['resolvedExecutorDefinitions']) <= {binding['definitionSource'] for binding in row['roleBindings']}
for name in ('publicImporter', 'existingSeedPipeline'):
    result = probe[name]
    assert not result['success'] and not result['commitCalled']
    assert any(issue['Code'] == 'MissingDataRows' for issue in result['issues'])
print(json.dumps({'semanticErrors': 0, 'matchedExecutorDefinitions': 43, 'foreignBypassFindings': 0, 'emptySource': 'rejected without commit'}, ensure_ascii=False))
