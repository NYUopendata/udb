from pathlib import Path
r=Path.cwd();d=r/'src/cli/docs/school/report-migration/sird-director-and-supervisor-list/physical-projection/reproduce';d.mkdir(parents=True,exist_ok=True);s=(r/'src/cli/tools/acceptance/school_sird_director_and_supervisor_list_acceptance.py').read_text().replace('ROOT=Path(__file__).resolve().parents[4]','ROOT=next(p for p in Path(__file__).resolve().parents if (p/"IP_Web.sln").exists())')
a=s.index('def manifests(a):');z=s.index('class LocalSql:',a)
s=s[:a]+'''def manifests(a):
 import importlib.util
 spec=importlib.util.spec_from_file_location('original_ooxml',ROOT/'src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/accommodation/verify-acceptance.py');original=importlib.util.module_from_spec(spec);spec.loader.exec_module(original)
 facts=json.loads((ROOT/'src/cli/docs/school/report-migration/sird-director-and-supervisor-list/source-facts-2026-10-06.json').read_text())['selected'];facts={('tvedb' if '技專' in f['path'] else 'hedb'):f for f in facts};result=[]
 for profile,source in [('hedb','HEDB'),('tvedb','TVEDB'),('all-filtered-synthetic','HEDB')]:
  path=next((a.normalized/profile).glob('*.manifest.json'));m=json.loads(path.read_text());assert m['schema']=='ipweb.school.normalized-sheet.v1' and m['normalizationMode']=='physicalProjection'
  if profile in facts:
   f=facts[profile];assert m['sourcePath']==f['path'] and sha(f['path'])==m['sourceSha256']==f['sha256'] and m['sourceSheet']==f['sheet'];count=f['rows']
  else:count=1
  assert sha(m['sourcePath'])==m['sourceSha256'] and sha(m['outputPath'])==m['outputSha256']
  assert m['sourceRowCount']==m['dataRowCount']==count and not m['excludedRows']
  raw=original.worksheet(m['sourcePath'],m['sourceSheet'],10);ledger=m['sourceHeaderLedger']+m['sourceRowLedger'];assert len(ledger)==count+1
  reconciliation=[];ordinal=0
  for n,entry in enumerate(ledger,1):
   assert entry['sourceRow']==n and entry['sourceValues']==raw[n]
   assert [c['rawValue'] for c in entry['sourceCells']]==raw[n]
   if n>1:
    cells={c['coordinate']:c for c in entry['sourceCells']};seen=[]
    for o in entry['outputs']:assert o['value']==cells[o['sourceCoordinate']]['value'];seen.append(o['sourceCoordinate'])
    seen += [o['coordinate']for o in entry['omittedCells']];assert len(seen)==len(set(seen))==len(cells)
    role=raw[n][4].strip();kept=ROLES.get(role,role) in ROLES.values();reconciliation.append(dict(sourceRow=n,sourceValues=raw[n],disposition='retained' if kept else 'filtered-role',reason=None if kept else 'role-outside-four-approved-statuses',targetOrdinals=[ordinal] if kept else []));ordinal+=int(kept)
  m.update(profile=profile,dataSource=source,sourceRows=count,manifestPath=str(path.resolve()),sourceReconciliation=reconciliation);result.append(m)
 return result

def verify_original_projection(actual,expected):
 assert actual==expected,'Original ordered per-field projection differs'

'''+s[z:]
a=s.index('def render(a):');z=s.index('def canonical_schema():',a);s=s[:a]+s[z:]
a=s.index(' if a.resume_from:');z=s.index(' schema_query=',a);s=s[:a]+''' assert sql.container=='de88df7cbe98dc7abe75f783182a44f832a5b79b249bd6dc6b2ca2f830496016'
 baseline=json.loads((a.bundle/'state.json').read_text());assert sql.state()==baseline and len(baseline['rows'])==3937 and baseline['sequence']==3937
'''+s[z:]
a=s.index(' for m,e in zip(ms,expected):');z=s.index(' sentinel=sql.state()',a);s=s[:a]+''' for m,e in zip(ms,expected):
  save(a.output/(m['profile']+'-oracle.json'),e);save(a.output/(m['profile']+'-source-reconciliation.json'),m['sourceReconciliation'])
'''+s[z:]
s=s.replace("before=sql.state();_,artifact,_,_=invoke(i,m['profile']+'-json','json');a1=json.loads(artifact.read_text());assert a1['writePlan']['rows']==expected[i]and a1['persistence']['hasDatabaseSideEffects']is False;assert sql.state()==before;", "before=sql.state();save(a.output/(m['profile']+'-json-before.json'),before);_,artifact,_,_=invoke(i,m['profile']+'-json','json');a1=json.loads(artifact.read_text());verify_original_projection(a1['writePlan']['rows'],expected[i]);assert a1['persistence']['hasDatabaseSideEffects']is False;after=sql.state();save(a.output/(m['profile']+'-json-after.json'),after);assert after==before;")
s=s.replace("before=sql.state();_,_,begin,end=invoke(i,label);after=sql.state();old=", "before=sql.state();save(a.output/(label+'-before.json'),before);_,_,begin,end=invoke(i,label);after=sql.state();save(a.output/(label+'-after.json'),after);old=")
s=s.replace('numericSums=sums,existingUnchanged=True))',"numericSums=sums,existingUnchanged=True,kind='sql',before=label+'-before.json',after=label+'-after.json',addedRows=label+'.rows.json'))").replace('lateLastRetainedRowConstraint=True,retry=True))',"lateLastRetainedRowConstraint=True,retry=True,before=label+'-rollback-before.json',after=label+'-rollback-after.json'))")
s=s.replace("assert sentinel['rows'][0]in final['rows'];", "assert len(final['rows'])==7873 and final['sequence']==7873 and all(row in final['rows']for row in sentinel['rows']);")
s=s.replace('containerId=sql.container,finalRows=', 'containerId=sql.container,initialRows=3937,initialSequence=3937,finalRows=')
s=s.replace(";save(a.output/'receipt.json',receipt)",";receipt['json']=[dict(label=m['profile']+'-json',kind='json',before=m['profile']+'-json-before.json',after=m['profile']+'-json-after.json',artifact=m['profile']+'-json.artifact.json')for m in ms];receipt['files']={str(p.relative_to(a.output)):sha(p) for p in a.output.rglob('*') if p.is_file() and 'appsettings' not in p.name};save(a.output/'receipt.json',receipt)")
s=s.replace("choices=['render','replay']","choices=['replay']").replace('dict(render=render,replay=replay)','dict(replay=replay)')
(d/'run_acceptance.py').write_text(s)
b=r/'src/cli/docs/school/report-migration/tuition-and-miscellaneous-fees-exemption/physical-projection/reproduce/run_after_gate.py';(d/'run_after_gate.py').write_bytes(b.read_bytes())
