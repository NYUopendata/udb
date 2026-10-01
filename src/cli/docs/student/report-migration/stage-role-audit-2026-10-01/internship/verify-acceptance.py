"""Independent lexical source, full artifact, parent/detail SQL keys and schema oracle; read only."""
from pathlib import Path
from decimal import Decimal, ROUND_HALF_UP, localcontext
from xml.etree import ElementTree as ET
import argparse,hashlib,json,re,zipfile,unicodedata
NS = {'s': 'http://schemas.openxmlformats.org/spreadsheetml/2006/main'}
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
    for match in re.finditer(r'^\s*\[(\w+)\]\s+(INT|VARCHAR|NVARCHAR|DECIMAL)(?:\((\d+)(?:,\s*(\d+))?\))?\s*(NOT NULL)?\s*,?\s*$', text, re.M):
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


TABLES=['SIRD_STUDENT_INTERNSHIP_INSTITUTION','SIRD_STUDENT_INTERNSHIP_EQUITY','SIRD_STUDENT_INTERNSHIP_SITUATION','SIRD_STUDENT_INTERNSHIP_PERIOD_STATS','SIRD_STUDENT_INTERNSHIP_PERIOD_HOURS']
TAGS=['institution','equity','situation','stats','hours']
ROWS=['institutionRows','equityRows','situationRows','statRows','hourRows']
EQUITIES=[('投保勞保','insurance','i1'),('投保校外實習保險','insurance','i2'),('投保兩者皆有','insurance','i3'),('投保兩者皆無','insurance','i4'),('待遇工資','salary','s1'),('待遇獎學金','salary','s2'),('待遇津貼','salary','s3'),('待遇無','salary','s4')]
PERIODS=[('寒假','winter'),('暑假','summer'),('全學期/單一學期','semester'),('學期期間','in_semester'),('全學年','year')]
FIELD_MAP={'rpt_seq':'rptSeq','serial_number':'serialNumber','id':'id','year':'year','data_source':'dataSource','university_key':'universityKey','isced_id':'departmentId','department_name':'departmentName','school_system_id':'schoolSystemId','industry':'industry','count':'count','internship_id':'internshipId','equity':'equity','item':'item','situation_id':'situationId','internship':'internship','gender':'gender','total_hour':'totalHour','active':'active','trx_user':'transactionUser','trx_user_serial_key':'transactionUserSerialKey'}
def count(raw):
    value=raw.replace(',','').strip();assert re.fullmatch(r'[+-]?\d+',value);n=int(value);assert 0<=n<=2147483647;return n
def hours(raw):
    value=raw.replace(',','').strip()
    assert re.fullmatch(r'[+-]?(?:\d+(?:\.\d*)?|\.\d+)',value) or re.fullmatch(r'(?:\d+(?:\.\d*)?|\.\d+)\s*[+-]',value)
    if value.endswith(('+','-')):value=value[-1]+value[:-1].strip()
    with localcontext() as context:
        context.prec=60
        n=Decimal(value);assert 0<=n<=Decimal('79228162514264337593543950335')
        n=n.quantize(Decimal('.01'),rounding=ROUND_HALF_UP)
    assert n<=Decimal('99999999.99');return n
def business_id(kind,c):
    parts=[c['學年度'].replace('學年度','').strip(),'S21' if kind=='institution' else 'S20',c['學校代碼'].zfill(4),c['學系代碼']]
    parts += [hashlib.sha256(c[k].encode()).hexdigest()[:12].upper() for k in ['學系名稱','學制名稱']+(['實習機構行業別'] if kind=='institution' else [])]
    value='-'.join(parts);assert len(value)<=(70 if kind=='institution' else 50);return value

def lookup_system(name,reference):
    rows=sorted((r for r in reference if r['SYSTEM_NAME'].strip()==name),key=lambda r:r['SYSTEM_DET_KEY'])
    assert rows and rows[0]['SYSTEM_DET_KEY'].strip() and rows[0]['SCHOOL_SYSTEM'].strip(),('missing/halfblankTOP1',name)
    return rows[0]['SYSTEM_DET_KEY'].strip()
def expected_plan(kind,mode,source,headers,schools,systems,after=False):
    parents=[];equities=[];stats=[];hourrows=[]
    audit={'serialNumber':1,'active':'N','transactionUser':'Robot','transactionUserSerialKey':1}
    for index,cells in enumerate(source):
        c=dict(zip(headers,(v.strip() for v in cells)));identity=business_id(kind,c)
        parent=dict(audit,rptSeq=index,id=identity,year=c['學年度'].replace('學年度','').strip(),dataSource=mode.upper(),universityKey=schools[c['學校代碼'].zfill(4)],departmentId=c['學系代碼'],departmentName=unicodedata.normalize('NFKC',c['學系名稱']) if after and kind=='institution' else c['學系名稱'],schoolSystemId=lookup_system(c['學制名稱'],systems))
        if kind=='institution':
            parent.update(industry=c['實習機構行業別'],count=count(c['實習機構數']))
            for header,typ,item in EQUITIES:equities.append(dict(audit,rptSeq=len(equities),internshipId=identity,equity=typ,item=item,count=count(c[header])))
        else:
            for header,period in PERIODS:
                for gender,label in [('男','Male'),('女','Female')]:stats.append(dict(audit,rptSeq=len(stats),situationId=identity,internship=period,gender=label,count=count(c[header+'實習人次'+gender])))
                hourrows.append(dict(audit,rptSeq=len(hourrows),situationId=identity,internship=period,totalHour=hours(c[header+'實習總時數'])))
        parents.append(parent)
    common={'primaryTableName':TABLES[0 if kind=='institution' else 2],'dryRun':True,'universityResolutionMode':'Dapper'}
    if kind=='institution':common.update(detailTableName=TABLES[1],institutionRows=parents,equityRows=equities)
    else:common.update(statsTableName=TABLES[3],hoursTableName=TABLES[4],situationRows=parents,statRows=stats,hourRows=hourrows)
    return common

def sql_row(row,index,columns,tag,phase,before_exceptions):
    expected={name:row[FIELD_MAP[name]] for name in columns if name!='trx_date'};expected['rpt_seq']=index
    if 'year' in expected:expected['year']=int(expected['year'])
    if phase=='before' and tag=='institution' and index in before_exceptions:
        exception=before_exceptions[index];assert expected['id']==exception['id'] and expected['department_name']==exception['source'];expected['department_name']=exception['db']
    return expected

def validate_row(actual,expected):
    assert set(actual)==set(expected)|{'trx_date'},'exact SQL column set mismatch'
    for name,value in expected.items():assert actual[name]==value,(name,actual[name],value)
    assert re.fullmatch(r'\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}',actual['trx_date'])

def require_schema_probes(workdir):
    return {tag:read_json(workdir/f'{tag}-schema-probe.json') for tag in TAGS}

def main():
    parser=argparse.ArgumentParser();parser.add_argument('--workdir',type=Path,required=True);parser.add_argument('--before-only',action='store_true');args=parser.parse_args();w=args.workdir
    probes=require_schema_probes(w)
    packet=Path(__file__).parent;pins=read_json(packet/'source-manifests.json');manifests=[read_json(p) for p in (w/'normalized').glob('*.manifest.json')]
    schools={r['UNIVERSITY_ID'].strip():r['UNIVERSITY_KEY'] for r in read_json(w/'reference-snapshot.json')};systems=read_json(w/'system-reference-snapshot.json');profiles=[]
    phases=['before'] if args.before_only else ['before','after'];expected={phase:{r:[] for r in ROWS} for phase in phases}
    for kind in ['institution','situation']:
        for mode in ['hedb','tvedb']:
            config='student-internship-'+kind+'-'+mode;selected=[m for m in manifests if m['configId']==config];assert len(selected)==1;m=selected[0];validate_manifest_pin(m,next(p for p in pins if p['configId']==config));literal=literal_rows(m)
            for phase in phases:
                plan=expected_plan(kind,mode,literal,m['headers'],schools,systems,phase=='after');artifact=read_json(w/f'{phase}-{config}-plan.json');assert artifact['schema']==f'ipweb.student.student-internship-{kind}.persistence-artifact.v1';assert artifact['writePlan']==plan,('whole ordered plan',phase,config)
                for rows in ROWS:expected[phase][rows].extend(plan.get(rows,[]))
            profiles.append({'configId':config,'sourceRows':len(literal),'sourceSha256':m['sourceSha256'],'normalizedSha256':m['outputSha256'],'lexicalMatrix':'PASS','wholeOrderedPlan':'PASS'})
    text=read_json(packet/'before-department-text-facts.json');assert len(text['institution_changes'])==17 and len(text['institution_nfkc'])==17 and text['situation_changes']==[]
    exceptions={r['index']:r for r in text['institution_changes']};assert len(exceptions)==17
    for r in text['institution_nfkc']:assert unicodedata.normalize('NFKC',r['source'])==r['target'] and exceptions[r['index']]['id']==r['id'] and exceptions[r['index']]['db']==r['target']
    results=[];repo=packet.resolve().parents[6]
    for phase in phases:
        rounds=1 if phase=='before' else 2;counts={};sums={}
        for tag,table,rows in zip(TAGS,TABLES,ROWS):
            planrows=expected[phase][rows];actual=read_json(w/f'{phase}-{tag}-db.json');assert len(actual)==len(planrows)*rounds,(phase,tag,len(actual),len(planrows)*rounds)
            schema=read_json(w/f'{phase}-{tag}-schema.json');ddl=canonical_schema(repo/f'Docs/ERD/HEIP_114_PRODUCTION/tables/{table.lower()}.md');assert schema==ddl
            validate_schema(schema,ddl,probes[tag])
            names=[c['name'] for c in schema]
            for i,(a,r) in enumerate(zip(actual,planrows*rounds)):validate_row(a,sql_row(r,i,names,tag,phase,exceptions))
            counts[tag]=len(actual)
            if tag=='equity':keys=['equity','item'];measure='count'
            elif tag=='stats':keys=['internship','gender'];measure='count'
            elif tag=='hours':keys=['internship'];measure='total_hour'
            else:keys=['data_source'];measure='count' if tag=='institution' else None
            if measure:
                grouped={}
                for a in actual:
                    key='/'.join(a[k] for k in keys);grouped[key]=grouped.get(key,Decimal(0))+Decimal(a[measure])
                sums[tag]={k:str(v) for k,v in sorted(grouped.items())}
        assert read_json(w/f'{phase}-sequence.json')==read_json(w/'before-sequence.json'),'unexpected SYS_SEQ usage'
        results.append({'phase':phase,'rounds':rounds,'rows':counts,'allFieldsAndParentIds':'PASS','numericSums':sums,'sequenceUnchanged':'PASS'})
    print(json.dumps({'profiles':profiles,'phases':results,'schema':'PASS','columns':[15,10,13,10,9],'beforeDepartmentNameChanges':17,'afterDepartmentNamePolicy':'Institution only NFKC; original ID unchanged','formalReference':'NOT_RUN'},ensure_ascii=False))
if __name__=='__main__':main()
