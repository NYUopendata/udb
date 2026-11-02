"""Independent raw-workbook and snapshot oracle for the research-7 isolated replay."""
import argparse
import hashlib
import json
import os
import re
import subprocess
import sys
from decimal import Decimal
from datetime import datetime
from pathlib import Path
from openpyxl import Workbook, load_workbook
import yaml

TABLES=['sird_spin_out_and_cooperative_info','sird_spin_out_and_cooperative_employees']
HEADERS=['年度','學校代碼','學校名稱','合作企業新事業部門總數','合作企業新事業部門回饋學校之總金額','專任教師兼職','專任教師借調','在學學生','畢業學生']
KINDS=['part-time','secondment','undergraduate','graduate']

def sha(path):return hashlib.sha256(Path(path).read_bytes()).hexdigest()
def save(path,value):
    with Path(path).open('x',encoding='utf-8') as f:json.dump(value,f,ensure_ascii=False,indent=2,default=str);f.write('\n')
def source_rows(profile):
    path=Path(profile['path'])
    if sha(path)!=profile['sha256']:raise ValueError('Source hash mismatch')
    w=load_workbook(path,read_only=False,data_only=False)
    try:
        s=w[profile['sheet']]
        if s.merged_cells.ranges:raise ValueError('Merged profile unsupported')
        matrix=[]
        for cells in s.rows:
            if all(c.value is None for c in cells):break
            if len(cells)!=9 or any(c.data_type in ('f','e','b','d') or c.is_date or c.number_format not in ('General','@') for c in cells):raise ValueError('Unsupported source representation')
            matrix.append(['' if c.value is None else str(c.value).strip() for c in cells])
        if not matrix or matrix[0]!=HEADERS:raise ValueError('Headers differ')
        if len(matrix)-1!=profile['rows']:raise ValueError('Source row count differs')
        return matrix[1:]
    finally:w.close()
def origin(path):
    value='MOE'
    for pattern,target in [('教.*育.*部','MOE'),('高.*教','HEDB'),('技.*專','TVEDB'),('統.*計.*處','STAT'),('會.*計.*處','ACCOUNTING')]:
        if re.search(pattern,str(path)):value=target
    return value

def oracle(rows,path,snapshot):
    source=origin(path);companies=[]
    for r in rows:
        code=r[1].zfill(4);school=next((s for s in snapshot if s['UniversityId']==code),None)
        if school is None:raise ValueError('Missing source reference '+code)
        companies.append(dict(year=int(r[0]),code=school['UniversityId'],key=school['UniversityKey'],count=int(r[3]),investment=Decimal(0),feedback_fund=Decimal(r[4]),employees=[int(x) for x in r[5:]],zero=False))
    for school in snapshot:
        eligible=(school['EducationSystem']!='技專校院') if source=='HEDB' else (school['EducationSystem']=='技專校院')
        if eligible and not any(c['code']==school['UniversityId'] for c in companies):
            first=next(s for s in snapshot if s['UniversityId']==school['UniversityId'])
            companies.append(dict(year=113,code=first['UniversityId'],key=first['UniversityKey'],count=0,investment=Decimal(0),feedback_fund=Decimal(0),employees=[0]*4,zero=True))
    main=[];children=[]
    for c in companies:
        ident=f"{c['year']}-MOE-r6-{c['code']}-2"
        main.append(dict(serial_number=1,year=c['year'],id=ident,data_source=source,university_key=c['key'],category=2,count=c['count'],investment=c['investment'],feedback_fund=c['feedback_fund'],active='N',trx_user='Robot',trx_user_serial_key=1))
        children.extend(dict(serial_number=1,info_id=ident,employees=k,count=n,active='N',trx_user='Robot',trx_user_serial_key=1) for k,n in zip(KINDS,c['employees']))
    return main,children,dict(sourceRows=len(rows),zeroFillRows=sum(c['zero'] for c in companies),dataSource=source)

def require_target(args):
    if not re.fullmatch(r'127\.0\.0\.1,\d+',args.endpoint) or not re.fullmatch(r'IPWEB_[A-Za-z0-9_]+',args.database):raise ValueError('Explicit isolated endpoint/database required')

def render(args):
    require_target(args);c=yaml.safe_load(args.contract.read_text())
    if c['id']!='research.cooperative' or args.output.exists():raise ValueError('Wrong contract or non-new bundle')
    args.output.mkdir(parents=True);ref=args.output/'simulated-reference';ref.mkdir();schools={};profiles=[]
    for i,profile in enumerate(c['source']['profiles']):
        p=dict(profile,id=f'p{i:02d}');rows=source_rows(p)
        for r in rows:
            code=r[1].zfill(4);system='技專校院' if '技專' in p['path'] else '一般大學'
            if code in schools and schools[code]!=system:raise ValueError('Cross-system ambiguity')
            schools[code]=system
        profiles.append(p)
    schools.update({'9H01':'一般大學','9T01':'技專校院','9N01':'UNMAPPED','9X01':'一般大學'})
    w=Workbook();s=w.active;s.title='學校清單';s.append(['序號','設立別','學校類型','學校代碼','學校名稱'])
    for i,(code,system) in enumerate(sorted(schools.items()),1):s.append([i,'公立',system,code,'模擬學校'+code])
    w.save(ref/'explicit-simulated-cohort.xlsx');w.close()
    command=[sys.executable,str(Path(__file__).with_name('bootstrap_acceptance_db.py')),'render','--slice-contract',str(args.contract.resolve()),'--output-dir',str(args.output.resolve()),'--database',args.database,'--university-source-dir',str(ref.resolve()),'--period','113/1=PERIOD-113-1']
    for table in TABLES:command+=['--target-table',table.upper()]
    result=subprocess.run(command,capture_output=True,text=True)
    if result.returncode:raise ValueError('Shared renderer failed: '+result.stdout[-1000:]+result.stderr[-1000:])
    manifest_path=args.output/'bootstrap-summary.json';manifest=json.loads(manifest_path.read_text());base_hashes={}
    schema=args.output/'02-slice-target-schema.sql';base_hashes[schema.name]=sha(schema);text=schema.read_text()
    for table,seed,step in [(TABLES[0],101,3),(TABLES[1],1001,7)]:
        pattern=r'(CREATE TABLE \[dbo\]\.\['+table+r'\] \(\s*\[rpt_seq\] INT)( NOT NULL)'
        text,count=re.subn(pattern,rf'\1 IDENTITY({seed},{step})\2',text,flags=re.I)
        if count!=1:raise ValueError('Identity overlay did not target exactly one table')
    schema.write_text(text)
    seed=args.output/'03-reference-seed.sql';base_hashes[seed.name]=sha(seed);text=seed.read_text().replace("UT-","SIM-")
    first=sorted(k for k in schools if not k.startswith('9'))[0]
    text+=f"\n-- Explicit simulated cohort boundaries; no formal authority.\nUPDATE SYS_B_UNIVERSITY SET IS_OLD='Y' WHERE UNIVERSITY_ID='{first}';\nUPDATE OPENDATA_B_SBRD_UNIVERSITY_MTL SET UNIVERSITY_STATE='Closed' WHERE STAT_UNIVERSITY_ID='{first}';\nUPDATE SYS_B_UNIVERSITY SET ACTIVE='N' WHERE UNIVERSITY_ID='9X01';\nINSERT INTO OPENDATA_B_SBRD_UNIVERSITY_MTL SELECT * FROM OPENDATA_B_SBRD_UNIVERSITY_MTL WHERE STAT_UNIVERSITY_ID='9H01';\n"
    seed.write_text(text)
    for path in [schema,seed]:manifest['artifacts'][path.name]=dict(path=path.name,sha256=sha(path),size=path.stat().st_size)
    manifest['offlineOverlay']=dict(identity={TABLES[0]:[101,3],TABLES[1]:[1001,7]},collation='Chinese_Taiwan_Stroke_CI_AS',baseHashes=base_hashes,formalMetadata='NOT_VERIFIED',referenceMode='SIMULATED_SOURCE_UNION_PLUS_BOUNDARIES')
    manifest_path.write_text(json.dumps(manifest,ensure_ascii=False,indent=2)+'\n')
    save(args.output/'source-oracle.json',dict(endpoint=args.endpoint,database=args.database,profiles=profiles,sourceSchoolCount=len(schools)-4,fixtureSchoolCount=len(schools),oldNonCurrentCode=first,classification=schools,formalReference='NOT_RUN',formalSchema='NOT_VERIFIED',contractSha256=sha(args.contract)))
    return dict(success=True,profiles=len(profiles),sourceRows=sum(p['rows'] for p in profiles),schools=len(schools),containerCreated=False,manifestSha256=sha(manifest_path))

def normalize(args):
    oracle_info=json.loads((args.bundle/'source-oracle.json').read_text());config=args.output/'config.json';args.output.mkdir(parents=True,exist_ok=False)
    mappings=[]
    for i,(name,sheet) in enumerate(sorted({(Path(p['path']).name,p['sheet']) for p in oracle_info['profiles']})):
        mappings.append(dict(id=f'research7-{i}',fileNamePattern='^'+re.escape(name)+'$',sheetName=sheet,target=dict(titleZh='研7 學校合作企業新事業部門',legacyForm='FrmSirdSpinOutAndCooperativeInfo.cs',table=TABLES[0]),output=dict(fileNamePrefix='研究',reportName='研7-學校合作企業新事業部門'),sourceHeaders=[HEADERS],headers=HEADERS,stopBefore=[],dataRowPolicy=dict(allowedTransforms=[])))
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
    def both(self):return [self.rows(t) for t in TABLES]
    def identity(self,table):return int(self.execute(f"SELECT COALESCE(IDENT_CURRENT('dbo.{table}'),0) value FOR JSON PATH",True)[0]['value'])
    def refs(self):
        return {table:self.execute(f'SELECT * FROM dbo.[{table}] FOR JSON PATH,INCLUDE_NULL_VALUES',True) for table in ['SYS_B_UNIVERSITY','SSYS_COMBOBOX_LIST','OPENDATA_B_SBRD_UNIVERSITY_MTL','SYS_SEQ','SYS_B_PERIOD','SYS_RPT_MST','SYS_SYSTEM_DET']}

def snapshot_from_references(refs):
    result=[]
    for u in sorted(refs['SYS_B_UNIVERSITY'],key=lambda u:u['UNIVERSITY_ID']):
        if u['ACTIVE']!='Y':continue
        builds=[c for c in refs['SSYS_COMBOBOX_LIST'] if c['DATA_TYPE']=='build_type' and c['DATA_ID']==u['UNIVERSITY_KIND']] or [None]
        systems=[c for c in refs['SSYS_COMBOBOX_LIST'] if c['DATA_TYPE']=='university_type' and c['DATA_ID']==u['UNIVERSITY_TYPE']] or [None]
        states=[m for m in refs['OPENDATA_B_SBRD_UNIVERSITY_MTL'] if m['STAT_UNIVERSITY_ID']==u['UNIVERSITY_ID']] or [None]
        for b in builds:
            for s in systems:
                for m in states:result.append(dict(UniversityId=u['UNIVERSITY_ID'],UniversityKey=u['UNIVERSITY_KEY'],UniversityName=u['UNIVERSITY_NAME'],EducationSystem=s['DATA_NAME'] if s else None,BuildType=b['DATA_NAME'] if b else None,IsOld=u['IS_OLD']=='Y',State=m['UNIVERSITY_STATE'] if m else None))
    return result

def compare(actual,expected,json_mode=False,seed=101,step=3):
    if len(actual)!=len(expected):raise ValueError('Row count differs')
    times=set()
    for got,want in zip(actual,expected):
        if set(got)!=set(want)|{'rpt_seq','trx_date'}:raise ValueError('Exact column set differs')
        for field,value in want.items():
            if got[field]!=value:raise ValueError(f'Value differs at {field}: {got[field]} != {value}')
        if json_mode:
            if got['rpt_seq']!=0:raise ValueError('JSON identity placeholder differs')
        elif got['rpt_seq']<seed or (got['rpt_seq']-seed)%step:raise ValueError('DB identity progression differs')
        if not re.fullmatch(r'\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}',got['trx_date']):raise ValueError('Date format differs')
        times.add(got['trx_date'])
    if len(times)>1:raise ValueError('Batch clock differs')
    numeric={field:sum((r[field] for r in actual),Decimal(0)) for field in ['count','investment','feedback_fund'] if actual and field in actual[0]}
    if any(value!=sum((r[field] for r in expected),Decimal(0)) for field,value in numeric.items()):raise ValueError('Numeric sum differs')
    employee_sums={kind:sum((r['count'] for r in actual if r.get('employees')==kind),Decimal(0)) for kind in KINDS} if actual and 'employees' in actual[0] else {}
    if any(value!=sum((r['count'] for r in expected if r.get('employees')==kind),Decimal(0)) for kind,value in employee_sums.items()):raise ValueError('Employee numeric sum differs')
    return dict(rows=len(actual),sums=numeric,employeeSums=employee_sums,clock=next(iter(times),None))

def replay(args):
    require_target(args);info=json.loads((args.bundle/'source-oracle.json').read_text());contract=yaml.safe_load(args.contract.read_text())
    if info['endpoint']!=args.endpoint or info['database']!=args.database or info['contractSha256']!=sha(args.contract):raise ValueError('Reviewed bundle target/contract differs')
    if args.output.exists():raise ValueError('New replay directory required')
    args.output.mkdir(parents=True);sql=IsolatedSql(args)
    facts=sql.execute("SELECT DB_NAME() name,CONVERT(varchar(100),DATABASEPROPERTYEX(DB_NAME(),'Collation')) collation FOR JSON PATH",True)[0]
    if facts!=dict(name=args.database,collation='Chinese_Taiwan_Stroke_CI_AS'):raise ValueError('DB/collation gate failed')
    if any(sql.both()):raise ValueError('Initial target tables must be empty')
    schemas={}
    for table,key,seed,step in [(TABLES[0],'main_columns',101,3),(TABLES[1],'employee_columns',1001,7)]:
        cols=sql.execute(f"SELECT c.name,TYPE_NAME(c.user_type_id) type,c.max_length,c.precision,c.scale,c.is_nullable,c.is_identity,CONVERT(int,i.seed_value) seed,CONVERT(int,i.increment_value) increment,CONVERT(int,COLLATIONPROPERTY(c.collation_name,'CodePage')) codepage FROM sys.columns c LEFT JOIN sys.identity_columns i ON i.object_id=c.object_id AND i.column_id=c.column_id WHERE c.object_id=OBJECT_ID('dbo.{table}') ORDER BY c.column_id FOR JSON PATH,INCLUDE_NULL_VALUES",True)
        if len(cols)!=len(contract['persistence'][key]):raise ValueError('Schema column count differs')
        for i,(got,want) in enumerate(zip(cols,contract['persistence'][key])):
            if got['name']!=want['name'] or got['type']!=want['sql_type'] or got['is_nullable']!=want['nullable'] or got['is_identity']!=(i==0):raise ValueError('Schema name/type/nullability/identity differs')
            if want['sql_type']=='varchar' and (got['max_length']!=want['length'] or got['codepage']!=950):raise ValueError('Text schema differs')
            if want['sql_type']=='decimal' and (got['precision']!=15 or got['scale']!=2):raise ValueError('Decimal schema differs')
        if (cols[0]['seed'],cols[0]['increment'])!=(seed,step):raise ValueError('Identity metadata differs')
        schemas[table]=cols
    save(args.output/'schema.json',dict(database=facts,columns=schemas))
    references=sql.refs();snapshot=snapshot_from_references(references);save(args.output/'reference-snapshot.json',references);save(args.output/'resolved-oracle-snapshot.json',snapshot)
    if len(references['SYS_B_UNIVERSITY'])!=info['fixtureSchoolCount'] or any(s['UniversityId']=='9X01' for s in snapshot) or not any(s['IsOld'] and s['State']=='Closed' for s in snapshot) or sum(s['UniversityId']=='9H01' for s in snapshot)!=2:raise ValueError('Reference boundary fixture differs')
    entries=[]
    for p in info['profiles']:
        manifests=list((args.normalized/p['id']).glob('*.manifest.json'))
        if len(manifests)!=1:raise ValueError('Expected one normalized manifest')
        manifest=json.loads(manifests[0].read_text());rows=source_rows(p)
        if manifest['sourceSha256']!=p['sha256'] or manifest['sourcePath']!=p['path']:raise ValueError('Manifest source identity differs')
        normalized=dict(p,path=manifest['outputPath'],sha256=manifest['outputSha256'])
        if source_rows(normalized)!=rows:raise ValueError('Normalized original-cell parity differs')
        main,child,counts=oracle(rows,p['path'],snapshot);entries.append((p,manifests[0],manifest,main,child,counts))
    env=dict(os.environ,IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT='Test',IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING=sql.connection)
    def schema_snapshot():
        return {t:sql.execute(f"SELECT c.name,TYPE_NAME(c.user_type_id) type,c.max_length,c.precision,c.scale,c.is_nullable,c.is_identity,CONVERT(int,i.seed_value) seed,CONVERT(int,i.increment_value) increment,CONVERT(int,COLLATIONPROPERTY(c.collation_name,'CodePage')) codepage FROM sys.columns c LEFT JOIN sys.identity_columns i ON i.object_id=c.object_id AND i.column_id=c.column_id WHERE c.object_id=OBJECT_ID('dbo.{t}') ORDER BY c.column_id FOR JSON PATH,INCLUDE_NULL_VALUES",True) for t in TABLES}
    windows={}
    def invoke(entry,label,target='mssql',success=True):
        output=(args.output/(label+'.json')).resolve()
        cmd=['dotnet',str(args.cli.resolve()),'cooperative','import','--file',entry[2]['outputPath'],'--manifest',str(entry[1].resolve()),'--sheet',entry[0]['sheet'],'--target',target,'--format','json']
        if target=='json':cmd+=['--output',str(output)]
        start=datetime.now().replace(microsecond=0)
        proc=subprocess.run(cmd,cwd=args.settings.parent,env=env,capture_output=True,text=True,timeout=120)
        end=datetime.now().replace(microsecond=0);windows[label]=(start,end)
        save(args.output/(label+'.invocation.json'),dict(argv=cmd,exitCode=proc.returncode,start=start.isoformat(),end=end.isoformat()))
        for kind,text in [('stdout',proc.stdout),('stderr',proc.stderr)]:
            (args.output/(label+'.'+kind+'.txt')).write_text(text.replace(sql.password,'[REDACTED]'))
        try:summary=json.loads(proc.stdout,parse_float=Decimal)
        except Exception as ex:raise ValueError('CLI summary invalid: '+label) from ex
        save(args.output/(label+'.summary.json'),summary)
        if summary['success']!=success or proc.returncode!=(0 if success else 2):raise ValueError('Unexpected CLI outcome '+label+': '+str(summary.get('issues')))
        if success and (summary['sourceRowCount']!=entry[0]['rows'] or summary['preparedRowCount']!=len(entry[3])+len(entry[4]) or summary['persistence']['committedRowCount']!=(len(entry[3])+len(entry[4]) if target=='mssql' else 0)):raise ValueError('CLI source/prepared/committed counts differ')
        if success and summary['warnings']:raise ValueError('Actual corpus should have no count/money warnings')
        if success and [t['stage'] for t in summary['stageTraces']]!=['ReadSource','Validate','ApplyBusinessRules','ShapeTarget','PrepareWrite','Commit','ProjectResult']:raise ValueError('Actual stage trace differs')
        return summary,output
    negatives=[];first=entries[0]
    cases=[('audit_name',f"EXEC sp_rename 'dbo.{TABLES[0]}.trx_user','trx_user_key','COLUMN';",f"EXEC sp_rename 'dbo.{TABLES[0]}.trx_user_key','trx_user','COLUMN';"),('nullable',f'ALTER TABLE dbo.{TABLES[0]} ALTER COLUMN investment decimal(15,2) NULL;',f'ALTER TABLE dbo.{TABLES[0]} ALTER COLUMN investment decimal(15,2) NOT NULL;'),('precision',f'ALTER TABLE dbo.{TABLES[0]} ALTER COLUMN investment decimal(16,2) NOT NULL;',f'ALTER TABLE dbo.{TABLES[0]} ALTER COLUMN investment decimal(15,2) NOT NULL;'),('scale',f'ALTER TABLE dbo.{TABLES[0]} ALTER COLUMN investment decimal(15,3) NOT NULL;',f'ALTER TABLE dbo.{TABLES[0]} ALTER COLUMN investment decimal(15,2) NOT NULL;')]
    schema_text=(args.bundle/'02-slice-target-schema.sql').read_text();main_ddl=re.search(r'CREATE TABLE \[dbo\]\.\[SIRD_SPIN_OUT_AND_COOPERATIVE_INFO\][\s\S]+?\n\);',schema_text,re.I).group(0)
    cases.append(('identity',f'DROP TABLE dbo.{TABLES[0]};\n'+main_ddl.replace(' IDENTITY(101,3)',''),f'DROP TABLE dbo.{TABLES[0]};\n'+main_ddl))
    for label,change,restore in cases:
        sql.execute(change)
        save(args.output/('schema-'+label+'-changed.json'),schema_snapshot())
        try:
            summary,_=invoke(first,'schema-'+label,success=False)
            if not any(i['code']=='TargetSchemaMismatch' for i in summary['issues']) or any(sql.both()):raise ValueError('Schema guard failed to prevent writes')
            negatives.append(dict(case=label,code='TargetSchemaMismatch',rowsAfter=[0,0]))
        finally:sql.execute(restore)
        restored=schema_snapshot();save(args.output/('schema-'+label+'-restored.json'),restored)
        if restored!=schemas or sql.refs()!=references:raise ValueError('Schema negative did not restore schema/reference exactly')
    save(args.output/'schema-negative.json',negatives)
    # Sentinel is explicitly outside import corpus; it witnesses preservation in every replay.
    sql.execute(f"INSERT dbo.{TABLES[0]} (serial_number,year,id,data_source,university_key,category,count,investment,feedback_fund,active,trx_date,trx_user,trx_user_serial_key) VALUES(1,100,'sentinel','fixture','SIM-SENT',1,7,8.25,9.75,'N','2026/10/05 00:00:00','Sentinel',1); INSERT dbo.{TABLES[1]} (serial_number,info_id,employees,count,active,trx_date,trx_user,trx_user_serial_key) VALUES(1,'sentinel','graduate',11,'N','2026/10/05 00:00:00','Sentinel',1);")
    records=[]
    for entry in entries:
        before_json=dict(tables=sql.both(),references=sql.refs());save(args.output/(entry[0]['id']+'-json-before.json'),before_json)
        summary,output=invoke(entry,entry[0]['id']+'-json','json')
        after_json=dict(tables=sql.both(),references=sql.refs());save(args.output/(entry[0]['id']+'-json-after.json'),after_json)
        if before_json!=after_json:raise ValueError('JSON path mutated database')
        artifact=json.loads(output.read_text(),parse_float=Decimal)['writePlan']
        a=compare(artifact['Main'],entry[3],True);b=compare(artifact['Employees'],entry[4],True,1001,7)
        if a['clock']!=b['clock']:raise ValueError('JSON main/child clocks differ')
        stamp=datetime.strptime(a['clock'],'%Y/%m/%d %H:%M:%S');start,end=windows[entry[0]['id']+'-json']
        if not start<=stamp<=end:raise ValueError('JSON audit time outside invocation window')
    def import_round(entry,label):
        before=sql.both();identity_before=[sql.identity(t) for t in TABLES];summary,_=invoke(entry,label);after=sql.both();result=[]
        for index,(old,now,expected,seed,step) in enumerate(zip(before,after,[entry[3],entry[4]],[101,1001],[3,7])):
            lookup={r['rpt_seq']:r for r in now}
            if any(lookup.get(r['rpt_seq'])!=r for r in old):raise ValueError('Existing row changed')
            old_ids={r['rpt_seq'] for r in old};batch=[r for r in now if r['rpt_seq'] not in old_ids]
            checked=compare(batch,expected,False,seed,step)
            if [r['rpt_seq'] for r in batch]!=[identity_before[index]+step*(n+1) for n in range(len(batch))]:raise ValueError('Identity order or append offset differs')
            result.append(checked);save(args.output/(label+f'.table{index}.json'),batch)
        if result[0]['clock']!=result[1]['clock']:raise ValueError('Main/child batch clock differs')
        stamp=datetime.strptime(result[0]['clock'],'%Y/%m/%d %H:%M:%S');start,end=windows[label]
        if not start<=stamp<=end:raise ValueError('SQL audit time outside invocation window')
        if summary['preparedRowCount']!=len(entry[3])+len(entry[4]) or summary['persistence']['committedRowCount']!=summary['preparedRowCount']:raise ValueError('Summary counts differ')
        if sql.refs()!=references:raise ValueError('References or SYS_SEQ changed')
        records.append(dict(label=label,**entry[5],tables=result))
    for round_number in [1,2]:
        for entry in entries:import_round(entry,f"round{round_number}-{entry[0]['id']}")
    before=sql.both();identities_before=[sql.identity(t) for t in TABLES]
    save(args.output/'rollback-before.json',dict(tables=before,references=sql.refs(),identities=identities_before))
    sql.execute(f"ALTER TABLE dbo.{TABLES[1]} WITH NOCHECK ADD CONSTRAINT CK_RESEARCH7_ROLLBACK CHECK(employees <> 'part-time');")
    try:
        failed,_=invoke(first,'rollback-child',success=False)
        if not any('CK_RESEARCH7_ROLLBACK' in issue['message'] or '547' in issue['message'] for issue in failed['issues']):raise ValueError('Failure was not the injected child CHECK')
        if [t['stage'] for t in failed['stageTraces']]!=['ReadSource','Validate','ApplyBusinessRules','ShapeTarget','PrepareWrite']:raise ValueError('Failure did not occur at Commit after first five stages')
        if sql.both()!=before or sql.refs()!=references:raise ValueError('Rollback changed old rows or references')
        save(args.output/'rollback-failed.json',dict(tables=sql.both(),references=sql.refs(),issues=failed['issues']))
        identities_after=[sql.identity(t) for t in TABLES]
        if identities_after[0]<=identities_before[0]:raise ValueError('No evidence that parent bulk executed before child failure')
    finally:sql.execute(f'ALTER TABLE dbo.{TABLES[1]} DROP CONSTRAINT CK_RESEARCH7_ROLLBACK;')
    save(args.output/'rollback-cleanup.json',dict(tables=sql.both(),references=sql.refs(),schema=schema_snapshot()))
    if sql.both()!=before or sql.refs()!=references or schema_snapshot()!=schemas:raise ValueError('Rollback cleanup changed baseline')
    import_round(first,'retry-after-child-failure')
    for p in info['profiles']:
        if sha(p['path'])!=p['sha256']:raise ValueError('Original source changed')
    final=sql.both();save(args.output/'final-main.json',final[0]);save(args.output/'final-employees.json',final[1]);save(args.output/'final-references.json',sql.refs())
    totals=[1+2*sum(len(e[3+i]) for e in entries)+len(first[3+i]) for i in range(2)]
    if [len(x) for x in final]!=totals or sql.refs()!=references:raise ValueError('Unexpected final rows or reference mutation')
    receipt=dict(success=True,database=args.database,endpoint=args.endpoint,containerId=sql.container,sourceProfiles=len(info['profiles']),sourceRowsPerRound=sum(p['rows'] for p in info['profiles']),replays=records,finalRows=[len(x) for x in final],rollback=dict(success=True,parentIdentityBefore=identities_before[0],parentIdentityAfterFailure=identities_after[0],retry=True),schemaNegative=negatives,referenceUnchanged=True,sourceHashesUnchanged=True,formalReference='NOT_RUN',formalSchema='NOT_VERIFIED')
    save(args.output/'receipt.json',receipt);return dict(success=True,finalRows=receipt['finalRows'],replays=len(records),receiptSha256=sha(args.output/'receipt.json'))

if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('action',choices=['render','normalize','replay'])
    for name in ['contract','bundle','output','normalized','settings','cli']:p.add_argument('--'+name,type=Path,required=name=='output')
    for name in ['endpoint','database','container']:p.add_argument('--'+name)
    args=p.parse_args();print(json.dumps({'render':render,'normalize':normalize,'replay':replay}[args.action](args),ensure_ascii=False))
