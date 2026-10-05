"""Independent physical-cell oracle and offline school 1-2 acceptance runner."""
import argparse, hashlib, json, os, re, subprocess, sys, zipfile
from pathlib import Path
from decimal import Decimal
from datetime import datetime
from xml.etree import ElementTree as ET
from openpyxl import Workbook

TABLE = 'MOE_TUITION_FEE_STANDARD'
COLUMNS = ['RPT_SEQ','TUITION_FEE_STANDARD_KEY','TUITION_FEE_STANDARD_SERIAL_KEY','YEAR','DATA_SOURCE','UNIVERSITY_KEY','CLASSIFICATION','FEE','HAVE_DATA','ACTIVE','TRX_DATE','TRX_USER_KEY','TRX_USER_SERIAL_KEY']
PLAN_NAMES = ['RptSeq','TuitionFeeStandardKey','TuitionFeeStandardSerialKey','Year','DataSource','UniversityKey','Classification','Fee','HaveData','Active','TrxDate','TrxUserKey','TrxUserSerialKey']
ROOT = Path(__file__).resolve().parents[4]
DEFAULT_FACTS = ROOT/'src/cli/docs/school/report-migration/moe-tuition-fee-standard/source-facts.json'

def sha(p): return hashlib.sha256(Path(p).read_bytes()).hexdigest()
def save(p, value):
    with Path(p).open('x', encoding='utf-8') as f:
        json.dump(value, f, ensure_ascii=False, indent=2, default=str); f.write('\n')
def target(args):
    if not re.fullmatch(r'127\.0\.0\.1,\d+',args.endpoint or '') or not re.fullmatch(r'IPWEB_SCHOOL12_[A-Z0-9_]+',args.database or ''):
        raise ValueError('Explicit school12 loopback endpoint and database required')

def physical(profile, mapping):
    path=Path(profile['path'])
    if sha(path)!=profile['sha256']: raise ValueError('Source hash changed')
    ns={'s':'http://schemas.openxmlformats.org/spreadsheetml/2006/main'}
    with zipfile.ZipFile(path) as z:
        shared=[]
        if 'xl/sharedStrings.xml' in z.namelist():
            shared=[''.join(item.itertext()) for item in ET.fromstring(z.read('xl/sharedStrings.xml'))]
        rows=ET.fromstring(z.read('xl/worksheets/sheet1.xml')).findall('.//s:row',ns)
        def cell(c):
            value=c.findtext('s:v',default='',namespaces=ns);typ=c.get('t')
            if typ=='s':value=shared[int(value)]
            elif typ=='inlineStr':value=''.join(c.find('s:is',ns).itertext())
            elif value and typ in (None,'n'):value=format(Decimal(value),'f').rstrip('0').rstrip('.') if '.' in value else str(int(Decimal(value)))
            return re.sub('[0-9]','',c.get('r')),value.replace('\u00a0',' ').strip()
        headers=dict(cell(c) for c in rows[0]); source=[]
        for row in rows[1:]:
            cells=list(row)
            if all(c.find('s:v',ns) is None and c.find('s:is',ns) is None for c in cells):break
            values=dict(cell(c) for c in cells);year=int(values[next(c for c,h in headers.items() if h=='學年度')]);school=values[next(c for c,h in headers.items() if h=='學校代碼')]
            fees=[]
            for c in cells:
                col,value=cell(c);index=0
                for ch in col:index=index*26+ord(ch)-64
                blank=c.find('s:v',ns) is None and c.find('s:is',ns) is None and c.get('t') is None
                if blank and index-1>len(cells):break
                if headers.get(col) in mapping:fees.append((mapping[headers[col]],value))
            source.append(dict(year=year,school=school,fees=fees))
    if len(source)!=profile['source_rows'] or sum(len(r['fees']) for r in source)!=profile['physical_fee_rows']:
        raise ValueError('Source physical profile drift')
    return source

def render(args):
    target(args);facts=json.loads(args.facts.read_text());args.output.mkdir(parents=True,exist_ok=False)
    schools=sorted({r['school'] for p in facts['profiles'] for r in physical(p,facts['classification_map'])})
    ref=args.output/'simulated-reference';ref.mkdir();w=Workbook();s=w.active;s.title='學校清單';s.append(['序號','設立別','學校類型','學校代碼','學校名稱'])
    for i,code in enumerate(schools,1):s.append([i,'公立','一般大學',code,'模擬學校'+code])
    w.save(ref/'simulated-schools.xlsx');w.close()
    cmd=[sys.executable,str(Path(__file__).with_name('bootstrap_acceptance_db.py')),'render','--output-dir',str(args.output.resolve()),'--database',args.database,'--university-source-dir',str(ref.resolve()),'--period','114/1=PERIOD-114-1','--target-table',TABLE]
    proc=subprocess.run(cmd,capture_output=True,text=True,cwd=ROOT)
    if proc.returncode:raise ValueError('Shared bootstrap renderer failed: '+proc.stderr)
    (args.output/'renderer.stdout.log').write_text(proc.stdout)
    schema=args.output/'02-slice-target-schema.sql';text,n=re.subn(r'(\[RPT_SEQ\]\s+INT)(\s+NOT NULL)',r'\1 IDENTITY(101,3)\2',schema.read_text(),flags=re.I)
    if n!=1:raise ValueError('Identity overlay count differs')
    schema.write_text(text)
    seed=args.output/'03-reference-seed.sql'
    # Deliberate simulated reference distinctions exercise shared v3 eligibility.
    seed.write_text(seed.read_text()+f"\nUPDATE dbo.OPENDATA_B_SBRD_UNIVERSITY_MTL SET UNIVERSITY_STATE='Reorganized', UNIVERSITY_GROUP_KEY='NO_REMAP' WHERE UNIVERSITY_KEY='UT-{schools[0]}';\nDELETE dbo.OPENDATA_B_SBRD_UNIVERSITY_MTL WHERE UNIVERSITY_KEY='UT-{schools[1]}';\nDELETE dbo.SYS_B_UNIVERSITY WHERE UNIVERSITY_ID='{schools[2]}';\n")
    manifest_path=args.output/'bootstrap-summary.json';manifest=json.loads(manifest_path.read_text())
    for path in (schema,seed):manifest['artifacts'][path.name]=dict(path=path.name,sha256=sha(path),size=path.stat().st_size)
    manifest['offlineOverlay']=dict(identity=[101,3],formalIdentity='NOT_VERIFIED',references='SIMULATED_SOURCE_DERIVED',reorganized=schools[0],missingState=schools[1],missingMaster=schools[2])
    manifest_path.write_text(json.dumps(manifest,ensure_ascii=False,indent=2)+'\n')
    save(args.output/'scope.json',dict(endpoint=args.endpoint,database=args.database,factsPath=str(args.facts.resolve()),factsSha256=sha(args.facts),profiles=facts['profiles'],referenceCases=manifest['offlineOverlay']))
    return dict(success=True,schools=len(schools),sqlApplied=False,manifestSha256=sha(manifest_path))

class LocalSql:
    def __init__(self,args):
        target(args)
        if not re.fullmatch(r'udb-acceptance-school12-[a-z0-9-]+',args.container or ''):raise ValueError('Wrong container scope')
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

def oracle(profile,rows,keys):
    origin=''
    for token,code in [('高教','HEDB'),('技專','TVEDB'),('統計處','STAT'),('教育部','MOE')]:
        if token in profile['path']:origin=code
    return [dict(TUITION_FEE_STANDARD_SERIAL_KEY=1,YEAR=r['year'],DATA_SOURCE=origin,UNIVERSITY_KEY=keys.get(r['school'],''),CLASSIFICATION=kind,FEE=fee,HAVE_DATA='Y',ACTIVE='N',TRX_USER_KEY='Robot',TRX_USER_SERIAL_KEY=1) for r in rows for kind,fee in r['fees']]

def compare(actual,expected,start,json_mode=False):
    if len(actual)!=len(expected):raise ValueError('Count differs')
    times=set()
    for i,(got,want) in enumerate(zip(actual,expected)):
        if set(got)!=set(COLUMNS) or any(got[k]!=v for k,v in want.items()):raise ValueError(f'Field parity differs at {i}')
        if got['TUITION_FEE_STANDARD_KEY']!=('' if json_mode else f'{start+i+1:012X}'):raise ValueError('Business key differs')
        if json_mode and got['RPT_SEQ']!=i:raise ValueError('JSON placeholder order differs')
        if not json_mode and (got['RPT_SEQ']<101 or (got['RPT_SEQ']-101)%3):raise ValueError('Fixture identity differs')
        datetime.strptime(got['TRX_DATE'],'%Y/%m/%d %H:%M:%S');times.add(got['TRX_DATE'])
    if len(times)!=1:raise ValueError('Audit clock differs within batch')
    def sums(rows):
        return {kind:str(sum((Decimal(r['FEE']) for r in rows if r['CLASSIFICATION']==kind and re.fullmatch(r'[+-]?\d+(?:\.\d+)?',r['FEE'] or '')),Decimal(0))) for kind in sorted({r['CLASSIFICATION'] for r in rows})}
    if sums(actual)!=sums(expected):raise ValueError('Fee checksum differs')
    return dict(rows=len(actual),all13ColumnsCompared=True,feeNumericSums=sums(actual),auditTime=next(iter(times)))

def replay(args):
    target(args);scope=json.loads((args.bundle/'scope.json').read_text());facts=json.loads(args.facts.read_text())
    if (scope['endpoint'],scope['database'],scope['factsSha256'])!=(args.endpoint,args.database,sha(args.facts)):raise ValueError('Reviewed scope drift')
    args.output.mkdir(parents=True,exist_ok=False);sql=LocalSql(args)
    if sql.rows() or sql.seq()!=0:raise ValueError('Initial fixture not empty')
    if sql.execute('SELECT DB_NAME() name FOR JSON PATH',True)[0]['name']!=args.database:raise ValueError('Database scope differs')
    schema=sql.execute(f"SELECT c.name,TYPE_NAME(c.user_type_id) type,c.max_length,c.precision,c.scale,c.is_nullable,c.is_identity,CONVERT(int,COLLATIONPROPERTY(c.collation_name,'CodePage')) codepage FROM sys.columns c WHERE c.object_id=OBJECT_ID('dbo.{TABLE}') ORDER BY c.column_id FOR JSON PATH,INCLUDE_NULL_VALUES",True);save(args.output/'schema.json',schema)
    if [c['name'] for c in schema]!=COLUMNS or not schema[0]['is_identity'] or not schema[7]['is_nullable']:raise ValueError('Schema differs')
    refs=sql.execute('SELECT * FROM SYS_B_UNIVERSITY ORDER BY UNIVERSITY_KEY FOR JSON PATH,INCLUDE_NULL_VALUES',True);save(args.output/'reference-snapshot.json',refs)
    keys={str(r['UNIVERSITY_ID']):r['UNIVERSITY_KEY'] for r in refs if r['ACTIVE']=='Y' and r.get('IS_OLD')!='Y'}
    # Preserve a pre-existing row across JSON, replay and rollback scenarios.
    sql.execute(f"INSERT dbo.{TABLE} (TUITION_FEE_STANDARD_KEY,TUITION_FEE_STANDARD_SERIAL_KEY,YEAR,DATA_SOURCE,UNIVERSITY_KEY,CLASSIFICATION,FEE,HAVE_DATA,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) VALUES('000000000001',1,100,'FIXTURE','SENTINEL','DB1',NULL,'Y','N','2000/01/01 00:00:00','Fixture',1); UPDATE dbo.SYS_SEQ SET NOW_VALUE=1 WHERE ID='SEQ_RPT';")
    env=dict(os.environ,IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT='Test',IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING=sql.connection)
    # CWD configuration only selects permitted targets; the connection comes from the highest-priority env override.
    save(args.output/'appsettings.local.json',dict(EnvironmentName='Test',Persistence=dict(AllowedTargets=['json','mssql'])))
    entries=[]
    for i,p in enumerate(facts['profiles']):
        manifest=args.normalized/f'profile{i}.manifest.json';m=json.loads(manifest.read_text())
        if m['sourcePath']!=p['path'] or m['sourceSha256']!=p['sha256'] or sha(m['outputPath'])!=m['outputSha256']:raise ValueError('Manifest/source drift')
        entries.append((p,manifest,m,oracle(p,physical(p,facts['classification_map']),keys)))
    def invoke(entry,label,provider='mssql',success=True):
        artifact=args.output/(label+'.artifact.json');cmd=['dotnet',str(args.cli.resolve()),'moe-tuition-fee-standard','import','--file',entry[2]['outputPath'],'--manifest',str(entry[1].resolve()),'--target',provider,'--format','json']
        if provider=='json':cmd+=['--output',str(artifact.resolve())]
        begin=datetime.now().replace(microsecond=0);p=subprocess.run(cmd,cwd=args.output,env=env,capture_output=True,text=True,timeout=120);end=datetime.now().replace(microsecond=0)
        save(args.output/(label+'.process.json'),dict(argv=cmd,exit=p.returncode,begin=begin.isoformat(),end=end.isoformat()))
        for name,text in [('stdout',p.stdout),('stderr',p.stderr)]: (args.output/(label+'.'+name+'.log')).write_text(text.replace(sql.password,'[REDACTED]'))
        result=json.loads(p.stdout)
        if p.returncode!=(0 if success else 2) or result['success']!=success:raise ValueError('CLI outcome differs '+label)
        if success and (result['sourceRowCount']!=entry[0]['source_rows'] or result['preparedRowCount']!=len(entry[3]) or [t['stage'] for t in result['stageTraces']]!=['ReadSource','Validate','ApplyBusinessRules','ShapeTarget','PrepareWrite','Commit','ProjectResult']):raise ValueError('Pipeline summary differs')
        return result,artifact,begin,end
    schema_before=sql.state()
    sql.execute(f'ALTER TABLE dbo.{TABLE} ALTER COLUMN FEE varchar(49) NULL;')
    try:
        result,_,_,_=invoke(entries[0],'schema-length-negative',success=False)
        if sql.state()!=schema_before or not any(i['code']=='TargetSchemaMismatch' for i in result['issues']):
            raise ValueError('Schema negative must reject before any row/sequence write')
        save(args.output/'schema-length-negative-comparison.json',dict(rejected=True,rowsAndSequenceUnchanged=True))
    finally:sql.execute(f'ALTER TABLE dbo.{TABLE} ALTER COLUMN FEE varchar(50) NULL;')
    for value in [-1,2147483647]:
        original=sql.state();sql.execute(f"UPDATE dbo.SYS_SEQ SET NOW_VALUE={value} WHERE ID='SEQ_RPT';")
        try:
            before=sql.state();result,_,_,_=invoke(entries[0],f'sequence-negative-{value}',success=False)
            if sql.state()!=before or not any(i['code'] in ['InvalidSequence','SequenceExhausted'] for i in result['issues']):raise ValueError('Sequence guard failed')
        finally:sql.execute(f"UPDATE dbo.SYS_SEQ SET NOW_VALUE={original['sequence']} WHERE ID='SEQ_RPT';")
        if sql.state()!=original:raise ValueError('Sequence fixture restoration differs')
    for i,e in enumerate(entries):
        before=sql.state();_,artifact,begin,end=invoke(e,f'profile{i}-json','json')
        raw=json.loads(artifact.read_text())['writePlan']['Rows'];rows=[dict(zip(COLUMNS,[r[k] for k in PLAN_NAMES])) for r in raw]
        checked=compare(rows,e[3],0,True)
        if sql.state()!=before or not begin<=datetime.strptime(checked['auditTime'],'%Y/%m/%d %H:%M:%S')<=end:raise ValueError('JSON side effect/clock differs')
        save(args.output/f'profile{i}-json-comparison.json',checked)
    records=[]
    def run_batch(e,label):
        before=sql.state();identity_before=sql.identity();_,_,begin,end=invoke(e,label);after=sql.state();old={r['RPT_SEQ']:r for r in before['rows']};new={r['RPT_SEQ']:r for r in after['rows']}
        if any(new.get(k)!=r for k,r in old.items()):raise ValueError('Existing row changed')
        added=[r for r in after['rows'] if r['RPT_SEQ'] not in old];checked=compare(added,e[3],before['sequence'])
        if [r['RPT_SEQ'] for r in added]!=[identity_before+3*(i+1) for i in range(len(added))]:raise ValueError('Exact identity allocation differs')
        if after['sequence']!=before['sequence']+len(added) or not begin<=datetime.strptime(checked['auditTime'],'%Y/%m/%d %H:%M:%S')<=end:raise ValueError('Sequence/clock differs')
        save(args.output/(label+'.rows.json'),added);records.append(dict(label=label,sequenceBefore=before['sequence'],sequenceAfter=after['sequence'],existingRowsUnchanged=True,**checked))
    for n in [1,2]:
        for i,e in enumerate(entries):run_batch(e,f'round{n}-profile{i}')
    rollbacks=[]
    for i,e in enumerate(entries):
        before=sql.state();identity=sql.identity();save(args.output/f'rollback{i}-before.json',before);constraint=f'CK_SCHOOL12_ROLLBACK_{i}';kind=e[3][0]['CLASSIFICATION']
        sql.execute(f"ALTER TABLE dbo.{TABLE} WITH NOCHECK ADD CONSTRAINT {constraint} CHECK(CLASSIFICATION <> '{kind}');")
        try:
            result,_,_,_=invoke(e,f'rollback{i}',success=False);after=sql.state();save(args.output/f'rollback{i}-after.json',after)
            if before!=after or not any(constraint in x['message'] for x in result['issues']):raise ValueError('Real bulk rollback not proven')
            failed_identity=sql.identity()
            if failed_identity<=identity:raise ValueError('Bulk did not allocate identity')
        finally:sql.execute(f'ALTER TABLE dbo.{TABLE} DROP CONSTRAINT {constraint};')
        if sql.state()!=before:raise ValueError('Constraint cleanup changed state')
        run_batch(e,f'retry-profile{i}');rollbacks.append(dict(profile=i,rowsAndSequenceUnchanged=True,identityBefore=identity,identityAfterFailure=failed_identity,retry=True))
    if sql.execute('SELECT * FROM SYS_B_UNIVERSITY ORDER BY UNIVERSITY_KEY FOR JSON PATH,INCLUDE_NULL_VALUES',True)!=refs:raise ValueError('Reference changed')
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
    args=parser.parse_args();print(json.dumps(dict(render=render,replay=replay)[args.action](args),ensure_ascii=False))
