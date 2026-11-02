"""Current approved role boundaries, including effectful Apply, from semantic Roslyn facts."""
import argparse,hashlib,json
from pathlib import Path
H=Path(__file__).resolve().parent
p=argparse.ArgumentParser();p.add_argument('--roslyn',required=True,type=Path);p.add_argument('--output',required=True,type=Path);p.add_argument('--baseline',type=Path,default=H/'expected-graph.json');a=p.parse_args();e=json.loads(a.baseline.read_text());g=json.loads(a.roslyn.read_text());scope=set(e['types']);types=[t for t in g['types'] if t['id'] in scope or (t['id'].startswith('IPWeb.AccountingImport.Cli.School.TeacherTeachingRatio') or t['id'].startswith('IPWeb.AccountingImport.Contracts.School.TeacherTeachingRatio'))];bindings=[{k:b[k] for k in ['role','stageType','inputType','outputType']} for b in g['stageBindings'] if b['pipelineType']==e['pipelineType']];calls=[c for c in g['calls'] if any(c['source'].startswith('M:'+t+'.') or c['source'].startswith('F:'+t+'.') for t in scope)];errors=[]
# The original Expected keeps its reviewed digest; the narrow provider clarification is tracked separately.
clarification=json.loads((H/'reviewed-clarification-lock.json').read_text())
for path,digest in e['contractHashes'].items():
 actual_digest=hashlib.sha256(Path(path).read_bytes()).hexdigest()
 permitted=clarification['reviewedPersistenceSHA256'] if path.endswith('ratio-persistence.contract.yaml') and digest==clarification['previousPersistenceSHA256'] else digest
 if path.endswith('/school-teacher-teaching-ratio.contract.yaml') and digest==clarification.get('previousImportSHA256'):permitted=clarification['reviewedImportSHA256']
 if actual_digest!=permitted:errors.append('contract_hash_drift:'+path)
if bindings!=e['bindings']:errors.append(dict(binding_drift=bindings))
actual={t['id'] for t in types}
if actual!=scope:errors.append(dict(missing=sorted(scope-actual),added=sorted(actual-scope)))
for b in e['bindings']:
 t=next((t for t in types if t['id']==b['stageType']),{})
 if t.get('stageRole')!=b['role'] or t.get('boundary')!=e['boundaries'][b['role']]:errors.append(b['role']+'_boundary_drift')
for source,target in e['requiredCalls']:
 if not any(source in c['source'] and target in c['target'] for c in calls):errors.append(source+'_missing_'+target)
for c in calls:
 if any('TeacherTeachingRatio'+r+'Stage' in c['source'] for r in ['Validate','ShapeTarget','PrepareWrite']):
  if any(s in c['target'] for s in ['M:System.IO.','M:Dapper.','SqlConnection','ITeacherTeachingRatioQueryService.','IUniversityKeyResolver.','ITeacherTeachingRatioPersistence.Commit']):errors.append(dict(forbidden_call=c))
if g['diagnostics']:errors.append('semantic_errors')
x=dict(status='PASS_STRUCTURAL_ONLY' if not errors else 'FAIL',roslynVersion=g['roslynVersion'],types=types,bindings=bindings,calls=calls,errors=errors,limits=e['limitations']);a.output.write_text(json.dumps(x,ensure_ascii=False,indent=2)+'\n');print(json.dumps(dict(types=len(types),bindings=len(bindings),calls=len(calls),errors=errors)));raise SystemExit(bool(errors))
