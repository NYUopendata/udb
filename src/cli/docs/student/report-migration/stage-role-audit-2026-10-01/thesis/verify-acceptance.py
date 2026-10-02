"""Independent lexical source, full artifact, parent/detail SQL keys and schema oracle; read only."""
from pathlib import Path
from decimal import Decimal, ROUND_HALF_UP, localcontext
from xml.etree import ElementTree as ET
import argparse,hashlib,json,re,zipfile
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


METRICS = [
 ('畢業總人數(A)','GraudatedCount','A'),
 ('課程必修或畢業條件(A1)','AcademicResearchEthicsEducation','A1'),
 ('自主修讀(A2)','AcademicResearchEthicsEducation','A2'),
 ('無修讀(A3)','AcademicResearchEthicsEducation','A3'),
 ('修習比率(%)(B)','AcademicResearchEthicsEducation','B'),
 ('公開件數(C1)','Thesis','C1'),
 ('延後公開件數(C2)','Thesis','C2'),
 ('不公開件數(C3)','Thesis','C3'),
 ('延後及不公開比率(%)(D)','Thesis','D'),
 ('符合各學位考試委員職級之教師或院士(E)','ExaminationCommittee','E'),
 ('有博士學位且學術有成就(F)','ExaminationCommittee','F'),
 ('屬稀少或特殊性考試委員(G)','ExaminationCommittee','G'),
 ('遴聘稀少或特殊條件之考試委員人次比率(%)(H)','ExaminationCommittee','H')]
TABLES = ['GRAUDATEDMASTERANDDOCTORATETHESISMASTER','GRAUDATEDMASTERANDDOCTORATETHESISDETAIL']
STEM = 'student-sird-graudated-master-and-doctorate-thesis'

def metric(raw, percentage):
    if not raw.strip():return Decimal(0)
    value=Decimal(raw.strip().replace(',','').replace('%',''))
    assert value >= 0
    with localcontext() as context:
        context.prec=60
        if percentage and '%' not in raw:value*=100
        value=value.quantize(Decimal('.001'),rounding=ROUND_HALF_UP)
    assert value <= Decimal('9999999.999')
    return value

def lookup_system(code, name, reference):
    # Preserve SQL TOP1/ORDER then blank-key fallback, name first.
    for field,lookup_value in [('SYSTEM_NAME',name),('SCHOOL_SYSTEM',code)]:
        if field=='SCHOOL_SYSTEM' and not lookup_value:continue
        rows=sorted((r for r in reference if r[field].strip()==lookup_value),key=lambda r:r['SYSTEM_DET_KEY'])
        if rows and rows[0]['SYSTEM_DET_KEY'].strip():return rows[0]['SYSTEM_DET_KEY'].strip()
    raise AssertionError(('missing system',code,name))

def expected_plan(mode, source, headers, schools, systems):
    masters=[];details=[]
    for index,cells in enumerate(source):
        c=dict(zip(headers,(v.strip() for v in cells)))
        year=c['學年度'].replace('學年度','').strip();assert re.fullmatch(r'[+-]?\d+',year)
        key=f'DRYRUN-SIRD-THESIS-M-{index+1:06d}'
        masters.append({'rptSeq':index,'temporaryMasterKey':key,'graudatedThesisMasterSerialKey':1,'year':year,'dataSource':mode.upper(),'universityKey':schools[c['學校代碼'].zfill(4)],'collegeName':c['學院名稱'],'departmentId':c['單位代碼'],'departmentName':c['單位名稱'],'educationSystemId':lookup_system(c.get('學制代碼',''),c['學制名稱'],systems),'grouping':c.get('學籍分組','') or '-','haveData':'Y','active':'N','transactionUserKey':'Robot','transactionUserSerialKey':1})
        for header,typ,item in METRICS:
            n=len(details)
            details.append({'rptSeq':n,'temporaryDetailKey':f'DRYRUN-SIRD-THESIS-D-{n+1:06d}','graudatedThesisDetailSerialKey':1,'temporaryMasterKey':key,'dataType':typ,'dataItem':item,'value':metric(c[header],item in ['B','D','H'])})
    return {'primaryTableName':TABLES[0],'detailTableName':TABLES[1],'dryRun':True,'universityResolutionMode':'Dapper','educationSystemResolutionMode':'Dapper','masterRows':masters,'detailRows':details}

def master_sql(plan,index):
    fields={'GraudatedThesisMasterSerialKey':'graudatedThesisMasterSerialKey','Year':'year','DataSource':'dataSource','UniversityKey':'universityKey','CollegeName':'collegeName','DepartmentId':'departmentId','DepartmentName':'departmentName','EduSystemId':'educationSystemId','Grouping':'grouping','HAVE_DATA':'haveData','ACTIVE':'active','TRX_USER_KEY':'transactionUserKey','TRX_USER_SERIAL_KEY':'transactionUserSerialKey'}
    return dict({k:plan[v] for k,v in fields.items()},RptSeq=index,GraudatedThesisMasterKey=f'{index*14+1:012X}')

def detail_sql(plan,index):
    parent,item=divmod(index,13)
    return {'RptSeq':index,'GraudatedThesisDetailKey':f'{parent*14+item+2:012X}','GraudatedThesisDetailSerialKey':plan['graudatedThesisDetailSerialKey'],'GraudatedThesisMasterKey':f'{parent*14+1:012X}','DataType':plan['dataType'],'DataItem':plan['dataItem'],'Value':plan['value']}

def validate_row(actual,expected,audit=False):
    assert set(actual)==set(expected)|({'TRX_DATE'} if audit else set()), 'exact column set mismatch'
    for name,value in expected.items():assert actual[name]==value,(name,actual[name],value)
    if audit:assert re.fullmatch(r'\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}',actual['TRX_DATE'])

def main():
    parser=argparse.ArgumentParser();parser.add_argument('--workdir',type=Path,required=True);args=parser.parse_args();w=args.workdir
    pins=read_json(Path(__file__).with_name('source-manifests.json'));manifests=[read_json(p) for p in (w/'normalized').glob('*.manifest.json')]
    schools={r['UNIVERSITY_ID'].strip():r['UNIVERSITY_KEY'] for r in read_json(w/'reference-snapshot.json')};systems=read_json(w/'system-reference-snapshot.json')
    master=[];detail=[];profiles=[]
    for mode in ['hedb','tvedb']:
        config=STEM+'-'+mode;selected=[m for m in manifests if m['configId']==config];assert len(selected)==1
        m=selected[0];validate_manifest_pin(m,next(p for p in pins if p['configId']==config));literal=literal_rows(m)
        plan=expected_plan(mode,literal,m['headers'],schools,systems)
        for phase in ['before','after']:
            artifact=read_json(w/f'{phase}-{mode}-plan.json');assert artifact['schema']=='ipweb.student.'+STEM+'.persistence-artifact.v1';assert artifact['writePlan']==plan,('whole ordered plan',phase,mode)
        master.extend(plan['masterRows']);detail.extend(plan['detailRows']);profiles.append({'mode':mode,'sourceRows':len(literal),'masterRows':len(plan['masterRows']),'detailRows':len(plan['detailRows']),'sourceSha256':m['sourceSha256'],'normalizedSha256':m['outputSha256'],'lexicalMatrix':'PASS','wholeBeforeAfterPlan':'PASS'})
    phases=[]
    for phase,rounds in [('before',1),('after',2)]:
        masters=read_json(w/f'{phase}-master-db.json');details=read_json(w/f'{phase}-detail-db.json');assert len(masters)==len(master)*rounds and len(details)==len(detail)*rounds
        for i,(actual,row) in enumerate(zip(masters,master*rounds)):validate_row(actual,master_sql(row,i),True)
        sums={item:Decimal(0) for _,_,item in METRICS}
        for i,(actual,row) in enumerate(zip(details,detail*rounds)):
            validate_row(actual,detail_sql(row,i));sums[actual['DataItem']]+=actual['Value']
        expected={item:sum((r['value'] for r in detail if r['dataItem']==item),Decimal(0))*rounds for _,_,item in METRICS};assert sums==expected
        metadata=read_json(w/f'{phase}-metadata.json');assert metadata=={'masters':len(masters),'details':len(details),'sequence':len(masters)+len(details)}
        phases.append({'phase':phase,'masterRows':len(masters),'detailRows':len(details),'sequence':metadata['sequence'],'numericSums':{k:str(v) for k,v in sums.items()},'allFieldsAndParentKeys':'PASS'})
    repo=Path(__file__).resolve().parents[7]
    for tag,name in [('master','GraudatedMasterAndDoctorateThesisMaster'),('detail','GraudatedMasterAndDoctorateThesisDetail')]:
        ddl=canonical_schema(repo/f'Docs/ERD/HEIP_114_PRODUCTION/tables/{name}.md');validate_schema(read_json(w/f'after-{tag}-schema.json'),ddl,read_json(w/f'{tag}-schema-probe.json'))
    print(json.dumps({'profiles':profiles,'phases':phases,'schema':'PASS','columns':[16,7],'formalReference':'NOT_RUN'},ensure_ascii=False))

if __name__=='__main__':main()
