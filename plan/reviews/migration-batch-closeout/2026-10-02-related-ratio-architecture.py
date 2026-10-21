"""Emit scoped Roslyn evidence after checking the approved SH01 role changes."""
import hashlib
import json
from pathlib import Path

if not __debug__:
    raise SystemExit('Assertions required')
root = Path(__file__).resolve().parents[3]
paths = [Path('/tmp/udb-related-ratio-before.json'), Path('/tmp/udb-related-ratio-after.json')]
before, after = [json.loads(p.read_text()) for p in paths]
assert not before['diagnostics'] and not after['diagnostics']
bindings = lambda g: [b for b in g['stageBindings'] if b['pipelineType'].endswith('.RelatedRatioSeedPipeline')]
assert bindings(before) == bindings(after) and len(bindings(after)) == 7
constructs = lambda g: [c for c in g['calls'] if '.RelatedRatioRow.#ctor' in c['target']]
assert len(constructs(before)) == len(constructs(after)) == 4
assert all('.RelatedRatioApplyBusinessRulesStage.Execute' in c['source'] for c in constructs(before))
assert all('.RelatedRatioShapeTargetStage.Execute' in c['source'] for c in constructs(after))
business = [c for c in after['calls'] if '.RelatedRatioBusinessRow.#ctor' in c['target']]
assert len(business) == 1 and '.RelatedRatioApplyBusinessRulesStage.Execute' in business[0]['source']
shape_calls = [c for c in after['calls'] if '.RelatedRatioShapeTargetStage.Execute' in c['source']]
assert not any('Resolver.Resolve' in c['target'] or 'ParsePercent' in c['target'] or 'Persistence' in c['target'] for c in shape_calls)
assert any('ToArray' in c['target'] for c in shape_calls)
execution = [c for c in after['calls'] if '.RelatedRatioSeedPipeline.Import' in c['source'] and c.get('definitionArgument')]
assert len(execution) == 1 and execution[0]['definitionArgument'].endswith('.RelatedRatioSeedPipeline.Definition')
facts = dict(base='a01e3800a8057868cd6c34789d9d00c9185ce864', contract='2.0.0',
             semanticErrors=0, bindings=bindings(after), executions=execution,
             beforeExpansion=constructs(before), afterExpansion=constructs(after), businessConstruction=business,
             graphHashes=[hashlib.sha256(p.read_bytes()).hexdigest() for p in paths],
             limits=['Semantic call graph is not execution evidence.',
                     'Deferred Shape lambda is materialized by ToArray; tests/replay must verify cardinality.',
                     'SQL projection is materialized by DataTable.Create before BulkInsert.',
                     'Independent review and data acceptance remain separate gates.'])
out = root / 'src/cli/docs/accounting/stage-role-refactor-2026-10-02/related-ratio'
out.mkdir(exist_ok=True)
(out / 'architecture-facts.json').write_text(json.dumps(facts, ensure_ascii=False, indent=2)+'\n')
print(json.dumps(dict(semanticErrors=0, bindings=7, businessConstructions=1, shapeConstructors=4)))
