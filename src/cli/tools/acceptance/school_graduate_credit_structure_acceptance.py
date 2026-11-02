"""Independent physical-cell oracle and offline school 3 acceptance runner."""
import argparse, hashlib, json, os, re, subprocess, sys, zipfile
from pathlib import Path
from decimal import Decimal, ROUND_HALF_UP
from datetime import datetime
from xml.etree import ElementTree as ET
from openpyxl import Workbook

TABLE = 'SIRD_GRADUATE_CREDIT_STRUCTURE'
COLUMNS = ['RPT_SEQ','CREDIT_STRUCTURE_KEY','CREDIT_STRUCTURE_SERIAL_KEY','RPT_MST_KEY','DATA_SOURCE','UNIVERSITY_KEY','COLLAGE_NAME','ISCED_ID','DEPARTMENT_ID','DEPARTMENT_NAME','SYSTEM_ID','CLASS','SUBJECT_TYPE','CREDITS','HAVE_DATA','ACTIVE','TRX_DATE','TRX_USER_KEY','TRX_USER_SERIAL_KEY','AREA_ID']
JSON_COLUMNS = ['RPT_SEQ','CREDIT_STRUCTURE_KEY','CREDIT_STRUCTURE_SERIAL_KEY','YEAR','DATA_SOURCE','UNIVERSITY_KEY','COLLAGE_NAME','ISCED_ID','DEPARTMENT_ID','DEPARTMENT_NAME','SYSTEM_ID','CLASS','SUBJECT_TYPE','CREDITS','HAVE_DATA','ACTIVE','TRX_DATE','TRX_USER_KEY','TRX_USER_SERIAL_KEY','AREA_ID']
PLAN_NAMES = ['RptSeq','CreditStructureKey','CreditStructureSerialKey','Year','DataSource','UniversityKey','CollageName','IscedId','DepartmentId','DepartmentName','SystemId','Class','SubjectType','Credits','HaveData','Active','TrxDate','TrxUserKey','TrxUserSerialKey','AreaId']
ROOT = Path(__file__).resolve().parents[4]
DEFAULT_FACTS = ROOT/'src/cli/docs/school/report-migration/graduate-credit-structure/source-facts.json'

def sha(p): return hashlib.sha256(Path(p).read_bytes()).hexdigest()
def save(p, value):
    with Path(p).open('x', encoding='utf-8') as f:
        json.dump(value, f, ensure_ascii=False, indent=2, default=str); f.write('\n')
def target(args):
    if not re.fullmatch(r'127\.0\.0\.1,\d+',args.endpoint or '') or not re.fullmatch(r'IPWEB_SCHOOL3_[A-Z0-9_]+',args.database or ''):
        raise ValueError('Explicit school3 loopback endpoint and database required')

CREDIT_MAPPING = {'畢業專業學分數必修': ('Profession', 'Compulsory'), '畢業專業學分數選修': ('Profession', 'Elective'), '畢業通識/共同學分數必修': ('Common', 'Compulsory'), '畢業通識/共同學分數選修': ('Common', 'Elective'), '畢業實習學分數校內必修': ('InPractical', 'Compulsory'), '畢業實習學分數校內選修': ('InPractical', 'Elective'), '畢業實習學分數校外必修': ('OutSidePractical', 'Compulsory'), '畢業實習學分數校外選修': ('OutSidePractical', 'Elective'), '其他畢業學分數': ('Other', 'N'), '畢業總學分數': ('Total', 'N')}

def physical(profile):
    path=Path(profile['path'])
    if sha(path)!=profile['sha256']:raise ValueError('Source hash changed')
    ns={'s':'http://schemas.openxmlformats.org/spreadsheetml/2006/main'}
    with zipfile.ZipFile(path) as z:
        shared=[]
        if 'xl/sharedStrings.xml' in z.namelist():shared=[''.join(item.itertext()) for item in ET.fromstring(z.read('xl/sharedStrings.xml'))]
        rows=ET.fromstring(z.read('xl/worksheets/sheet1.xml')).findall('.//s:row',ns)
        if 'area_allocation' in profile and max(int(r.get('r')) for r in rows)-1!=profile['area_allocation']:raise ValueError('AREA budget/source row bound differs')
        def cell(c):
            value=c.findtext('s:v',default='',namespaces=ns);typ=c.get('t')
            if typ=='s':value=shared[int(value)]
            elif typ=='inlineStr':value=''.join(c.find('s:is',ns).itertext())
            elif typ in (None,'n') and value:
                # Independent XML reader applies the reviewed, limited Excel display profile.
                displayed=Decimal(format(float(value),'.15g'))
                if not displayed.is_finite() or abs(displayed)>=100000000 or displayed*100!=(displayed*100).to_integral_value():raise ValueError('Numeric precision outside reviewed profile')
                value=format(displayed,'f')
            return re.sub('[0-9]','',c.get('r')),value.strip()
        headers=dict(cell(c) for c in rows[0]);result=[]
        for row in rows[1:]:
            cells=list(row)
            if all(c.find('s:v',ns) is None and c.find('s:is',ns) is None and c.get('t') is None for c in cells):break
            values=dict(year=None,school='',college=None,isced=None,department=None,name=None,system=[],subjects=[],ordinal=len(result))
            mappings={'學年度':'year','學校代碼':'school','學院名稱':'college','學系代碼(新制統計處代碼)':'isced','學系代碼(舊制統計處)':'department','學系名稱':'name'}
            for c in cells:
                col,value=cell(c);index=0
                for ch in col:index=index*26+ord(ch)-64
                blank=c.find('s:v',ns) is None and c.find('s:is',ns) is None and c.get('t') is None
                if blank and index-1>len(cells):break
                header=headers[col]
                if header in mappings:values[mappings[header]]=value
                if header in CREDIT_MAPPING:values['subjects'].append((*CREDIT_MAPPING[header],value))
                if header in ('學制代碼','學制名稱'):values['system'].append(('code' if header=='學制代碼' else 'name',value))
            values['school']=values['school'].rjust(4,'0')
            result.append(values)
    if len(result)!=profile['rows']:raise ValueError('Source profile row count drift')
    return result

def render(args):
    target(args);facts=json.loads(args.facts.read_text());args.output.mkdir(parents=True,exist_ok=False)
    schools=sorted({r['school'] for p in facts['sources'] for r in physical(p)})
    ref=args.output/'simulated-reference';ref.mkdir();w=Workbook();s=w.active;s.title='學校清單';s.append(['序號','設立別','學校類型','學校代碼','學校名稱'])
    for i,code in enumerate(schools,1):s.append([i,'公立','一般大學',code,'模擬學校'+code])
    w.save(ref/'simulated-schools.xlsx');w.close()
    cmd=[sys.executable,str(Path(__file__).with_name('bootstrap_acceptance_db.py')),'render','--output-dir',str(args.output.resolve()),'--database',args.database,'--university-source-dir',str(ref.resolve()),'--period','114/1=P1141','--target-table',TABLE]
    proc=subprocess.run(cmd,capture_output=True,text=True,cwd=ROOT)
    if proc.returncode:raise ValueError('Shared bootstrap renderer failed: '+proc.stderr)
    (args.output/'renderer.stdout.log').write_text(proc.stdout)
    schema=args.output/'02-slice-target-schema.sql';text,n=re.subn(r'(\[RPT_SEQ\]\s+INT)(\s+NOT NULL)',r'\1 IDENTITY(1,1)\2',schema.read_text(),flags=re.I)
    if n!=1:raise ValueError('Identity overlay count differs')
    if text.count("[RPT_MST_KEY]")!=1:raise ValueError("Formal RPT_MST_KEY target column missing")
    schema.write_text(text)
    seed=args.output/'03-reference-seed.sql'
    # Deliberate simulated reference distinctions exercise shared v3 eligibility.
    seed.write_text(seed.read_text()+f"\nUPDATE dbo.OPENDATA_B_SBRD_UNIVERSITY_MTL SET UNIVERSITY_STATE='Reorganized', UNIVERSITY_GROUP_KEY='NO_REMAP' WHERE UNIVERSITY_KEY='UT-{schools[0]}';\nDELETE dbo.OPENDATA_B_SBRD_UNIVERSITY_MTL WHERE UNIVERSITY_KEY='UT-{schools[1]}';\nDELETE dbo.SYS_B_UNIVERSITY WHERE UNIVERSITY_ID='{schools[2]}';\n")
    systems=sorted({tuple(pair) for profile in facts['sources'] for row in physical(profile) for pair in row['system']})
    system_sql=[]
    for i,(kind,value) in enumerate(systems,1):
        escaped=value.replace("'","''");key=f'S{i:04d}'
        system_sql.append(f"INSERT dbo.SYS_SYSTEM_DET (SYSTEM_DET_KEY,SYSTEM_DET_SERIAL_KEY,SCHOOL_SYSTEM,SYSTEM_NAME,SYSTEM_TYPE,DATA_ID,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) VALUES ('{key}',1,N'{escaped if kind=='code' else 'SYN-'+key}',N'{escaped if kind=='name' else '模擬'+key}','SYNTHETIC','SYNTHETIC','N','2026/10/05 00:00:00','Fixture',1);")
    seed.write_text(seed.read_text()+"\n"+'\n'.join(system_sql)+'\n')
    manifest_path=args.output/'bootstrap-summary.json';manifest=json.loads(manifest_path.read_text())
    for path in (schema,seed):manifest['artifacts'][path.name]=dict(path=path.name,sha256=sha(path),size=path.stat().st_size)
    manifest['offlineOverlay']=dict(identity=[1,1],formalIdentity='READ_ONLY_VERIFIED_2026_10_06',yearTarget='source_YEAR_value_direct_to_RPT_MST_KEY_no_master_lookup',references='SIMULATED_SOURCE_DERIVED',reorganized=schools[0],missingState=schools[1],missingMaster=schools[2])
    manifest_path.write_text(json.dumps(manifest,ensure_ascii=False,indent=2)+'\n')
    save(args.output/'scope.json',dict(endpoint=args.endpoint,database=args.database,factsPath=str(args.facts.resolve()),factsSha256=sha(args.facts),profiles=facts['sources'],referenceCases=manifest['offlineOverlay']))
    return dict(success=True,schools=len(schools),sqlApplied=False,manifestSha256=sha(manifest_path))

class LocalSql:
    def __init__(self,args):
        target(args)
        if not re.fullmatch(r'udb-acceptance-school3-[a-z0-9-]+',args.container or ''):raise ValueError('Wrong container scope')
        self.database=args.database
        settings=json.loads(args.settings.read_text());self.connection=settings['ConnectionStrings']['HEIP_Conn_Test'];parts=dict(p.split('=',1) for p in self.connection.split(';') if p)
        if parts.get('Server')!=args.endpoint or parts.get('Database')!=args.database:raise ValueError('Settings scope differs')
        self.password=parts['Password'];cmd=['docker','--host','unix:///var/run/docker.sock','inspect','--format','{{.Id}} {{json .NetworkSettings.Ports}}',args.container]
        proc=subprocess.run(cmd,capture_output=True,text=True,check=True);self.container,raw=proc.stdout.strip().split(' ',1)
        if json.loads(raw).get('1433/tcp')!=[dict(HostIp='127.0.0.1',HostPort=args.endpoint.split(',')[1])]:raise ValueError('Container binding differs')
    def execute(self,sql,read=False):
        cmd=['docker','--host','unix:///var/run/docker.sock','exec','-i','-e','SQLCMDPASSWORD',self.container,'/opt/mssql-tools18/bin/sqlcmd','-S','localhost','-U','sa','-C','-b','-r','1','-d',self.database,'-y','0','-w','65535']
        proc=subprocess.run(cmd,input='SET NOCOUNT ON;\n'+sql+'\nGO\n',env=dict(os.environ,SQLCMDPASSWORD=self.password),capture_output=True,text=True,timeout=120)
        if proc.returncode:raise ValueError('Isolated SQL failed; raw diagnostics withheld')
        return json.loads(''.join(proc.stdout.splitlines()).strip() or '[]') if read else None
    def rows(self):return self.execute(f'SELECT * FROM dbo.{TABLE} ORDER BY RPT_SEQ FOR JSON PATH,INCLUDE_NULL_VALUES',True)
    def seq(self):return int(self.execute("SELECT NOW_VALUE v FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT' FOR JSON PATH",True)[0]['v'])
    def state(self):return dict(rows=self.rows(),sequence=self.seq())
    def identity(self):return int(self.execute(f"SELECT IDENT_CURRENT('dbo.{TABLE}') v FOR JSON PATH",True)[0]['v'])

def oracle(profile,rows,keys,systems):
    origin=''
    for token,code in [('高教','HEDB'),('技專','TVEDB'),('統計處','STAT')]:
        if token in profile['path']:origin=code
    result=[]
    for row in rows:
        total=next(Decimal(v.replace(',','')) for c,t,v in row['subjects'] if c=='Total')
        if '中心' in row['name'] or ('不分' in row['name'] and total==0):continue
        system=None
        for kind,value in row['system']:system=systems.get(kind+':'+value,'')
        for group,kind,credits in row['subjects']:
            result.append(dict(CREDIT_STRUCTURE_SERIAL_KEY=1,YEAR=row['year'],DATA_SOURCE=origin,UNIVERSITY_KEY=keys.get(row['school'],''),COLLAGE_NAME=row['college'],ISCED_ID=row['isced'],DEPARTMENT_ID=row['department'] or '-',DEPARTMENT_NAME=row['name'],SYSTEM_ID=system,CLASS=group,SUBJECT_TYPE=kind,CREDITS=Decimal(credits.replace(',','')),HAVE_DATA='Y',ACTIVE='N',TRX_USER_KEY='Robot',TRX_USER_SERIAL_KEY=1,area_ordinal=row['ordinal']))
    if 'target_rows' in profile and len(result)!=profile['target_rows']:raise ValueError('Target source profile drift')
    return result

def compare(actual,expected,start,area_budget,json_mode=False):
    if not json_mode:expected=[dict(r,CREDITS=r['CREDITS'].quantize(Decimal('0.01'),rounding=ROUND_HALF_UP)) for r in expected]
    if not json_mode:expected=[dict((('RPT_MST_KEY' if k=='YEAR' else k),v) for k,v in r.items()) for r in expected]
    if len(actual)!=len(expected):raise ValueError('Count differs')
    times=[]
    for i,(got,want) in enumerate(zip(actual,expected)):
        if set(got)!=set(JSON_COLUMNS if json_mode else COLUMNS)|({'area_ordinal'} if json_mode else set()):raise ValueError('Column set differs')
        for k,v in want.items():
            if k=='area_ordinal':continue
            observed=Decimal(str(got[k])) if k=='CREDITS' else got[k]
            if observed!=v:raise ValueError(f'Field parity differs at {i}: {k}')
        if got['CREDIT_STRUCTURE_KEY']!=('' if json_mode else f'{start+area_budget+i+1:012X}'):raise ValueError('Business key differs')
        if got['AREA_ID']!=('' if json_mode else f"{start+want['area_ordinal']+1:012X}"):raise ValueError('AREA key/group/filtered-gap differs')
        if json_mode and (got['RPT_SEQ']!=i or got['area_ordinal']!=want['area_ordinal']):raise ValueError('JSON placeholder/AREA ordinal differs')
        if not json_mode and got['RPT_SEQ']<=0:raise ValueError('Fixture identity differs')
        datetime.strptime(got['TRX_DATE'],'%Y/%m/%d %H:%M:%S');times.append(got['TRX_DATE'])
    def sums(rows):
        pairs=sorted({(r['CLASS'],r['SUBJECT_TYPE']) for r in rows})
        return {c+'/'+t:sum((Decimal(str(r['CREDITS'])) for r in rows if (r['CLASS'],r['SUBJECT_TYPE'])==(c,t)),Decimal(0)) for c,t in pairs}
    if sums(actual)!=sums(expected):raise ValueError('Credit class/subject sums differ')
    return dict(rows=len(actual),all20ColumnsCompared=True,areaAllocation=area_budget,creditSums={k:str(v) for k,v in sums(actual).items()},auditMin=min(times),auditMax=max(times))

def replay(args):
    target(args);scope=json.loads((args.bundle/'scope.json').read_text());facts=json.loads(args.facts.read_text())
    if (scope['endpoint'],scope['database'],scope['factsSha256'])!=(args.endpoint,args.database,sha(args.facts)):raise ValueError('Reviewed scope drift')
    args.output.mkdir(parents=True,exist_ok=False);sql=LocalSql(args)
    resume=getattr(args,'resume_sentinel_receipt',None)
    if resume:
        if not args.resume_sentinel_sha256 or sha(resume)!=args.resume_sentinel_sha256:raise ValueError('Resume receipt hash differs')
        reviewed=json.loads(resume.read_text())
        if (reviewed['containerId'],reviewed['endpoint'],reviewed['database'])!=(sql.container,args.endpoint,args.database):raise ValueError('Resume container scope differs')
        if reviewed['state']['sequence']!=1 or len(reviewed['state']['rows'])!=1 or reviewed['state']['rows'][0]['UNIVERSITY_KEY']!='SENTINEL':raise ValueError('Resume receipt must describe only original sentinel')
        if sql.state()!=reviewed['state'] or sql.identity()!=reviewed['identity'] or reviewed['identity']!=1:raise ValueError('Resume exact sentinel state differs')
        if sha(args.bundle/'scope.json')!=reviewed['scopeSha256'] or sha(args.bundle/'bootstrap-summary.json')!=reviewed['bootstrapManifestSha256']:raise ValueError('Resume bootstrap drift')
        save(args.output/'resume-receipt.json',reviewed)
    elif sql.rows() or sql.seq()!=0:raise ValueError('Initial fixture not empty')
    if sql.execute('SELECT DB_NAME() name FOR JSON PATH',True)[0]['name']!=args.database:raise ValueError('Database scope differs')
    schema=sql.execute(f"SELECT c.name,TYPE_NAME(c.user_type_id) type,c.max_length,c.precision,c.scale,c.is_nullable,c.is_identity,c.collation_name,CONVERT(int,COLLATIONPROPERTY(c.collation_name,'CodePage')) codepage FROM sys.columns c WHERE c.object_id=OBJECT_ID('dbo.{TABLE}') ORDER BY c.column_id FOR JSON PATH,INCLUDE_NULL_VALUES",True);save(args.output/'schema.json',schema)
    if [c['name'] for c in schema]!=COLUMNS or not schema[0]['is_identity'] or not schema[7]['is_nullable'] or not schema[6]['is_nullable'] or schema[13]['precision']!=10 or schema[13]['scale']!=2:raise ValueError('Schema differs')
    refs=sql.execute('SELECT * FROM SYS_B_UNIVERSITY ORDER BY UNIVERSITY_KEY FOR JSON PATH,INCLUDE_NULL_VALUES',True);save(args.output/'reference-snapshot.json',refs)
    keys={str(r['UNIVERSITY_ID']):r['UNIVERSITY_KEY'] for r in refs if r['ACTIVE']=='Y' and r.get('IS_OLD')!='Y'}
    projection_refs=sql.execute('SELECT * FROM OPENDATA_B_SBRD_UNIVERSITY_MTL ORDER BY UNIVERSITY_KEY FOR JSON PATH,INCLUDE_NULL_VALUES',True)
    save(args.output/'university-projection-reference-snapshot.json',projection_refs)
    system_refs=sql.execute('SELECT * FROM SYS_SYSTEM_DET ORDER BY SYSTEM_DET_KEY FOR JSON PATH,INCLUDE_NULL_VALUES',True)
    master_refs=sql.execute('SELECT * FROM SYS_RPT_MST ORDER BY RPT_MST_KEY FOR JSON PATH,INCLUDE_NULL_VALUES',True)
    save(args.output/'system-reference-snapshot.json',system_refs);save(args.output/'master-reference-snapshot.json',master_refs)
    systems={}
    for r in system_refs:
        systems.setdefault('code:'+r['SCHOOL_SYSTEM'],r['SYSTEM_DET_KEY'].strip());systems.setdefault('name:'+r['SYSTEM_NAME'],r['SYSTEM_DET_KEY'].strip())
    metadata=sql.execute(f"SELECT IDENT_SEED('dbo.{TABLE}') seed,IDENT_INCR('dbo.{TABLE}') increment,(SELECT COUNT(*) FROM sys.indexes WHERE object_id=OBJECT_ID('dbo.{TABLE}') AND is_primary_key=1) pk FOR JSON PATH",True)
    if metadata!=[dict(seed=1,increment=1,pk=1)]:raise ValueError('Identity/PK differs')
    save(args.output/'identity-pk.json',metadata)
    if resume:
        current={'schema.json':schema,'identity-pk.json':metadata,'reference-snapshot.json':refs,'university-projection-reference-snapshot.json':projection_refs,'system-reference-snapshot.json':system_refs,'master-reference-snapshot.json':master_refs}
        for name,actual in current.items():
            baseline=resume.parent/'acceptance'/name
            if sha(baseline)!=reviewed['baselineSnapshots'][name] or json.loads(baseline.read_text())!=actual:raise ValueError('Resume original schema/reference differs: '+name)
        for i,p in enumerate(facts['sources']):
            manifest=args.normalized/f'profile{i}.manifest.json';normalized=json.loads(manifest.read_text())
            if sha(manifest)!=reviewed['sourceHashes'][i]['manifestSha256'] or sha(p['path'])!=p['sha256'] or sha(normalized['outputPath'])!=normalized['outputSha256']:raise ValueError('Resume source hash drift')
        save(args.output/'resume-guard.json',dict(receiptSha256=sha(resume),exactStateSchemaReferencesHashesMatched=True,sentinelReinserted=False))
    # Preserve a pre-existing row across JSON, replay and rollback scenarios.
    if not resume:
        sql.execute(f"INSERT dbo.{TABLE} (CREDIT_STRUCTURE_KEY,CREDIT_STRUCTURE_SERIAL_KEY,RPT_MST_KEY,DATA_SOURCE,UNIVERSITY_KEY,COLLAGE_NAME,ISCED_ID,DEPARTMENT_ID,DEPARTMENT_NAME,SYSTEM_ID,CLASS,SUBJECT_TYPE,CREDITS,HAVE_DATA,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,AREA_ID) VALUES('000000000001',1,'100','FIXTURE','SENTINEL','Fixture',NULL,'-','Fixture','Fixture','Total','N',0,'Y','N','2000/01/01 00:00:00','Fixture',1,'000000000001'); UPDATE dbo.SYS_SEQ SET NOW_VALUE=1 WHERE ID='SEQ_RPT';")
    env=dict(os.environ,IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT='Test',IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING=sql.connection)
    # CWD configuration only selects permitted targets; the connection comes from the highest-priority env override.
    save(args.output/'appsettings.local.json',dict(EnvironmentName='Test',Persistence=dict(AllowedTargets=['json','mssql'])))
    entries=[]
    for i,p in enumerate(facts['sources']):
        manifest=args.normalized/f'profile{i}.manifest.json';m=json.loads(manifest.read_text())
        if m['sourcePath']!=p['path'] or m['sourceSha256']!=p['sha256'] or sha(m['outputPath'])!=m['outputSha256']:raise ValueError('Manifest/source drift')
        entries.append((p,manifest,m,oracle(p,physical(p),keys,systems)))
    def invoke(entry,label,provider='mssql',success=True):
        artifact=args.output/(label+'.artifact.json');cmd=['dotnet',str(args.cli.resolve()),'graduate-credit-structure','import','--file',entry[2]['outputPath'],'--manifest',str(entry[1].resolve()),'--target',provider,'--format','json']
        if provider=='json':cmd+=['--output',str(artifact.resolve())]
        begin=datetime.now().replace(microsecond=0);p=subprocess.run(cmd,cwd=args.output,env=env,capture_output=True,text=True,timeout=120);end=datetime.now().replace(microsecond=0)
        save(args.output/(label+'.process.json'),dict(argv=cmd,exit=p.returncode,begin=begin.isoformat(),end=end.isoformat()))
        for name,text in [('stdout',p.stdout),('stderr',p.stderr)]: (args.output/(label+'.'+name+'.log')).write_text(text.replace(sql.password,'[REDACTED]'))
        result=json.loads(p.stdout)
        if p.returncode!=(0 if success else 2) or result['success']!=success:raise ValueError('CLI outcome differs '+label)
        if success and (result['sourceRowCount']!=entry[0]['rows'] or result['preparedRowCount']!=len(entry[3]) or [t['stage'] for t in result['stageTraces']]!=['ReadSource','Validate','ApplyBusinessRules','ShapeTarget','PrepareWrite','Commit','ProjectResult']):raise ValueError('Pipeline summary differs')
        return result,artifact,begin,end
    schema_before=sql.state()
    sql.execute(f'ALTER TABLE dbo.{TABLE} ALTER COLUMN COLLAGE_NAME nvarchar(49) NULL;')
    try:
        result,_,_,_=invoke(entries[0],'schema-length-negative',success=False)
        if sql.state()!=schema_before or not any(i['code']=='TargetSchemaMismatch' for i in result['issues']):
            raise ValueError('Schema negative must reject before any row/sequence write')
        save(args.output/'schema-length-negative-comparison.json',dict(rejected=True,rowsAndSequenceUnchanged=True))
    finally:sql.execute(f'ALTER TABLE dbo.{TABLE} ALTER COLUMN COLLAGE_NAME nvarchar(50) NULL;')
    for value in [-1,2147483647]:
        original=sql.state();sql.execute(f"UPDATE dbo.SYS_SEQ SET NOW_VALUE={value} WHERE ID='SEQ_RPT';")
        try:
            before=sql.state();result,_,_,_=invoke(entries[0],f'sequence-negative-{value}',success=False)
            if sql.state()!=before or not any(i['code'] in ['InvalidSequence','SequenceExhausted'] for i in result['issues']):raise ValueError('Sequence guard failed')
        finally:sql.execute(f"UPDATE dbo.SYS_SEQ SET NOW_VALUE={original['sequence']} WHERE ID='SEQ_RPT';")
        if sql.state()!=original:raise ValueError('Sequence fixture restoration differs')
    for i,e in enumerate(entries):
        before=sql.state();_,artifact,begin,end=invoke(e,f'profile{i}-json','json')
        plan=json.loads(artifact.read_text(),parse_float=Decimal)['writePlan'];raw=plan['Rows'];rows=[dict(zip(JSON_COLUMNS,[r[k] for k in PLAN_NAMES]),area_ordinal=r['AreaOrdinal']) for r in raw]
        if plan['AreaAllocationCount']!=e[0]['area_allocation']:raise ValueError('JSON AREA allocation budget differs')
        checked=compare(rows,e[3],0,e[0]['area_allocation'],True)
        if sql.state()!=before or not begin<=datetime.strptime(checked['auditMin'],'%Y/%m/%d %H:%M:%S')<=datetime.strptime(checked['auditMax'],'%Y/%m/%d %H:%M:%S')<=end:raise ValueError('JSON side effect/clock differs')
        save(args.output/f'profile{i}-json-comparison.json',checked)
    records=[]
    def run_batch(e,label):
        before=sql.state();identity_before=sql.identity();_,_,begin,end=invoke(e,label);after=sql.state();old={r['RPT_SEQ']:r for r in before['rows']};new={r['RPT_SEQ']:r for r in after['rows']}
        if any(new.get(k)!=r for k,r in old.items()):raise ValueError('Existing row changed')
        added=[r for r in after['rows'] if r['RPT_SEQ'] not in old];checked=compare(added,e[3],before['sequence'],e[0]['area_allocation'])
        if [r['RPT_SEQ'] for r in added]!=[identity_before+i+1 for i in range(len(added))]:raise ValueError('Exact identity allocation differs')
        if after['sequence']!=before['sequence']+e[0]['area_allocation']+len(added) or not begin<=datetime.strptime(checked['auditMin'],'%Y/%m/%d %H:%M:%S')<=datetime.strptime(checked['auditMax'],'%Y/%m/%d %H:%M:%S')<=end:raise ValueError('Sequence/clock differs')
        save(args.output/(label+'.rows.json'),added);records.append(dict(label=label,sequenceBefore=before['sequence'],sequenceAfter=after['sequence'],existingRowsUnchanged=True,**checked))
    for n in [1,2]:
        for i,e in enumerate(entries):run_batch(e,f'round{n}-profile{i}')
    rollbacks=[]
    for i,e in enumerate(entries):
        before=sql.state();identity=sql.identity();save(args.output/f'rollback{i}-before.json',before);constraint=f'CK_SCHOOL3_ROLLBACK_{i}';kind=e[3][0]['DATA_SOURCE']
        sql.execute(f"ALTER TABLE dbo.{TABLE} WITH NOCHECK ADD CONSTRAINT {constraint} CHECK(DATA_SOURCE <> '{kind}');")
        try:
            result,_,_,_=invoke(e,f'rollback{i}',success=False);after=sql.state();save(args.output/f'rollback{i}-after.json',after)
            if before!=after or not any(constraint in x['message'] for x in result['issues']):raise ValueError('Real bulk rollback not proven')
            if not any(t['stage']=='PrepareWrite' and t['outputCount']==len(e[3]) for t in result['stageTraces']) or any(t['stage']=='Commit' for t in result['stageTraces']):raise ValueError('Failure must reach Commit after successful PrepareWrite')
            failed_identity=sql.identity()
            if failed_identity<=identity:raise ValueError('Bulk did not allocate identity')
        finally:sql.execute(f'ALTER TABLE dbo.{TABLE} DROP CONSTRAINT {constraint};')
        if sql.state()!=before:raise ValueError('Constraint cleanup changed state')
        run_batch(e,f'retry-profile{i}');rollbacks.append(dict(profile=i,rowsAndSequenceUnchanged=True,identityBefore=identity,identityAfterFailure=failed_identity,retry=True))
    if sql.execute('SELECT * FROM SYS_B_UNIVERSITY ORDER BY UNIVERSITY_KEY FOR JSON PATH,INCLUDE_NULL_VALUES',True)!=refs:raise ValueError('Reference changed')
    if sql.execute('SELECT * FROM SYS_SYSTEM_DET ORDER BY SYSTEM_DET_KEY FOR JSON PATH,INCLUDE_NULL_VALUES',True)!=system_refs or sql.execute('SELECT * FROM SYS_RPT_MST ORDER BY RPT_MST_KEY FOR JSON PATH,INCLUDE_NULL_VALUES',True)!=master_refs:raise ValueError('System/master reference changed')
    schema_after=sql.execute(f"SELECT c.name,TYPE_NAME(c.user_type_id) type,c.max_length,c.precision,c.scale,c.is_nullable,c.is_identity,c.collation_name,CONVERT(int,COLLATIONPROPERTY(c.collation_name,'CodePage')) codepage FROM sys.columns c WHERE c.object_id=OBJECT_ID('dbo.{TABLE}') ORDER BY c.column_id FOR JSON PATH,INCLUDE_NULL_VALUES",True)
    if schema_after!=schema:raise ValueError('Schema changed')
    if sql.execute('SELECT * FROM OPENDATA_B_SBRD_UNIVERSITY_MTL ORDER BY UNIVERSITY_KEY FOR JSON PATH,INCLUDE_NULL_VALUES',True)!=projection_refs:raise ValueError('University projection reference changed')
    metadata_after=sql.execute(f"SELECT IDENT_SEED('dbo.{TABLE}') seed,IDENT_INCR('dbo.{TABLE}') increment,(SELECT COUNT(*) FROM sys.indexes WHERE object_id=OBJECT_ID('dbo.{TABLE}') AND is_primary_key=1) pk FOR JSON PATH",True)
    if metadata_after!=metadata:raise ValueError('PK/identity schema changed')
    save(args.output/'identity-pk-after.json',metadata_after)
    save(args.output/'schema-after.json',schema_after)
    for _,_,m,_ in entries:
        if sha(m['sourcePath'])!=m['sourceSha256'] or sha(m['outputPath'])!=m['outputSha256']:raise ValueError('Input hash changed')
    final=sql.state();save(args.output/'final-state.json',final)
    receipt=dict(success=True,endpoint=args.endpoint,database=args.database,containerId=sql.container,profiles=2,replays=records,rollbacks=rollbacks,finalRows=len(final['rows']),finalSequence=final['sequence'],sourceAndNormalizedHashesUnchanged=True,formalSchema='NOT_VERIFIED',formalReference='NOT_RUN',referenceMode='SIMULATED_SOURCE_DERIVED')
    save(args.output/'receipt.json',receipt);return dict(success=True,finalRows=receipt['finalRows'],receiptSha256=sha(args.output/'receipt.json'))

if __name__=='__main__':
    parser=argparse.ArgumentParser(description=__doc__);parser.add_argument('action',choices=['render','replay'])
    parser.add_argument('--facts',type=Path,default=DEFAULT_FACTS)
    for name in ['output','bundle','normalized','settings','cli']:parser.add_argument('--'+name,type=Path,required=name=='output')
    for name in ['endpoint','database','container']:parser.add_argument('--'+name)
    parser.add_argument('--resume-sentinel-receipt',type=Path)
    parser.add_argument('--resume-sentinel-sha256')
    args=parser.parse_args();print(json.dumps(dict(render=render,replay=replay)[args.action](args),ensure_ascii=False))
