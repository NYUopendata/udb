"""Independent original-Excel assertions for raw and CLI; no normalization mapping execution."""
import json
from collections import Counter
from pathlib import Path
from openpyxl import load_workbook
from unicode_acceptance import DOC,LOCAL,SPECS,RANKS,PERIODS,originals,expected_exclusions,snapshot,rows,digest,sha,write

KEY=('serial_number','period_key','data_source','university_key','isced_id','department_name','class','reasons')
TARGET_FIELDS={'SerialNumber':'serial_number','PeriodKey':'period_key','DataSource':'data_source','UniversityKey':'university_key','IscedId':'isced_id','DepartmentName':'department_name','Class':'class','Reason':'reasons','Count':'count','Active':'active'}

def key(row):return tuple(str(row[x]) for x in KEY)
def source_expected(name):
 spec=SPECS[name];original=originals(name);groups={};ledger=[]
 frozen=snapshot();current={}
 for u in frozen['schools']:
  if u['ACTIVE']=='Y' and u['IS_OLD']!='Y':
   assert u['UNIVERSITY_ID'] not in current
   current[u['UNIVERSITY_ID']]=u['UNIVERSITY_KEY']
 for n,cells in original:
  rank=cells[spec['rank']]
  if rank=='助教':
   ledger.append({'source':spec['source'],'sourceRow':n,'originalCells':cells,'disposition':'excluded','reason':'助教不在核准四職級範圍'})
   continue
  assert rank in RANKS
  k=(cells[0],cells[1],cells[spec['code']],cells[spec['code']+1],cells[spec['code']+2],cells[spec['department']].strip(),rank)
  groups.setdefault(k,[]).append((n,cells))
  ledger.append({'source':spec['source'],'sourceRow':n,'originalCells':cells,'disposition':'four-reason-group','groupKey':k})
 result=[]
 for k,members in groups.items():
  year,semester,code,_school,isced,dept,rank=k
  targets=[]
  for reason in range(1,5):
   if name=='tvedb':
    assert len(members)==1
    count=int(members[0][1][spec['reasons']+reason-1])
   else:
    values=[cells[spec['reasons']+reason-1] for _,cells in members]
    assert all(v in ('','是') for v in values)
    count=sum(v=='是' for v in values)
   targets.append({'serial_number':1,'period_key':PERIODS[(year,{'下':'2','上':'1'}.get(semester,semester))],'data_source':spec['source'],'university_key':current[code],'university_id':code,'isced_id':isced,'department_name':dept,'class':RANKS[rank],'reasons':str(reason),'count':count,'active':'N'})
  result.append({'members':members,'targets':targets})
 return original,result,ledger

def verify_cli(name,phase):
 folder=LOCAL/'runs'/phase;response=json.loads((folder/'stdout.json').read_text())
 original,expected,ledger=source_expected(name)
 assert response['success'] and response['totals']['original']==len(original)
 assert response['excludedRows']==expected_exclusions(name)
 assert response['totals']['excluded']==len(response['excludedRows'])
 assert response['totals']['groups']==len(expected)==len(response['groups'])
 flat,= (LOCAL/'normalized'/name).glob('*.normalized.xlsx')
 book=load_workbook(flat,read_only=True,data_only=True)
 try:
  actual=list(book[SPECS[name]['sheet']].iter_rows(min_row=2,max_col=SPECS[name]['width'],values_only=True))
  assert len(actual)==len(original)
  for (_,cells),values in zip(original,actual):assert cells==['' if x is None else str(x) for x in values]
 finally:book.close()
 count=0
 for exp,got in zip(expected,response['groups']):
  assert got['sourceRows']==[{'sourceRowNumber':n,'originalCells':cells} for n,cells in exp['members']]
  assert len(got['targets'])==4
  for target,actual in zip(exp['targets'],got['targets']):
   projected={label:int(target[field]) if label=='Reason' else target[field] for label,field in TARGET_FIELDS.items()}
   projected['UniversityId']=target['university_id']
   assert actual==projected
   count+=len(projected)
 write(LOCAL/'lineage'/f'{phase}.json',ledger)
 assert len(ledger)==len(original)
 return {'source':name,'phase':phase,'originalRows':len(original),'originalFlatCells':len(original)*SPECS[name]['width'],'groups':len(expected),'targetFields':count,'excludedRows':len(response['excludedRows']),'lineageSha256':sha(LOCAL/'lineage'/f'{phase}.json'),'differentCells':0,'publicJsonSha256':sha(folder/'stdout.json')}

def verify_sql(name,seeded,sources=('tvedb','moe')):
 data=rows(name);actual={key(r):r for r in data};assert len(actual)==len(data)
 frozen=snapshot();schools={s['UNIVERSITY_KEY']:s for s in frozen['schools']}
 expected_count=0;preserved=0;newcount=0;glyph_source=0;special=Counter();matched=set()
 if seeded:
  by_id={r['rpt_seq']:r for r in data}
  for original in frozen['existing']:assert by_id.get(original['rpt_seq'])==original
  preserved=len(frozen['existing'])
 for source in sources:
  _,groups,_=source_expected(source)
  for group in groups:
   for target in group['targets']:
    k=key(target);row=actual.get(k)
    if row is None and seeded and target['university_id']=='0007':
     candidates=[r for r in data if all(str(r[f])==str(target[f]) for f in KEY if f!='university_key') and schools[r['university_key']]['UNIVERSITY_ID']=='0007' and schools[r['university_key']]['IS_OLD']=='Y']
     assert len(candidates)==1
     row=candidates[0]
    assert row is not None,(source,'missing source target')
    assert row['count']==target['count']
    assert row['department_name']==target['department_name']
    assert row['serial_number']==1 and row['reasons'] in ('1','2','3','4')
    assert key(row) not in matched
    matched.add(key(row));expected_count+=1
    if row['active']=='N':
     assert row['trx_user']=='Robot' and row['trx_user_serial_key']==1 and len(row['trx_date'])==19
     newcount+=1
    else:assert seeded and row['active']=='Y'
    if '\uf9be' in target['department_name']:glyph_source+=1
    if target['university_id'] in ('0007','1148','1195'):special[target['university_id']]+=1
 assert expected_count==sum(len(source_expected(s)[1])*4 for s in sources)
 if set(sources)=={'tvedb','moe'}:
  assert expected_count==56804
  assert len(data)==(56864 if seeded else 56804)
  assert newcount==(72 if seeded else 56804)
  assert glyph_source==8
  assert special=={'0007':408,'1148':12,'1195':52}
 if seeded:
  oldglyph=[r for r in frozen['existing'] if r['department_name']=='半導體材料與製程學士學位學程' and r['class'] in ('Associate Prof','Assistant Prof') and r['period_key']=='00002090C5F2' and r['data_source']=='TVEDB']
  assert len(oldglyph)==8 and all(actual[key(r)]==r for r in oldglyph)
  assert len(data)==preserved+newcount
 return {'database':name,'sourceTargetsCompared':expected_count,'rows':len(data),'allHistoricalRowsPreserved':preserved,'newActiveN':newcount,'sourceGlyphRows':glyph_source,'specialSourceRows':dict(special),'dataSha256':digest(data),'sourceRawDifferentFields':0,'sysSeq':'not used by this importer'}
