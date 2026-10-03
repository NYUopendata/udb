"""Independent research industry-project acceptance oracle and offline bootstrap.

The selected corpus uses dot decimals and comma groups; other cultures/formulas
are not silently treated as equivalent to legacy CurrentCulture parsing.
"""
from __future__ import annotations

import hashlib
import argparse
import json
import os
import re
import subprocess
import sys
from decimal import Decimal, ROUND_HALF_UP
from datetime import datetime
from pathlib import Path

from openpyxl import load_workbook
from openpyxl import Workbook
import yaml

BUCKETS = [('T','N'),('G','A'),('G','B'),('G','C'),('G','D'),('G','E1'),('E','A'),('E','B'),('E','D'),('O','A'),('O','B'),('O','D')]
TABLE = 'SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT'
COLUMNS = ['RPT_SEQ','RESEARCH_PROJECT_KEY','RESEARCH_PROJECT_SERIAL_KEY','DATA_SOURCE','YEAR','UNIVERSITY_KEY','FUND_CATEGORY','PROJECT_CATEGORY','NT','HAVE_DATA','ACTIVE','TRX_DATE','TRX_USER_KEY','TRX_USER_SERIAL_KEY','REPRESENTATIVE_UNIT']


def sha256(path):
    return hashlib.sha256(Path(path).read_bytes()).hexdigest()


def amount(value):
    text = str(value).strip()
    negative = text.startswith('(') and text.endswith(')')
    if negative:
        text = text[1:-1]
    if not re.fullmatch(r'[+-]?(?:\d[\d,]*(?:\.\d*)?|\.\d+)', text):
        raise ValueError('Unsupported amount lexical form')
    if negative and text[:1] in '+-':
        raise ValueError('Conflicting amount signs')
    result = Decimal(text.replace(',', '')) * (-1 if negative else 1)
    result = int(result.quantize(Decimal(1), rounding=ROUND_HALF_UP))
    if abs(result) > 999999999999:
        raise ValueError('Amount exceeds decimal(12,0)')
    return result


def source_rows(path, sheet, expected_sha, headers):
    path = Path(path)
    if sha256(path) != expected_sha:
        raise ValueError('Source hash mismatch')
    workbook = load_workbook(path, read_only=True, data_only=False)
    try:
        worksheet = workbook[sheet]
        cells = list(worksheet.iter_rows())
        def values(row):
            return ['' if cell.value is None else str(cell.value).strip() for cell in row]
        if not cells or values(cells[0]) != headers:
            raise ValueError('Source header mismatch')
        result = []
        for row in cells[1:]:
            if any(cell.data_type == 'f' for cell in row):
                raise ValueError('Formula unsupported by selected-corpus oracle')
            # Empty inline/shared string cells may deserialize to None, but are
            # text cells, not legacy physical blanks. Fail closed below.
            if all(cell.value is None and cell.data_type == 'n' for cell in row):
                break
            text = values(row)
            if not any(text):
                raise ValueError('Text blank differs from physical blank')
            if len(text) != 16:
                raise ValueError('Source must have sixteen columns')
            result.append(text)
        if not result:
            raise ValueError('Source has no data')
        if sha256(path) != expected_sha:
            raise ValueError('Source hash changed during read')
        return result
    finally:
        workbook.close()


def expand_rows(rows, original_path, school_keys):
    origin = ''
    for token, label in [('高教','HEDB'),('技專','TVEDB'),('統計處','STAT')]:
        if token in str(original_path):
            origin = label
    result = []
    for row in rows:
        school_id = row[1].strip().zfill(4)
        if school_id not in school_keys:
            raise ValueError('Unaccounted school reference')
        for (fund, project), metric in zip(BUCKETS, row[4:], strict=True):
            result.append({'YEAR': int(row[0] or '0'), 'DATA_SOURCE': origin,
                'UNIVERSITY_KEY': school_keys[school_id], 'REPRESENTATIVE_UNIT': row[3],
                'FUND_CATEGORY': fund, 'PROJECT_CATEGORY': project, 'NT': amount(metric),
                'RESEARCH_PROJECT_SERIAL_KEY': 1, 'HAVE_DATA': 'Y', 'ACTIVE': 'N',
                'TRX_USER_KEY': 'Robot', 'TRX_USER_SERIAL_KEY': 1})
    return result


def identity_overlay(sql, seed, increment):
    if not isinstance(seed, int) or not isinstance(increment, int) or seed < 1 or increment < 1:
        raise ValueError('Positive explicit identity seed/increment required')
    if f'[{TABLE}]' not in sql or re.search(r'\bIDENTITY\s*\(', sql, re.I):
        raise ValueError('Unexpected target or pre-existing identity')
    result, count = re.subn(r'(\[RPT_SEQ\]\s+int)(\s+NOT NULL)', rf'\1 IDENTITY({seed},{increment})\2', sql, flags=re.I)
    if count != 1:
        raise ValueError('Expected exactly one non-null RPT_SEQ int')
    return result


def require_endpoint(endpoint, database):
    match = re.fullmatch(r'127\.0\.0\.1,(\d+)', endpoint)
    if not match or not 1024 <= int(match[1]) <= 65535:
        raise ValueError('Explicit high-port loopback endpoint required')
    if not re.fullmatch(r'IPWEB_[A-Za-z0-9_]+', database):
        raise ValueError('Explicit isolated IPWEB database required')


def update_overlay_manifest(bundle, seed, increment):
    bundle = Path(bundle)
    sql_path = bundle / '02-slice-target-schema.sql'
    manifest_path = bundle / 'bootstrap-summary.json'
    manifest = json.loads(manifest_path.read_text())
    original_hash = sha256(sql_path)
    if manifest['artifacts'][sql_path.name]['sha256'] != original_hash:
        raise ValueError('Bootstrap schema hash mismatch before overlay')
    sql = identity_overlay(sql_path.read_text(), seed, increment)
    sql_path.write_text(sql, encoding='utf-8')
    manifest['artifacts'][sql_path.name] = {'path':sql_path.name, 'sha256':sha256(sql_path),'size':sql_path.stat().st_size}
    manifest['offlineOverlay'] = {'target':TABLE,'column':'RPT_SEQ','seed':seed,'increment':increment,
        'baseSchemaSha256':original_hash,'formalMetadata':'NOT_VERIFIED',
        'reason':'ERD omits identity; legacy insert omits RPT_SEQ. Offline assumption only.'}
    manifest_path.write_text(json.dumps(manifest, ensure_ascii=False, indent=2)+'\n', encoding='utf-8')


def compare_rows(actual, expected, start_sequence, json_mode=False):
    if len(actual) != len(expected):
        raise ValueError('Target row count differs')
    identities = []
    for index, (observed, source) in enumerate(zip(actual, expected, strict=True)):
        if set(observed) != set(COLUMNS):
            raise ValueError('Target must contain exactly all fifteen columns')
        for column, value in source.items():
            if observed[column] != value:
                raise ValueError(f'Target row {index} column {column} differs')
        key = '000000000000' if json_mode else f'{start_sequence+index+1:012X}'
        if observed['RESEARCH_PROJECT_KEY'] != key:
            raise ValueError('Business sequence differs')
        identity = observed['RPT_SEQ']
        if not isinstance(identity, int) or (json_mode and identity != index):
            raise ValueError('Invalid identity or JSON placeholder')
        identities.append(identity)
        stamp = observed['TRX_DATE']
        if not isinstance(stamp,str) or len(stamp) != 19:
            raise ValueError('Timestamp must have nineteen characters')
        datetime.strptime(stamp,'%Y/%m/%d %H:%M:%S')
    if not json_mode and (len(set(identities)) != len(identities) or identities != sorted(identities)):
        raise ValueError('DB identity must be unique and increasing')
    if len({row['TRX_DATE'] for row in actual}) != 1:
        raise ValueError('One prepared batch must share one timestamp')


def compare_existing(before, after):
    by_identity = {row['RPT_SEQ']:row for row in after}
    if len(by_identity) != len(after) or any(by_identity.get(row['RPT_SEQ']) != row for row in before):
        raise ValueError('Previously existing rows changed')


def verify_schema(metadata, identity_seed, identity_increment):
    if [row['name'] for row in metadata] != COLUMNS:
        raise ValueError('Schema column order mismatch')
    sizes = [4,12,4,12,4,12,12,12,9,1,1,19,12,4,100]
    integers = {'RPT_SEQ','RESEARCH_PROJECT_SERIAL_KEY','YEAR','TRX_USER_SERIAL_KEY'}
    for index,row in enumerate(metadata):
        name = row['name']
        expected_type = 'int' if name in integers else 'decimal' if name=='NT' else 'varchar'
        if row['type'] != expected_type or row['max_length'] != sizes[index] or bool(row['is_nullable']) != (name=='REPRESENTATIVE_UNIT'):
            raise ValueError(f'Schema type/size/nullability differs: {name}')
        if bool(row['is_identity']) != (name=='RPT_SEQ'):
            raise ValueError('Identity column differs')
        if name=='NT' and (row['precision']!=12 or row['scale']!=0):
            raise ValueError('Amount precision/scale differs')
    if metadata[0]['seed'] != identity_seed or metadata[0]['increment'] != identity_increment:
        raise ValueError('Identity metadata differs from explicit offline overlay')


class IsolatedSql:
    def __init__(self, container, settings, endpoint, database):
        require_endpoint(endpoint,database)
        if not re.fullmatch(r'udb-acceptance-[a-z0-9-]+',container):
            raise ValueError('Only an explicitly named acceptance container is allowed')
        self.container, self.database = container,database
        config = json.loads(Path(settings).read_text())
        self.connection = config['ConnectionStrings']['HEIP_Conn_Test']
        parts = dict(item.split('=',1) for item in self.connection.split(';') if item)
        if parts.get('Server') != endpoint or parts.get('Database') != database or parts.get('User Id')!='sa':
            raise ValueError('Connection settings differ from explicit isolated target')
        self.password = parts['Password']
        result = subprocess.run(['docker','--host','unix:///var/run/docker.sock','inspect','--format','{{json .NetworkSettings.Ports}}',container],capture_output=True,text=True,check=True)
        ports = json.loads(result.stdout)
        if ports.get('1433/tcp') != [{'HostIp':'127.0.0.1','HostPort':endpoint.split(',')[1]}]:
            raise ValueError('Container binding differs from explicit loopback endpoint')

    def execute(self, sql, read_json=False):
        environment = dict(os.environ, SQLCMDPASSWORD=self.password)
        result = subprocess.run(['docker','--host','unix:///var/run/docker.sock','exec','-i','-e','SQLCMDPASSWORD',self.container,
            '/opt/mssql-tools18/bin/sqlcmd','-S','localhost','-U','sa','-C','-b','-r','1','-d',self.database,
            '-y','0','-w','65535'],input='SET NOCOUNT ON;\n'+sql+'\nGO\n',capture_output=True,text=True,env=environment,timeout=120)
        if result.returncode:
            raise ValueError('Isolated SQL execution failed; no credential/raw SQL diagnostic emitted')
        return json.loads(''.join(result.stdout.splitlines()).strip() or '[]') if read_json else None

    def schema_gate(self, school_keys, seed, increment):
        facts = self.execute("SELECT DB_NAME() [database],CONVERT(varchar(100),DATABASEPROPERTYEX(DB_NAME(),'Collation')) collation,CONVERT(int,COLLATIONPROPERTY(CONVERT(varchar(100),DATABASEPROPERTYEX(DB_NAME(),'Collation')),'CodePage')) codepage FOR JSON PATH",True)[0]
        if facts != {'database':self.database,'collation':'Chinese_Taiwan_Stroke_CI_AS','codepage':950}:
            raise ValueError('Database/collation/codepage differs')
        metadata = self.execute(f"SELECT c.name,TYPE_NAME(c.user_type_id) [type],c.max_length,c.precision,c.scale,c.is_nullable,c.is_identity,CONVERT(int,i.seed_value) seed,CONVERT(int,i.increment_value) increment FROM sys.columns c LEFT JOIN sys.identity_columns i ON i.object_id=c.object_id AND i.column_id=c.column_id WHERE c.object_id=OBJECT_ID('dbo.{TABLE}') ORDER BY c.column_id FOR JSON PATH,INCLUDE_NULL_VALUES",True)
        verify_schema(metadata,seed,increment)
        current = self.execute("SELECT RIGHT('00'+CAST(u.UNIVERSITY_ID AS VARCHAR),4) code,u.UNIVERSITY_KEY [key] FROM dbo.SYS_B_UNIVERSITY u WHERE u.ACTIVE='Y' AND (u.IS_OLD IS NULL OR u.IS_OLD<>'Y') AND EXISTS (SELECT 1 FROM dbo.OPENDATA_B_SBRD_UNIVERSITY_MTL m WHERE m.STAT_UNIVERSITY_ID=u.UNIVERSITY_ID AND UPPER(LTRIM(RTRIM(m.UNIVERSITY_STATE)))='CURRENT') ORDER BY u.UNIVERSITY_ID FOR JSON PATH",True)
        if len(current)!=len(school_keys) or {r['code']:r['key'] for r in current} != school_keys:
            raise ValueError('Current school reference coverage/uniqueness differs')
        return dict(facts,columns=metadata,currentSchools=len(current),referenceMode='simulated_explicit_keys',formalReference='NOT_RUN')


def render_bundle(args):
    require_endpoint(args.endpoint, args.database)
    contract_path = args.contract.resolve()
    contract = yaml.safe_load(contract_path.read_text())
    output = args.output.resolve()
    if output.exists():
        raise ValueError('Bundle output must be a new directory')
    headers = [*contract['source']['required_identifiers'], *[metric['header'] for metric in contract['rules']['metrics']]]
    sources, schools = [], {}
    for profile in contract['source']['profiles']:
        source = Path(contract['source']['root']) / profile['path']
        rows = source_rows(source, profile['sheet'], profile['sha256'], headers)
        for row in rows:
            key = row[1].zfill(4)
            if key in schools and schools[key] != row[2]:
                raise ValueError('Conflicting source school names require review')
            schools[key] = row[2]
        sources.append((profile, source, rows))
    output.mkdir(parents=True)
    reference_dir = output / 'simulated-reference'
    reference_dir.mkdir()
    workbook = Workbook()
    sheet = workbook.active
    sheet.title = '學校清單'
    sheet.append(['序號','設立別','學校類型','學校代碼','學校名稱'])
    for index, (key, name) in enumerate(sorted(schools.items()), 1):
        sheet.append([index,'Public','Reg',key,name])
    workbook.save(reference_dir / 'simulated-school-list.xlsx')
    school_keys = {key: f'UT-{key}' for key in schools}
    oracle = {'schema':'ipweb.research.industry-source-oracle.v1',
        'referenceMode':'simulated_explicit_keys','formalReference':'NOT_RUN',
        'fixtureOnlyFields':['Public build_type','Reg university_type'],
        'endpoint':args.endpoint,'database':args.database,'schoolKeys':school_keys,'profiles':[]}
    for profile, source, rows in sources:
        oracle['profiles'].append({'id':profile['id'],'sourcePath':str(source),'sourceSha256':profile['sha256'],
            'sheet':profile['sheet'],'rows':rows,'expected':expand_rows(rows, source, school_keys),
            'sourceRows':len(rows),'formulaCount':0,'textBlankBeforeTerminator':0})
    (output / 'source-oracle.json').write_text(json.dumps(oracle,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
    process = subprocess.run([sys.executable,str(Path(__file__).with_name('bootstrap_acceptance_db.py')),'render',
        '--slice-contract',str(contract_path),'--output-dir',str(output),'--database',args.database,
        '--university-source-dir',str(reference_dir),'--period',args.period],capture_output=True,text=True)
    if process.returncode:
        raise ValueError(f'Bootstrap renderer failed: {process.stderr}')
    update_overlay_manifest(output,args.identity_seed,args.identity_increment)
    for profile, source, _ in sources:
        if sha256(source) != profile['sha256']:
            raise ValueError('Original source hash changed during bootstrap')
    return {'success':True,'artifactDirectory':str(output),'sourceProfiles':len(sources),'schools':len(schools),
        'formalReference':'NOT_RUN','containerCreated':False}


def verify_replay(args):
    oracle = json.loads(args.bundle.joinpath('source-oracle.json').read_text())
    if oracle['endpoint'] != args.endpoint or oracle['database'] != args.database:
        raise ValueError('Oracle target differs from explicit target')
    sql = IsolatedSql(args.container,args.settings,args.endpoint,args.database)
    schema = sql.schema_gate(oracle['schoolKeys'],args.identity_seed,args.identity_increment)
    output = args.output.resolve()
    if output.exists():
        raise ValueError('Replay output must be a new directory')
    output.mkdir(parents=True)
    def save(name,data):
        output.joinpath(name).write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
    save('schema.json',schema)
    def snapshot():
        return sql.execute(f"SELECT {','.join('['+c+']' for c in COLUMNS)} FROM dbo.{TABLE} ORDER BY RPT_SEQ FOR JSON PATH,INCLUDE_NULL_VALUES",True)
    def sequence():
        return int(sql.execute("SELECT NOW_VALUE value FROM SYS_SEQ WHERE ID='SEQ_RPT' FOR JSON PATH",True)[0]['value'])
    profiles = []
    # Re-read original sources rather than trusting stored expected arrays.
    for profile in oracle['profiles']:
        candidates = list(args.normalized.joinpath(profile['id']).glob('*.manifest.json'))
        if len(candidates) != 1:
            raise ValueError('Exactly one explicit profile manifest required')
        manifest_path = candidates[0]
        manifest = json.loads(manifest_path.read_text())
        if manifest['sourcePath'] != profile['sourcePath'] or manifest['sourceSha256'] != profile['sourceSha256']:
            raise ValueError('Normalization source binding differs')
        rows = source_rows(profile['sourcePath'],profile['sheet'],profile['sourceSha256'],manifest['headers'])
        workbook = load_workbook(manifest['outputPath'],read_only=True,data_only=False)
        sheet = workbook.sheetnames[0]
        workbook.close()
        normalized_rows = source_rows(manifest['outputPath'],sheet,manifest['outputSha256'],manifest['headers'])
        if normalized_rows != rows:
            raise ValueError('Normalized cells differ from original source')
        expected = expand_rows(rows,profile['sourcePath'],oracle['schoolKeys'])
        profiles.append((profile,manifest_path,manifest,sheet,expected))
    env = dict(os.environ,IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING=sql.connection,
        IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT='Test',DOTNET_ENVIRONMENT='Test',LANG='en_US.UTF-8')
    def invoke(entry,target,label,expect_success=True):
        profile,manifest_path,manifest,sheet,expected = entry
        command = ['dotnet',str(args.cli.resolve()),'research-industry-cooperative-research-project','import',
            '--file',manifest['outputPath'],'--manifest',str(manifest_path.resolve()),'--sheet',sheet,'--target',target]
        if target=='json':
            command += ['--output',str(output/f'{label}.artifact.json')]
        result = subprocess.run(command,cwd=output,env=env,capture_output=True,text=True,timeout=180)
        try:
            summary = json.loads(result.stdout)
        except ValueError as exc:
            raise ValueError('CLI did not emit a structured summary; raw output suppressed') from exc
        save(f'{label}.summary.json',summary)
        if bool(summary['success']) != expect_success or (result.returncode==0) != expect_success:
            raise ValueError(f'Unexpected CLI outcome: {label}')
        return summary
    before_all = snapshot()
    if any(row['RESEARCH_PROJECT_KEY']=='FFFFFFFFFFFF' for row in before_all):
        raise ValueError('Acceptance sentinel already exists; use a fresh reviewed database')
    sql.execute(f"INSERT INTO dbo.{TABLE} (RESEARCH_PROJECT_KEY,RESEARCH_PROJECT_SERIAL_KEY,DATA_SOURCE,YEAR,UNIVERSITY_KEY,FUND_CATEGORY,PROJECT_CATEGORY,NT,HAVE_DATA,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,REPRESENTATIVE_UNIT) VALUES ('FFFFFFFFFFFF',1,'FIXTURE',0,'-', 'T','N',0,'Y','N','2000/01/01 00:00:00','Robot',1,N'驗收既存');")
    receipt = {'schema':'ipweb.research.industry-replay.v1','success':False,'formalReference':'NOT_RUN',
        'referenceMode':'simulated_explicit_keys','database':args.database,'profiles':[],'rollback':None}
    save('receipt.json',receipt)
    def import_round(entry,label):
        old = snapshot(); start = sequence()
        invoke(entry,'mssql',label)
        after = snapshot(); end = sequence()
        compare_existing(old,after)
        ids = {row['RPT_SEQ'] for row in old}
        batch = [row for row in after if row['RPT_SEQ'] not in ids]
        compare_rows(batch,entry[4],start)
        if end != start+len(batch):
            raise ValueError('Sequence delta differs')
        if any((row['RPT_SEQ']-args.identity_seed)%args.identity_increment for row in batch):
            raise ValueError('Identity values violate independent seed/increment')
        save(f'{label}.rows.json',batch)
        sums = {f'{fund}/{project}':sum(row['NT'] for row in batch if row['FUND_CATEGORY']==fund and row['PROJECT_CATEGORY']==project) for fund,project in BUCKETS}
        return {'beforeRows':len(old),'afterRows':len(after),'rows':len(batch),'sequenceBefore':start,'sequenceAfter':end,'bucketSums':sums,'allExistingUnchanged':True}
    for entry in profiles:
        profile = entry[0]
        old = snapshot(); start = sequence()
        invoke(entry,'json',profile['id']+'-json')
        artifact = json.loads(output.joinpath(profile['id']+'-json.artifact.json').read_text())
        compare_rows(artifact['writePlan']['Rows'],entry[4],0,True)
        if snapshot()!=old or sequence()!=start:
            raise ValueError('JSON mutated database')
        rounds = [import_round(entry,f"{profile['id']}-round-{number}") for number in (1,2)]
        receipt['profiles'].append({'id':profile['id'],'sourceSha256':profile['sourceSha256'],
            'sourceRows':len(entry[4])//12,'normalizedCellsExact':True,'jsonAll15Columns':True,'rounds':rounds})
        save('receipt.json',receipt)
    entry = profiles[0]
    old = snapshot(); start = sequence()
    constraint = 'CK_RESEARCH_ACCEPTANCE_ROLLBACK'
    sql.execute(f'ALTER TABLE dbo.{TABLE} WITH NOCHECK ADD CONSTRAINT {constraint} CHECK (NT <> {entry[4][0]["NT"]});')
    try:
        failure = invoke(entry,'mssql','rollback-bulk',False)
        if [trace.get('stage') for trace in failure.get('stageTraces',[])] != ['ReadSource','Validate','ApplyBusinessRules','ShapeTarget','PrepareWrite'] or not any(constraint in issue.get('message','') for issue in failure.get('issues',[])):
            raise ValueError('Rollback failure was not the expected CHECK failure at Commit')
        if snapshot()!=old or sequence()!=start:
            raise ValueError('Real bulk failure did not restore rows and business sequence')
    finally:
        sql.execute(f'ALTER TABLE dbo.{TABLE} DROP CONSTRAINT {constraint};')
    retry = import_round(entry,'rollback-retry')
    if retry['sequenceBefore'] != start:
        raise ValueError('Retry did not reuse unconsumed business sequence')
    receipt['rollback'] = {'allExistingUnchanged':True,'sequenceRestored':True,'identityGapAllowed':True,'retry':retry}
    for profile in oracle['profiles']:
        if sha256(profile['sourcePath']) != profile['sourceSha256']:
            raise ValueError('Original source hash changed')
    receipt['success'] = True
    save('receipt.json',receipt)
    return {'success':True,'receipt':str(output/'receipt.json'),'formalReference':'NOT_RUN','profiles':len(profiles)}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('action',choices=['render-bundle','verify-replay'])
    parser.add_argument('--contract',type=Path)
    parser.add_argument('--output',required=True,type=Path)
    parser.add_argument('--endpoint',required=True)
    parser.add_argument('--database',required=True)
    parser.add_argument('--period')
    parser.add_argument('--identity-seed',required=True,type=int)
    parser.add_argument('--identity-increment',required=True,type=int)
    parser.add_argument('--bundle',type=Path)
    parser.add_argument('--normalized',type=Path)
    parser.add_argument('--container')
    parser.add_argument('--settings',type=Path)
    parser.add_argument('--cli',type=Path)
    args = parser.parse_args()
    try:
        required = ['contract','period'] if args.action=='render-bundle' else ['bundle','normalized','container','settings','cli']
        if any(getattr(args,name) is None for name in required):
            raise ValueError('Missing action-specific explicit input')
        print(json.dumps(render_bundle(args) if args.action=='render-bundle' else verify_replay(args),ensure_ascii=False))
    except (ValueError, KeyError, OSError) as exc:
        print(json.dumps({'success':False,'error':str(exc)},ensure_ascii=False))
        return 1
    return 0


if __name__ == '__main__':
    raise SystemExit(main())
