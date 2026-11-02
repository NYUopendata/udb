import json,gzip,hashlib,re
from pathlib import Path
from datetime import datetime
from openpyxl import load_workbook
repo=Path('/home/cys/core/projects/udb-school');base=repo/'src/cli/.local/school16-normalization/acceptance-final'
def read(p):return json.loads(Path(p).read_text())
def sha(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
prior=json.loads(gzip.decompress(Path(__file__).with_name('root-preread-original.json.gz').read_bytes()));keys={}
for r in read(base/'university-reference.json'):
 if r['ACTIVE']=='Y':keys.setdefault(r['UNIVERSITY_ID'],r)
expected={};facts=[]
for source,profile in zip(prior,['hedb113','mixed114']):
 assert sha(source['source'])==source['sha256'];w=load_workbook(source['source'],data_only=False);s=w[source['sheet']];assert [list(r) for r in s.values]==source['rows'];rows=[]
 for cells in list(s)[1:]:
  v=[(format(c.value,',.0f') if c.data_type=='n' and c.number_format=='#,##0' else str(c.value)).strip() for c in cells];year=int(v[0]);u=keys[v[3].zfill(4)];assert u['IS_OLD']!='Y' and u['UNIVERSITY_KEY'];count=int(v[5]) if re.fullmatch(r'[+-]?\d+',v[5]) and -2147483648<=int(v[5])<=2147483647 else 0
  rows.append(dict(rptSeq=len(rows),serialNumber=1,dataSource='MOE',year=year,universityKey=u['UNIVERSITY_KEY'],count=count,active='N',trxUser='Robot',trxUserSerialKey=1))
 w.close();expected[profile]=rows;actual=read(base/(profile+'-json.artifact.json'))['writePlan'];assert actual['rows']==rows,(profile,actual['rows'][0],rows[0]);assert not actual['diagnostics'];facts.append(dict(profile=profile,sourceRows=len(rows),countSum=sum(r['count'] for r in rows)))
r=read(base/'receipt.json');cols=dict(rptSeq='rpt_seq',serialNumber='serial_number',dataSource='data_source',year='year',universityKey='university_key',count='count',active='active',trxUser='trx_user',trxUserSerialKey='trx_user_serial_key')
for run in r['json']:assert read(base/run['before'])==read(base/run['after'])
for run in r['replays']:
 label=run['label'];profile='hedb113' if 'hedb113' in label else 'mixed114';before=read(base/run['before']);after=read(base/run['after']);actual=read(base/run['addedRows']);assert len(actual)==len(expected[profile]);assert before['sequence']==after['sequence']==0
 current={x['rpt_seq']:x for x in after['rows']};assert all(current[x['rpt_seq']]==x for x in before['rows']);start=before['identity']['last']+1;assert after['identity']['last']==start+len(actual)-1
 proc=read(base/(label+'.process.json'));begin=datetime.fromisoformat(proc['begin']);end=datetime.fromisoformat(proc['end']);assert proc['exit']==0 and len({x['trx_date'] for x in actual})==1
 for i,(got,want) in enumerate(zip(actual,expected[profile])):
  assert set(got)==set(cols.values())|{'trx_date'}
  for field,value in want.items():assert got[cols[field]]==(start+i if field=='rptSeq' else value),(label,i,field)
  assert begin<=datetime.strptime(got['trx_date'],'%Y/%m/%d %H:%M:%S')<=end
for run in r['rollbacks']:
 before=read(base/run['before']);after=read(base/run['after']);assert before['rows']==after['rows'] and before['sequence']==after['sequence']==0;assert after['identity']['last']>before['identity']['last']
for n in ['university','current','combo','system','master']:assert read(base/(n+'-reference.json'))==read(base/(n+'-reference-after.json'))
for n in ['schema','pk']:assert read(base/(n+'.json'))==read(base/(n+'-after.json'))
assert read(base/'empty-sql-before.json')==read(base/'empty-sql-after.json')
for p,h in r['files'].items():assert sha(base/p)==h,p
assert r['initialRows']==310 and r['finalRows']==619 and r['finalSequence']==0
print(json.dumps(dict(status='PASS',reviewer='root',authority='independent original Excel direct expected; no normalized/mapping expected',profiles=facts,json9Fields=True,sql10Fields=True,batchClock=True,allExistingRowsAndReferencesAndSchemaUnchanged=True,identityGapsPreserved=True,initialRows=310,finalRows=619,finalIdentity=r['finalIdentity'],formalDatabase='NOT_CONNECTED'),ensure_ascii=False,indent=2))
