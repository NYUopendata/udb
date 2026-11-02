"""Continue positive cases without deleting prior receipts or resetting databases."""
from unicode_acceptance import *
from verify_unicode_case import verify_cli,verify_sql

def projection_checkpoint(name,prior_receipt):
 db=connect(name)
 try:
  q=db.cursor(as_dict=True);q.execute(f'SELECT * FROM dbo.[{TABLE}] ORDER BY rpt_seq');raw=q.fetchall()
 finally:db.close()
 current=state(name)
 assert len(raw)==prior_receipt['after']['rows']==current['rows']
 assert digest(raw)==prior_receipt['after']['dataSha256']
 result={'database':DBS[name],'priorProjection':'raw-driver-v1','priorReceiptAfterSha256':prior_receipt['after']['dataSha256'],'sameCurrentDataRawDriverSha256':digest(raw),'newCanonicalCheckpoint':current,'databaseMutated':False,'explanation':'read-only bridge from retained initial raw-driver hashes to explicit SQL Unicode text projection'}
 write(DOC/'evidence'/f'unicode-projection-checkpoint-{name.lower()}-20261102.json',result)
 return result

def main():
 summary={'schema':'teacher20-1.unicode-positive-acceptance.v1','formalWrites':0,'runs':[],'sqlRounds':[]}
 for db,seeded in [('EMPTY',False),('SNAPSHOT',True)]:
  for round in [1,2]:
   before=state(db)
   for source in ['tvedb','moe']:
    phase=f'{db.lower()}-round{round}-{source}';folder=LOCAL/'runs'/phase
    if folder.exists():
     assert db=='EMPTY' and round==1,'Only original verified first-round writes may be resumed'
     response=json.loads((folder/'stdout.json').read_text());receipt=json.loads((folder/'receipt.json').read_text())
     assert receipt['processExit']==0
     if source=='moe':summary['projectionBridge']=projection_checkpoint(db,receipt)
    else:response,receipt=cli(db,source,phase)
    assert response['totals']['written']==(0 if round==2 else (20 if source=='tvedb' else 52) if seeded else (21808 if source=='tvedb' else 34996))
    summary['runs'].append({'receipt':receipt,'originalOracle':verify_cli(source,phase)})
    write(LOCAL/'positive-summary-progress-v2.json',summary)
   result=verify_sql(db,seeded)
   if round==2:assert before['dataSha256']==result['dataSha256']
   summary['sqlRounds'].append({'round':round,**result})
   write(LOCAL/'positive-summary-progress-v2.json',summary)
   print('VERIFIED',db,round,result['rows'],flush=True)
 write(DOC/'evidence/unicode-positive-acceptance-20261102.json',summary)
if __name__=='__main__':main()
