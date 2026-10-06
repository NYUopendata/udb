"""Original Excel oracle for school14; no converter or worker projection import."""
import json,gzip,hashlib,sys,zipfile,re
from pathlib import Path
from datetime import datetime
from xml.etree import ElementTree as E
from openpyxl import load_workbook
repo=Path(sys.argv[1]);base=repo/'src/cli/.local/school14-normalization/acceptance-final'
def read(p):return json.loads(Path(p).read_text())
def sha(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
prior=json.loads(gzip.decompress(Path(__file__).with_name('root-preread-original.json.gz').read_bytes()));keys={}
for r in read(base/'university-reference.json'):keys.setdefault(('00'+r['UNIVERSITY_ID'])[-4:],r['UNIVERSITY_KEY'].strip())
expected_by={};raw_by={};facts=[];ns={'s':'http://schemas.openxmlformats.org/spreadsheetml/2006/main'}
for source in prior:
 profile=source['profile'];assert sha(source['source'])==source['sha256'];w=load_workbook(source['source'],data_only=False);rows=[list(r) for r in w[source['sheet']].values];w.close();assert rows==source['rows'];expected=[]
 for row in rows[1:]:
  for category,url in zip(['COURSE','PURCHASE','IR'],row[3:]):expected.append(dict(rptSeq=len(expected),openDataWebsiteKey='',openDataWebsiteSerialKey=1,year=int(row[0]),dataSource=profile.upper(),universityKey=keys[row[1].strip().zfill(4)],category=category,webAddress=url.strip() or '-',haveData='Y',active='N',trxUserKey='Robot',trxUserSerialKey=1))
 expected_by[profile]=expected;raw_by[profile]=rows;manifest=read(next((base.parent/'normalized'/profile).glob('*.manifest.json')))
 with zipfile.ZipFile(source['source']) as z:
  shared=[''.join(t.itertext()) for t in E.fromstring(z.read('xl/sharedStrings.xml'))] if 'xl/sharedStrings.xml' in z.namelist() else []
  wb=E.fromstring(z.read('xl/workbook.xml'));sh=next(x for x in wb.find('s:sheets',ns) if x.get('name')==source['sheet']);rid=sh.get('{http://schemas.openxmlformats.org/officeDocument/2006/relationships}id');rels=E.fromstring(z.read('xl/_rels/workbook.xml.rels'));target=next(x.get('Target') for x in rels if x.get('Id')==rid);target=target.lstrip('/') if target.startswith('/') else 'xl/'+target;root=E.fromstring(z.read(target));cells={}
  for c in root.findall('.//s:row/s:c',ns):
   value=c.findtext('s:v',default='',namespaces=ns)
   if c.get('t')=='s':value=shared[int(value)]
   elif c.get('t')=='inlineStr':value=''.join(c.find('s:is',ns).itertext())
   cells[c.get('r')]=(value,c.get('t'))
  observed={c['coordinate']:(c['rawValue'],c['type']) for entry in manifest['sourceHeaderLedger']+manifest['sourceRowLedger'] for c in entry['sourceCells']};assert observed==cells
  assert manifest['sourcePhysicalRowNumbers']==[int(r.get('r')) for r in root.findall('.//s:sheetData/s:row',ns)]
 assert not manifest['excludedRows']
 for entry in manifest['sourceRowLedger']:
  assert not entry['omittedCells'];assert [o['sourceCoordinate'] for o in entry['outputs']]==[c['coordinate'] for c in entry['sourceCells']]
  assert entry['missingColumns']==[{'targetHeader':'採購案件公告網址2','reason':'source-column-absent'}]
 rec=read(base/(profile+'-source-reconciliation.json'));assert len(rec)==len(rows)-1
 for n,(row,e) in enumerate(zip(rows[1:],rec),2):assert e['sourceRow']==n and e['sourceValues']==row and e['targetOrdinals']==list(range((n-2)*3,(n-1)*3))
 actual=read(base/(profile+'-json.artifact.json'))['writePlan'];assert actual['rows']==expected
 facts.append(dict(profile=profile,sourceRows=len(rows)-1,targetRows=len(expected),originalPhysicalCells=len(cells)))
r=read(base/'receipt.json');cols=dict(rptSeq='RPT_SEQ',openDataWebsiteKey='OPENDATA_WEBSITE_KEY',openDataWebsiteSerialKey='OPENDATA_WEBSITE_SERIAL_KEY',year='YEAR',dataSource='DATA_SOURCE',universityKey='UNIVERSITY_KEY',category='CATEGORY',webAddress='WEB_ADDRESS',haveData='HAVE_DATA',active='ACTIVE',trxUserKey='TRX_USER_KEY',trxUserSerialKey='TRX_USER_SERIAL_KEY')
for run in r['json']:assert read(base/run['before'])==read(base/run['after'])
for run in r['replays']:
 label=run['label'];profile='hedb' if 'hedb' in label else 'tvedb';expected=expected_by[profile];before=read(base/run['before']);after=read(base/run['after']);actual=read(base/run['addedRows']);assert len(actual)==len(expected)
 current={x['RPT_SEQ']:x for x in after['rows']};assert all(current[x['RPT_SEQ']]==x for x in before['rows']);assert after['sequence']-before['sequence']==len(actual)
 process=read(base/(label+'.process.json'));begin=datetime.fromisoformat(process['begin']);end=datetime.fromisoformat(process['end'])
 for i,(got,want) in enumerate(zip(actual,expected)):
  for field,value in want.items():
   if field=='rptSeq':value=before['sequence']+i
   elif field=='openDataWebsiteKey':value=f'{before["sequence"]+i+1:012X}'
   assert got[cols[field]]==value,(label,i,field)
  assert begin<=datetime.strptime(got['TRX_DATE'],'%Y/%m/%d %H:%M:%S')<=end
for run in r['rollbacks']:assert read(base/run['before'])==read(base/run['after'])
for p,h in r['files'].items():assert sha(base/p)==h,p
for n in ['university-reference','master-reference','current-reference','combo-reference','schema','pk']:assert read(base/(n+'.json'))==read(base/(n+'-after.json'))
assert r['initialRows']==1324 and r['finalRows']==2647 and r['finalSequence']==2647

report_count=0;detail_count=0
for run in r['json']+r['replays']:
 label=run['label'];profile='hedb' if 'hedb' in label else 'tvedb';raw=raw_by[profile];w=load_workbook(base/(label+'.report.xlsx'));assert w.sheetnames==['問題資料','網址檢查明細'];problems=list(w.worksheets[0].values);details=list(w.worksheets[1].values);assert len(problems)==1 and list(problems[0])==raw[0]+['來源列號','問題數','問題摘要'];assert len(details)-1==len(expected_by[profile])
 for i,d in enumerate(details[1:]):
  row=raw[1+i//3];col=3+i%3;category=['COURSE','PURCHASE','IR'][i%3];assert list(d[:8])==[str(2+i//3),row[0],row[1],row[2],raw[0][col],category,row[col],row[col].strip()]
  assert d[8]=='NotEvaluated' and (d[9] or '')=='' and d[10]=='已明示略過網址連線檢查；尚未確認可達性。' and (d[11] or '')=='' and d[13]=='0';datetime.fromisoformat(re.sub(r'(\.\d{6})\d+',r'\1',d[12]));assert len(d)==14
 for sh in w:
  for row in sh:
   for c in row:assert c.data_type!='f'
 w.close();report_count+=1;detail_count+=len(details)-1
http=base.parent/'http-final';state=base.parent/'http-state';hr=read(http/'receipt.json');sr=read(state/'receipt.json');assert read(state/'before.json')==read(state/'after.json');assert sha(http/'receipt.json')==sr['httpReceiptSha256']
for b,j in [(http,hr),(state,sr)]:
 for p,h in j['files'].items():assert sha(b/p)==h,p
categories={'課程資訊公開網址':'COURSE','採購案件公告網址':'PURCHASE','採購案件公告網址2':'PURCHASE2','學校資訊公開網址':'IR'}
for label in ['normal','race']:
 original=next(http.glob(label+'-高教-*.xlsx'));w=load_workbook(original);raw=[[str(v) if v is not None else '' for v in row] for row in w.active.values];w.close();artifact=read(http/(label+'.artifact.json'));expected=[];requests=[]
 for n,row in enumerate(raw[1:],2):
  for field,url in zip(raw[0],row):
   if field not in categories:continue
   category=categories[field];expected.append(dict(rptSeq=len(expected),openDataWebsiteKey='',openDataWebsiteSerialKey=1,year=int(row[0]),dataSource='HEDB',universityKey=keys[row[1].strip().zfill(4)],category=category,webAddress=url.strip() if url.strip() or category=='PURCHASE2' else '-',haveData='Y',active='N',trxUserKey='Robot',trxUserSerialKey=1));requests.append(dict(sourceRowNumber=n,year=row[0].strip(),schoolId=row[1].strip(),schoolName=row[2].strip(),field=field,category=category,rawUrl=url))
 assert artifact['writePlan']['rows']==expected;checks=artifact['writePlan']['reportContext']['checks'];assert [c['request'] for c in checks]==requests
 outcome=read(http/(label+'.stdout.log'));assert outcome['success'] and not outcome['persistence']['hasDatabaseSideEffects'];assert read(http/(label+'.process.json'))['exit']==0
 if label=='race':assert not outcome['report']['success'] and (http/'race.report.xlsx').read_text()=='KEEP';continue
 assert [c['result'] for c in checks]==['Success','OptionalBlank','HttpError','HttpError','Success','Success','Timeout','InvalidUrl']
 assert checks[2]['httpStatus']==404 and checks[3]['httpStatus']==403 and '拒' in checks[3]['reason'];assert checks[4]['finalUrl']==hr['baseUrl']+'/final';assert checks[6]['durationMilliseconds']>=2500
 w=load_workbook(http/'normal.report.xlsx');problem=list(w.worksheets[0].values);detail=list(w.worksheets[1].values);assert list(problem[0])==raw[0]+['來源列號','問題數','問題摘要'];assert [list(x[:7]) for x in problem[1:]]==raw[1:]
 for i,c in enumerate(checks):
  q=c['request'];want=[str(q['sourceRowNumber']),q['year'],q['schoolId'],q['schoolName'],q['field'],q['category'],q['rawUrl'],c['requestUrl'],c['result'],str(c['httpStatus']) if c['httpStatus'] is not None else '',c['reason'],c['finalUrl'] or '',c['checkedAtUtc'],str(c['durationMilliseconds'])];assert list(detail[i+1])==want
 for n,row in enumerate(problem[1:],2):
  issues=[c for c in checks if c['request']['sourceRowNumber']==n and c['isProblem']];assert list(row[7:])==[str(n),str(len(issues)),'；'.join(c['request']['field']+'：'+c['reason'] for c in issues)]
 assert all(c.data_type!='f' for sh in w for row in sh for c in row);w.close()
paths=[e['path'] for e in read(http/'http-requests.json')];assert all(x in paths for x in ['/ok','/missing','/forbidden','/redirect','/final','/slow','/race'])
print(json.dumps(dict(status='PASS',reviewer='root',authority='Original Excel independent openpyxl+OOXML; no converter/worker projector',profiles=facts,json12Fields=True,sql13FieldsIncludingClock=True,originalReports=report_count,originalReportDetails=detail_count,controlledHTTPDetails=8,controlledRawProblemRows=2,all14HTTPReportFields=True,lateReportRaceKeepsCommit=True,httpDBUnchanged=True,allEvidenceHashesVerified=True,initialRows=1324,finalRows=2647,formalDatabase='NOT_CONNECTED',formalSchema='NOT_VERIFIED',references='SYNTHETIC'),ensure_ascii=False,indent=2))
