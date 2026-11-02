"""Emit scoped Roslyn evidence after checking the approved SH01 role changes."""
import hashlib
import json
import subprocess
from pathlib import Path

if not __debug__:
    raise SystemExit('Assertions required')
root = Path(__file__).resolve().parents[3]
paths = [Path('/tmp/udb-private-capital-expenditure-before.json'), Path('/tmp/udb-private-capital-expenditure-after.json')]
before, after = [json.loads(p.read_text()) for p in paths]
assert not before['diagnostics'] and not after['diagnostics']
bindings = lambda g: [b for b in g['stageBindings'] if b['pipelineType'].endswith('.PrivateCapitalExpenditureSeedPipeline')]
assert bindings(before) == bindings(after) and len(bindings(after)) == 7
constructs = lambda g: [c for c in g['calls'] if '.PrivateCapitalExpenditureRow.#ctor' in c['target']]
assert len(constructs(before)) == 1 and len(constructs(after)) == 7
assert all('.PrivateCapitalExpenditureApplyBusinessRulesStage.Execute' in c['source'] for c in constructs(before))
assert all('.PrivateCapitalExpenditureShapeTargetStage.Execute' in c['source'] for c in constructs(after))
business = [c for c in after['calls'] if '.PrivateCapitalExpenditureBusinessRow.#ctor' in c['target']]
assert len(business) == 1 and '.PrivateCapitalExpenditureApplyBusinessRulesStage.Execute' in business[0]['source']
shape_calls = [c for c in after['calls'] if '.PrivateCapitalExpenditureShapeTargetStage.Execute' in c['source']]
assert not any('Resolver.Resolve' in c['target'] or 'ParseAmount' in c['target'] or 'Persistence' in c['target'] for c in shape_calls)
assert any('ToArray' in c['target'] for c in shape_calls)
execution = [c for c in after['calls'] if '.PrivateCapitalExpenditureSeedPipeline.Import' in c['source'] and c.get('definitionArgument')]
assert len(execution) == 1 and execution[0]['definitionArgument'].endswith('.PrivateCapitalExpenditureSeedPipeline.Definition')
facts = dict(base='bd19bf1312495aae3655747703a0172728c7e585', contract='2.0.0',
             semanticErrors=0, bindings=bindings(after), executions=execution,
             beforeExpansion=constructs(before), afterExpansion=constructs(after), businessConstruction=business,
             graphHashes=[hashlib.sha256(p.read_bytes()).hexdigest() for p in paths],
             limits=['Semantic call graph is not execution evidence.',
                     'Deferred Shape lambda is materialized by ToArray; tests/replay must verify cardinality.',
                     'SQL projection is materialized by DataTable.Create before BulkInsert.',
                     'Independent review and data acceptance remain separate gates.'])
facts['toolchain'] = dict(dotnetSdk=subprocess.check_output(['dotnet', '--version'], text=True).strip(),
    scannerSourceSha256=hashlib.sha256((root / 'src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/reproduce/execution-roslyn/Program.cs').read_bytes()).hexdigest())
facts['msbuildInputHashes'] = {phase: {p.name: hashlib.sha256(p.read_bytes()).hexdigest()
    for p in sorted(Path('/tmp/udb-capital-' + phase + '-inputs').glob('*.json'))}
    for phase in ('before', 'after')}
facts['scannedRuntimeChanges'] = subprocess.check_output(['git', 'diff', facts['base'], '--name-only', '--',
    'src/cli/src'], cwd=root, text=True).splitlines()
out = root / 'src/cli/docs/accounting/stage-role-refactor-2026-10-02/private-capital-expenditure'
out.mkdir(exist_ok=True)
(out / 'architecture-facts.json').write_text(json.dumps(facts, ensure_ascii=False, indent=2)+'\n')
print(json.dumps(dict(semanticErrors=0, bindings=7, businessConstructions=1, shapeConstructors=7)))
