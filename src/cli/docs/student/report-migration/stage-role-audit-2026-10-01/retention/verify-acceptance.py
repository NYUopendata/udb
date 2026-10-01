from pathlib import Path
import argparse,json,zipfile,xml.etree.ElementTree as E,decimal,os,subprocess,re,hashlib
p=argparse.ArgumentParser();p.add_argument('--workdir',type=Path,required=True);p.add_argument('--db');p.add_argument('--server',default='127.0.0.1,14336');p.add_argument('--user',default='sa');a=p.parse_args();out=a.workdir
D=decimal.Decimal;N={'m':'http://schemas.openxmlformats.org/spreadsheetml/2006/main','r':'http://schemas.openxmlformats.org/officeDocument/2006/relationships'}
def read(path,sheet):
 with zipfile.ZipFile(path) as z:
  wb=E.fromstring(z.read('xl/workbook.xml'));sid=next(s for s in wb.findall('m:sheets/m:sheet',N) if s.attrib['name']==sheet).attrib['{'+N['r']+'}id'];rels=E.fromstring(z.read('xl/_rels/workbook.xml.rels'));target=next(x.attrib['Target'] for x in rels if x.attrib['Id']==sid);path=target.lstrip('/') if target.startswith('/') else 'xl/'+target
  strings=[]
  if 'xl/sharedStrings.xml' in z.namelist():strings=[''.join(x.itertext()) for x in E.fromstring(z.read('xl/sharedStrings.xml'))]
  rows={}
  for row in E.fromstring(z.read(path)).findall('m:sheetData/m:row',N):
   cells=['']*18
   for c in row:
    ref=c.attrib['r'];letters=''.join(x for x in ref if x.isalpha());idx=0
    for ch in letters:idx=idx*26+ord(ch)-64
    if idx>18:continue
    text=c.findtext('m:v',default='',namespaces=N)
    if c.attrib.get('t')=='s':text=strings[int(text)]
    elif c.attrib.get('t')=='inlineStr':text=''.join(c.find('m:is',N).itertext())
    cells[idx-1]=text
   rows[int(row.attrib['r'])]=cells
  return rows
manifest=json.loads(next((out/'normalized').glob('*.manifest.json')).read_text());sheet=manifest['sourceSheet'];rawpath=Path(manifest['sourcePath']);assert hashlib.sha256(rawpath.read_bytes()).hexdigest()==manifest['sourceSha256'];raw=read(rawpath,sheet);norm=read(manifest['outputPath'],sheet);assert [raw[i] for i in range(5,152)]==[norm[i] for i in range(2,149)]
ledger=json.loads((out/'before-ledger.json').read_text()); actualInput=Path(ledger[0]['sourcePath']); assert hashlib.sha256(actualInput.read_bytes()).hexdigest()==ledger[0]['sourceSha256']; actualRows=read(actualInput,sheet); assert [actualRows[i] for i in range(2,149)]==[norm[i] for i in range(2,149)]; ref=json.loads((out/'reference-snapshot.json').read_text());keys={x['UNIVERSITY_ID'].strip():x['UNIVERSITY_KEY'].strip() for x in ref};expected=[];buckets={};blank=0
for num,cells in sorted(norm.items()):
 if num==1:continue
 year,code,name,*_=cells;assert year=='114';code=code.strip().zfill(4);assert code in keys;rowcount=0
 for i,(dns,level,system) in enumerate([('D','B','4R'),('N','B','4T'),('D','2','2R'),('N','2','2T'),('D','5','5')]):
  token=cells[3+i].replace(',','').replace('%','').strip()
  if not token:continue
  prior=D(cells[8+i]);current=D(cells[13+i]);assert prior>=0 and prior==prior.to_integral_value();assert current>=0 and current==current.to_integral_value()
  rate=D(token);rate=rate if '%' in cells[3+i] or rate>1 else rate*100;rate=rate.quantize(D('.01'),rounding=decimal.ROUND_HALF_UP);idx=len(expected)
  row=dict(rptSeq=idx,temporaryStudentRetentionRateKey=f'DRYRUN-STAT-STUDENT-RETENTION-{idx+1:06}',studentRetentionRateSerialKey=1,rptMstKey='RPTMST1141',dataSource='STUDB',universityKey=keys[code],dns=dns,level=level,systemId=system,exFreshman=int(prior),currentSophomore=int(current),exRetentionRate=rate,haveData='Y',active='N',transactionUserKey='Robot',transactionUserSerialKey=1);expected.append(row);rowcount+=1
  bucket=buckets.setdefault(system,dict(rows=0,exFreshman=0,currentSophomore=0,rateSum=D(0)));bucket['rows']+=1;bucket['exFreshman']+=int(prior);bucket['currentSophomore']+=int(current);bucket['rateSum']+=rate
 if rowcount==0:blank+=1
assert len(expected)==301 and blank==8
before=json.loads((out/('before-'+sheet+'-plan.json')).read_text(),parse_float=D)['writePlan'];after=json.loads((out/('after-'+sheet+'-plan.json')).read_text(),parse_float=D)['writePlan'];assert before==after;assert after['rows']==expected
facts=dict(sourceRows=147,sourceColumns=18,rawNormalizedTokensExact=True,rawSha256=manifest['sourceSha256'],dataChecksum=manifest['dataChecksum'],normalizedSha256=manifest['outputSha256'],beforeAfterActualInputSha256=ledger[0]['sourceSha256'],actualInputAndFreshNormalizationAllCellsExact=True,referenceSchoolCount=len(ref),sourceSchoolCoverage=147,missingSchoolIds=[],blankSystemSchools=blank,orderedSourceJsonAllFieldsExact=True,beforeAfterWholeWritePlanExact=True,targetRows=301,numericBuckets=buckets,formalReferenceAcceptance='NOT_RUN')
if a.db:
 env=os.environ.copy();assert env.get('SQLCMDPASSWORD'),'SQLCMDPASSWORD is required for DB verification'
 def query(sql):
  r=subprocess.run(['sqlcmd','-S',a.server,'-U',a.user,'-C','-b','-d',a.db,'-h','-1','-y','0','-Q','SET NOCOUNT ON; '+sql],env=env,text=True,capture_output=True);assert r.returncode==0;return ''.join(r.stdout.splitlines()).strip()
 rows=json.loads(query('SELECT * FROM STAT_STUDENT_RETENTION_RATE_STATISTICS ORDER BY RPT_SEQ FOR JSON PATH'),parse_float=D);assert len(rows)==602
 mappings={'STUDENT_RETENTION_RATE_SERIAL_KEY':'studentRetentionRateSerialKey','RPT_MST_KEY':'rptMstKey','DATA_SOURCE':'dataSource','UNIVERSITY_KEY':'universityKey','DNS':'dns','LEVEL':'level','SYSTEM_ID':'systemId','EX_FRESHMAN':'exFreshman','CURRENT_SOPHOMORE':'currentSophomore','EX_RETENTION_RATE':'exRetentionRate','HAVE_DATA':'haveData','ACTIVE':'active','TRX_USER_KEY':'transactionUserKey','TRX_USER_SERIAL_KEY':'transactionUserSerialKey'}
 for i,row in enumerate(rows):
  expectedRow=expected[i%301];assert len(row)==17;assert row['RPT_SEQ']==i;assert row['STUDENT_RETENTION_RATE_KEY']==f'{i+1:012X}';assert re.fullmatch(r'\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}',row['TRX_DATE']);assert all(row[col]==expectedRow[field] for col,field in mappings.items())
 assert query("SELECT NOW_VALUE FROM SYS_SEQ WHERE ID='SEQ_RPT'")=='602';assert query('SELECT DB_NAME()')==a.db
 facts.update(database=a.db,databaseRows=602,databaseAll17ColumnsExact=True,continuousRptSeq=True,continuousKeys=True,sequenceValue=602)
print(json.dumps(facts,ensure_ascii=False,indent=2,default=str))
