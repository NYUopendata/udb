"""Independent school15 original-source acceptance, with explicit approved CP950 exception."""
import json,gzip,hashlib,sys,zipfile
from pathlib import Path
from datetime import datetime
from xml.etree import ElementTree as E
from openpyxl import load_workbook
repo=Path(sys.argv[1]);base=repo/'src/cli/.local/school15-normalization/acceptance-final'
def read(p):return json.loads(Path(p).read_text())
def sha(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
prior=json.loads(gzip.decompress(Path(__file__).with_name('root-preread-original.json.gz').read_bytes()));keys={};codes={};names={};masters={}
for r in read(base/'university-reference.json'):keys.setdefault(('00'+r['UNIVERSITY_ID'])[-4:],r['UNIVERSITY_KEY'].strip())
for r in read(base/'system-reference.json'):
 codes.setdefault(r['SCHOOL_SYSTEM'],r['SYSTEM_DET_KEY'].strip());names.setdefault(r['SYSTEM_NAME'],r['SYSTEM_DET_KEY'].strip())
for r in read(base/'master-reference.json'):
 if r['ACTIVE']=='Y' and int(r['SEMESTER'])==1:masters.setdefault(str(r['YEAR']),r['RPT_MST_KEY'])
expected_by={};facts=[];ns={'s':'http://schemas.openxmlformats.org/spreadsheetml/2006/main'}
countfields={'本國學生男':'domesticStudentMaleCount','本國學生女':'domesticStudentFemaleCount','境外學生男':'foreignStudentMaleCount','境外學生女':'foreignStudentFemaleCount','專任師資':'fullTimeTeacher','兼任師資':'partTimeTeacher'}
for source in prior:
 profile=source['profile'];assert sha(source['source'])==source['sha256'];w=load_workbook(source['source'],data_only=False);rows=[list(r) for r in w[source['sheet']].values];w.close();assert rows==source['rows'];expected=[]
 for row in rows[1:]:
  r=dict(zip(rows[0],[str(v).strip() if v is not None else '' for v in row]));item=dict(rptSeq=len(expected),dataSource=profile.upper(),reportMasterKey=masters[str(int(r['學年度']))],universityKey=keys[r['學校代碼'].zfill(4)],teachingUnitChineseName=r['學系名稱'],iscedId=r['新制學系代碼'],eduSystemId=codes[r['學制代碼']] if profile=='hedb' else names[r['學制名稱']],teachingLanguage=r['授課語言'],haveData='Y',active='N',trxUserKey='Robot',trxUserSerialKey=1)
  for raw,field in countfields.items():item[field]=int(r[raw]) if raw in r else 0
  expected.append(item)
 expected_by[profile]=expected;manifest=read(next((base.parent/'normalized'/profile).glob('*.manifest.json')))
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
  selected=[o['sourceCoordinate'] for o in entry['outputs']];omitted=[o['coordinate'] for o in entry['omittedCells']];assert len(selected+omitted)==len(set(selected+omitted)) and set(selected+omitted)=={c['coordinate'] for c in entry['sourceCells']}
  for o in entry['omittedCells']:assert profile=='hedb' and o['coordinate'].startswith('G') and o['reason']=='not-selected-column'
  missing=['學制名稱'] if profile=='hedb' else ['學制代碼','專任師資','兼任師資'];assert [x['targetHeader'] for x in entry['missingColumns']]==missing and all(x['reason']=='source-column-absent' for x in entry['missingColumns'])
 rec=read(base/(profile+'-source-reconciliation.json'));assert len(rec)==len(rows)-1
 for n,(row,e) in enumerate(zip(rows[1:],rec),2):assert e['sourceRow']==n and e['sourceValues']==['' if v is None else str(v) for v in row] and e['targetOrdinals']==[n-2]
 for n,e in enumerate(rec,2):
  assert e['disposition']=='retained' and e['legacyTeacherDefault']==('both-absent-model-zero-not-source-values' if profile=='tvedb' else None)
  assert e['sqlProjection']==('department-F9E4-to-7406-F969-to-6578' if profile=='hedb' and n==139 else None)
 actual=read(base/(profile+'-json.artifact.json'))['writePlan'];assert actual['rows']==expected
 assert actual['diagnostics']==([dict(code='LegacyVarcharBestFitProjection',sourceRowNumber=139,field='TEACHING_UNIT_CHINESE_NAME')] if profile=='hedb' else [])
 facts.append(dict(profile=profile,sourceRows=len(rows)-1,targetRows=len(expected),originalPhysicalCells=len(cells),sums={f:sum(x[f] for x in expected) for f in countfields.values()}))
r=read(base/'receipt.json');cols=dict(rptSeq='RPT_SEQ',dataSource='DATA_SOURCE',reportMasterKey='RPT_MST_KEY',universityKey='UNIVERSITY_KEY',teachingUnitChineseName='TEACHING_UNIT_CHINESE_NAME',iscedId='ISCED_ID',eduSystemId='EDU_SYSTEM_ID',teachingLanguage='TEACHING_LANGUAGE',domesticStudentMaleCount='DOMESTIC_STUDENT_MALE_COUNT',domesticStudentFemaleCount='DOMESTIC_STUDENT_FEMALE_COUNT',foreignStudentMaleCount='FOREIGN_STUDENT_MALE_COUNT',foreignStudentFemaleCount='FOREIGN_STUDENT_FEMALE_COUNT',fullTimeTeacher='FULL_TIME_TEACHER',partTimeTeacher='PART_TIME_TEACHER',haveData='HAVE_DATA',active='ACTIVE',trxUserKey='TRX_USER_KEY',trxUserSerialKey='TRX_USER_SERIAL_KEY')
for run in r['json']:assert read(base/run['before'])==read(base/run['after'])
projections=[]
for run in r['replays']:
 label=run['label'];profile='hedb' if 'hedb' in label else 'tvedb';expected=expected_by[profile];before=read(base/run['before']);after=read(base/run['after']);actual=read(base/run['addedRows']);assert len(actual)==len(expected)
 current={x['RPT_SEQ']:x for x in after['rows']};assert all(current[x['RPT_SEQ']]==x for x in before['rows']);assert after['sequence']-before['sequence']==len(actual)
 process=read(base/(label+'.process.json'));begin=datetime.fromisoformat(process['begin']);end=datetime.fromisoformat(process['end'])
 for i,(got,want) in enumerate(zip(actual,expected)):
  for field,value in want.items():
   if field=='rptSeq':value=before['sequence']+i
   if field=='teachingUnitChineseName' and ('\uf9e4' in value or '\uf969' in value):
    assert profile=='hedb' and i+2==139;value=value.replace('\uf9e4','\u7406').replace('\uf969','\u6578');projections.append(dict(label=label,originalExcelRow=139,approvedCodepoints=['F9E4->7406','F969->6578']))
   assert got[cols[field]]==value,(label,i,field)
  dt=datetime.fromisoformat(got['TRX_DATE']);assert dt.microsecond==0 and begin<=dt<=end
for run in r['rollbacks']:assert read(base/run['before'])==read(base/run['after'])
for p,h in r['files'].items():assert sha(base/p)==h,p
for n in ['university-reference','master-reference','system-reference','current-reference','combo-reference','schema','pk']:assert read(base/(n+'.json'))==read(base/(n+'-after.json'))
assert r['initialRows']==1309 and r['finalRows']==2617 and r['finalSequence']==2617 and len(projections)==3
print(json.dumps(dict(status='PASS',reviewer='root',authority='Independent original Excel openpyxl+OOXML; no converter/projector',profiles=facts,json18RawUnicodeFields=True,sql19FieldsIncludingClock=True,explicitApprovedProjection=projections,unicodeEquivalenceClaim=False,allOriginalCellDispositionsVerified=True,existingRowsUnchanged=True,allEvidenceHashesVerified=True,initialRows=1309,finalRows=2617,formalDatabase='NOT_CONNECTED',formalSchema='NOT_VERIFIED',references='SYNTHETIC'),ensure_ascii=False,indent=2))
