"""Independent original-workbook oracle for research intellectual property acceptance."""
import argparse
import hashlib
import json
import os
import re
import subprocess
import sys
import zipfile
import posixpath
from xml.etree import ElementTree as ET
from datetime import datetime
from decimal import Decimal
from pathlib import Path

from openpyxl import Workbook, load_workbook
import yaml

TABLE = 'SIRD_INTELLECTUAL_PROPERTY_STATISTICS'
HEADERS = ['年度', '學校代碼', '學校名稱', '代表單位', '方式', '科技部', '經濟部', '農委會', '內政部',
           '衛生福利部', '原子能委員會', '勞動部', '中研院', '故宮博物院', '其他部會', '不須繳交科發基金之金額']
ORGS = list('ABCDEHIJKLM')
COLUMNS = ['RPT_SEQ', 'INTELLECTUAL_KEY', 'INTELLECTUAL_SERIAL_KEY', 'DATA_SOURCE', 'YEAR',
           'UNIVERSITY_KEY', 'ORGANIZE', 'DOLLAR', 'HAVE_DATA', 'ACTIVE', 'TRX_DATE',
           'TRX_USER_KEY', 'TRX_USER_SERIAL_KEY', 'KIND', 'COMMENT', 'REPRESENTATIVE_UNIT']
KINDS = {'現金金額': 'Cash', '股票股數': 'Shares', '股票-股數': 'Shares',
         '股票股價': 'Price of shares', '股票-股價': 'Price of shares',
         '其他項目說明': 'Comment', '其他-項目說明': 'Comment', '其他合計金額': 'Other', '其他-合計金額': 'Other'}


def sha256(path):
    return hashlib.sha256(Path(path).read_bytes()).hexdigest()


def save(path, value):
    with Path(path).open('x', encoding='utf-8') as stream:
        json.dump(value, stream, ensure_ascii=False, indent=2, default=str)
        stream.write('\n')


def source_rows(path, sheet, expected_sha, raw_numeric=False, evidence=None):
    if sha256(path) != expected_sha:
        raise ValueError('Source hash mismatch')
    ns = {'m':'http://schemas.openxmlformats.org/spreadsheetml/2006/main'}
    with zipfile.ZipFile(path) as archive:
        workbook_xml = ET.fromstring(archive.read('xl/workbook.xml'))
        sheet_xml = next(s for s in workbook_xml.findall('.//m:sheet',ns) if s.attrib['name']==sheet)
        rid = sheet_xml.attrib['{http://schemas.openxmlformats.org/officeDocument/2006/relationships}id']
        relationships = ET.fromstring(archive.read('xl/_rels/workbook.xml.rels'))
        target = next(r.attrib['Target'] for r in relationships if r.attrib['Id']==rid)
        part = target.lstrip('/') if target.startswith('/') else posixpath.normpath('xl/'+target)
        raw = {c.attrib['r']:c.findtext('m:v',default='',namespaces=ns)
               for c in ET.fromstring(archive.read(part)).findall('.//m:c',ns) if c.attrib.get('t','n')=='n'}
    workbook = load_workbook(path, read_only=False, data_only=False)
    try:
        worksheet = workbook[sheet]
        if worksheet.merged_cells.ranges:
            raise ValueError('Merged source unsupported')
        matrix = []
        for cells in worksheet.iter_rows():
            if all(c.value is None and c.data_type == 'n' for c in cells):
                break
            if len(cells) != 16 or any(c.data_type in ('f', 'b', 'e', 'd') or c.is_date for c in cells):
                raise ValueError('Unsupported source row shape or cell type')
            values = []
            for c in cells:
                value = '' if c.value is None else str(c.value).strip()
                if c.data_type == 'n' and c.value is not None:
                    lexical = raw[c.coordinate]
                    converted = format(float(lexical), '.15g')
                    value = lexical if raw_numeric else converted
                    if evidence is not None and lexical != converted:
                        evidence.append(dict(coordinate=c.coordinate, originalType='numeric', raw=lexical, legacyText=converted))
                values.append(value)
            matrix.append(values)
        if not matrix or matrix[0] != HEADERS or len(matrix) < 2:
            raise ValueError('Source headers or data missing')
        if sha256(path) != expected_sha:
            raise ValueError('Source changed while reading')
        return matrix[1:]
    finally:
        workbook.close()


def amount(raw):
    if not re.fullmatch(r'[+-]?(?:\d[\d,]*(?:\.\d*)?|\.\d+)', raw):
        raise ValueError('Unsupported decimal lexical form')
    result = Decimal(raw.replace(',', ''))
    if abs(result) > Decimal('999999999999999999.99') or result.quantize(Decimal('.01')) != result:
        raise ValueError('Amount cannot be represented losslessly by numeric(20,2)')
    return result


def expand_rows(rows, original_path, school_keys):
    groups = {}
    for row in rows:
        if len(row) != 16 or row[4] not in KINDS:
            raise ValueError('Unknown measure or invalid row width')
        key = (int(row[0]), row[1].zfill(4), row[3])
        measures = groups.setdefault(key, {})
        kind = KINDS[row[4]]
        if kind in measures:
            raise ValueError('Duplicate measure')
        measures[kind] = row[5:]
    origin = ''
    for token, value in [('高教', 'HEDB'), ('技專', 'TVEDB'), ('統計處', 'STAT')]:
        if token in str(original_path): origin = value
    result = []
    for (year, code, unit), measures in groups.items():
        if set(measures) != {'Cash', 'Shares', 'Price of shares', 'Other', 'Comment'}:
            raise ValueError('Missing measure')
        if code not in school_keys:
            raise ValueError('Missing explicit school reference')
        for kind in ('Cash', 'Shares', 'Price of shares', 'Other'):
            for i, org in enumerate(ORGS):
                result.append(dict(INTELLECTUAL_SERIAL_KEY=1, DATA_SOURCE=origin, YEAR=year,
                    UNIVERSITY_KEY=school_keys[code], ORGANIZE=org, DOLLAR=amount(measures[kind][i]),
                    HAVE_DATA='Y', ACTIVE='N', TRX_USER_KEY='Robot', TRX_USER_SERIAL_KEY=1, KIND=kind,
                    COMMENT=measures['Comment'][i] if kind == 'Other' else '-', REPRESENTATIVE_UNIT=unit))
    return result


def compare_rows(actual, expected, start_sequence, json_mode=False):
    if len(actual) != len(expected): raise ValueError('Target count differs')
    identities = []
    for index, (row, source) in enumerate(zip(actual, expected, strict=True)):
        if set(row) != set(COLUMNS): raise ValueError('Target columns differ')
        for column, value in source.items():
            observed = Decimal(str(row[column])) if column == 'DOLLAR' else row[column]
            if observed != value: raise ValueError(f'Target row {index} column {column} differs')
        key = '000000000000' if json_mode else f'{start_sequence+index+1:012X}'
        if row['INTELLECTUAL_KEY'] != key: raise ValueError('Business sequence differs')
        identity = row['RPT_SEQ']
        if not isinstance(identity, int) or (json_mode and identity != 0): raise ValueError('Identity/placeholder differs')
        identities.append(identity)
        stamp = row['TRX_DATE']
        if not isinstance(stamp, str) or len(stamp) != 19: raise ValueError('Invalid timestamp')
        datetime.strptime(stamp, '%Y/%m/%d %H:%M:%S')
    if not json_mode and (len(set(identities)) != len(identities) or identities != sorted(identities)):
        raise ValueError('DB identities not unique/increasing')
    if len({r['TRX_DATE'] for r in actual}) != 1: raise ValueError('Batch timestamp differs')


def require_endpoint(endpoint, database):
    match = re.fullmatch(r'127\.0\.0\.1,(\d+)', endpoint)
    if not match or not 1024 <= int(match[1]) <= 65535 or not re.fullmatch(r'IPWEB_[A-Za-z0-9_]+', database):
        raise ValueError('Explicit isolated loopback endpoint and IPWEB database required')


def render_bundle(args):
    require_endpoint(args.endpoint, args.database)
    contract = yaml.safe_load(args.contract.read_text())
    if contract['id'] != 'research.intellectual_property': raise ValueError('Wrong slice contract')
    if args.output.exists(): raise ValueError('New bundle directory required')
    profiles, schools = [], {}
    for profile in contract['source']['profiles']:
        rows = source_rows(profile['path'], profile['sheet'], profile['sha256'])
        if len(rows) != profile['rows']: raise ValueError('Contract source count differs')
        for row in rows:
            code = row[1].zfill(4)
            if code in schools and schools[code] != row[2]: raise ValueError('Conflicting school names')
            schools[code] = row[2]
        profiles.append(dict(profile))
    keys = {code: f'UT-{code}' for code in schools}
    args.output.mkdir(parents=True)
    reference = args.output / 'simulated-reference'; reference.mkdir()
    workbook = Workbook(); worksheet = workbook.active; worksheet.title = '學校清單'
    worksheet.append(['序號', '設立別', '學校類型', '學校代碼', '學校名稱'])
    for i, (code, name) in enumerate(sorted(schools.items()), 1): worksheet.append([i, 'Public', 'Reg', code, name])
    workbook.save(reference / 'simulated-school-list.xlsx'); workbook.close()
    result = subprocess.run([sys.executable, str(Path(__file__).with_name('bootstrap_acceptance_db.py')), 'render',
        '--slice-contract', str(args.contract.resolve()), '--target-table', TABLE, '--output-dir', str(args.output.resolve()),
        '--database', args.database, '--university-source-dir', str(reference.resolve()), '--period', '113/1=PERIOD-113-1'],
        capture_output=True, text=True)
    if result.returncode: raise ValueError('Shared bootstrap renderer failed')
    sql_path = args.output / '02-slice-target-schema.sql'
    manifest_path = args.output / 'bootstrap-summary.json'
    manifest = json.loads(manifest_path.read_text()); base_hash = sha256(sql_path)
    if manifest['artifacts'][sql_path.name]['sha256'] != base_hash: raise ValueError('Schema hash mismatch')
    overlay, count = re.subn(r'(\[RPT_SEQ\]\s+INT)(\s+NOT NULL)', r'\1 IDENTITY(101,3)\2', sql_path.read_text(), flags=re.I)
    if count != 1 or 'IDENTITY' in sql_path.read_text().upper(): raise ValueError('Unexpected identity base schema')
    sql_path.write_text(overlay, encoding='utf-8')
    manifest['artifacts'][sql_path.name] = dict(path=sql_path.name, sha256=sha256(sql_path), size=sql_path.stat().st_size)
    manifest['offlineOverlay'] = dict(identity=[101, 3], collation='Chinese_Taiwan_Stroke_CI_AS',
        baseSchemaSha256=base_hash, formalMetadata='NOT_VERIFIED', referenceMode='simulated_source_derived')
    manifest_path.write_text(json.dumps(manifest, ensure_ascii=False, indent=2)+'\n', encoding='utf-8')
    save(args.output / 'source-oracle.json', dict(endpoint=args.endpoint, database=args.database, schoolKeys=keys,
        profiles=profiles, formalMetadata='NOT_VERIFIED', formalReference='NOT_VERIFIED',
        fixtureOnlyFields=['Public build_type', 'Reg university_type']))
    return dict(success=True, profiles=len(profiles), schools=len(schools), containerCreated=False)


class IsolatedSql:
    def __init__(self, args):
        require_endpoint(args.endpoint, args.database)
        if not re.fullmatch(r'udb-acceptance-[a-z0-9-]+', args.container): raise ValueError('Invalid acceptance container')
        self.container, self.database = args.container, args.database
        self.connection = json.loads(args.settings.read_text())['ConnectionStrings']['HEIP_Conn_Test']
        parts = dict(p.split('=', 1) for p in self.connection.split(';') if p)
        if parts.get('Server') != args.endpoint or parts.get('Database') != args.database or parts.get('User Id') != 'sa':
            raise ValueError('Settings differ from explicit isolated target')
        self.password = parts['Password']
        result = subprocess.run(['docker', '--host', 'unix:///var/run/docker.sock', 'inspect', '--format',
            '{{json .NetworkSettings.Ports}}', self.container], capture_output=True, text=True, check=True)
        if json.loads(result.stdout).get('1433/tcp') != [{'HostIp': '127.0.0.1', 'HostPort': args.endpoint.split(',')[1]}]:
            raise ValueError('Unexpected container port binding')

    def execute(self, sql, read_json=False):
        result = subprocess.run(['docker', '--host', 'unix:///var/run/docker.sock', 'exec', '-i', '-e', 'SQLCMDPASSWORD',
            self.container, '/opt/mssql-tools18/bin/sqlcmd', '-S', 'localhost', '-U', 'sa', '-C', '-b', '-r', '1',
            '-d', self.database, '-y', '0', '-w', '65535'], input='SET NOCOUNT ON;\n'+sql+'\nGO\n',
            capture_output=True, text=True, env=dict(os.environ, SQLCMDPASSWORD=self.password), timeout=120)
        if result.returncode: raise ValueError('Isolated SQL failed; raw diagnostics suppressed')
        return json.loads(''.join(result.stdout.splitlines()).strip() or '[]', parse_float=Decimal) if read_json else None

    def snapshot(self):
        return self.execute(f"SELECT {','.join('['+c+']' for c in COLUMNS)} FROM dbo.{TABLE} ORDER BY RPT_SEQ FOR JSON PATH,INCLUDE_NULL_VALUES", True)

    def sequence(self):
        return int(self.execute("SELECT NOW_VALUE value FROM SYS_SEQ WHERE ID='SEQ_RPT' FOR JSON PATH", True)[0]['value'])

    def schema_gate(self, keys):
        facts = self.execute("SELECT DB_NAME() [database],CONVERT(varchar(100),DATABASEPROPERTYEX(DB_NAME(),'Collation')) collation FOR JSON PATH", True)[0]
        if facts != dict(database=self.database, collation='Chinese_Taiwan_Stroke_CI_AS'): raise ValueError('Database/collation differs')
        columns = self.execute(f"SELECT c.name,TYPE_NAME(c.user_type_id) [type],c.max_length,c.precision,c.scale,c.is_nullable,c.is_identity,c.collation_name,CONVERT(int,i.seed_value) seed,CONVERT(int,i.increment_value) increment FROM sys.columns c LEFT JOIN sys.identity_columns i ON i.object_id=c.object_id AND i.column_id=c.column_id WHERE c.object_id=OBJECT_ID('dbo.{TABLE}') ORDER BY c.column_id FOR JSON PATH,INCLUDE_NULL_VALUES", True)
        if [c['name'] for c in columns] != COLUMNS: raise ValueError('Column order differs')
        lengths = [4,12,4,12,4,12,12,13,1,1,19,12,4,50,400,100]
        for i, c in enumerate(columns):
            kind = 'int' if i in (0,2,4,12) else 'numeric' if i == 7 else 'varchar'
            if c['type'] != kind or c['max_length'] != lengths[i] or bool(c['is_nullable']) != (i in (6,14,15)):
                raise ValueError('Schema type/width/nullability differs: '+c['name'])
            if bool(c['is_identity']) != (i == 0): raise ValueError('Identity differs')
            if kind == 'varchar' and c['collation_name'] != 'Chinese_Taiwan_Stroke_CI_AS': raise ValueError('Text collation differs')
        if columns[0]['seed'] != 101 or columns[0]['increment'] != 3 or columns[7]['precision'] != 20 or columns[7]['scale'] != 2:
            raise ValueError('Identity or numeric metadata differs')
        current = self.execute("SELECT RIGHT('00'+CAST(u.UNIVERSITY_ID AS VARCHAR),4) code,u.UNIVERSITY_KEY [key] FROM dbo.SYS_B_UNIVERSITY u WHERE u.ACTIVE='Y' AND (u.IS_OLD IS NULL OR u.IS_OLD<>'Y') AND EXISTS (SELECT 1 FROM dbo.OPENDATA_B_SBRD_UNIVERSITY_MTL m WHERE m.STAT_UNIVERSITY_ID=u.UNIVERSITY_ID AND UPPER(LTRIM(RTRIM(m.UNIVERSITY_STATE)))='CURRENT') FOR JSON PATH", True)
        if len(current) != len(keys) or {r['code']:r['key'] for r in current} != keys: raise ValueError('School reference differs')
        return dict(facts, columns=columns, currentSchools=len(keys), formalMetadata='NOT_VERIFIED', formalReference='NOT_VERIFIED')


def verify_replay(args):
    oracle = json.loads((args.bundle / 'source-oracle.json').read_text())
    if oracle['endpoint'] != args.endpoint or oracle['database'] != args.database: raise ValueError('Bundle target differs')
    if args.output.exists(): raise ValueError('New replay evidence directory required')
    sql = IsolatedSql(args); schema = sql.schema_gate(oracle['schoolKeys'])
    profiles = []; numeric_evidence = {}
    for profile in oracle['profiles']:
        manifests = list((args.normalized / profile['id']).glob('*.manifest.json'))
        if len(manifests) != 1: raise ValueError('Exactly one manifest per profile required')
        manifest = json.loads(manifests[0].read_text())
        if manifest['sourcePath'] != profile['path'] or manifest['sourceSha256'] != profile['sha256']: raise ValueError('Manifest source differs')
        changes = []
        original = source_rows(profile['path'], profile['sheet'], profile['sha256'], evidence=changes)
        raw_original = source_rows(profile['path'], profile['sheet'], profile['sha256'], raw_numeric=True)
        normalized = source_rows(manifest['outputPath'], profile['sheet'], manifest['outputSha256'])
        if raw_original != normalized: raise ValueError('Normalized cells differ from original raw values')
        numeric_evidence[profile['id']] = changes
        expected = expand_rows(original, profile['path'], oracle['schoolKeys'])
        if len(expected) != profile['expected_target_rows']: raise ValueError('Expected row count differs from contract')
        profiles.append((profile, manifests[0], manifest, expected))
    if sql.snapshot() or sql.sequence() != 0: raise ValueError('Fresh empty acceptance target required before first run')
    args.output.mkdir(parents=True); save(args.output / 'schema.json', schema)
    save(args.output / 'numeric-source-evidence.json', numeric_evidence)
    env = dict(os.environ, IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING=sql.connection,
        IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT='Test', DOTNET_ENVIRONMENT='Test', LANG='en_US.UTF-8')
    def invoke(entry, target, label, success=True):
        profile, manifest_path, manifest, _ = entry
        command = ['dotnet', str(args.cli.resolve()), 'research-intellectual-property', 'import', '--file',
            manifest['outputPath'], '--manifest', str(manifest_path.resolve()), '--sheet', profile['sheet'], '--target', target]
        if target == 'json': command += ['--output', str((args.output / (label+'.artifact.json')).resolve())]
        process = subprocess.run(command, cwd=args.output, env=env, capture_output=True, text=True, timeout=180)
        try: summary = json.loads(process.stdout)
        except ValueError as exc: raise ValueError('CLI emitted no structured summary') from exc
        save(args.output / (label+'.summary.json'), summary)
        if summary['success'] != success or (process.returncode == 0) != success: raise ValueError('Unexpected CLI outcome: '+label)
        return summary
    def import_round(entry, label):
        old, start = sql.snapshot(), sql.sequence()
        summary = invoke(entry, 'mssql', label)
        after, end = sql.snapshot(), sql.sequence()
        by_id = {r['RPT_SEQ']:r for r in after}
        if len(by_id) != len(after) or any(by_id.get(r['RPT_SEQ']) != r for r in old): raise ValueError('Existing row changed')
        old_ids = {r['RPT_SEQ'] for r in old}; batch = [r for r in after if r['RPT_SEQ'] not in old_ids]
        compare_rows(batch, entry[3], start)
        if end != start+len(batch) or any((r['RPT_SEQ']-101)%3 for r in batch): raise ValueError('Sequence/identity delta differs')
        if summary['preparedRowCount'] != len(batch) or summary['persistence']['committedRowCount'] != len(batch): raise ValueError('Summary count differs')
        save(args.output / (label+'.rows.json'), batch)
        return dict(beforeRows=len(old), afterRows=len(after), rows=len(batch), sequenceBefore=start, sequenceAfter=end,
            sums={kind+'/'+org: str(sum((r['DOLLAR'] for r in batch if r['KIND']==kind and r['ORGANIZE']==org), Decimal(0)))
                  for kind in ('Cash','Shares','Price of shares','Other') for org in ORGS}, allExistingUnchanged=True)
    sql.execute(f"INSERT INTO dbo.{TABLE} (INTELLECTUAL_KEY,INTELLECTUAL_SERIAL_KEY,DATA_SOURCE,YEAR,UNIVERSITY_KEY,ORGANIZE,DOLLAR,HAVE_DATA,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,KIND,COMMENT,REPRESENTATIVE_UNIT) VALUES ('FFFFFFFFFFFF',1,'FIXTURE',0,'-','A',0,'Y','N','2000/01/01 00:00:00','Robot',1,'Cash',NULL,N'驗收既存');")
    results = []
    for entry in profiles:
        name = entry[0]['id']; old, start = sql.snapshot(), sql.sequence()
        invoke(entry, 'json', name+'-json')
        artifact = json.loads((args.output / (name+'-json.artifact.json')).read_text(), parse_float=Decimal)
        compare_rows(artifact['writePlan']['Rows'], entry[3], 0, True)
        if old != sql.snapshot() or start != sql.sequence(): raise ValueError('JSON mutated DB')
        rounds = [import_round(entry, name+f'-round-{i}') for i in (1,2)]
        results.append(dict(id=name, sourceRows=entry[0]['rows'], sourceSha256=entry[0]['sha256'],
            normalizedCellsExact=True, all16ColumnsCompared=True, jsonNoWrites=True, rounds=rounds))
        save(args.output / (name+'-receipt.json'), results[-1])
    old, start = sql.snapshot(), sql.sequence(); entry = profiles[0]
    constraint = 'CK_RESEARCH4_ACCEPTANCE_ROLLBACK'
    sql.execute(f'ALTER TABLE dbo.{TABLE} WITH NOCHECK ADD CONSTRAINT {constraint} CHECK (DOLLAR <> {entry[3][0]["DOLLAR"]});')
    try:
        summary = invoke(entry, 'mssql', 'rollback-bulk', False)
        if [t['stage'] for t in summary['stageTraces']] != ['ReadSource','Validate','ApplyBusinessRules','ShapeTarget','PrepareWrite'] or not any(constraint in i['message'] for i in summary['issues']):
            raise ValueError('Failure was not CHECK failure at Commit')
        if sql.snapshot() != old or sql.sequence() != start: raise ValueError('Rows/sequence not rolled back')
    finally:
        sql.execute(f'ALTER TABLE dbo.{TABLE} DROP CONSTRAINT {constraint};')
    retry = import_round(entry, 'rollback-retry')
    for profile in oracle['profiles']:
        if sha256(profile['path']) != profile['sha256']: raise ValueError('Original source changed')
    receipt = dict(success=True, profiles=results, rollback=dict(rowsRestored=True, sequenceRestored=True,
        identityGapAllowed=True, retry=retry), formalMetadata='NOT_VERIFIED', formalReference='NOT_VERIFIED',
        referenceMode='simulated_source_derived', endpoint=args.endpoint, database=args.database)
    save(args.output / 'receipt.json', receipt)
    return dict(success=True, receipt=str(args.output / 'receipt.json'), formalReference='NOT_VERIFIED')


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('action', choices=['render-bundle', 'verify-replay'])
    for name in ('contract','output','bundle','normalized','settings','cli'):
        parser.add_argument('--'+name, type=Path, required=name=='output')
    for name in ('endpoint','database','container'):
        parser.add_argument('--'+name, required=name!='container')
    args = parser.parse_args()
    required = ['contract'] if args.action == 'render-bundle' else ['bundle','normalized','settings','cli','container']
    if any(getattr(args, name) is None for name in required): parser.error('Missing action-specific input')
    try:
        print(json.dumps(render_bundle(args) if args.action == 'render-bundle' else verify_replay(args), ensure_ascii=False))
        return 0
    except (ValueError, KeyError, OSError) as exc:
        print(json.dumps(dict(success=False, error=str(exc)), ensure_ascii=False)); return 1


if __name__ == '__main__':
    raise SystemExit(main())
