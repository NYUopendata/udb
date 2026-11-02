"""Case-owned local negative scenarios; never reset a running acceptance chain."""
import csv,json
from unicode_acceptance import *
from verify_unicode_case import source_expected,key,KEY,verify_cli,verify_sql

def select_group(source,old=False):
 frozen=snapshot();by_key={key(r):r for r in frozen['existing']};schools={u['UNIVERSITY_KEY']:u for u in frozen['schools']}
 for group in source_expected(source)[1]:
  target=group['targets'][0]
  if old:
   if target['university_id']!='0007':continue
   candidates=[r for r in frozen['existing'] if all(str(r[f])==str(target[f]) for f in KEY if f not in ('university_key','reasons')) and schools[r['university_key']]['UNIVERSITY_ID']=='0007' and schools[r['university_key']]['IS_OLD']=='Y']
   if len(candidates)==4:return group,sorted(candidates,key=lambda x:x['reasons'])
  else:
   found=[by_key.get(key(t)) for t in group['targets']]
   if all(found) and target['university_id'] not in ('0007','1148','1195'):return group,found
 raise AssertionError('No approved scenario group')

def issue_oracle(source,phase,technical=False):
 f=LOCAL/'runs'/phase/'issues.csv'
 with f.open(newline='') as fp:issues=list(csv.DictReader(fp))
 assert issues
 if technical:
  assert all(x['source_row']=='0' and json.loads(x['original_cells_json'])==[] for x in issues)
 else:
  original=dict(originals(source))
  for x in issues:
   assert x['data_source']==SPECS[source]['source']
   assert json.loads(x['original_cells_json'])==original[int(x['source_row'])]
   assert x['reason']
 return {'issues':len(issues),'fullOriginalCellsVerified':not technical,'technicalFailure':technical,'issueCsvSha256':sha(f)}

def mutate(name):
 source='moe' if name in ('OLDKEY','DOUBLEKEY') else 'tvedb'
 group,selected=select_group(source,old=name in ('OLDKEY','DOUBLEKEY'))
 db=connect(name,False)
 try:
  q=db.cursor()
  if name=='PARTIAL':q.execute(f'DELETE dbo.[{TABLE}] WHERE rpt_seq=%s',(selected[-1]['rpt_seq'],));assert q.rowcount==1
  elif name in ('DIFF','OLDKEY'):q.execute(f'UPDATE dbo.[{TABLE}] SET [count]=[count]+1 WHERE rpt_seq=%s',(selected[-1]['rpt_seq'],));assert q.rowcount==1
  elif name=='DOUBLEKEY':
   fields=[c['name'] for c in snapshot()['columns'] if c['name']!='rpt_seq']
   for old,t in zip(selected,group['targets']):
    r=dict(old);r['university_key']=t['university_key']
    q.execute(f'INSERT dbo.[{TABLE}] ('+','.join('['+f+']' for f in fields)+') VALUES ('+','.join(['%s']*len(fields))+')',tuple(r[f] for f in fields))
  else:raise AssertionError('Unknown mutation')
  db.commit()
 finally:db.close()
 return source,{'scenario':name,'affectedSourceRows':[n for n,_ in group['members']],'source':source,'existingIdsSha256':digest([r['rpt_seq'] for r in selected]),'caseSetupOnly':True}

def main():
 summary={'schema':'teacher20-1.unicode-negative-acceptance.v1','formalWrites':0,'cases':[]}
 for name in ('PARTIAL','DIFF','OLDKEY','DOUBLEKEY'):
  bootstrap(name);source,setup=mutate(name)
  response,receipt=cli(name,source,name.lower()+'-reject',expected=2)
  assert receipt['before']==receipt['after']
  case={'setup':setup,'receipt':receipt,'issues':issue_oracle(source,name.lower()+'-reject')}
  summary['cases'].append(case);write(LOCAL/'negative-summary-progress.json',summary)
 bootstrap('VARCHAR')
 response,receipt=cli('VARCHAR','tvedb','varchar-reject',expected=2)
 assert 'nvarchar(150)' in response['message'] and receipt['before']==receipt['after']
 summary['cases'].append({'case':'varchar-schema-reject','receipt':receipt,'issues':issue_oracle('tvedb','varchar-reject',True)})
 write(LOCAL/'negative-summary-progress.json',summary)
 bootstrap('FAULT');before=state('FAULT');threshold=int(before['identityCurrent'])+3
 db=connect('FAULT')
 try:
  q=db.cursor();q.execute(f'ALTER TABLE dbo.[{TABLE}] ADD CONSTRAINT CK_T20U_LATE CHECK (rpt_seq <= {threshold})')
 finally:db.close()
 response,receipt=cli('FAULT','tvedb','fault-bulk-reject',expected=2)
 assert 'CK_T20U_LATE' in response['message']
 assert receipt['before']['dataSha256']==receipt['after']['dataSha256']
 assert int(receipt['after']['identityCurrent'])>int(receipt['before']['identityCurrent'])
 case={'case':'real-late-bulk-CHECK','threshold':threshold,'receipt':receipt,'issues':issue_oracle('tvedb','fault-bulk-reject',True),'bulkAttemptEvidence':'SQL CHECK name in real DbException plus identity allocation advanced; full raw/reference hashes unchanged'}
 summary['cases'].append(case);write(LOCAL/'negative-summary-progress.json',summary)
 db=connect('FAULT')
 try:db.cursor().execute(f'ALTER TABLE dbo.[{TABLE}] DROP CONSTRAINT CK_T20U_LATE')
 finally:db.close()
 response,retry=cli('FAULT','tvedb','fault-same-db-retry')
 assert response['totals']['written']==20
 result=verify_sql('FAULT',True,('tvedb',));ledger=verify_cli('tvedb','fault-same-db-retry')
 summary['cases'].append({'case':'same-db-retry-with-identity-gaps','receipt':retry,'sql':result,'originalOracle':ledger})
 write(DOC/'evidence/unicode-negative-acceptance-20261102.json',summary)
 print('NEGATIVE SCENARIOS VERIFIED',len(summary['cases']),flush=True)

if __name__=='__main__':main()
