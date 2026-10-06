from pathlib import Path
r=Path.cwd();d=r/'src/cli/docs/school/report-migration/sird-opendata-website-list/physical-projection/reproduce';d.mkdir(parents=True,exist_ok=True);s=(r/'src/cli/tools/acceptance/school_sird_opendata_website_list_acceptance.py').read_text().replace('ROOT=Path(__file__).resolve().parents[4]','ROOT=next(p for p in Path(__file__).resolve().parents if (p/"CHARTER.md").exists())')
a=s.index('def manifests(a):');z=s.index('class LocalSql:',a);s=s[:a]+'''def manifests(a):
 import importlib.util
 spec=importlib.util.spec_from_file_location('original_ooxml',ROOT/'src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/accommodation/verify-acceptance.py');original=importlib.util.module_from_spec(spec);spec.loader.exec_module(original)
 facts=json.loads((ROOT/'src/cli/docs/school/report-migration/sird-opendata-website-list/source-facts-2026-10-06.json').read_text())['inventory'];facts={('tvedb' if '技專' in f['path'] else 'hedb'):f for f in facts if f.get('selected')};result=[]
 for profile,source in [('hedb','HEDB'),('tvedb','TVEDB')]:
  path=next((a.normalized/profile).glob('*.manifest.json'));m=json.loads(path.read_text());f=facts[profile];count=f['rows'];assert m['schema']=='ipweb.school.normalized-sheet.v1' and m['normalizationMode']=='physicalProjection'
  assert m['sourcePath']==f['path'] and sha(f['path'])==m['sourceSha256']==f['sha256'] and m['sourceSheet']==f['sheet'];assert sha(m['outputPath'])==m['outputSha256']
  assert m['sourceRowCount']==m['dataRowCount']==count and not m['excludedRows']
  raw=original.worksheet(m['sourcePath'],m['sourceSheet'],6);ledger=m['sourceHeaderLedger']+m['sourceRowLedger'];assert len(ledger)==count+1
  for n,entry in enumerate(ledger,1):
   assert entry['sourceRow']==n and entry['sourceValues']==raw[n] and [c['rawValue']for c in entry['sourceCells']]==raw[n]
   if n>1:
    cells={c['coordinate']:c for c in entry['sourceCells']};seen=[]
    for o in entry['outputs']:assert o['value']==cells[o['sourceCoordinate']]['value'];seen.append(o['sourceCoordinate'])
    seen += [o['coordinate']for o in entry['omittedCells']];assert len(seen)==len(set(seen))==len(cells);assert entry['derivedColumns']==[] and entry['missingColumns']==[dict(targetHeader='採購案件公告網址2',reason='source-column-absent')]
  m.update(profile=profile,dataSource=source,sourceRows=count,manifestPath=str(path.resolve()),raw=raw,sourceReconciliation=[dict(sourceRow=n,sourceValues=raw[n],disposition='three-URL-expansion',targetOrdinals=list(range((n-2)*3,(n-1)*3)))for n in sorted(raw)if n>1]);result.append(m)
 return result

def verify_original_projection(actual,expected):
 assert actual==expected,'Original ordered per-field projection differs'

'''+s[z:]
a=s.index('def render(a):');z=s.index('def canonical_schema():',a);s=s[:a]+s[z:]
a=s.index(' if a.resume_from:');z=s.index(' schema_query=',a);s=s[:a]+''' assert sql.container=='ebba8b88a551a06ed2a38af6de2cf3e1747169ed725c75d722256fdab03a2451'
 baseline=json.loads((a.bundle/'state.json').read_text());assert sql.state()==baseline and len(baseline['rows'])==1324 and baseline['sequence']==1324
'''+s[z:]
a=s.index(' for m,e in zip(ms,expected):');z=s.index(' sentinel=sql.state()',a);s=s[:a]+''' for m,e in zip(ms,expected):
  save(a.output/(m['profile']+'-oracle.json'),e);save(a.output/(m['profile']+'-source-reconciliation.json'),m['sourceReconciliation'])
'''+s[z:]
needle="  return outcome,artifact,begin,end";s=s.replace(needle,'''  if success:
   report=a.output/(label+'.report.xlsx');assert outcome['report']['success'] and outcome['report']['urlCount']==len(expected[i]);w=load_workbook(report);assert w.sheetnames==['問題資料','網址檢查明細'];problem=list(w.worksheets[0].values);detail=list(w.worksheets[1].values);assert len(problem)==1 and list(problem[0])==ms[i]['raw'][1]+['來源列號','問題數','問題摘要'];assert len(detail)==len(expected[i])+1
   for n,record in enumerate(detail[1:]):
    source_n=n//3+2;col=n%3+3;raw=ms[i]['raw'][source_n];assert list(record[:7])==[str(source_n),raw[0],raw[1],raw[2],ms[i]['raw'][1][col],expected[i][n]['category'],raw[col]];assert record[8]=='NotEvaluated'
   assert all(c.data_type!='f'for sh in w for row in sh for c in row);w.close()
  return outcome,artifact,begin,end''')
s=s.replace("before=sql.state();_,artifact,_,_=invoke(i,m['profile']+'-json','json');a1=json.loads(artifact.read_text());assert a1['writePlan']['rows']==expected[i]and a1['persistence']['hasDatabaseSideEffects']is False;assert sql.state()==before;", "before=sql.state();save(a.output/(m['profile']+'-json-before.json'),before);_,artifact,_,_=invoke(i,m['profile']+'-json','json');a1=json.loads(artifact.read_text());verify_original_projection(a1['writePlan']['rows'],expected[i]);assert a1['persistence']['hasDatabaseSideEffects']is False;after=sql.state();save(a.output/(m['profile']+'-json-after.json'),after);assert after==before;")
s=s.replace("before=sql.state();_,_,begin,end=invoke(i,label);after=sql.state();old=", "before=sql.state();save(a.output/(label+'-before.json'),before);_,_,begin,end=invoke(i,label);after=sql.state();save(a.output/(label+'-after.json'),after);old=")
s=s.replace('numericSums=sums,existingUnchanged=True))',"numericSums=sums,existingUnchanged=True,kind='sql',before=label+'-before.json',after=label+'-after.json',addedRows=label+'.rows.json'))").replace('lateLastExpandedRowConstraint=True,retry=True))',"lateLastExpandedRowConstraint=True,retry=True,before=label+'-rollback-before.json',after=label+'-rollback-after.json'))")
s=s.replace("assert sentinel['rows'][0]in final['rows'];", "assert len(final['rows'])==2647 and final['sequence']==2647 and all(row in final['rows']for row in sentinel['rows']);").replace('containerId=sql.container,finalRows=', 'containerId=sql.container,initialRows=1324,initialSequence=1324,finalRows=')
s=s.replace(";save(a.output/'receipt.json',receipt)",";receipt['json']=[dict(label=m['profile']+'-json',kind='json',before=m['profile']+'-json-before.json',after=m['profile']+'-json-after.json',artifact=m['profile']+'-json.artifact.json')for m in ms];receipt['files']={str(p.relative_to(a.output)):sha(p) for p in a.output.rglob('*') if p.is_file() and 'appsettings' not in p.name};save(a.output/'receipt.json',receipt)").replace("choices=['render','replay']","choices=['replay']").replace('dict(render=render,replay=replay)','dict(replay=replay)');(d/'run_acceptance.py').write_text(s)
(d/'run_after_gate.py').write_bytes((r/'src/cli/docs/school/report-migration/sird-director-and-supervisor-list/physical-projection/reproduce/run_after_gate.py').read_bytes())
