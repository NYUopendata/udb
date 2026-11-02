"""Project contract graph and semantic Roslyn facts; never overwrite expected."""
import argparse
import hashlib
import json
from pathlib import Path

import yaml

HERE = Path(__file__).resolve().parent
CLI = 'IPWeb.AccountingImport.Cli.'
CONTRACTS = 'IPWeb.AccountingImport.Contracts.Research.'


def write_new(path, value):
    with path.open('x', encoding='utf-8') as stream:
        json.dump(value, stream, ensure_ascii=False, indent=2)
        stream.write('\n')


def expected(contract, destination):
    c = yaml.safe_load(contract.read_text())
    stages = c['architecture']['stages']
    def data_type(name):
        return ('IPWeb.AccountingImport.Contracts.Accounting.' if name == 'ImportRequest' else CONTRACTS) + name
    bindings = [dict(role=s['role'], stageType=CLI+'Research.IntellectualProperty'+s['role']+'Stage',
                     inputType=data_type(s['types'][0]), outputType=data_type(s['types'][1])) for s in stages]
    data_names = ['SourceRow','Source','Validated','Warning','Organization','Group','Ruled','TargetRow',
                  'Shaped','DataModel','WritePlan','PersistenceResult','CommitResult','Outcome']
    types = [b['stageType'] for b in bindings] + [CONTRACTS+'IntellectualProperty'+n for n in data_names]
    types += [CONTRACTS+'IIntellectualPropertyPersistence',CLI+'Research.IntellectualPropertyImporter',
              CLI+'Research.IntellectualPropertyWarningState',CLI+'CommandLine.IntellectualPropertyCommand']
    types += [CLI+'Infrastructure.Persistence.'+n for n in
              ['JsonIntellectualPropertyPersistence','SqlIntellectualPropertyPersistence','IntellectualPropertyDataTable']]
    edges = [dict(source='Program',target='IntellectualPropertyCommand',kind='entry'),
             dict(source='IntellectualPropertyCommand',target='IntellectualPropertyImporter',kind='call'),
             dict(source='IntellectualPropertyImporter',target='TrackedPipelineExecutor',kind='single-executor')]
    edges += [dict(source=b['inputType'],target=b['outputType'],via=b['stageType'],kind='stage-binding') for b in bindings]
    edges += [dict(source='ReadSource',target='IUniversityQueryService',kind='reference-read'),
              dict(source='Commit',target='IIntellectualPropertyPersistence',kind='port-call')]
    write_new(destination, dict(version=1,contractVersion=c['metadata']['version'],
        contractSha256=hashlib.sha256(contract.read_bytes()).hexdigest(), source='locked contract, not observed implementation',
        types=sorted(types),bindings=bindings,edges=edges,
        limitations=['Graph alone cannot prove business equivalence, runtime dispatch or dependency purity.']))


def observe(path, phase, contract, baseline, destination):
    graph=json.loads(Path(path).read_text()); expected=json.loads(baseline.read_text())
    bindings=[{k:b[k] for k in ['role','stageType','inputType','outputType']} for b in graph['stageBindings']
              if b['pipelineType']==CLI+'Research.IntellectualPropertyImporter']
    types=[t for t in graph['types'] if 'IntellectualProperty' in t['id'] and t.get('file')]
    calls=[c for c in graph['calls'] if 'IntellectualProperty' in c['file'] or
           ('Program.cs' in c['file'] and 'IntellectualProperty' in c['target'])]
    executors=[c for c in calls if 'TrackedPipelineExecutor.Execute' in c['target']]
    errors=[]
    if hashlib.sha256(contract.read_bytes()).hexdigest()!=expected['contractSha256']: errors.append('contract_hash_changed')
    if bindings!=expected['bindings']: errors.append('stage_bindings_drift')
    actual={t['id'] for t in types}; target=set(expected['types'])
    if actual!=target: errors.append(dict(type_drift=dict(added=sorted(actual-target),missing=sorted(target-actual))))
    if len(executors)!=1 or not executors[0]['definitionArgument'] or 'Definition' not in executors[0]['definitionArgument']: errors.append('executor_definition_binding_mismatch')
    if graph['diagnostics']: errors.append('semantic_errors')
    if phase=='observed':
        checks=[('command_import','IntellectualPropertyCommand','IntellectualPropertyImporter.Import'),
                ('query_read','IntellectualPropertyReadSourceStage','IUniversityQueryService.GetUniversityKey'),
                ('commit_port','IntellectualPropertyCommitStage','IIntellectualPropertyPersistence.Commit')]
        for label,source,target in checks:
            if not any(source in c['source'] and target in c['target'] for c in calls): errors.append(label+'_missing')
        for call in calls:
            if any('IntellectualProperty'+r+'Stage' in call['source'] for r in ['Validate','ApplyBusinessRules','ShapeTarget','ProjectResult']):
                if any(x in call['target'] for x in ['M:System.IO.','M:System.Console.','M:Dapper.','SqlConnection','IUniversityQueryService.Get','IIntellectualPropertyPersistence.Commit']):
                    errors.append(dict(forbidden_direct_call=call))
    report=dict(phase=phase,roslynVersion=graph['roslynVersion'],semanticErrorCount=len(graph['diagnostics']),
                bindings=bindings,types=types,calls=calls,errors=errors,
                status='PASS_STRUCTURAL_ONLY' if not errors else 'FAIL',
                limits=['Transitive helper effects, DI dispatch, warning lifetime and persistence require manual review and tests.'])
    write_new(destination,report)
    print(json.dumps(dict(phase=phase,types=len(types),bindings=len(bindings),calls=len(calls),errors=errors),ensure_ascii=False))
    if errors: raise SystemExit(1)


if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('action',choices=['expected','skeleton','observed']);p.add_argument('--roslyn')
    p.add_argument('--contract',type=Path,default=HERE/'contract.yaml')
    p.add_argument('--baseline',type=Path,default=HERE/'expected-graph.json')
    p.add_argument('--output',type=Path)
    args=p.parse_args()
    if args.action=='expected': expected(args.contract,args.output or HERE/'expected-graph.json')
    elif not args.roslyn: p.error('--roslyn required')
    else: observe(args.roslyn,args.action,args.contract,args.baseline,args.output or HERE/(args.action+'-graph.json'))
