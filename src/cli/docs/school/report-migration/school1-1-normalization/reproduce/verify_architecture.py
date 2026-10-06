"""Compare fresh Roslyn facts with the unchanged seven-role contract."""
import hashlib
import json
from pathlib import Path
import re
import sys

repo, graph_path, output = map(Path, sys.argv[1:])
graph = json.loads(graph_path.read_text())
roles = ['ReadSource', 'Validate', 'ApplyBusinessRules', 'ShapeTarget', 'PrepareWrite', 'Commit', 'ProjectResult']
pipeline = 'IPWeb.AccountingImport.Cli.School.SchoolFeesSeedPipeline'
expected = [{'role': role, 'stageType': 'IPWeb.AccountingImport.Cli.School.SchoolFees' + role + 'Stage',
             'boundary': 'Effect' if role in ('ReadSource', 'Commit') else 'Pure'} for role in roles]
bindings = [b for b in graph['stageBindings'] if b['pipelineType'] == pipeline]
errors = []
if [(b['role'], b['stageType']) for b in bindings] != [(b['role'], b['stageType']) for b in expected]:
    errors.append('stage binding/order mismatch')
source_path = repo / 'src/cli/src/IPWeb.AccountingImport.Cli/School/SchoolFeesPipelineStages.cs'
source = source_path.read_text()
for item in expected:
    pattern = r'\[Stage\("' + item['role'] + r'"(?P<effect>, StageBoundary\.Effect)?\)\]\s*public sealed class SchoolFees' + item['role'] + r'Stage'
    match = re.search(pattern, source)
    if not match or bool(match['effect']) != (item['boundary'] == 'Effect'):
        errors.append('source attribute boundary mismatch: ' + item['role'])
for project in graph['projects']:
    if project['compilationErrors']:
        errors.append('compilation error: ' + project['project'])
if graph['diagnostics']:
    errors.append('Roslyn diagnostics')
pure_types = {x['stageType'] for x in expected if x['boundary'] == 'Pure'}
pure_members = {m['id'] for m in graph['methods'] if m['type'] in pure_types}
io_calls = [call for call in graph['calls'] if call['source'] in pure_members and any(
    forbidden in call['target'] for forbidden in ('System.IO.File.', 'SqlConnection.', 'IUniversityQueryService.', 'ISchoolFeesSystemQueryService.', 'ISchoolFeesPersistence.Commit'))]
if io_calls:
    errors.append('direct I/O found in pure stage')
result = {'status': 'PASS' if not errors else 'FAIL', 'errors': errors,
          'expectedAuthority': 'school-fees-charges-standards.contract.yaml pipeline roles; unchanged pre-fill contract',
          'expected': expected, 'observedBindings': bindings,
          'counts': {name: len(graph[name]) for name in ('types', 'methods', 'calls', 'stageBindings', 'diagnostics')},
          'projects': graph['projects'], 'pureDirectIoViolations': io_calls,
          'hashes': {str(path): hashlib.sha256(path.read_bytes()).hexdigest() for path in (graph_path, source_path)},
          'limits': ['Roslyn scanner uses legacy StageAttribute name; Effect/Pure annotations checked directly in hashed source.',
                     'Direct I/O call check is not whole-program effect proof; source review and architecture tests complement it.']}
output.write_text(json.dumps(result, ensure_ascii=False, indent=2) + '\n')
print(json.dumps({'status': result['status'], 'schoolBindings': len(bindings), 'errors': errors}))
sys.exit(bool(errors))
