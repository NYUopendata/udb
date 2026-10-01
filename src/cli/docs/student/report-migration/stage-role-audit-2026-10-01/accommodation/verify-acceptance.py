"""Readonly full lexical/canonical-source-pinned accommodation oracle, actual reference snapshots."""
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



from decimal import InvalidOperation,ROUND_HALF_UP,ROUND_HALF_EVEN,localcontext
COLUMNS = dict(RPT_SEQ='rptSeq', ACCOMMODATION_KEY='temporaryKey', ACCOMMODATION_SERIAL_KEY='serialKey',
    DATA_SOURCE='dataSource', RPT_MST_KEY='reportMasterKey', UNIVERSITY_KEY='universityKey', COUNTY_ID='countyId',
    NUMBER_OF_APPLICANTS='numberOfApplicants', OWNERS_RESIDENCE_MALE='ownersResidenceMale',
    OWNERS_RESIDENCE_FEMALE='ownersResidenceFemale', RENT_RESIDENCE_MALE='rentResidenceMale',
    RENT_RESIDENCE_FEMALE='rentResidenceFemale', RESIDENCE_PERCENT='residencePercent', HAVE_DATA='haveData',
    ACTIVE='active', TRX_DATE=None, TRX_USER_KEY='transactionUserKey', TRX_USER_SERIAL_KEY='transactionUserSerialKey',
    GRADE='grade', OUTSIDE_RESIDENCE_MALE='outsideResidenceMale', OUTSIDE_RESIDENCE_FEMALE='outsideResidenceFemale')
NUMERIC = ['numberOfApplicants', 'ownersResidenceMale', 'ownersResidenceFemale', 'rentResidenceMale',
           'rentResidenceFemale', 'outsideResidenceMale', 'outsideResidenceFemale', 'residencePercent']


def fixed_source_number(raw):
    """Invariant/en-US lexical profile of the pinned source, not a culture-neutral parser."""
    value = '' if raw is None else str(raw).strip()
    negative = value.startswith('(') and value.endswith(')')
    if negative:
        value = value[1:-1]
        if value.startswith(('+', '-')):
            return None
    if not re.fullmatch(r'[+-]?(?:[0-9][0-9,]*(?:\.[0-9]*)?|\.[0-9]+)', value):
        return None
    try:
        number = Decimal(value.replace(',', ''))
        return number.copy_negate() if negative else number
    except InvalidOperation:
        return None


def legacy_decimal(raw):
    number = fixed_source_number(raw)
    if number is None:
        return Decimal(0)
    # .NET decimal has a 96-bit coefficient and scale 0..28. Parsing rounds ties to even.
    maximum = Decimal('79228162514264337593543950335')
    scale = min(28, max(0, -number.as_tuple().exponent))
    with localcontext() as context:
        context.prec = max(60, len(number.as_tuple().digits) + 30)
        while True:
            rounded = number.quantize(Decimal(1).scaleb(-scale), rounding=ROUND_HALF_EVEN)
            if rounded.copy_abs().scaleb(scale) <= maximum:
                return rounded
            if scale == 0:
                return Decimal(0)
            scale -= 1


def legacy_int(raw):
    # Int32.TryParse must reject a nonzero fractional tail before decimal's precision rounding.
    number = fixed_source_number(raw)
    return int(number) if number is not None and number == number.to_integral_value() and -(2**31) <= number <= 2**31-1 else 0


def round4(value):
    with localcontext() as context:
        context.prec=60
        return value.quantize(Decimal('.0001'), rounding=ROUND_HALF_UP)


def project_rows(rows,grade,offset,universities,counties,master):
    result=[]
    for index,row in enumerate(rows):
        values=[legacy_int(row[i]) for i in [5,7,8,10,11,13,14]]
        school=row[16].strip().zfill(4);assert school in universities
        seq=index+offset
        result.append(dict(rptSeq=seq,temporaryKey=f'AC{seq+1:010d}',serialKey=1,reportMasterKey=master,dataSource='STAT',universityKey=universities[school],countyId=counties.get(re.sub(r'[\d-]','',row[4]).strip(),''),grade=grade,**dict(zip(NUMERIC,values+[round4(legacy_decimal(row[15]))])),haveData='Y',active='N',transactionUserKey='Robot',transactionUserSerialKey=1))
    return result

def verify_plan(artifact,planned):
    assert artifact['schema']=='ipweb.student.stat-accommodation-status.persistence-artifact.v1'
    persistence=artifact['persistence'];assert set(persistence)=={'provider','preparedRowCount','committedRowCount','hasDatabaseSideEffects','artifactPath'}
    assert persistence['provider']=='json' and persistence['preparedRowCount']==len(planned) and persistence['committedRowCount']==len(planned) and persistence['hasDatabaseSideEffects'] is False
    assert artifact['writePlan']==dict(tableName='STAT_ACCOMMODATION_STATUS',dryRun=True,rows=planned)

def verify_db(actual,planned):
    assert len(actual)==len(planned)*2==658
    for index,row in enumerate(actual):
        assert list(row)==list(COLUMNS)
        for column,field in COLUMNS.items():
            wanted=index if column=='RPT_SEQ' else f'{index+1:012X}' if column=='ACCOMMODATION_KEY' else planned[index%329].get(field)
            if column=='TRX_DATE':assert re.fullmatch(r'[0-9]{4}/[0-9]{2}/[0-9]{2} [0-9]{2}:[0-9]{2}:[0-9]{2}',row[column])
            else:assert row[column]==wanted,(index,column,row[column],wanted)

def main():
    parser=argparse.ArgumentParser();parser.add_argument('--workdir',required=True,type=Path);parser.add_argument('--phase',choices=['before','after','both'],default='both');a=parser.parse_args();w=a.workdir
    manifests=sorted([read_json(x) for x in (w/'normalized').glob('*.manifest.json')],key=lambda m:m['configId']);pins=read_json(Path(__file__).with_name('source-manifests.json'));assert len(manifests)==len(pins)==2
    refs=read_json(w/'reference-snapshot.json');universities={x['UNIVERSITY_ID']:x['UNIVERSITY_KEY'] for x in refs};assert len(universities)==len(refs)==150
    cityrows=read_json(w/'city-snapshot.json');counties={x['DATA_NAME']:x['DATA_ID'] for x in cityrows};assert len(counties)==len(cityrows)==22
    repo=next(p for p in Path(__file__).resolve().parents if (p/'CHARTER.md').exists());fixture=read_json(repo/'src/cli/docs/student/report-migration/stat-accommodation-status/simulated-city-reference.json');assert fixture['mode']=='simulated';assert counties=={x['data_name']:x['data_id'] for x in fixture['rows']}
    masters=[x for x in read_json(w/'master-snapshot.json') if x['YEAR']==114 and x['SEMESTER']==1 and x['ACTIVE']=='Y'];assert len(masters)==1 and masters[0]['RPT_MST_KEY']=='RPTMST1141'
    planned=[];subtotalChecks=0;formulaExceptions=[]
    for m,pin in zip(manifests,pins):
        validate_manifest_pin(m,pin);rows=literal_rows(m);assert m['appliedDataRowTransforms']==[]
        grade='N' if m['configId'].endswith('-all') else '1';assert len(rows)==(166 if grade=='N' else 163)
        for index,row in enumerate(rows):
            assert row[0]=='114';county=re.sub(r'[\d-]','',row[4]).strip();assert county in counties
            for total,male,female in [(6,7,8),(9,10,11),(12,13,14)]:assert legacy_int(row[total])==legacy_int(row[male])+legacy_int(row[female]);subtotalChecks+=1
            own,rent,outside=[legacy_int(row[i]) for i in [6,9,12]];ratio=Decimal(100)*(own+rent)/(own+rent+outside) if own+rent+outside else Decimal(0)
            if abs(ratio-legacy_decimal(row[15]))>Decimal('.051'):formulaExceptions.append(dict(sheet=m['sourceSheet'],sourceRow=index+m['sourceDataStartRow'],supplied=str(legacy_decimal(row[15])),calculated=str(ratio)))
        planned+=project_rows(rows,grade,len(planned),universities,counties,masters[0]['RPT_MST_KEY'])
    ddl=canonical_schema(repo/'Docs/ERD/HEIP_114_PRODUCTION/tables/STAT_ACCOMMODATION_STATUS.md');assert len(ddl)==21
    phases=['before','after'] if a.phase=='both' else [a.phase]
    for phase in phases:
        artifact=read_json(w/f'{phase}-plan.json');verify_plan(artifact,planned);assert Path(artifact['persistence']['artifactPath'])==(w/f'{phase}-plan.json').resolve()
        actual_db=read_json(w/f'{phase}-db.json');verify_db(actual_db,planned)
        totals={field:sum((row[field] for row in planned),Decimal(0)) for field in NUMERIC}
        for field,total in totals.items():
            column=next(column for column,key in COLUMNS.items() if key==field)
            assert sum((row[column] for row in actual_db),Decimal(0))==total*2,('numeric total',field)
            assert sum((row[field] for row in artifact['writePlan']['rows']),Decimal(0))==total,('JSON numeric total',field)
        validate_schema(read_json(w/f'{phase}-schema.json'),ddl,read_json(w/f'{phase}-schema-probe.json'))
        sequence=read_json(w/f'{phase}-sequence.json');assert len(sequence)==1 and sequence[0]['ID']=='SEQ_RPT' and sequence[0]['NOW_VALUE']==658
        for round in [1,2]:
            outcome=read_json(w/f'{phase}-round{round}-outcome.json');assert outcome['success'] and outcome['sourceRowCount']==outcome['preparedRowCount']==329;assert [x['stage'] for x in outcome['stageTraces']]==['ReadSource','Validate','ApplyBusinessRules','ShapeTarget','PrepareWrite','Commit','ProjectResult']
    print(json.dumps(dict(sourceRows=329,rowsPerRun=329,dbRows=658,phases=phases,wholeLexical='PASS',wholePlan='PASS',all21DbFields='PASS',schema='PASS',sequence='PASS',numericTotals={k:str(v) for k,v in totals.items()},dbNumericTotals={k:str(v*2) for k,v in totals.items()},countyGradeBuckets=len({(r['countyId'],r['grade']) for r in planned}),subtotalChecks=subtotalChecks,formulaExceptions=formulaExceptions,referenceMode='simulated',formalReferences='NOT_RUN')))
if __name__=='__main__':main()
