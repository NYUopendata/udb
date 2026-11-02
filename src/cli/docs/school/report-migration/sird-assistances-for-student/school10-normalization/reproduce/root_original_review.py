"""Independent original Excel school10 review; no converter/projector import."""
from pathlib import Path
import sys,json,gzip,hashlib,re,zipfile
from xml.etree import ElementTree as E
from collections import OrderedDict
from decimal import Decimal
import openpyxl
repo=Path(sys.argv[1]);base=repo/'src/cli/.local/school10-normalization/acceptance-final'
def read(p):return json.loads(Path(p).read_text(),parse_float=Decimal)
prior=json.loads(gzip.decompress(Path(__file__).with_name('root-preread-original.json.gz').read_bytes()))
refs=read(base/'university-reference.json');keys={str(r['UNIVERSITY_ID']).strip().zfill(4):r['UNIVERSITY_KEY'].strip() for r in refs if r['ACTIVE']=='Y' and r.get('IS_OLD')!='Y'}
masters=[r['RPT_MST_KEY'].strip() for r in read(base/'master-reference.json') if r['ACTIVE']=='Y' and int(r['YEAR'])==113 and int(r['SEMESTER'])==1];assert len(masters)==1
cols=dict(serialKey='ASSISTANCES_SERIAL_KEY',reportMasterKey='RPT_MST_KEY',dataSource='DATA_SOURCE',universityKey='UNIVERSITY_KEY',measuresKind='MEASURES_KIND',gender='GENDER',count='COUNT',moeDollar='MOE_DOLLAR',schoolDollar='SCHOOL_DOLLAR',haveData='HAVE_DATA',active='ACTIVE',transactionUserKey='TRX_USER_KEY',transactionUserSerialKey='TRX_USER_SERIAL_KEY')
def integer(v):
 s='' if v is None else str(v).strip()
 return int(s) if re.fullmatch(r'[+-]?[0-9]+',s) and -2147483648<=int(s)<=2147483647 else 0
results=[]
for source in prior:
 assert hashlib.sha256(Path(source['source']).read_bytes()).hexdigest()==source['sha256']
 w=openpyxl.load_workbook(source['source'],read_only=True,data_only=False);it=iter(w[source['sheet']].values);headers=next(it);rows=[dict(zip(headers,r)) for r in it];w.close();assert rows==source['rows']
 manifest=read(next((base.parent/'normalized'/source['profile']).glob('*.manifest.json')))
 ns={'s':'http://schemas.openxmlformats.org/spreadsheetml/2006/main'}
 with zipfile.ZipFile(source['source']) as z:
  shared=[''.join(t.itertext()) for t in E.fromstring(z.read('xl/sharedStrings.xml'))] if 'xl/sharedStrings.xml' in z.namelist() else []
  root=E.fromstring(z.read('xl/worksheets/sheet1.xml'));original_cells={}
  for c in root.findall('.//s:row/s:c',ns):
   value=c.findtext('s:v',default='',namespaces=ns)
   if c.get('t')=='s':value=shared[int(value)]
   elif c.get('t')=='inlineStr':value=''.join(c.find('s:is',ns).itertext())
   original_cells[c.get('r')]=(value,c.get('t'))
  observed={c['coordinate']:(c['rawValue'],c['type']) for entry in manifest['sourceHeaderLedger']+manifest['sourceRowLedger'] for c in entry['sourceCells']};assert observed==original_cells
 for entry in manifest['sourceRowLedger']:
  expected_missing=['學校自籌經費(B)男','學校自籌經費(B)女'] if source['profile']=='higher-a' else ['教育部補助經費(A)男','教育部補助經費(A)女','學校自籌經費(B)男','學校自籌經費(B)女']
  assert [v['targetHeader'] for v in entry['missingColumns']]==expected_missing and all(v['reason']=='source-column-absent' for v in entry['missingColumns'])
  assert len(entry['derivedColumns'])==(0 if source['profile']=='higher-a' else 1)
  for v in entry['derivedColumns']:assert v['targetHeader']=='學期' and v['value']=='1' and v['reason']=='profile-metadata'
 groups=OrderedDict()
 for r in rows:
  code=str(r['學校代碼']).strip().zfill(4);assert str(r['學年度']).strip()=='113';assert r['助學措施類別'] in ['A','大專校院弱勢學生助學金']
  if code not in groups:groups[code]=[0]*6
  v=[integer(r.get(h)) for h in ['補助人數(次)男','教育部補助經費(A)男','學校自籌經費(B)男','補助人數(次)女','教育部補助經費(A)女','學校自籌經費(B)女']];groups[code]=[a+b for a,b in zip(groups[code],v)]
 expected=[]
 for sex,start in [('Male',0),('Female',3)]:
  for code,values in groups.items():expected.append(dict(serialKey=1,reportMasterKey=masters[0],dataSource='HEDB' if source['profile']=='higher-a' else 'TVEDB',universityKey=keys[code],measuresKind='A',gender=sex,count=values[start],moeDollar=values[start+1],schoolDollar=values[start+2],haveData='Y',active='N',transactionUserKey='Robot',transactionUserSerialKey=1))
 label=source['profile'];artifact=read(base/(label+'-json.artifact.json'))['writePlan']['rows'];assert len(artifact)==len(expected)
 for i,(got,want) in enumerate(zip(artifact,expected)):
  assert all(got[k]==v for k,v in want.items()),(label,i)
  assert got['rptSeq']==i and got['temporaryKey']==f'AS{i+1:010d}'
 before=read(base/(label+'-retry-before.json'));after=read(base/(label+'-retry-after.json'));actual=read(base/(label+'-retry.rows.json'));assert len(actual)==len(expected);current={r['RPT_SEQ']:r for r in after['rows']};assert all(current[r['RPT_SEQ']]==r for r in before['rows']);assert after['sequence']-before['sequence']==len(expected)
 for i,(got,want) in enumerate(zip(actual,expected)):
  assert all(got[cols[k]]==v for k,v in want.items()),(label,i)
  assert got['ASSISTANCES_KEY']==f"{before['sequence']+i+1:012X}" and got['RPT_SEQ']>before['identity']
 for kind in ['failure','duplicate']:
  b=read(base/(label+'-'+kind+'-before.json'));a=read(base/(label+'-'+kind+'-after.json'));assert a['rows']==b['rows'] and a['sequence']==b['sequence'];assert a['identity']>=b['identity']
 b=read(base/(label+'-json-before.json'));a=read(base/(label+'-json-after.json'));assert a==b
 results.append(dict(profile=label,sourceRows=len(rows),targetRows=len(expected),count=sum(r['count'] for r in expected),moeDollar=sum(r['moeDollar'] for r in expected),schoolDollar=sum(r['schoolDollar'] for r in expected),allOriginalHeaderAndDataCellsEqual=True,derivedAndMissingReasonsVerified=True,all13BusinessFieldsAndOrderEqual=True,jsonDatabaseUnchanged=True,lateCheckAndDuplicateRollback=True))
b=read(base/'mixed-before.json');a=read(base/'mixed-after.json');assert a['rows']==b['rows'] and a['sequence']==b['sequence']
r=read(base/'receipt.json')
print(json.dumps(dict(status='PASS',reviewer='root',authority='Original Excel reread and prefill snapshot; independent grouping and sex ordering; no normalizer/projector import',profiles=results,formalDatabase='NOT_CONNECTED',finalRows=r['finalRows'],finalSequence=r['finalSequence'],identityGapsPreserved=True),ensure_ascii=False,indent=2))
