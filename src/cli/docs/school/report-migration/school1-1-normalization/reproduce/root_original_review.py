from pathlib import Path
import json,hashlib,openpyxl
root=Path('/home/cys/core/projects/udb-school')
a=root/'src/cli/.local/school11/latest-sop-acceptance-20261006'
run=json.loads((a/'run-manifest.json').read_text());live=json.loads((a/'final-live.json').read_text())
fields=['YEAR','DATA_SOURCE','UNIVERSITY_KEY','ISCED_ID','DEPARTMENT_NAME','SYSTEM_ID','SCHOOL_FEES','MISCELLANEOUS_FEES','REMARK']
refs={r['ID']:r['K'] for r in live['universities'] if r['ACTIVE']=='Y' and r['IS_OLD']=='N'}
if not refs:
 print('reference flags',sorted({(str(r['ACTIVE']),str(r['IS_OLD'])) for r in live['universities']}));raise SystemExit(2)
expected={};counts={};hashes={}
def txt(v):return '' if v is None else str(v).strip()
for d in run['profiles']:
 p=Path(d['source']);hashes[d['id']]=hashlib.sha256(p.read_bytes()).hexdigest();book=openpyxl.load_workbook(p,read_only=True,data_only=False);sheet=book['工作表1'];matrix=list(sheet.values);h=[txt(v) for v in matrix[0]];out=[];seen={}
 for n,raw in enumerate(matrix[1:],2):
  r=dict(zip(h,map(txt,raw)));kind='SCHOOL_SYSTEM' if d['id']=='hedb' else 'SYSTEM_NAME';token=r['學制代碼' if d['id']=='hedb' else '學制名稱'];systems=[s['SYSTEM_DET_KEY'] for s in live['systems'] if s[kind]==token];assert len(systems)==1
  uni=refs[r['學校代碼'].rjust(4,'0')];grain=(r['學年度'],uni,r['學系代碼'],r['學系名稱'],systems[0])
  assert grain not in seen,('unexpected actual source duplicate',d['id'],n);seen[grain]=n
  out.append(dict(zip(fields,[str(int(r['學年度'])),d['id'].upper(),uni,r['學系代碼'],r['學系名稱'],systems[0],r['學費收費基準'],r['雜費收費基準'],r['備註']])))
 book.close();expected[d['id']]=[{k:v.replace('\u00a0',' ') for k,v in r.items()} for r in out];counts[d['id']]=len(out)
 ledger=json.loads((a/f"original-oracle-{d['id']}.json").read_text());assert [r['sourceRow'] for r in ledger['sourceRowLedger']]==list(range(2,len(out)+2));assert all(r['disposition']=='included' and r['targetOrdinal']==i for i,r in enumerate(ledger['sourceRowLedger'],1));assert ledger['rows']==expected[d['id']]
verified=[]
for receipt in run['receipts']:
 before=json.loads(Path(receipt['before']['path']).read_text());after=json.loads(Path(receipt['after']['path']).read_text());old={r['RPT_SEQ']:r for r in before['rows']};new={r['RPT_SEQ']:r for r in after['rows']};assert all(new.get(k)==v for k,v in old.items())
 kind=receipt['kind'];name=receipt['profile']
 if kind=='failure':assert before==after;continue
 if kind=='json':
  assert before==after
  plan=json.loads(Path(receipt['json_artifact']['path']).read_text())['writePlan']['rows']
  def camel(k):
   first,*tail=k.lower().split('_');return first+''.join(w.title() for w in tail)
  actual=[{k:r[camel(k)] for k in fields} for r in plan];want=expected[name]
 else:
  actual=[{k:r[k] for k in fields} for r in after['rows'] if r['RPT_SEQ'] not in old]
  want=[{k:v.replace('\uf9e4','理').replace('\uf969','數') for k,v in r.items()} for r in expected[name]]
 assert actual==want,(kind,name)
 verified.append({'kind':kind,'profile':name,'round':receipt['round'],'rows':len(actual),'businessCells':len(actual)*9})
report={'reviewer':'root','mode':'independent_original_openpyxl_to_actual_json_and_sql_no_normalizer_or_oracle_import','sourceRows':counts,'sourceSha256':hashes,'sourceLedger':'complete_no_duplicate_or_excluded_rows_for_selected_profiles','verifiedRuns':verified,'rollbackAndExistingRows':'PASS','businessComparison':'PASS','limitations':['synthetic references and offline identity overlay','approved NBSP normalization and two CP950 storage codepoint projections retained','only selected 114 HEDB and TVEDB sources'],'runManifestSha256':hashlib.sha256((a/'run-manifest.json').read_bytes()).hexdigest()}
p=root/'plan/reviews/migration-batch-closeout/2026-10-06-school1-1-original-data-review.json';p.write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n');print(json.dumps(report,ensure_ascii=False))
