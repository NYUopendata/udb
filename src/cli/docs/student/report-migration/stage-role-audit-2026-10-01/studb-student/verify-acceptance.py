"""Read-only pinned student statistics whole source/JSON/DB/schema oracle; fixed legacy degree codes require no reference lookup."""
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

from collections import defaultdict
HEADERS=['博士班','碩士班(日間)','碩士在職專班','學士班(日間)','學士班(進修)','二專(日間)','二專(進修)','五專']
CODES=['D','MR','MT','4R','4T','2R','2T','5']
COLUMNS=dict(RPT_SEQ='rptSeq',STUDB_STUDENT_KEY='studentKey',STUDB_STUDENT_SERIAL_KEY='studentSerialKey',YEAR='year',DATA_SOURCE='dataSource',UNIVERSITY_KEY='universityKey',EDU_SYSTEM_ID='educationSystemId',COUNT='count',HAVE_DATA='haveData',ACTIVE='active',TRX_DATE=None,TRX_USER_KEY='transactionUserKey',TRX_USER_SERIAL_KEY='transactionUserSerialKey')
def count(raw):
    # Pinned source grammar only. Runtime retains TypeDescriptor signed and hexadecimal forms.
    raw=raw.strip();assert raw=='' or re.fullmatch(r'[+-]?[0-9]+',raw),raw
    value=int(raw or '0');assert -(2**31)<=value<=2**31-1;return value

def project(row,index,universities):
    return [dict(rptSeq=index*8+j,studentKey=f'{index*8+j+1:012X}',studentSerialKey=1,year=114,dataSource='STUDB',universityKey=universities[row[2].strip().zfill(4)],educationSystemId=code,count=count(raw),haveData='Y',active='N',transactionUserKey='Robot',transactionUserSerialKey=1) for j,(code,raw) in enumerate(zip(CODES,row[4:12]))]

def envelope(artifact,size,path):
    assert set(artifact)=={'schema','persistence','writePlan'}
    assert artifact['schema']=='ipweb.student.studb-student-statistics.persistence-artifact.v1'
    assert artifact['persistence']==dict(provider='json',preparedRowCount=size,committedRowCount=size,hasDatabaseSideEffects=False,artifactPath=str(path.absolute()))
    assert set(artifact['writePlan'])=={'tableName','dryRun','rows'}
    assert artifact['writePlan']['tableName']=='STUDB_STUDENT_STATISTICS' and artifact['writePlan']['dryRun'] is True

def db_row(actual,planned,index):
    assert list(actual)==list(COLUMNS)
    for column,field in COLUMNS.items():
        if column=='RPT_SEQ':assert actual[column]==index
        elif column=='STUDB_STUDENT_KEY':assert actual[column]==f'{index+1:012X}'
        elif column=='TRX_DATE':assert re.fullmatch(r'\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}',actual[column])
        else:assert actual[column]==planned[field],(column,actual[column],planned[field])

def main():
    parser=argparse.ArgumentParser();parser.add_argument('--workdir',required=True,type=Path);parser.add_argument('--phase',choices=['before','after','both'],default='both');a=parser.parse_args();w=a.workdir
    m=read_json(next((w/'normalized').glob('*.manifest.json')));pin=read_json(Path(__file__).with_name('source-manifest.json'));validate_manifest_pin(m,pin);assert m['appliedDataRowTransforms']==[];source=literal_rows(m);assert len(source)==147 and len(m['headers'])==12 and m['headers'][4:]==HEADERS
    repo=next(x for x in Path(__file__).resolve().parents if (x/'CHARTER.md').exists());original=read_json(repo/'src/cli/docs/student/report-migration/studb-student-statistics/source-facts.json');assert original['sourceSha256']==m['sourceSha256'] and original['academicYear']==114 and original['sheet']==m['sourceSheet']=='114在學生';assert original['degreeMapping']==[dict(sourceHeader=h,code=c) for h,c in zip(HEADERS,CODES)]
    school=read_json(w/'full-schools.json');universities={r['UNIVERSITY_ID']:r['UNIVERSITY_KEY'].strip() for r in school if r['ACTIVE']=='Y'};assert len(school)==len(universities)==149
    expected=[r for i,row in enumerate(source) for r in project(row,i,universities)];assert len(expected)==1176;buckets=defaultdict(lambda:[0,0])
    for row in expected:key=(row['year'],row['educationSystemId']);buckets[key][0]+=1;buckets[key][1]+=row['count']
    assert [buckets[(114,c)][1] for c in CODES]==original['numericTotals']
    ddl=canonical_schema(repo/'Docs/ERD/HEIP_114_PRODUCTION/tables/STUDB_STUDENT_STATISTICS.md');assert len(ddl)==13;facts=[]
    for phase in ['before','after'] if a.phase=='both' else [a.phase]:
        artifact=read_json(w/f'{phase}-plan.json');envelope(artifact,1176,w/f'{phase}-plan.json');assert artifact['writePlan']['rows']==expected
        actual=read_json(w/f'{phase}-db.json');assert len(actual)==2352;groups=defaultdict(lambda:[0,0])
        for i,row in enumerate(actual):
            planned=expected[i%1176];db_row(row,planned,i);key=(row['YEAR'],row['EDU_SYSTEM_ID']);groups[key][0]+=1;groups[key][1]+=row['COUNT']
        assert groups=={k:[x*2 for x in v] for k,v in buckets.items()};assert sum(r['COUNT']==0 for r in actual)==1062;validate_schema(read_json(w/f'{phase}-schema.json'),ddl,read_json(w/f'{phase}-schema-probe.json'));seq=read_json(w/f'{phase}-sequence.json');assert len(seq)==1 and seq[0]['ID']=='SEQ_RPT' and seq[0]['NOW_VALUE']==2352
        for round in [1,2]:
            o=read_json(w/f'{phase}-round{round}-outcome.json');assert o['success'] and o['sourceRowCount']==147 and o['preparedRowCount']==1176 and o['persistence']==dict(provider='mssql',preparedRowCount=1176,committedRowCount=1176,hasDatabaseSideEffects=True);assert [t['stage'] for t in o['stageTraces']]==['ReadSource','Validate','ApplyBusinessRules','ShapeTarget','PrepareWrite','Commit','ProjectResult']
        facts.append(dict(phase=phase,wholeJson='PASS',all13DbFields='PASS',schema='PASS',sequence='PASS'))
    print(json.dumps(dict(sourceRows=147,rowsPerRun=1176,dbRows=2352,lexical='PASS',sourcePins='PASS',yearAndFixedCodes='PASS',phases=facts,numericBuckets=8,zeroRowsTwoRuns=1062,numericTotals=[dict(year=k[0],educationSystemId=k[1],values=v) for k,v in sorted(buckets.items())],degreeReferences='NOT_REQUIRED',formalSchoolReferences='NOT_RUN')))
if __name__=='__main__':main()
