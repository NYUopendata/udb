"""Readonly registration fullsource/allplan/schema/DB oracle, original percent/lookup policies."""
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



TAGS=['department','system','university']
def count(raw,nullable=False):
    text=raw.strip().replace(',','').replace('%','')
    if not text:return None if nullable else 0
    # .NET Number permits one leading or trailing sign but no exponent for count.
    assert re.fullmatch(r'(?:[+-]?(?:[0-9]+(?:\.[0-9]*)?|\.[0-9]+)|(?:[0-9]+(?:\.[0-9]*)?|\.[0-9]+)\s*[+-])',text),raw
    if text[-1:] in ['+','-']:text=text[-1]+text[:-1].strip()
    value=Decimal(text);assert value==int(value) and 0<=value<=2147483647
    return int(value)
def percent(raw,scale,capacity=False):
    text=raw.strip().replace(',','').replace('%','')
    assert re.fullmatch(r'[+-]?(?:[0-9]+(?:\.[0-9]*)?|\.[0-9]+)(?:[eE][+-]?[0-9]+)?',text),raw
    value=Decimal(text);assert value>=0
    from decimal import ROUND_HALF_UP
    rounded=value.quantize(Decimal(1).scaleb(-scale),rounding=ROUND_HALF_UP)
    if capacity:assert rounded<=Decimal("999999.9999"),"decimal10,4 capacity"
    return rounded
def lookup_period(year,semester,reference):
    selected=[r for r in reference if int(r['YEAR'])==int(year) and int(r['SEMESTER'])==int(semester)]
    assert len(selected)==1 and selected[0]['PERIOD_KEY'].strip(),'original QuerySingleOrDefault period semantics'
    return selected[0]['PERIOD_KEY'].strip()
def decode_numeric_entity(match):
    raw=match[0];text=raw[2:-1]
    if text[:1] in ['x','X']:
        digits=text[1:];base=16;valid=re.fullmatch(r'[0-9A-Fa-f]+',digits)
    else:
        digits=text;base=10;valid=re.fullmatch(r'[0-9]+',digits)
    if not valid:return raw
    value=int(digits,base)
    if value>0x10ffff or 0xd800<=value<=0xdfff:return raw
    return chr(value)
def features(raw,tag,after=False):
    value=raw.strip()
    if not value:return '' if tag=='system' else None
    maximum=600 if tag=='system' else 800
    assert len(value.encode('utf-16-le'))//2<=maximum,'raw feature capacity'
    if tag=='university' or after:
        # Report legacy decoder targets numeric entities only, named entities stay literal.
        value=re.sub(r'&#\w+;',decode_numeric_entity,value)
    persisted=value.replace("'","''")
    if after:assert len(persisted.encode("utf-16-le"))//2<=maximum,"persisted feature capacity"
    return persisted
def expected_rows(tag,rows,headers,schools,periods,after=False):
    result=[]
    for values in rows:
        c=dict(zip(headers,(v.strip() for v in values)))
        if tag=='department' and c['是否公布註冊率(1:公布2:不公布)'].replace(',','').replace('%','')!='1':continue
        year=c['學年度'].replace('學年度','').strip();assert re.fullmatch(r'[+-]?[0-9]+',year)
        school=c['學校代碼'].zfill(4);assert school in schools,'acceptance must cover every published school'
        key=tag+'Registration';index=len(result)
        row=dict(rptSeq=index,**{'temporary'+tag.title()+'RegistrationKey':f'DRYRUN-STAT-{tag.upper()}-REGISTRATION-{index+1:06}',key+'SerialKey':1},rptMstKey=lookup_period(year,'1',periods),dataSource='STAT',universityKey=schools[school],features=features(c[{'department':'系所招生特色說明','system':'各學制招生特色說明','university':'各校招生特色說明'}[tag]],tag,after),newStudentAllowedCount=count(c['核定總量招生名額']),keepQualificationCount=count(c['新生保留入學資格人數']),registerCount=count(c['實際註冊人數']),registerPercent=percent(c['新生註冊率(含境外生)'],2 if tag=='department' else 4,after),haveData='Y',active='N',transactionUserKey='Robot',transactionUserSerialKey=1,foreignRegisterCount=count(c['境外新生實際註冊人數'],tag=='university'))
        if tag!='university':row.update(level=c['等級別'],dns=c['日夜別'],website=c['招生特色說明資訊網'] or None if tag=='department' else '-')
        if tag=='department':row.update(departmentId=c['科系代碼'],departmentName=c['科系名稱'])
        result.append(row)
    return result

def sql_row(plan,tag,index,sequence,after):
    mapping=dict(RPT_MST_KEY='rptMstKey',DATA_SOURCE='dataSource',UNIVERSITY_KEY='universityKey',FEATURES='features',NEW_STUDENT_ALLOWED_COUNT='newStudentAllowedCount',KEEP_QUALIFICATION_COUNT='keepQualificationCount',REGISTER_COUNT='registerCount',REGISTER_PERCENT='registerPercent',HAVE_DATA='haveData',ACTIVE='active',TRX_USER_KEY='transactionUserKey',TRX_USER_SERIAL_KEY='transactionUserSerialKey',FOREIGN_REGISTER_COUNT='foreignRegisterCount')
    mapping[tag.upper()+'_REGISTRATION_SERIAL_KEY']=tag+'RegistrationSerialKey'
    if tag!='university':mapping.update(LEVEL='level',DNS='dns',WEB_SITE='website')
    if tag=='department':mapping.update(DEPARTMENT_ID='departmentId',DEPARTMENT_NAME='departmentName')
    return dict({k:plan[v] for k,v in mapping.items()},RPT_SEQ=sequence-1 if after else index,**{tag.upper()+'_REGISTRATION_KEY':f'{sequence:012X}'})
def validate_row(actual,expected):
    assert set(actual)==set(expected)|{'TRX_DATE'},'full column set drift'
    assert re.fullmatch(r'[0-9]{4}/[0-9]{2}/[0-9]{2} [0-9]{2}:[0-9]{2}:[0-9]{2}',actual['TRX_DATE'])
    for k,v in expected.items():assert actual[k]==v,(k,actual[k],v)
def require_schema_probes(out,phase):
    for tag in TAGS:assert (out/(('before-' if phase=='before' else '')+tag+'-schema-probe.json')).is_file(),'mandatory probe missing'
def main():
    parser=argparse.ArgumentParser();parser.add_argument('--workdir',type=Path,required=True);parser.add_argument('--before-only',action='store_true');args=parser.parse_args();out=args.workdir
    phases=['before'] if args.before_only else ['before','after']
    for phase in phases:require_schema_probes(out,phase)
    pins=read_json(Path(__file__).with_name('source-manifests.json'));manifests=[read_json(p) for p in (out/'normalized').glob('*.manifest.json')];assert len(manifests)==len(pins)==3
    schools={r['UNIVERSITY_ID']:r['UNIVERSITY_KEY'] for r in read_json(out/'reference-snapshot.json')};periods=read_json(out/'period-reference-snapshot.json');plans={};profiles=[]
    for tag in TAGS:
        id='student-stat-'+tag+'-registration-rate-statistics';selected=[m for m in manifests if m['configId']==id];assert len(selected)==1
        m=selected[0];validate_manifest_pin(m,next(p for p in pins if p['configId']==id));source=literal_rows(m)
        for phase in phases:
            expected=expected_rows(tag,source,m['headers'],schools,periods,phase=='after');a=read_json(out/(phase+'-'+id+'-plan.json'));assert a['schema']=='ipweb.student.stat-'+tag+'-registration-rate-statistics.persistence-artifact.v1'
            whole=dict(tableName='STAT_'+tag.upper()+'_REGISTRATION_RATE_STATISTICS',dryRun=True,universityResolutionMode='Dapper',rows=[{k:v for k,v in r.items() if v is not None} for r in expected]);assert a['writePlan']==whole,(tag,phase,'whole plan mismatch');plans[phase,tag]=expected
        profiles.append(dict(id=id,sourceRows=len(source),targetRows=len(expected),lexical='PASS',wholePlan='PASS'))
    for phase in phases:
        sequence=0;expected_by_tag={k:[] for k in TAGS}
        for _ in range(1 if phase=='before' else 2):
            for tag in TAGS:
                for plan in plans[phase,tag]:
                    sequence+=1;target=expected_by_tag[tag];target.append(sql_row(plan,tag,len(target),sequence,phase=='after'))
        for tag,expected in expected_by_tag.items():
            actual=read_json(out/(phase+'-'+tag+'-db.json'));assert len(actual)==len(expected)
            for a,e in zip(actual,expected):validate_row(a,e)
            table='STAT_'+tag.upper()+'_REGISTRATION_RATE_STATISTICS';canonical=canonical_schema(Path(__file__).resolve().parents[7]/('Docs/ERD/HEIP_114_PRODUCTION/tables/'+table+'.md'))
            actualschema=read_json(out/(phase+'-'+tag+'-schema.json'));assert actualschema==canonical
            probe=read_json(out/(('before-' if phase=='before' else '')+tag+'-schema-probe.json'))
            if phase=='before' and tag=='system':
                column=next(v for v in probe['model'] if v['name']=='FOREIGN_REGISTER_COUNT');assert column['nullable'] is False;column['nullable']=True
            validate_schema(actualschema,canonical,probe)
        assert next(v['NOW_VALUE'] for v in read_json(out/(phase+'-sequence.json')) if v['ID']=='SEQ_RPT')==sequence
    print(json.dumps(dict(profiles=profiles,allFields='PASS',before='PASS',after='NOT_RUN' if args.before_only else 'PASS',formalReferences='NOT_RUN'),ensure_ascii=False))
if __name__=='__main__':main()
