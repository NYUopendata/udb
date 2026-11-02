"""Compare the independently locked contract graph with semantic Roslyn facts."""
import argparse,hashlib,json
from pathlib import Path
import yaml
HERE=Path(__file__).resolve().parent
CLI='IPWeb.AccountingImport.Cli.'
CONTRACTS='IPWeb.AccountingImport.Contracts.Research.'
def save(p,x):
 with p.open('x') as f:json.dump(x,f,ensure_ascii=False,indent=2);f.write('\n')
def expected(c,path,out):
 def data(n):return ('IPWeb.AccountingImport.Contracts.Accounting.' if n=='ImportRequest' else CONTRACTS)+n
 bindings=[dict(role=s['role'],stageType=CLI+'Research.ResearchAuthorization'+s['role']+'Stage',inputType=data(s['input']),outputType=data(s['output'])) for s in c['architecture']['stages']]
 types=[]
 for n in c['architecture']['new_types']:
  if n in ['ResearchAuthorizationImporter','ResearchAuthorizationDiagnosticState']:types.append(CLI+'Research.'+n)
  elif n=='ResearchAuthorizationCommand':types.append(CLI+'CommandLine.'+n)
  elif 'QueryService' in n:types.append(CLI+'Queries.'+n)
  elif n in ['ResearchAuthorizationDataTable','JsonResearchAuthorizationPersistence','SqlResearchAuthorizationPersistence']:types.append(CLI+'Infrastructure.Persistence.'+n)
  else:types.append(CONTRACTS+n)
 types += [b['stageType'] for b in bindings]
 edges=[dict(source='Program',target='ResearchAuthorizationCommand',kind='entry'),dict(source='ResearchAuthorizationCommand',target='ResearchAuthorizationImporter',kind='call'),dict(source='ResearchAuthorizationImporter',target='TrackedPipelineExecutor',kind='single-executor')]
 edges += [dict(source=b['inputType'],target=b['outputType'],via=b['stageType'],kind='stage-binding') for b in bindings]
 edges += [dict(source='ReadSource',target='IResearchAuthorizationUniversityQueryService',kind='reference-read'),dict(source='Commit',target='IResearchAuthorizationPersistence',kind='port-call'),dict(source='SqlResearchAuthorizationPersistence',target='ISysSequenceService',kind='same-transaction-allocation'),dict(source='SqlResearchAuthorizationPersistence',target='IAccountingDbContext',kind='same-transaction-bulk')]
 save(out,dict(version=1,contractVersion=c['metadata']['version'],contractSha256=hashlib.sha256(path.read_bytes()).hexdigest(),source='locked contract before filling implementation',types=sorted(types),bindings=bindings,edges=edges,limits=['Structured errors, exact numeric parsing, DI dispatch and live SQL ordering require manual and runtime evidence.']))
def observe(a):
 g=json.loads(a.roslyn.read_text());e=json.loads(a.baseline.read_text());scope=set(e['types']);types=[t for t in g['types'] if t['id'] in scope or ('ResearchAuthorization' in t['id'] and t.get('file'))];bindings=[{k:b[k] for k in ['role','stageType','inputType','outputType']} for b in g['stageBindings'] if b['pipelineType']==CLI+'Research.ResearchAuthorizationImporter'];calls=[c for c in g['calls'] if any(c['source'].startswith('M:'+t+'.') or c['source'].startswith('F:'+t+'.') for t in scope) or ('Program.cs' in c['file'] and 'ResearchAuthorization' in c['target'])];errors=[]
 if e['contractSha256']!=hashlib.sha256(a.contract.read_bytes()).hexdigest():errors.append('contract_hash_changed')
 if bindings!=e['bindings']:errors.append('stage_bindings_drift')
 actual={t['id'] for t in types}
 if actual!=scope:errors.append(dict(type_drift=dict(added=sorted(actual-scope),missing=sorted(scope-actual))))
 executors=[c for c in calls if 'ResearchAuthorizationImporter' in c['source'] and 'TrackedPipelineExecutor.Execute' in c['target']]
 if len(executors)!=1 or 'Definition' not in (executors[0]['definitionArgument'] or ''):errors.append('executor_definition_binding')
 if g['diagnostics']:errors.append('semantic_errors')
 if a.action=='observed':
  for source,target in [('ResearchAuthorizationCommand','ResearchAuthorizationImporter.Import'),('ResearchAuthorizationReadSourceStage','IResearchAuthorizationUniversityQueryService.LoadSnapshot'),('ResearchAuthorizationCommitStage','IResearchAuthorizationPersistence.Commit')]:
   if not any(source in c['source'] and target in c['target'] for c in calls):errors.append(source+'_missing_call')
  for call in calls:
   if any('ResearchAuthorization'+r+'Stage' in call['source'] for r in ['Validate','ApplyBusinessRules','ShapeTarget']):
    if any(x in call['target'] for x in ['M:System.IO.File.','M:System.Console.','M:Dapper.','SqlConnection','IResearchAuthorizationUniversityQueryService.Load','IResearchAuthorizationPersistence.Commit']):errors.append(dict(forbidden_call=call))
 save(a.output or HERE/(a.action+'-graph.json'),dict(phase=a.action,roslynVersion=g['roslynVersion'],semanticErrorCount=len(g['diagnostics']),types=types,bindings=bindings,calls=calls,errors=errors,status='PASS_STRUCTURAL_ONLY' if not errors else 'FAIL',limits=e['limits']))
 print(json.dumps(dict(types=len(types),bindings=len(bindings),calls=len(calls),errors=errors)))
 if errors:raise SystemExit(1)
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('action',choices=['expected','skeleton','observed']);p.add_argument('--roslyn',type=Path);p.add_argument('--contract',type=Path,default=HERE/'contract.yaml');p.add_argument('--baseline',type=Path,default=HERE/'expected-graph.json');p.add_argument('--output',type=Path);a=p.parse_args()
 if a.action=='expected':expected(yaml.safe_load(a.contract.read_text()),a.contract,a.output or HERE/'expected-graph.json')
 else:observe(a)
