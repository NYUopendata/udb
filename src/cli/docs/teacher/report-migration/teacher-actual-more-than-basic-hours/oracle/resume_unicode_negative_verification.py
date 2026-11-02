"""Read-only continuation after Unicode transport correction; never rerun writes or reset DBs."""
from unicode_acceptance import *
from verify_unicode_case import verify_cli,verify_sql
from run_unicode_positive_cases import projection_checkpoint

def main():
 summary=json.loads((LOCAL/'negative-summary-progress.json').read_text())
 summary['readProjectionCorrection']='Initial negative runner used raw-driver-v1 and final retry oracle encountered known isced_id CP950 read mismatch; original receipts retained. This continuation performs only canonical SELECT verification.'
 summary['projectionBridges']=[]
 for name,phase in [('PARTIAL','partial-reject'),('DIFF','diff-reject'),('OLDKEY','oldkey-reject'),('DOUBLEKEY','doublekey-reject'),('VARCHAR','varchar-reject'),('FAULT','fault-same-db-retry')]:
  receipt=json.loads((LOCAL/'runs'/phase/'receipt.json').read_text())
  summary['projectionBridges'].append(projection_checkpoint(name,receipt))
  verify_schema(name)
 retry=json.loads((LOCAL/'runs/fault-same-db-retry/receipt.json').read_text())
 assert retry['totals']['written']==20
 result=verify_sql('FAULT',True,('tvedb',));ledger=verify_cli('tvedb','fault-same-db-retry')
 summary['cases'].append({'case':'same-db-retry-with-identity-gaps','receipt':retry,'sql':result,'originalOracle':ledger})
 assert len(summary['cases'])==7
 write(DOC/'evidence/unicode-negative-acceptance-20261102.json',summary)
 print('NEGATIVE SCENARIOS VERIFIED',len(summary['cases']))
if __name__=='__main__':main()
