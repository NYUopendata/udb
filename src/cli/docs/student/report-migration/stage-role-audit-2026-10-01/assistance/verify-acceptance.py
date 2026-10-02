"""Readonly independent assistance lexical/all-plan/all-DB/schema oracle; fixed source pins."""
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



MAPPING = {'大專校院弱勢學生助學金': 'A', '工讀助學金': 'E', '生活助學金': 'B',
           '研究生獎助學金': 'F', '緊急紓困助學金': 'C', '住宿優惠': 'D'}
COLUMNS = dict(RPT_SEQ='rptSeq', ASSISTANCES_KEY='temporaryKey', ASSISTANCES_SERIAL_KEY='serialKey',
               DATA_SOURCE='dataSource', RPT_MST_KEY='reportMasterKey', UNIVERSITY_KEY='universityKey',
               MEASURES_KIND='measuresKind', GENDER='gender', COUNT='count', MOE_DOLLAR='moeDollar',
               SCHOOL_DOLLAR='schoolDollar', HAVE_DATA='haveData', ACTIVE='active', TRX_DATE=None,
               TRX_USER_KEY='transactionUserKey', TRX_USER_SERIAL_KEY='transactionUserSerialKey')


def legacy_int(value):
    text = '' if value is None else str(value).strip()
    if not re.fullmatch(r'[+-]?[0-9]+', text):
        return 0
    value = int(text)
    return value if -(2**31) <= value <= 2**31 - 1 else 0


def expected_rows(source, headers, universities, master):
    assert len(source)==303
    result=[]
    for gender,suffix in [('Male','男'),('Female','女')]:
        for index,cells in enumerate(source):
            row={h:cells[i].strip() for i,h in enumerate(headers)}
            assert row['學年度']=='113' and row['學期'] in ('上','1')
            school=row['學校代碼'].zfill(4);assert school in universities
            count=legacy_int(row['補助人數(次)'+suffix]);moe=legacy_int(row['教育部補助經費(A)'+suffix]);money=legacy_int(row['學校自籌經費(B)'+suffix])
            assert legacy_int(row['經費總和(C=A+B)'+suffix])==moe+money,(index,suffix)
            result.append(dict(rptSeq=len(result),temporaryKey=f'AS{len(result)+1:010d}',serialKey=1,
                reportMasterKey=master,dataSource='TVEDB',universityKey=universities[school],measuresKind=MAPPING.get(row['助學措施類別'],row['助學措施類別']),gender=gender,count=count,moeDollar=moe,schoolDollar=money,haveData='Y',active='N',transactionUserKey='Robot',transactionUserSerialKey=1))
    return result

def verify_db(actual,planned):
    assert len(actual)==len(planned)*2==1212
    for index,row in enumerate(actual):
        assert list(row)==list(COLUMNS),'missing/extra/order database columns'
        for column,field in COLUMNS.items():
            wanted=index if column=='RPT_SEQ' else f'{index+1:012X}' if column=='ASSISTANCES_KEY' else planned[index%606].get(field)
            if column=='TRX_DATE':assert re.fullmatch(r'[0-9]{4}/[0-9]{2}/[0-9]{2} [0-9]{2}:[0-9]{2}:[0-9]{2}',row[column])
            else:assert row[column]==wanted,(index,column,row[column],wanted)

def verify_plan(artifact,planned):
    assert artifact['schema']=='ipweb.student.sird-assistances-for-student.persistence-artifact.v1'
    persistence=artifact['persistence']
    assert set(persistence)=={'provider','preparedRowCount','committedRowCount','hasDatabaseSideEffects','artifactPath'}
    assert persistence['provider']=='json' and persistence['preparedRowCount']==len(planned) and persistence['committedRowCount']==len(planned)
    assert persistence['hasDatabaseSideEffects'] is False and isinstance(persistence['artifactPath'],str)
    assert artifact['writePlan']==dict(tableName='SIRD_ASSISTANCES_FOR_STUDENT',dryRun=True,rows=planned)

def main():
    parser=argparse.ArgumentParser();parser.add_argument('--workdir',type=Path,required=True);parser.add_argument('--phase',choices=['before','after','both'],default='both');a=parser.parse_args();w=a.workdir
    m=read_json(next((w/'normalized').glob('*.manifest.json')));pin=read_json(Path(__file__).with_name('source-manifest.json'));validate_manifest_pin(m,pin);raw=literal_rows(m);assert m['appliedDataRowTransforms']==[]
    refs=read_json(w/'reference-snapshot.json');universities={x['UNIVERSITY_ID']:x['UNIVERSITY_KEY'] for x in refs};assert len(universities)==len(refs)==150
    masters=[x for x in read_json(w/'master-snapshot.json') if x['YEAR']==113 and x['SEMESTER']==1 and x['ACTIVE']=='Y'];assert len(masters)==1;master=masters[0]['RPT_MST_KEY'];assert master=='RPTMST1131'
    planned=expected_rows(raw,m['headers'],universities,master)
    ddl=canonical_schema(next(p for p in Path(__file__).resolve().parents if (p/'CHARTER.md').exists())/'Docs/ERD/HEIP_114_PRODUCTION/tables/SIRD_ASSISTANCES_FOR_STUDENT.md')
    phases=['before','after'] if a.phase=='both' else [a.phase]
    for phase in phases:
        artifact=read_json(w/f'{phase}-plan.json');verify_plan(artifact,planned)
        assert Path(artifact['persistence']['artifactPath'])==(w/f'{phase}-plan.json').resolve()
        verify_db(read_json(w/f'{phase}-db.json'),planned)
        validate_schema(read_json(w/f'{phase}-schema.json'),ddl,read_json(w/f'{phase}-schema-probe.json'))
        sequence=read_json(w/f'{phase}-sequence.json');assert len(sequence)==1 and sequence[0]['ID']=='SEQ_RPT' and sequence[0]['NOW_VALUE']==1212
        for round in [1,2]:
            outcome=read_json(w/f'{phase}-round{round}-outcome.json');assert outcome['success'] and outcome['sourceRowCount']==303 and outcome['preparedRowCount']==606
            assert [x['stage'] for x in outcome['stageTraces']]==['ReadSource','Validate','ApplyBusinessRules','ShapeTarget','PrepareWrite','Commit','ProjectResult']
    print(json.dumps(dict(sourceRows=303,rowsPerRun=606,dbRows=1212,phases=phases,wholeLexical='PASS',wholePlan='PASS',all16DbFields='PASS',schema='PASS',sequence='PASS',sourceTotals=606,formalReferences='NOT_RUN',hedbSource='DEFERRED')))
if __name__=='__main__':main()
