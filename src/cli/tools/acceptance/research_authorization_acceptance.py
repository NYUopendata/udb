"""Independent exact original XML oracle and isolated research3 replay."""
import argparse,hashlib,json,os,re,subprocess,sys,zipfile,posixpath
from pathlib import Path
from decimal import Decimal,InvalidOperation
from datetime import datetime
from xml.etree import ElementTree as ET
from openpyxl import Workbook,load_workbook
import yaml
TABLE='SIRD_RESEARCH_AUTHORIZATION_STATISTICS'
HEADERS=['年度','學校代碼','學校名稱','代表單位','中華民國有實體審查專利公告數','中華民國有實體審查新品種數','美國專利公告數','其他國家有實體審查專利公告數','其他國家有實體審查新品種數','已授權專利公告數','已授權新品種數']
KINDS=['ROC/PATENT','ROC/NEW_ITEM','US/PATENT','OTHER/PATENT','OTHER/NEW_ITEM','AUTHORISED/PATENT','AUTHORISED/NEW_ITEM']
COLUMNS=['RPT_SEQ','RESEARCH_AUTH_KEY','RESEARCH_AUTH_SERIAL_KEY','DATA_SOURCE','YEAR','UNIVERSITY_KEY','INVESTIGATE','TYPE','COUNT','HAVE_DATA','ACTIVE','TRX_DATE','TRX_USER_KEY','TRX_USER_SERIAL_KEY','REPRESENTATIVE_UNIT']
def sha(path):return hashlib.sha256(Path(path).read_bytes()).hexdigest()
def save(path,value):
 with Path(path).open('x',encoding='utf-8') as f:json.dump(value,f,ensure_ascii=False,indent=2,default=str);f.write('\n')
def count(raw,numeric):
 text=raw.strip()
 pattern=r'[+-]?(?:[0-9]+(?:\.[0-9]*)?|\.[0-9]+)(?:[eE][+-]?[0-9]+)?' if numeric else r'[+-]?[0-9]+'
 if not re.fullmatch(pattern,text):raise ValueError('InvalidCount')
 try:value=Decimal(text)
 except InvalidOperation as ex:raise ValueError('InvalidCount') from ex
 if not value.is_finite() or value!=value.to_integral_value() or not -2147483648<=value<=2147483647:raise ValueError('InvalidCount')
 return int(value)
def source_rows(profile):
 path=Path(profile['path'])
 if sha(path)!=profile['sha256']:raise ValueError('Source hash differs')
 ns={'m':'http://schemas.openxmlformats.org/spreadsheetml/2006/main'}
 with zipfile.ZipFile(path) as z:
  book=ET.fromstring(z.read('xl/workbook.xml'));s=next(x for x in book.findall('.//m:sheet',ns) if x.attrib['name']==profile['sheet'])
  rid=s.attrib['{http://schemas.openxmlformats.org/officeDocument/2006/relationships}id'];rels=ET.fromstring(z.read('xl/_rels/workbook.xml.rels'));target=next(x.attrib['Target'] for x in rels if x.attrib['Id']==rid)
  part=target.lstrip('/') if target.startswith('/') else posixpath.normpath('xl/'+target)
  raw={c.attrib['r']:c.findtext('m:v',default='',namespaces=ns) for c in ET.fromstring(z.read(part)).findall('.//m:c',ns) if c.attrib.get('t','n')=='n'}
 w=load_workbook(path,data_only=False)
 try:
  s=w[profile['sheet']];matrix=[]
  if s.merged_cells.ranges:raise ValueError('Merged source unsupported')
  for cells in s.rows:
   if all(c.value is None for c in cells):break
   if len(cells)!=11 or any(c.data_type in ('f','e','b','d') or c.is_date or c.number_format not in ('General','@') for c in cells):raise ValueError('Unsupported source representation')
   matrix.append([(raw[c.coordinate],True) if c.data_type=='n' and c.value is not None else ('' if c.value is None else str(c.value),False) for c in cells])
  if not matrix or [x[0].strip() for x in matrix[0]]!=HEADERS or len(matrix)-1!=profile['rows']:raise ValueError('Source profile differs')
  return matrix[1:]
 finally:w.close()
def raw_parity(original,normalized):
 return len(original)==len(normalized) and all(len(a)==len(b) and all(x[0]==y[0] and (x[1] or not y[1]) for x,y in zip(a,b)) for a,b in zip(original,normalized))
def oracle(rows,path,keys):
 origin=''
 for token,code in [('高教','HEDB'),('技專','TVEDB'),('統計處','STAT')]:
  if token in str(path):origin=code
 result=[]
 for row in rows:
  if len(row)!=11:raise ValueError('Source width differs')
  year=count(*row[0]);key=next((v for k,v in keys.items() if k.casefold()==row[1][0].strip().casefold()),'-')
  for kind,cell in zip(KINDS,row[4:]):
   investigate,typ=kind.split('/')
   result.append(dict(RESEARCH_AUTH_SERIAL_KEY=1,DATA_SOURCE=origin,YEAR=year,UNIVERSITY_KEY=key,INVESTIGATE=investigate,TYPE=typ,COUNT=count(*cell),HAVE_DATA='Y',ACTIVE='N',TRX_USER_KEY='Robot',TRX_USER_SERIAL_KEY=1,REPRESENTATIVE_UNIT=row[3][0].strip()))
 return result
def compare(actual,expected,start,json_mode=False):
 if len(actual)!=len(expected):raise ValueError('Row count differs')
 times=set();identities=[]
 for i,(got,want) in enumerate(zip(actual,expected)):
  if set(got)!=set(COLUMNS):raise ValueError('Column set differs')
  if any(got[k]!=v for k,v in want.items()):raise ValueError('Column value differs')
  if got['RESEARCH_AUTH_KEY']!=('000000000000' if json_mode else f'{start+i+1:012X}'):raise ValueError('Business key differs')
  ident=got['RPT_SEQ'];identities.append(ident)
  if not isinstance(ident,int) or (ident!=0 if json_mode else ident<101 or (ident-101)%3):raise ValueError('Identity differs')
  stamp=got['TRX_DATE']
  if not re.fullmatch(r'\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}',stamp):raise ValueError('Clock format differs')
  datetime.strptime(stamp,'%Y/%m/%d %H:%M:%S');times.add(stamp)
 if len(times)!=1 or (not json_mode and (len(set(identities))!=len(identities) or identities!=sorted(identities))):raise ValueError('Clock/identity order differs')
 sums=[sum(r['COUNT'] for r in actual if r['INVESTIGATE']+'/'+r['TYPE']==kind) for kind in KINDS]
 if sums!=[sum(r['COUNT'] for r in expected if r['INVESTIGATE']+'/'+r['TYPE']==kind) for kind in KINDS]:raise ValueError('Sum differs')
 return dict(rows=len(actual),sums=sums,clock=next(iter(times)))
def require_target(args):
    if not re.fullmatch(r'127\.0\.0\.1,\d+',args.endpoint) or not re.fullmatch(r'IPWEB_[A-Za-z0-9_]+',args.database):raise ValueError('Explicit isolated endpoint/database required')

def normalize(args):
    oracle_info=json.loads((args.bundle/'source-oracle.json').read_text());config=args.output/'config.json';args.output.mkdir(parents=True,exist_ok=False)
    mappings=[]
    for i,(name,sheet) in enumerate(sorted({(Path(p['path']).name,p['sheet']) for p in oracle_info['profiles']})):
        mappings.append(dict(id=f'research3-{i}',fileNamePattern='^'+re.escape(name)+'$',sheetName=sheet,target=dict(titleZh='研3 專利新品種授權件數',legacyForm='FrmSirdResearchAuthorization.cs',table=TABLE),output=dict(fileNamePrefix='研究',reportName='研3-專利新品種授權件數'),sourceHeaders=[HEADERS],headers=HEADERS,stopBefore=[],dataRowPolicy=dict(allowedTransforms=[])))
    save(config,dict(schema='ipweb.research.normalization-config.v1',mappings=mappings))
    for p in oracle_info['profiles']:
        profile_config=args.output/(p['id']+'-config.json')
        selected=[m for m in mappings if m['sheetName']==p['sheet'] and re.fullmatch(m['fileNamePattern'],Path(p['path']).name)]
        if len(selected)!=1:raise ValueError('Exactly one profile mapping required')
        save(profile_config,dict(schema='ipweb.research.normalization-config.v1',mappings=selected))
        proc=subprocess.run([sys.executable,str(Path(__file__).parents[1]/'excel/normalize_excel.py'),'--source',p['path'],'--config',str(profile_config),'--out',str(args.output/p['id'])],capture_output=True,text=True)
        if proc.returncode:raise ValueError('Normalization failed '+p['id']+': '+proc.stdout[-500:]+proc.stderr[-500:])
    return dict(success=True,profiles=len(oracle_info['profiles']))

class IsolatedSql:
    def __init__(self,args):
        require_target(args)
        self.database=args.database;self.endpoint=args.endpoint
        settings=json.loads(args.settings.read_text());self.connection=settings['ConnectionStrings']['HEIP_Conn_Test']
        parts=dict(p.split('=',1) for p in self.connection.split(';') if p)
        if parts.get('Server')!=args.endpoint or parts.get('Database')!=args.database:raise ValueError('Explicit target/settings mismatch')
        self.password=parts['Password']
        inspect=subprocess.run(['docker','--host','unix:///var/run/docker.sock','inspect','--format','{{.Id}} {{json .NetworkSettings.Ports}}',args.container],capture_output=True,text=True,check=True)
        ident,ports=inspect.stdout.strip().split(' ',1)
        if json.loads(ports).get('1433/tcp')!=[dict(HostIp='127.0.0.1',HostPort=args.endpoint.split(',')[1])]:raise ValueError('Container port differs')
        self.container=ident
    def execute(self,sql,json_result=False):
        cmd=['docker','--host','unix:///var/run/docker.sock','exec','-i','-e','SQLCMDPASSWORD',self.container,'/opt/mssql-tools18/bin/sqlcmd','-S','localhost','-U','sa','-C','-b','-r','1','-d',self.database,'-y','0','-w','65535']
        proc=subprocess.run(cmd,input='SET NOCOUNT ON;\n'+sql+'\nGO\n',capture_output=True,text=True,env=dict(os.environ,SQLCMDPASSWORD=self.password),timeout=120)
        if proc.returncode:raise ValueError('Isolated SQL failed; sensitive diagnostics suppressed')
        return json.loads(''.join(proc.stdout.splitlines()).strip() or '[]',parse_float=Decimal) if json_result else None
    def rows(self,table):return self.execute(f'SELECT * FROM dbo.[{table}] ORDER BY rpt_seq FOR JSON PATH,INCLUDE_NULL_VALUES',True)
    def sequence(self):return int(self.execute("SELECT NOW_VALUE value FROM SYS_SEQ WHERE ID='SEQ_RPT' FOR JSON PATH",True)[0]['value'])
    def identity(self,table):return int(self.execute(f"SELECT COALESCE(IDENT_CURRENT('dbo.{table}'),0) value FOR JSON PATH",True)[0]['value'])
    def refs(self):
        return {table:self.execute(f'SELECT * FROM dbo.[{table}] FOR JSON PATH,INCLUDE_NULL_VALUES',True) for table in ['SYS_B_UNIVERSITY','SSYS_COMBOBOX_LIST','OPENDATA_B_SBRD_UNIVERSITY_MTL','SYS_SEQ','SYS_B_PERIOD','SYS_RPT_MST','SYS_SYSTEM_DET']}

def render(args):
 require_target(args);contract=yaml.safe_load(args.contract.read_text())
 if contract['id']!='research.research_authorization' or args.output.exists():raise ValueError('Wrong contract or non-new bundle')
 profiles=contract['source']['profiles'];schools={}
 for p in profiles:
  for r in source_rows(p):schools[r[1][0].strip()]='模擬學校'+r[1][0].strip()
 args.output.mkdir(parents=True);ref=args.output/'simulated-reference';ref.mkdir()
 w=Workbook();s=w.active;s.title='學校清單';s.append(['序號','設立別','學校類型','學校代碼','學校名稱'])
 for i,(code,name) in enumerate(sorted(schools.items()),1):s.append([i,'公立','一般大學',code,name])
 w.save(ref/'explicit-simulated-schools.xlsx');w.close()
 command=[sys.executable,str(Path(__file__).with_name('bootstrap_acceptance_db.py')),'render','--slice-contract',str(args.contract.resolve()),'--output-dir',str(args.output.resolve()),'--database',args.database,'--university-source-dir',str(ref.resolve()),'--period','113/1=PERIOD-113-1','--target-table',TABLE]
 p=subprocess.run(command,capture_output=True,text=True)
 if p.returncode:raise ValueError('Shared renderer failed: '+p.stdout[-1000:]+p.stderr[-1000:])
 manifest_path=args.output/'bootstrap-summary.json';manifest=json.loads(manifest_path.read_text());base={}
 schema=args.output/'02-slice-target-schema.sql';base[schema.name]=sha(schema)
 text,n=re.subn(r'(\[RPT_SEQ\]\s+INT)(\s+NOT NULL)',r'\1 IDENTITY(101,3)\2',schema.read_text(),flags=re.I)
 if n!=1:raise ValueError('Identity overlay differs')
 schema.write_text(text)
 seed=args.output/'03-reference-seed.sql';base[seed.name]=sha(seed);first=sorted(schools)[0]
 seed.write_text(seed.read_text().replace('UT-','SIM-')+f"\n-- Simulated inactive and old reference must still resolve: legacy has no filter.\nUPDATE SYS_B_UNIVERSITY SET ACTIVE='N',IS_OLD='Y' WHERE UNIVERSITY_ID='{first}';\n")
 for path in (schema,seed):manifest['artifacts'][path.name]=dict(path=path.name,sha256=sha(path),size=path.stat().st_size)
 manifest['offlineOverlay']=dict(identity=[101,3],collation='Chinese_Taiwan_Stroke_CI_AS',baseHashes=base,formalMetadata='NOT_VERIFIED',referenceMode='SIMULATED_SOURCE_DERIVED')
 manifest_path.write_text(json.dumps(manifest,ensure_ascii=False,indent=2)+'\n')
 save(args.output/'source-oracle.json',dict(endpoint=args.endpoint,database=args.database,contractSha256=sha(args.contract),profiles=profiles,schoolKeys={c:'SIM-'+c for c in schools},inactiveOldCode=first,formalSchema='NOT_VERIFIED',formalReference='NOT_RUN'))
 return dict(success=True,profiles=len(profiles),schools=len(schools),manifestSha256=sha(manifest_path),containerCreated=False)

def synthetic_negative(directory,raw,numeric):
 directory.mkdir();original=directory/'高教-synthetic-invalid.xlsx';normalized=directory/'normalized.xlsx';manifest=directory/'source.manifest.json'
 w=Workbook();s=w.active;s.title='工作表1';s.append(HEADERS);s.append(['113','0001','模擬','單位','0','0','0','0','0','0','0']);s.append(['113','0001','模擬','單位','0','0','0','0','0','0',raw]);w.save(original);w.close()
 if numeric:
  ns={'m':'http://schemas.openxmlformats.org/spreadsheetml/2006/main'}
  with zipfile.ZipFile(original) as z:parts={n:z.read(n) for n in z.namelist()}
  tree=ET.fromstring(parts['xl/worksheets/sheet1.xml']);cell=next(c for c in tree.findall('.//m:c',ns) if c.attrib['r']=='K3');cell.clear();cell.set('r','K3');cell.set('t','n');ET.SubElement(cell,'{'+ns['m']+'}v').text=raw
  parts['xl/worksheets/sheet1.xml']=ET.tostring(tree)
  with zipfile.ZipFile(original,'w',zipfile.ZIP_DEFLATED) as z:
   for name,data in parts.items():z.writestr(name,data)
 normalized.write_bytes(original.read_bytes());data=dict(sourcePath=str(original.resolve()),sourceSha256=sha(original),outputPath=str(normalized.resolve()),outputSha256=sha(normalized));save(manifest,data)
 return (dict(id=directory.name,sheet='工作表1',rows=2),manifest,data,[])

def replay(args):
 require_target(args);info=json.loads((args.bundle/'source-oracle.json').read_text());contract=yaml.safe_load(args.contract.read_text())
 if info['endpoint']!=args.endpoint or info['database']!=args.database or info['contractSha256']!=sha(args.contract) or args.output.exists():raise ValueError('Reviewed bundle target/hash or new output differs')
 args.output.mkdir(parents=True);sql=IsolatedSql(args)
 facts=sql.execute("SELECT DB_NAME() name,CONVERT(varchar(100),DATABASEPROPERTYEX(DB_NAME(),'Collation')) collation FOR JSON PATH",True)[0]
 if facts!=dict(name=args.database,collation='Chinese_Taiwan_Stroke_CI_AS') or sql.rows(TABLE) or sql.sequence()!=0:raise ValueError('Fresh isolated empty DB required')
 def schema_snapshot():
  return sql.execute(f"SELECT c.name,TYPE_NAME(c.user_type_id) type,c.max_length,c.precision,c.scale,c.is_nullable,c.is_identity,CONVERT(int,i.seed_value) seed,CONVERT(int,i.increment_value) increment,CONVERT(int,COLLATIONPROPERTY(c.collation_name,'CodePage')) codepage FROM sys.columns c LEFT JOIN sys.identity_columns i ON i.object_id=c.object_id AND i.column_id=c.column_id WHERE c.object_id=OBJECT_ID('dbo.{TABLE}') ORDER BY c.column_id FOR JSON PATH,INCLUDE_NULL_VALUES",True)
 schema=schema_snapshot()
 if len(schema)!=15:raise ValueError('Schema column count differs')
 for i,(got,want) in enumerate(zip(schema,contract['persistence']['columns'])):
  integer=want['sql_type']=='int'
  if got['name']!=want['name'] or got['type']!=want['sql_type'] or got['is_nullable']!=want['nullable'] or got['is_identity']!=(i==0) or got['max_length']!=(4 if integer else want['length']) or got['precision']!=(10 if integer else 0) or got['scale']!=0 or (not integer and got['codepage']!=950):raise ValueError('Schema metadata differs '+got['name'])
 if (schema[0]['seed'],schema[0]['increment'])!=(101,3):raise ValueError('Identity differs')
 save(args.output/'schema.json',dict(database=facts,columns=schema));refs=sql.refs();save(args.output/'reference-snapshot.json',refs)
 keys={r['UNIVERSITY_ID']:r['UNIVERSITY_KEY'] for r in refs['SYS_B_UNIVERSITY']}
 if keys!=info['schoolKeys'] or not any(r['UNIVERSITY_ID']==info['inactiveOldCode'] and r['ACTIVE']=='N' and r['IS_OLD']=='Y' for r in refs['SYS_B_UNIVERSITY']):raise ValueError('Simulated reference fixture differs')
 def unchanged_references():
  current=sql.refs()
  return all(current[t]==rows for t,rows in refs.items() if t!='SYS_SEQ')
 entries=[]
 for profile in info['profiles']:
  manifests=list((args.normalized/profile['id']).glob('*.manifest.json'))
  if len(manifests)!=1:raise ValueError('Exactly one manifest required')
  m=json.loads(manifests[0].read_text());original=source_rows(profile)
  if m['sourcePath']!=profile['path'] or m['sourceSha256']!=profile['sha256'] or not raw_parity(original,source_rows(dict(profile,path=m['outputPath'],sha256=m['outputSha256']))):raise ValueError('Raw original-normalized parity differs')
  expected=oracle(original,profile['path'],keys)
  if len(expected)!=profile['target_rows']:raise ValueError('Target count differs')
  entries.append((profile,manifests[0],m,expected))
 env=dict(os.environ,IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT='Test',IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING=sql.connection)
 windows={}
 def invoke(entry,label,target='mssql',success=True):
  artifact=(args.output/(label+'.artifact.json')).resolve();cmd=['dotnet',str(args.cli.resolve()),'research-authorization','import','--file',entry[2]['outputPath'],'--manifest',str(entry[1].resolve()),'--sheet',entry[0]['sheet'],'--target',target,'--format','json']
  if target=='json':cmd+=['--output',str(artifact)]
  start=datetime.now().replace(microsecond=0);proc=subprocess.run(cmd,cwd=args.settings.parent,env=env,capture_output=True,text=True,timeout=120);end=datetime.now().replace(microsecond=0);windows[label]=(start,end)
  save(args.output/(label+'.invocation.json'),dict(argv=cmd,exitCode=proc.returncode,start=start.isoformat(),end=end.isoformat()))
  for kind,text in [('stdout',proc.stdout),('stderr',proc.stderr)]:(args.output/(label+'.'+kind+'.txt')).write_text(text.replace(sql.password,'[REDACTED]'))
  result=json.loads(proc.stdout);save(args.output/(label+'.summary.json'),result)
  if result['success']!=success or proc.returncode!=(0 if success else 2):raise ValueError('Unexpected CLI result '+label+': '+str(result.get('issues')))
  if success and (result['sourceRowCount']!=entry[0]['rows'] or result['preparedRowCount']!=len(entry[3]) or result['persistence']['committedRowCount']!=(len(entry[3]) if target=='mssql' else 0) or result['warnings'] or [x['stage'] for x in result['stageTraces']]!=['ReadSource','Validate','ApplyBusinessRules','ShapeTarget','PrepareWrite','Commit','ProjectResult']):raise ValueError('CLI summary count/trace/warnings differs')
  return result,artifact
 def state():return dict(rows=sql.rows(TABLE),references=sql.refs())
 negatives=[];first=entries[0]
 ddl=re.search(r'CREATE TABLE \[dbo\]\.\[SIRD_RESEARCH_AUTHORIZATION_STATISTICS\][\s\S]+?\n\);',(args.bundle/'02-slice-target-schema.sql').read_text(),re.I).group(0)
 cases=[('name',f"EXEC sp_rename 'dbo.{TABLE}.TRX_USER_KEY','trx_user','COLUMN';",f"EXEC sp_rename 'dbo.{TABLE}.trx_user','TRX_USER_KEY','COLUMN';"),('nullable',f'ALTER TABLE dbo.{TABLE} ALTER COLUMN [COUNT] int NULL;',f'ALTER TABLE dbo.{TABLE} ALTER COLUMN [COUNT] int NOT NULL;'),('length',f'ALTER TABLE dbo.{TABLE} ALTER COLUMN REPRESENTATIVE_UNIT varchar(99) NULL;',f'ALTER TABLE dbo.{TABLE} ALTER COLUMN REPRESENTATIVE_UNIT varchar(100) NULL;'),('codepage',f'ALTER TABLE dbo.{TABLE} ALTER COLUMN REPRESENTATIVE_UNIT varchar(100) COLLATE Latin1_General_CI_AS NULL;',f'ALTER TABLE dbo.{TABLE} ALTER COLUMN REPRESENTATIVE_UNIT varchar(100) COLLATE Chinese_Taiwan_Stroke_CI_AS NULL;'),('identity',f'DROP TABLE dbo.{TABLE};'+ddl.replace(' IDENTITY(101,3)',''),f'DROP TABLE dbo.{TABLE};'+ddl)]
 for label,change,restore in cases:
  before=state();sql.execute(change);save(args.output/('schema-'+label+'-changed.json'),schema_snapshot())
  try:
   result,_=invoke(first,'schema-'+label,success=False)
   if not any(x['code']=='TargetSchemaMismatch' for x in result['issues']) or state()!=before:raise ValueError('Schema negative mutated DB')
   negatives.append(dict(case=label,code='TargetSchemaMismatch',noWrites=True))
  finally:sql.execute(restore)
  save(args.output/('schema-'+label+'-restored.json'),schema_snapshot())
  if schema_snapshot()!=schema:raise ValueError('Schema restore differs')
 save(args.output/'schema-negative.json',negatives)
 # Explicit sentinel is outside the source corpus and consumes business key 1 once.
 sql.execute(f"INSERT dbo.{TABLE} (RESEARCH_AUTH_KEY,RESEARCH_AUTH_SERIAL_KEY,DATA_SOURCE,YEAR,UNIVERSITY_KEY,INVESTIGATE,TYPE,[COUNT],HAVE_DATA,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,REPRESENTATIVE_UNIT) VALUES('000000000001',1,'FIXTURE',0,'-','ROC','PATENT',7,'Y','N','2000/01/01 00:00:00','Sentinel',1,NULL); UPDATE SYS_SEQ SET NOW_VALUE=1 WHERE ID='SEQ_RPT';")
 sequence_negatives=[]
 for label,value,code in [('missing',None,'SequenceMissing'),('negative',-1,'InvalidSequence'),('exhausted',2147483647,'SequenceExhausted')]:
  original_seq=sql.execute("SELECT * FROM SYS_SEQ WHERE ID='SEQ_RPT' FOR JSON PATH,INCLUDE_NULL_VALUES",True)
  sql.execute("DELETE SYS_SEQ WHERE ID='SEQ_RPT';" if value is None else f"UPDATE SYS_SEQ SET NOW_VALUE={value} WHERE ID='SEQ_RPT';")
  before=state();save(args.output/('sequence-'+label+'-before.json'),before)
  try:
   result,_=invoke(first,'sequence-'+label,success=False)
   after=state();save(args.output/('sequence-'+label+'-after.json'),after)
   if before!=after or not any(x['code']==code for x in result['issues']):raise ValueError('Sequence negative mutated DB')
   sequence_negatives.append(dict(case=label,code=code,noWrites=True))
  finally:
   if value is None:
    row=original_seq[0];columns=','.join('['+k+']' for k in row);values=','.join('NULL' if v is None else str(v) if isinstance(v,(int,Decimal)) else "N'"+str(v).replace("'","''")+"'" for v in row.values());sql.execute(f'INSERT SYS_SEQ ({columns}) VALUES ({values});')
   else:sql.execute("UPDATE SYS_SEQ SET NOW_VALUE=1 WHERE ID='SEQ_RPT';")
  if sql.execute("SELECT * FROM SYS_SEQ WHERE ID='SEQ_RPT' FOR JSON PATH,INCLUDE_NULL_VALUES",True)!=original_seq:raise ValueError('Sequence restore differs')
 save(args.output/'sequence-negative.json',sequence_negatives)
 invalid=[]
 for i,(raw,numeric) in enumerate([('  bad  ',False),('1.0000000000000001',True),('-0.00000000000000000000001',True),('2147483648',True),('-2147483649',False)]):
  entry=synthetic_negative(args.output/f'synthetic-negative-{i}',raw,numeric)
  for target in ['json','mssql']:
   label=f'invalid-{i}-{target}';before=state();save(args.output/(label+'-before.json'),before);result,artifact=invoke(entry,label,target,False);after=state();save(args.output/(label+'-after.json'),after)
   issue=next((x for x in result['issues'] if x['code']=='InvalidCount'),None)
   if before!=after or artifact.exists() or issue is None or (issue['sourceFile'],issue['sourceRow'],issue['sourceColumn'],issue['field'],issue['rawValue'])!=(entry[2]['sourcePath'],3,11,HEADERS[10],raw):raise ValueError('InvalidCount location/raw/no-write differs')
   invalid.append(dict(label=label,raw=raw,numeric=numeric,exitCode=2,structuredLocation=True,noWrites=True,fixture='SYNTHETIC_NEGATIVE_NOT_FORMAL'))
 save(args.output/'invalid-count-negative.json',invalid)
 records=[]
 for entry in entries:
  label=entry[0]['id']+'-json';before=state();save(args.output/(label+'-before.json'),before);_,path=invoke(entry,label,'json');after=state();save(args.output/(label+'-after.json'),after)
  checked=compare(json.loads(path.read_text())['writePlan']['Rows'],entry[3],0,True)
  if before!=after:raise ValueError('JSON modified database')
  stamp=datetime.strptime(checked['clock'],'%Y/%m/%d %H:%M:%S')
  if not windows[label][0]<=stamp<=windows[label][1]:raise ValueError('JSON clock outside invocation')
 def import_round(entry,label):
  before=sql.rows(TABLE);start=sql.sequence();identity=sql.identity(TABLE);invoke(entry,label);after=sql.rows(TABLE);lookup={r['RPT_SEQ']:r for r in after}
  if len(lookup)!=len(after) or any(lookup.get(r['RPT_SEQ'])!=r for r in before):raise ValueError('Existing row mutated')
  old={r['RPT_SEQ'] for r in before};batch=[r for r in after if r['RPT_SEQ'] not in old];checked=compare(batch,entry[3],start)
  if sql.sequence()!=start+len(batch) or [r['RPT_SEQ'] for r in batch]!=[identity+3*(i+1) for i in range(len(batch))] or not unchanged_references():raise ValueError('Identity/sequence/reference mutation differs')
  stamp=datetime.strptime(checked['clock'],'%Y/%m/%d %H:%M:%S')
  if not windows[label][0]<=stamp<=windows[label][1]:raise ValueError('SQL clock outside invocation')
  save(args.output/(label+'.rows.json'),batch);record=dict(label=label,sourceRows=entry[0]['rows'],sourceSha256=entry[0]['sha256'],**checked,sequenceBefore=start,sequenceAfter=sql.sequence(),all15ColumnsCompared=True,existingRowsUnchanged=True);records.append(record)
 for round_number in [1,2]:
  for entry in entries:import_round(entry,f"round{round_number}-{entry[0]['id']}")
 before=state();identity=sql.identity(TABLE);save(args.output/'rollback-before.json',before);constraint='CK_RESEARCH3_ROLLBACK'
 sql.execute(f"ALTER TABLE dbo.{TABLE} WITH NOCHECK ADD CONSTRAINT {constraint} CHECK(TYPE <> 'NEW_ITEM');")
 try:
  result,_=invoke(first,'rollback-bulk',success=False);after=state();save(args.output/'rollback-failed.json',after)
  if after!=before or not any(constraint in x['message'] or '547' in x['message'] for x in result['issues']) or [x['stage'] for x in result['stageTraces']]!=['ReadSource','Validate','ApplyBusinessRules','ShapeTarget','PrepareWrite']:raise ValueError('Expected bulk rollback not observed')
  identity_after=sql.identity(TABLE)
  if identity_after<=identity:raise ValueError('No evidence bulk allocation preceded CHECK failure')
 finally:sql.execute(f'ALTER TABLE dbo.{TABLE} DROP CONSTRAINT {constraint};')
 save(args.output/'rollback-cleanup.json',state())
 if state()!=before or schema_snapshot()!=schema:raise ValueError('Rollback cleanup differs')
 import_round(first,'retry-after-bulk-failure')
 final=sql.rows(TABLE);save(args.output/'final-rows.json',final);save(args.output/'final-references.json',sql.refs())
 if len(final)!=1+2*sum(len(e[3]) for e in entries)+len(first[3]) or sql.sequence()!=len(final) or not unchanged_references():raise ValueError('Final totals/reference differ')
 if any(sha(p['path'])!=p['sha256'] for p in info['profiles']):raise ValueError('Original source changed')
 receipt=dict(success=True,endpoint=args.endpoint,database=args.database,containerId=sql.container,sourceProfiles=len(entries),sourceRowsPerRound=sum(e[0]['rows'] for e in entries),replays=records,finalRows=len(final),finalSequence=sql.sequence(),rollback=dict(success=True,identityBefore=identity,identityAfterFailure=identity_after,rowsAndSequenceRestored=True,retry=True),schemaNegatives=negatives,sequenceNegatives=sequence_negatives,invalidCountNegatives=invalid,referenceUnchangedExceptAllocatedSequence=True,sourceHashesUnchanged=True,formalSchema='NOT_VERIFIED',formalReference='NOT_RUN',referenceMode='SIMULATED_SOURCE_DERIVED')
 save(args.output/'receipt.json',receipt);return dict(success=True,finalRows=len(final),receiptSha256=sha(args.output/'receipt.json'))

if __name__=='__main__':
 parser=argparse.ArgumentParser();parser.add_argument('action',choices=['render','normalize','replay'])
 for name in ['contract','bundle','output','normalized','settings','cli']:parser.add_argument('--'+name,type=Path,required=name=='output')
 for name in ['endpoint','database','container']:parser.add_argument('--'+name)
 args=parser.parse_args();print(json.dumps({'render':render,'normalize':normalize,'replay':replay}[args.action](args),ensure_ascii=False))
