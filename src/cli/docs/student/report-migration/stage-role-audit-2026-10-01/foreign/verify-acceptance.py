"""Readonly full lexical/canonical-source-pinned foreign-student oracle, actual reference snapshots."""
from pathlib import Path
from decimal import Decimal
import argparse,hashlib,json,re,zipfile
from xml.etree import ElementTree as ET
NS={"s":"http://schemas.openxmlformats.org/spreadsheetml/2006/main"}
def read_json(path):
    return json.loads(Path(path).read_text(), parse_float=Decimal)

def sha(path):
    return hashlib.sha256(Path(path).read_bytes()).hexdigest()

def worksheet(path, name, width):
    """Read lexical XML cells independently, including numeric cached text and merged anchors."""
    with zipfile.ZipFile(path) as z:
        strings = []
        if 'xl/sharedStrings.xml' in z.namelist():
            strings = [''.join(x.itertext()) for x in ET.fromstring(z.read('xl/sharedStrings.xml'))]
        workbook = ET.fromstring(z.read('xl/workbook.xml'))
        sheet = next(x for x in workbook.findall('s:sheets/s:sheet', NS) if x.get('name') == name)
        rid = sheet.get('{http://schemas.openxmlformats.org/officeDocument/2006/relationships}id')
        rels = ET.fromstring(z.read('xl/_rels/workbook.xml.rels'))
        target = next(x.get('Target') for x in rels if x.get('Id') == rid)
        entry = target.lstrip('/') if target.startswith('/') else 'xl/' + target
        xml = ET.fromstring(z.read(entry))
        rows = {}
        for row in xml.findall('s:sheetData/s:row', NS):
            cells = [''] * width
            for cell in row:
                ref = cell.get('r', '')
                letters = re.match(r'[A-Z]+', ref).group()
                index = 0
                for ch in letters:
                    index = index * 26 + ord(ch) - 64
                if index > width:
                    continue
                text = cell.findtext('s:v', '', NS)
                if cell.get('t') == 's':
                    text = strings[int(text)]
                elif cell.get('t') == 'inlineStr':
                    inline = cell.find('s:is', NS)
                    text = ''.join(inline.itertext()) if inline is not None else ''
                cells[index - 1] = text
            rows[int(row.get('r'))] = cells
        return rows

def literal_rows(manifest):
    width = len(manifest['headers'])
    assert sha(manifest['sourcePath']) == manifest['sourceSha256']
    assert sha(manifest['outputPath']) == manifest['outputSha256']
    assert manifest['appliedDataRowTransforms'] in ([], ['skipBlankSpacerRows'])
    raw = worksheet(manifest['sourcePath'], manifest['sourceSheet'], width)
    selected = [raw.get(i, [''] * width) for i in range(manifest['sourceDataStartRow'], manifest['sourceDataEndRow'] + 1)]
    if 'skipBlankSpacerRows' in manifest['appliedDataRowTransforms']:
        selected = [row for row in selected if any(x.strip() for x in row)]
    normalized = worksheet(manifest['outputPath'], manifest['sourceSheet'], width)
    assert normalized[1] == manifest['headers']
    actual = [row for number, row in sorted(normalized.items()) if number > 1]
    assert selected == actual, 'raw/normalized lexical matrix differs'
    assert len(actual) == manifest['dataRowCount']
    return selected

def canonical_schema(path):
    text = Path(path).read_text().split('CREATE TABLE', 1)[1]
    columns = []
    for match in re.finditer(r'^\s*\[(\w+)\]\s+(INT|VARCHAR|NVARCHAR|DECIMAL)(?:\(([0-9]+)(?:,\s*([0-9]+))?\))?\s*(NOT NULL)?\s*,?\s*$', text, re.M):
        name, typ, size, scale, required = match.groups()
        columns.append({'name': name, 'sql_type': typ.lower(), 'max_length': 4 if typ == 'INT' else 9 if typ == 'DECIMAL' else int(size) * (2 if typ == 'NVARCHAR' else 1), 'is_nullable': not bool(required), 'precision': 10 if typ == 'INT' else int(size) if typ == 'DECIMAL' else 0, 'scale': int(scale or 0)})
    return columns

def validate_schema(actual, canonical, probe):
    assert len(actual) == len(canonical) == len(probe['columns']) == len(probe['model'])
    for sql, ddl, column, model in zip(actual, canonical, probe['columns'], probe['model']):
        assert sql == ddl, (sql, ddl)
        assert sql['name'] == column['name'] == model['name']
        clr = 'Int32' if sql['sql_type'] == 'int' else 'Decimal' if sql['sql_type'] == 'decimal' else 'String'
        assert clr == column['clrType'] == model['clrType']
        assert bool(sql['is_nullable']) == column['nullable'] == model['nullable']
        if clr == 'String':
            size = sql['max_length'] // (2 if sql['sql_type'] == 'nvarchar' else 1)
            assert size == column['maxLength']

def validate_manifest_pin(manifest, canonical):
    # Paths and generation time may differ in a portable replay; every source/shape/hash fact is pinned.
    ignored = {'sourcePath', 'outputPath', 'generatedUtc'}
    assert set(manifest) == set(canonical), 'manifest field set drift'
    for field in set(canonical) - ignored:
        assert manifest[field] == canonical[field], ('manifest pin drift', field)



from decimal import ROUND_HALF_UP, localcontext
from collections import defaultdict
COLUMNS = {
    'RPT_SEQ': 'rptSeq', 'FOREIGN_STUDENT_KEY': 'temporaryForeignStudentKey',
    'FOREIGN_STUDENT_SERIAL_KEY': 'foreignStudentSerialKey', 'RPT_MST_KEY': 'reportMasterKey',
    'DATA_SOURCE': 'dataSource', 'UNIVERSITY_KEY': 'universityKey', 'DEPARTMENT_ID': 'departmentId',
    'DEPARTMENT_NAME': 'departmentName', 'LEVEL': 'level', 'DNS': 'dns', 'NATION': 'nation',
    'AREA_NAME': 'areaName', 'IDENTITY_STATUS': 'identityStatus', 'ADMISSION': 'admission',
    'CLASS': 'class', 'FOREIGN_PERCENT': 'foreignPercent', 'GRADE': 'grade', 'GENDER': 'gender',
    'COUNT': 'count', 'HAVE_DATA': 'haveData', 'ACTIVE': 'active', 'TRX_DATE': None,
    'TRX_USER_KEY': 'transactionUserKey', 'TRX_USER_SERIAL_KEY': 'transactionUserSerialKey', 'DATA_TYPE': 'dataType',
}

PROFILE_ORDER=['current','graduate','by-grade']
def count(raw):
    value=str(raw).strip().replace(',','').replace('%','')
    if value in ('','-','--'):return None
    assert re.fullmatch(r'[+-]?[0-9]+(?:\.[0-9]*)?',value),('fixed source count token',raw)
    number=Decimal(value)
    assert number==number.to_integral_value() and -2147483648<=number<=2147483647,('fixed source count',raw)
    return int(number)
def round2(raw):
    with localcontext() as context:
        context.prec=60
        value=Decimal(str(raw or '0').replace(',','').replace('%','').strip() or '0')
        rounded=value.quantize(Decimal('.01'),rounding=ROUND_HALF_UP)
        assert rounded.copy_abs()<=Decimal('99999999.99')
        return rounded

def source_rows(matrix,headers,kind,universities,master,offset):
    sequence=offset
    for cells in matrix:
        row=dict(zip(headers,cells))
        def text(header,default='-'):
            value=str(row.get(header,'')).strip();return value or default
        current=kind=='current';graduate=kind=='graduate';school=text('學校代碼').zfill(4)
        assert school in universities and text('學年度')=='114'
        common=dict(reportMasterKey=master,dataSource='STAT',universityKey=universities[school],departmentId=text('科系代碼'),departmentName=text('科系名稱'),level=text('等級別'),dns=text('日夜別'),nation=text('國別代碼'),areaName='-',admission='-',foreignPercent=round2(row['日間學制境外學位生比例']) if current else Decimal(0),grade='-' if current else 'G' if graduate else text('年級別'),haveData='Y',active='N',transactionUserKey='Robot',transactionUserSerialKey=1,dataType='PERCENTAGE' if current else 'NATION')
        def emit(identity,gender,number):
            nonlocal sequence
            result=dict(rptSeq=sequence,temporaryForeignStudentKey=f'FS{sequence+1:010d}',foreignStudentSerialKey=1,**common,identityStatus=identity,gender=gender,count=number);sequence+=1;return result
        if current and count(row.get('在學總學生','')) is not None:yield emit('NormalTotal','-',count(row['在學總學生']))
        summary=[count(row.get('合計'+suffix,'')) for suffix in ('','男','女')]
        if all(x is not None for x in summary):assert summary[0]==summary[1]+summary[2]
        if not graduate:
            for gender,number in zip(('Male','Female'),summary[1:]):
                if number is not None:yield emit('ForeignTotal',gender,number)
        names=['外籍生' if current else '外國學生','僑生','港澳生','大陸地區來臺學位生']
        for identity,name in zip(('Foreign','Overseas','Hk','China'),names):
            if graduate:name='畢業'+name
            values=[count(row.get(name+suffix,'')) for suffix in ('','男','女')]
            if all(x is not None for x in values):assert values[0]==values[1]+values[2]
            for gender,number in zip(('-','Male','Female'),values):
                if number is not None and (current or gender!='-'):yield emit(identity,gender,number)

def verify_envelope(artifact,size,path):
    assert set(artifact)=={'schema','persistence','writePlan'}
    assert artifact['schema']=='ipweb.student.stat-foreign-student-statistics.persistence-artifact.v1'
    artifact_path=Path(artifact['persistence']['artifactPath']);assert artifact_path.is_absolute() and artifact_path.resolve()==path.resolve()
    assert artifact['persistence']==dict(provider='json',tableName='STAT_FOREIGN_STUDENT_STATISTICS',preparedRowCount=size,committedRowCount=size,artifactPath=str(artifact_path),hasDatabaseSideEffects=False)
    assert set(artifact['writePlan'])=={'tableName','dryRun','universityResolutionMode','rows'}
    assert artifact['writePlan']['tableName']=='STAT_FOREIGN_STUDENT_STATISTICS' and artifact['writePlan']['dryRun'] is True
    assert artifact['writePlan']['universityResolutionMode']=='Dapper'

def verify_db_row(actual,planned,index):
    assert list(actual)==list(COLUMNS)
    for column,field in COLUMNS.items():
        wanted=index if column=='RPT_SEQ' else f'{index+1:012X}' if column=='FOREIGN_STUDENT_KEY' else planned.get(field)
        if column=='TRX_DATE':assert re.fullmatch(r'[0-9]{4}/[0-9]{2}/[0-9]{2} [0-9]{2}:[0-9]{2}:[0-9]{2}',actual[column])
        else:assert actual[column]==wanted,(index,column,actual[column],wanted)

def grouped(rows):
    sums=defaultdict(lambda:[0,0,Decimal(0)])
    for row in rows:
        key=tuple(row[f] for f in ['dataType','identityStatus','gender','grade']);sums[key][0]+=1;sums[key][1]+=row['count'];sums[key][2]+=row['foreignPercent']
    return sums

def main():
    parser=argparse.ArgumentParser();parser.add_argument('--workdir',required=True,type=Path);parser.add_argument('--phase',choices=['before','after','both'],default='both');a=parser.parse_args();w=a.workdir
    manifests=sorted([read_json(x) for x in (w/'normalized').glob('*.manifest.json')],key=lambda m:PROFILE_ORDER.index(m['configId'].split('statistics-')[1]));pins=read_json(Path(__file__).with_name('source-manifests.json'));assert len(manifests)==len(pins)==3
    refs=read_json(w/'reference-snapshot.json');universities={x['UNIVERSITY_ID']:x['UNIVERSITY_KEY'] for x in refs};assert len(universities)==len(refs)==150
    masters=[x for x in read_json(w/'master-snapshot.json') if x['YEAR']==114 and x['SEMESTER']==1 and x['ACTIVE']=='Y'];assert len(masters)==1 and masters[0]['RPT_MST_KEY']=='RPTMST1141'
    bundle=read_json(w/'bundle-provenance.json');pin=read_json(Path(__file__).with_name('bundle-provenance.json'));assert bundle==pin and sha(w/'normalized-bundle.xlsx')==pin['sha256']
    sources=[]
    for m,pin,kind in zip(manifests,pins,PROFILE_ORDER):
        validate_manifest_pin(m,pin);assert m['appliedDataRowTransforms']==[];matrix=literal_rows(m)
        packed=worksheet(w/'normalized-bundle.xlsx',m['sourceSheet'],len(m['headers']));assert packed[1]==m['headers'];assert [r for i,r in sorted(packed.items()) if i>1]==matrix
        sources.append((matrix,m['headers'],kind))
    repo=next(p for p in Path(__file__).resolve().parents if (p/'IP_Web.sln').exists());ddl=canonical_schema(repo/'Docs/ERD/HEIP_114_PRODUCTION/tables/STAT_FOREIGN_STUDENT_STATISTICS.md');assert len(ddl)==25
    phases=['before','after'] if a.phase=='both' else [a.phase];facts=[]
    for phase in phases:
        artifact=read_json(w/f'{phase}-plan.json');verify_envelope(artifact,488766,(w/f'{phase}-plan.json').resolve());planned=artifact['writePlan']['rows'];assert len(planned)==488766
        offset=0;expected_groups=defaultdict(lambda:[0,0,Decimal(0)])
        for (matrix,headers,kind),size in zip(sources,[144630,52896,291240]):
            generated=0
            for expected in source_rows(matrix,headers,kind,universities,masters[0]['RPT_MST_KEY'],offset):
                assert planned[offset+generated]==expected,(phase,kind,generated,'all JSON fields')
                key=tuple(expected[f] for f in ['dataType','identityStatus','gender','grade']);g=expected_groups[key];g[0]+=1;g[1]+=expected['count'];g[2]+=expected['foreignPercent'];generated+=1
            assert generated==size;offset+=size
        assert offset==488766 and grouped(planned)==expected_groups
        groups=defaultdict(lambda:[0,0,Decimal(0)]);actual_count=0
        with (w/f'{phase}-db.jsonl').open() as stream:
            for line in stream:
                if not line.strip():continue
                row=json.loads(line,parse_float=Decimal);verify_db_row(row,planned[actual_count%488766],actual_count);projection={v:row[k] for k,v in COLUMNS.items() if v};key=tuple(projection[f] for f in ['dataType','identityStatus','gender','grade']);g=groups[key];g[0]+=1;g[1]+=projection['count'];g[2]+=projection['foreignPercent'];actual_count+=1
        assert actual_count==977532 and groups=={key:[value[0]*2,value[1]*2,value[2]*2] for key,value in expected_groups.items()}
        validate_schema(read_json(w/f'{phase}-schema.json'),ddl,read_json(w/f'{phase}-schema-probe.json'))
        seq=read_json(w/f'{phase}-sequence.json');assert len(seq)==1 and seq[0]['ID']=='SEQ_RPT' and seq[0]['NOW_VALUE']==977532
        for round in [1,2]:
            o=read_json(w/f'{phase}-round{round}-outcome.json');assert o['success'] and o['sourceRowCount']==45378 and o['preparedRowCount']==488766 and o['persistence']['committedRowCount']==488766;assert [t['stage'] for t in o['stageTraces']]==['ReadSource','Validate','ApplyBusinessRules','ShapeTarget','PrepareWrite','Commit','ProjectResult']
        facts.append(dict(phase=phase,wholeJson='PASS',all25DbFields='PASS',schema='PASS',sequence='PASS'))
        del artifact,planned
    print(json.dumps(dict(sourceRows=45378,rowsPerRun=488766,dbRows=977532,wholeLexical='PASS',normalizedBundleCells='PASS',sourcePins='PASS',phases=facts,groupedBuckets=len(expected_groups),numericTotals=[dict(group=list(k),rows=v[0],countSum=v[1],foreignPercentSum=str(v[2])) for k,v in sorted(expected_groups.items())],referenceMode='source-derived_plus_master_fixture',formalReferences='NOT_RUN')))
if __name__=='__main__':main()
