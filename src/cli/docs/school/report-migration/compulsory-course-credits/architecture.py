"""Compare the independently locked contract graph with semantic Roslyn facts."""
import argparse,hashlib,json
from pathlib import Path
import yaml
HERE=Path(__file__).resolve().parent
CLI='IPWeb.AccountingImport.Cli.'
CONTRACTS='IPWeb.AccountingImport.Contracts.School.'
def save(p,x):
 with p.open('x') as f:json.dump(x,f,ensure_ascii=False,indent=2);f.write('\n')
def observe(a):
 g=json.loads(a.roslyn.read_text());e=json.loads(a.baseline.read_text());scope=set(e['types']);types=[t for t in g['types'] if t['id'] in scope or ('CompulsoryCourseCredits' in t['id'] and t.get('file'))];bindings=[{k:b[k] for k in ['role','stageType','inputType','outputType']} for b in g['stageBindings'] if b['pipelineType']==CLI+'School.CompulsoryCourseCreditsImporter'];calls=[c for c in g['calls'] if any(c['source'].startswith('M:'+t+'.') or c['source'].startswith('F:'+t+'.') for t in scope) or ('Program.cs' in c['file'] and 'CompulsoryCourseCredits' in c['target'])];errors=[]
 if e['contractSha256']!=hashlib.sha256(a.contract.read_bytes()).hexdigest():errors.append('contract_hash_changed')
 if bindings!=e['bindings']:errors.append('stage_bindings_drift')
 actual={t['id'] for t in types}
 if actual!=scope:errors.append(dict(type_drift=dict(added=sorted(actual-scope),missing=sorted(scope-actual))))
 executors=[c for c in calls if 'CompulsoryCourseCreditsImporter' in c['source'] and 'TrackedPipelineExecutor.Execute' in c['target']]
 if len(executors)!=1 or 'Definition' not in (executors[0]['definitionArgument'] or ''):errors.append('executor_definition_binding')
 for binding in e['bindings']:
  stage=next((t for t in types if t['id']==binding['stageType']),{})
  if stage.get('stageRole')!=binding['role'] or stage.get('boundary')!=e['boundaries'][binding['role']]:errors.append(binding['role']+'_boundary_drift')
 if g['diagnostics']:errors.append('semantic_errors')
 if a.action=='observed':
  for source,target in [('CompulsoryCourseCreditsCommand','CompulsoryCourseCreditsImporter.Import'),('CompulsoryCourseCreditsReadSourceStage','IUniversityQueryService.GetUniversityKey'),('CompulsoryCourseCreditsCommitStage','ICompulsoryCourseCreditsPersistence.Commit'),('CompulsoryCourseCreditsReadSourceStage','ISchoolFeesSystemQueryService.ByCode'),('CompulsoryCourseCreditsReadSourceStage','ISchoolFeesSystemQueryService.ByName'),('CompulsoryCourseCreditsReadSourceStage','ISirdAssistancesForStudentReportMasterQueryService.GetKey')]:
   if not any(source in c['source'] and target in c['target'] for c in calls):errors.append(source+'_missing_call')
  for call in calls:
   if any('CompulsoryCourseCredits'+r+'Stage' in call['source'] for r in ['Validate','ApplyBusinessRules','ShapeTarget','PrepareWrite']):
    if any(x in call['target'] for x in ['M:System.IO.File.','M:System.Console.','M:Dapper.','SqlConnection','IUniversityQueryService.', 'ISchoolFeesSystemQueryService.', 'ISirdAssistancesForStudentReportMasterQueryService.', 'System.DateTime.Now', 'System.DateTime.UtcNow', 'System.Func<System.DateTime>.Invoke','ICompulsoryCourseCreditsPersistence.Commit']):errors.append(dict(forbidden_call=call))
 save(a.output or HERE/(a.action+'-graph.json'),dict(phase=a.action,roslynVersion=g['roslynVersion'],semanticErrorCount=len(g['diagnostics']),types=types,bindings=bindings,calls=calls,errors=errors,status='PASS_STRUCTURAL_ONLY' if not errors else 'FAIL',limits=e['limitations']))
 print(json.dumps(dict(types=len(types),bindings=len(bindings),calls=len(calls),errors=errors)))
 if errors:raise SystemExit(1)
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('action',choices=['skeleton','observed']);p.add_argument('--roslyn',type=Path);p.add_argument('--contract',type=Path,default=HERE.parents[2]/'contracts/school-compulsory-course-credits.contract.yaml');p.add_argument('--baseline',type=Path,default=HERE/'expected-graph.json');p.add_argument('--output',type=Path);a=p.parse_args()
 observe(a)
