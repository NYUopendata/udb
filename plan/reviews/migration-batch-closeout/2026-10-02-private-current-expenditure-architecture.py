"""Emit scoped Roslyn evidence after checking the approved SH01 role changes."""
import hashlib
import json
from pathlib import Path

if not __debug__:
    raise SystemExit('Assertions required')
root = Path(__file__).resolve().parents[3]
paths = [Path('/tmp/udb-private-current-expenditure-before.json'), Path('/tmp/udb-private-current-expenditure-after.json')]
before, after = [json.loads(p.read_text()) for p in paths]
assert not before['diagnostics'] and not after['diagnostics']
bindings = lambda g: [b for b in g['stageBindings'] if b['pipelineType'].endswith('.PrivateCurrentExpenditureSeedPipeline')]
assert bindings(before) == bindings(after) and len(bindings(after)) == 7
constructs = lambda g: [c for c in g['calls'] if '.PrivateCurrentExpenditureRow.#ctor' in c['target']]
assert len(constructs(before)) == 1 and len(constructs(after)) == 10
assert all('.PrivateCurrentExpenditureApplyBusinessRulesStage.Execute' in c['source'] for c in constructs(before))
assert all('.PrivateCurrentExpenditureShapeTargetStage.Execute' in c['source'] for c in constructs(after))
business = [c for c in after['calls'] if '.PrivateCurrentExpenditureBusinessRow.#ctor' in c['target']]
assert len(business) == 1 and '.PrivateCurrentExpenditureApplyBusinessRulesStage.Execute' in business[0]['source']
shape_calls = [c for c in after['calls'] if '.PrivateCurrentExpenditureShapeTargetStage.Execute' in c['source']]
assert not any('Resolver.Resolve' in c['target'] or 'ParsePercent' in c['target'] or 'Persistence' in c['target'] for c in shape_calls)
assert any('ToArray' in c['target'] for c in shape_calls)
execution = [c for c in after['calls'] if '.PrivateCurrentExpenditureSeedPipeline.Import' in c['source'] and c.get('definitionArgument')]
assert len(execution) == 1 and execution[0]['definitionArgument'].endswith('.PrivateCurrentExpenditureSeedPipeline.Definition')
facts = dict(base='48ff4315381013f86d539b1ad5165f2e860600b7', contract='2.0.0',
             semanticErrors=0, bindings=bindings(after), executions=execution,
             beforeExpansion=constructs(before), afterExpansion=constructs(after), businessConstruction=business,
             graphHashes=[hashlib.sha256(p.read_bytes()).hexdigest() for p in paths],
             limits=['Semantic call graph is not execution evidence.',
                     'Deferred Shape lambda is materialized by ToArray; tests/replay must verify cardinality.',
                     'SQL projection is materialized by DataTable.Create before BulkInsert.',
                     'Independent review and data acceptance remain separate gates.'])
out = root / 'src/cli/docs/accounting/stage-role-refactor-2026-10-02/private-current-expenditure'
out.mkdir(exist_ok=True)
(out / 'architecture-facts.json').write_text(json.dumps(facts, ensure_ascii=False, indent=2)+'\n')
print(json.dumps(dict(semanticErrors=0, bindings=7, businessConstructions=1, shapeConstructors=10)))
