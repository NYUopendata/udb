from pathlib import Path
r=Path.cwd();d=r/'src/cli/docs/school/report-migration/member-of-the-board-relatives-by-blood/physical-projection/reproduce';d.mkdir(parents=True,exist_ok=True);s=(r/'src/cli/tools/acceptance/school_member_of_the_board_relatives_by_blood_acceptance.py').read_text().replace('ROOT=Path(__file__).resolve().parents[4]','ROOT=next(p for p in Path(__file__).resolve().parents if (p/"IP_Web.sln").exists())')
s=s.replace("result.append({h:str(c.value).strip()if c.value is not None else ''for h,c in zip(headers,cells)})","result.append({h:(format(c.value,',.0f')if c.data_type=='n'and c.number_format=='#,##0'else str(c.value)).strip()if c.value is not None else ''for h,c in zip(headers,cells)})")
a=s.index('def manifests(a):');z=s.index('class LocalSql:',a)
s=s[:a]+'''def manifests(a):
 import importlib.util
 spec=importlib.util.spec_from_file_location('original_ooxml',ROOT/'src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/accommodation/verify-acceptance.py');original=importlib.util.module_from_spec(spec);spec.loader.exec_module(original)
 facts=json.loads((ROOT/'src/cli/docs/school/report-migration/member-of-the-board-relatives-by-blood/source-facts-2026-10-06.json').read_text())['profiles'];facts=dict(zip(['hedb113','mixed114'],facts));result=[]
 for profile in ['hedb113','mixed114','all-filtered-synthetic']:
  path=next((a.normalized/profile).glob('*.manifest.json'));m=json.loads(path.read_text());assert m['schema']=='ipweb.school.normalized-sheet.v1' and m['normalizationMode']=='physicalProjection'
  if profile in facts:
   f=facts[profile];count=f['data_rows'];assert m['sourcePath']==f['path'] and sha(f['path'])==m['sourceSha256']==f['sha256'] and m['sourceSheet']=='工作表1'
  else:count=1
  assert sha(m['sourcePath'])==m['sourceSha256'] and sha(m['outputPath'])==m['outputSha256'];assert m['sourceRowCount']==m['dataRowCount']==count and not m['excludedRows']
  raw=original.worksheet(m['sourcePath'],m['sourceSheet'],6);ledger=m['sourceHeaderLedger']+m['sourceRowLedger'];assert len(ledger)==count+1;reconciliation=[]
  for n,entry in enumerate(ledger,1):
   assert entry['sourceRow']==n and entry['sourceValues']==raw[n];assert [c['rawValue']for c in entry['sourceCells']]==raw[n]
   if n>1:
    cells={c['coordinate']:c for c in entry['sourceCells']};seen=[]
    for o in entry['outputs']:assert o['value']==cells[o['sourceCoordinate']]['value'];seen.append(o['sourceCoordinate'])
    seen += [o['coordinate']for o in entry['omittedCells']];assert len(seen)==len(set(seen))==len(cells);assert not entry['derivedColumns']and not entry['missingColumns']
    kept=profile!='all-filtered-synthetic';reconciliation.append(dict(sourceRow=n,sourceValues=raw[n],disposition='retained'if kept else'filtered-university-missing',reason=None if kept else'UniversityMissing',targetOrdinals=[n-2]if kept else[]))
  m.update(profile=profile,sourceRows=count,manifestPath=str(path.resolve()),sourceReconciliation=reconciliation);result.append(m)
 return result

def verify_original_projection(actual,expected):
 assert actual==expected,'Original ordered per-field projection differs'

'''+s[z:]
a=s.index('def render(a):');z=s.index('def canonical_schema():',a);s=s[:a]+s[z:]
s=s.replace(" assert not sql.rows() and sql.seq()==0 and sql.identity()['last'] is None", " assert sql.container=='2d577ba277373bdabdaa199f1b61c7e849673539a96fd711b1e755e92c0fde8c'\n baseline=json.loads((a.bundle/'state.json').read_text());assert sql.state()==baseline and len(baseline['rows'])==310 and baseline['sequence']==0 and baseline['identity']['last']==413")
a=s.index(' for m,e in zip(ms,expected):');z=s.index(' sentinel=sql.state()',a);s=s[:a]+''' for m,e in zip(ms,expected):
  save(a.output/(m['profile']+'-oracle.json'),e);save(a.output/(m['profile']+'-source-reconciliation.json'),m['sourceReconciliation'])
'''+s[z:]
s=s.replace("before=sql.state();_,artifact,_,_=invoke(i,m['profile']+'-json','json');a1=json.loads(artifact.read_text());assert a1['writePlan']['rows']==expected[i]and a1['persistence']['hasDatabaseSideEffects']is False;assert sql.state()==before;", "before=sql.state();save(a.output/(m['profile']+'-json-before.json'),before);_,artifact,_,_=invoke(i,m['profile']+'-json','json');a1=json.loads(artifact.read_text());verify_original_projection(a1['writePlan']['rows'],expected[i]);assert a1['persistence']['hasDatabaseSideEffects']is False;after=sql.state();save(a.output/(m['profile']+'-json-after.json'),after);assert after==before;")
s=s.replace('oneBatchSlashClock=True))',"oneBatchSlashClock=True,kind='sql',before=label+'.before.json',after=label+'.after.json',addedRows=label+'.rows.json'))").replace('identityGapPreservedNoReseed=True,retry=True))',"identityGapPreservedNoReseed=True,retry=True,before=label+'-rollback-before.json',after=label+'-rollback-after.json'))")
s=s.replace("assert sentinel['rows'][0]in final['rows']and final['sequence']==0;", "assert len(final['rows'])==619 and final['sequence']==0 and all(row in final['rows']for row in sentinel['rows']);")
s=s.replace('containerId=sql.container,finalRows=', 'containerId=sql.container,initialRows=310,initialSequence=0,initialIdentity=baseline[\'identity\'],finalRows=')
s=s.replace(";save(a.output/'receipt.json',receipt)",";receipt['json']=[dict(label=m['profile']+'-json',kind='json',before=m['profile']+'-json-before.json',after=m['profile']+'-json-after.json',artifact=m['profile']+'-json.artifact.json')for m in ms];receipt['files']={str(p.relative_to(a.output)):sha(p) for p in a.output.rglob('*') if p.is_file() and 'appsettings' not in p.name};save(a.output/'receipt.json',receipt)")
s=s.replace("choices=['render','replay']","choices=['replay']").replace('dict(render=render,replay=replay)','dict(replay=replay)');(d/'run_acceptance.py').write_text(s);(d/'run_after_gate.py').write_bytes((r/'src/cli/docs/school/report-migration/foreign-language-teacher-and-student/physical-projection/reproduce/run_after_gate.py').read_bytes())
