"""Read-only pinned suspension whole source/JSON/DB/schema oracle; references remain simulated."""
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

def materialized_headers(path, name, width, header_rows):
    rows=worksheet(path,name,width)
    def position(cell):
        match=re.fullmatch(r'([A-Z]+)([0-9]+)',cell);assert match
        column=0
        for letter in match[1]:column=column*26+ord(letter)-64
        return int(match[2]),column-1
    with zipfile.ZipFile(path) as archive:
        workbook=ET.fromstring(archive.read('xl/workbook.xml'));sheet=next(x for x in workbook.findall('s:sheets/s:sheet',NS) if x.get('name')==name);rid=sheet.get('{http://schemas.openxmlformats.org/officeDocument/2006/relationships}id');rels=ET.fromstring(archive.read('xl/_rels/workbook.xml.rels'));target=next(x.get('Target') for x in rels if x.get('Id')==rid);entry=target.lstrip('/') if target.startswith('/') else 'xl/'+target;xml=ET.fromstring(archive.read(entry))
        for merged in xml.findall('s:mergeCells/s:mergeCell',NS):
            start,end=merged.get('ref').split(':');first,left=position(start);last,right=position(end)
            if first>header_rows:continue
            assert last<=header_rows and right<width
            anchor=rows[first][left]
            for row in range(first,last+1):
                for column in range(left,right+1):
                    assert rows[row][column] in ('',anchor)
                    rows[row][column]=anchor
    return [rows[row] for row in range(1,header_rows+1)]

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
NUMERIC=['totalSuspensionByYear','originalSchool','otherSchool','notStudying','originalSameDegree','originalDifferentDegree','otherSameDegree','otherDifferentDegree']
COLUMNS=dict(RPT_SEQ='rptSeq',YEAR='year',DATA_SOURCE='dataSource',UNIVERSITY_KEY='universityKey',EDU_SYSTEM_ID='educationSystemId',TOTAL_SUSPENSION_BY_YEAR=NUMERIC[0],STUDY_IN_ORIGINAL_SCHOOL_ON_FIRST_SEMISTER_OF_NEXT_YEAR=NUMERIC[1],STUDY_IN_OTHER_SCHOOL_ON_FIRST_SEMISTER_OF_NEXT_YEAR=NUMERIC[2],NOT_STUDY_ON_FIRST_SEMISTER_OF_NEXT_YEAR=NUMERIC[3],STUDY_IN_ORIGINAL_SAME_SYSTEM=NUMERIC[4],STUDY_IN_ORIGINAL_DIFF_SYSTEM=NUMERIC[5],STUDY_IN_OTHER_SAME_SYSTEM=NUMERIC[6],STUDY_IN_OTHER_DIFF_SYSTEM=NUMERIC[7],ACTIVE='active',TRX_DATE=None,TRX_USER_KEY='transactionUserKey',TRX_USER_SERIAL_KEY='transactionUserSerialKey')
def count(raw):
    raw=raw.strip();assert re.fullmatch(r'[+-]?[0-9]+',raw),raw
    value=int(raw);assert -(2**31)<=value<=2**31-1;return value

def project(row,index,universities,degrees):
    return dict(rptSeq=index,year=113,dataSource='STUDB',universityKey=universities[row[2].strip().zfill(4)],educationSystemId=degrees.get(row[4].strip(),''),**dict(zip(NUMERIC,[count(x) for x in row[5:13]])),active='N',transactionUserKey='Robot',transactionUserSerialKey=1)

def envelope(artifact,size,path):
    assert set(artifact)=={'schema','persistence','writePlan'}
    assert artifact['schema']=='ipweb.student.studb-suspension-status.persistence-artifact.v1'
    assert artifact['persistence']==dict(provider='json',preparedRowCount=size,committedRowCount=size,hasDatabaseSideEffects=False,artifactPath=str(path.absolute()))
    assert set(artifact['writePlan'])=={'tableName','dryRun','rows'}
    assert artifact['writePlan']['tableName']=='STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_SUSPENSION_STUDENT' and artifact['writePlan']['dryRun'] is True

def db_row(actual,planned,index):
    assert list(actual)==list(COLUMNS)
    for column,field in COLUMNS.items():
        if column=='RPT_SEQ':assert actual[column]==index
        elif column=='TRX_DATE':assert re.fullmatch(r'\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}',actual[column])
        else:assert actual[column]==planned[field],(column,actual[column],planned[field])

def main():
    parser=argparse.ArgumentParser();parser.add_argument('--workdir',required=True,type=Path);parser.add_argument('--phase',choices=['before','after','both'],default='both');a=parser.parse_args();w=a.workdir
    m=read_json(next((w/'normalized').glob('*.manifest.json')));pin=read_json(Path(__file__).with_name('source-manifest.json'));validate_manifest_pin(m,pin);assert m['appliedDataRowTransforms']==[];source=literal_rows(m);assert len(source)==631 and len(m['headers'])==13
    repo=next(x for x in Path(__file__).resolve().parents if (x/'CHARTER.md').exists());original=read_json(repo/'src/cli/docs/student/report-migration/studb-suspension-status/source-facts.json');assert original['sourceSha256']==m['sourceSha256'] and original['academicYear']==113 and original['sheet']==m['sourceSheet']=='休學(全)';assert materialized_headers(m['sourcePath'],'休學(全)',13,2)==original['materializedHeaderMatrix']
    school=read_json(w/'full-schools.json');universities={r['UNIVERSITY_ID']:r['UNIVERSITY_KEY'].strip() for r in school if r['ACTIVE']=='Y'};assert len(school)==len(universities)==149
    refs=read_json(w/'full-education.json');degrees={r['HEIP_EDU_SYSTEM_NAME']:r['HEIP_EDU_SYSTEM'].strip() for r in refs};assert len(refs)==len(degrees)==8
    fixture=read_json(repo/'src/cli/docs/student/report-migration/studb-suspension-status/simulated-education-system-reference.json');assert fixture['mode']=='simulated' and degrees=={r['heip_edu_system_name']:r['heip_edu_system'] for r in fixture['rows']}
    expected=[project(row,i,universities,degrees) for i,row in enumerate(source)];buckets=defaultdict(lambda:[0]*9)
    for row in expected:
        assert row['totalSuspensionByYear']==row['originalSchool']+row['otherSchool']+row['notStudying'];assert row['originalSchool']==row['originalSameDegree']+row['originalDifferentDegree'];assert row['otherSchool']==row['otherSameDegree']+row['otherDifferentDegree'];key=(row['year'],row['educationSystemId']);buckets[key]=[x+y for x,y in zip(buckets[key],[1]+[row[f] for f in NUMERIC])]
    assert [sum(r[f] for r in expected) for f in NUMERIC]==original['numericTotals']
    ddl=canonical_schema(repo/'Docs/ERD/HEIP_114_PRODUCTION/tables/STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_SUSPENSION_STUDENT.md');assert len(ddl)==17;facts=[]
    for phase in ['before','after'] if a.phase=='both' else [a.phase]:
        artifact=read_json(w/f'{phase}-plan.json');envelope(artifact,631,w/f'{phase}-plan.json');assert artifact['writePlan']['rows']==expected
        actual=read_json(w/f'{phase}-db.json');assert len(actual)==1262;groups=defaultdict(lambda:[0]*9)
        for i,row in enumerate(actual):
            planned=expected[i%631];db_row(row,planned,i);key=(row['YEAR'],row['EDU_SYSTEM_ID']);groups[key]=[x+y for x,y in zip(groups[key],[1]+[row[c] for c,f in COLUMNS.items() if f in NUMERIC])]
        assert groups=={k:[x*2 for x in v] for k,v in buckets.items()};validate_schema(read_json(w/f'{phase}-schema.json'),ddl,read_json(w/f'{phase}-schema-probe.json'));seq=read_json(w/f'{phase}-sequence.json');assert len(seq)==1 and seq[0]['ID']=='SEQ_RPT' and seq[0]['NOW_VALUE']==1262
        for round in [1,2]:
            o=read_json(w/f'{phase}-round{round}-outcome.json');assert o['success'] and o['sourceRowCount']==o['preparedRowCount']==631 and o['persistence']==dict(provider='mssql',preparedRowCount=631,committedRowCount=631,hasDatabaseSideEffects=True);assert [t['stage'] for t in o['stageTraces']]==['ReadSource','Validate','ApplyBusinessRules','ShapeTarget','PrepareWrite','Commit','ProjectResult']
        facts.append(dict(phase=phase,wholeJson='PASS',all17DbFields='PASS',schema='PASS',sequence='PASS'))
    print(json.dumps(dict(sourceRows=631,rowsPerRun=631,dbRows=1262,lexical='PASS',sourcePins='PASS',sourceYear='PASS',phases=facts,numericBuckets=len(buckets),sourceSubtotalChecks=1893,numericTotals=[dict(year=k[0],educationSystemId=k[1],values=v) for k,v in sorted(buckets.items())],referenceMode='authorized-simulated',formalReferences='NOT_RUN')))
if __name__=='__main__':main()
