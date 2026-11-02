"""Assert semantic role boundaries against separately collected before/after MSBuild inputs."""
import hashlib
import json
from pathlib import Path
import subprocess
ROOT=Path(__file__).resolve().parents[3]
if not __debug__: raise RuntimeError('Assertions required')
paths=[Path('/tmp/udb-financial-situation-'+phase+'.json') for phase in ('before','after')]
before,after=[json.loads(p.read_text()) for p in paths]
assert not before['diagnostics'] and not after['diagnostics']
bind=lambda g:[b for b in g['stageBindings'] if b['pipelineType'].endswith('.FinancialSituationSeedPipeline')]
assert bind(before)==bind(after) and len(bind(after))==7
construct=lambda g,name:[c for c in g['calls'] if '.FinancialSituation'+name+'.#ctor' in c['target']]
assert all('.FinancialSituationApplyBusinessRulesStage.' in c['source'] for c in construct(before,'Row'))
assert len(construct(after,'Row'))==2 and all('.FinancialSituationShapeTargetStage.' in c['source'] for c in construct(after,'Row'))
assert len(construct(after,'BusinessRow'))==2 and all('.FinancialSituationApplyBusinessRulesStage.' in c['source'] for c in construct(after,'BusinessRow'))
shape=[c for c in after['calls'] if '.FinancialSituationShapeTargetStage.' in c['source']]
assert not any('Resolver.Resolve' in c['target'] or 'ValueParser.' in c['target'] or 'Persistence.' in c['target'] for c in shape)
assert any('ToArray' in c['target'] for c in shape)
assert len([c for c in shape if 'ShapeTargetStage.AddCount(' in c['target']])==6
execution=[c for c in after['calls'] if '.FinancialSituationSeedPipeline.Import' in c['source'] and c.get('definitionArgument')]
assert len(execution)==1 and execution[0]['definitionArgument'].endswith('.FinancialSituationSeedPipeline.Definition')
facts=dict(base='a239d45fd',contract='2.0.0',semanticErrors=0,bindings=bind(after),execution=execution,beforeExpansion=construct(before,'Row'),afterExpansion=construct(after,'Row'),business=construct(after,'BusinessRow'),shapeCalls=shape,
 graphHashes=[hashlib.sha256(p.read_bytes()).hexdigest() for p in paths],dotnetSdk=subprocess.check_output(['dotnet','--version'],text=True).strip(),
 msbuildInputHashes={phase:{p.name:hashlib.sha256(p.read_bytes()).hexdigest() for p in Path('/tmp/udb-financial-'+phase+'-inputs').glob('*.json')} for phase in ('before','after')},
 limits=['Static constructor call-sites are not execution cardinality.','Local AddCount is resolved; six guarded invocations and immediate array materialization are reviewed separately.','Schema enforcement and existing SQL LOG date projection failure are outside role-only scope.'])
p=ROOT/'src/cli/docs/accounting/stage-role-refactor-2026-10-02/financial-situation/architecture-facts.json';p.write_text(json.dumps(facts,ensure_ascii=False,indent=2)+'\n')
print(json.dumps(dict(semanticErrors=0,bindings=7,businessConstructors=2,targetConstructors=2)))
