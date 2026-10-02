"""Readonly independent lexical source, complete ordered plans/DB/schema oracle."""
from pathlib import Path
from decimal import Decimal
import argparse,hashlib,json,re,zipfile,unicodedata
from xml.etree import ElementTree as ET
NS={'s':'http://schemas.openxmlformats.org/spreadsheetml/2006/main'}
PROFILES={'exchange':('continuing-education-and-exchange-students', 'SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS', 'ExchangeStudents','EXCHANGE_STUDENTS','SIRD-CONTEDU'), 'joint':('joint-dual-degree-students','SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS','JointDual','JOINT_DUAL','SIRD-JOINTDUAL'), 'study':('study-situation','SIRD_STUDY_SITUATION_STATISTICS','StudySituation','STUDY_SITUATION','SIRD-STUDYSITUATION'), 'delay':('delay-graduation','SIRD_DELAY_GRADUATION_STATISTICS','DelayGraduation','DELAY_GRADUATION','SIRD-DELAYGRADUATION')}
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

def lookup_system(code, name, reference):
    if code:
        matches = sorted((r for r in reference if r['SCHOOL_SYSTEM'].strip() == code), key=lambda r: r['SYSTEM_DET_KEY'])
        if matches and matches[0]['SYSTEM_DET_KEY'].strip():
            return matches[0]['SYSTEM_DET_KEY'].strip()
    matches = sorted((r for r in reference if r['SYSTEM_NAME'].strip() == name), key=lambda r: r['SYSTEM_DET_KEY'])
    assert matches and matches[0]['SYSTEM_DET_KEY'].strip(), (code, name)
    return matches[0]['SYSTEM_DET_KEY'].strip()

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


def number(raw,blank=False):
    text=raw.strip().replace(',','')
    if blank and not text:return 0
    assert re.fullmatch(r'[+-]?\d+',text),raw
    value=int(text);assert 0<=value<=2147483647
    return value

def expected_rows(kind,mode,source,headers,schools,systems,masters,after=False):
    result=[];suffix,table,key,_,prefix=PROFILES[kind]
    for row in source:
        c=dict(zip(headers,(v.strip() for v in row)))
        year=number(c['學年度'].replace('學年度',''));semester={'上':1,'下':2,'1':1,'2':2}[c['學期']]
        candidates=sorted((m for m in masters if str(m['YEAR']).strip()==str(year) and str(m['SEMESTER']).strip()==str(semester) and m['ACTIVE']=='Y'),key=lambda x:x['RPT_MST_KEY'])
        assert candidates and candidates[0]['RPT_MST_KEY'].strip()
        system=lookup_system(c.get('學制代碼',''),c['學制名稱'],systems)
        dept=c['單位代碼'] or ('N/A' if kind!='exchange' and c['單位名稱'] else '')
        assert dept and c['單位名稱']
        base=dict(reportMasterKey=candidates[0]['RPT_MST_KEY'].strip(),dataSource=mode.upper(),universityKey=schools[c['學校代碼'].zfill(4)],iscedId=dept,departmentId=dept,departmentName=c['單位名稱'],systemId=system,haveData='Y',active='N',transactionUserKey='Robot',transactionUserSerialKey=1)
        base[key[0].lower()+key[1:]+'SerialKey']=1
        if kind!='study':base['collegeName']=c.get('學院名稱',c.get('學院',''))
        if kind!='delay':base['externalDepartmentId']='-' if kind=='study' else '' if kind=='exchange' else dept
        targets=[]
        if kind=='exchange':
            assert c['國別名稱'] and c['中文名稱'] and c['英文名稱'] and c.get('學院名稱',c.get('學院',''))
            labels=['就讀一學年(含)以上(修讀學分者)','就讀一學年(含)以上(未修讀學分者)','就讀一學期(含)以上未滿一學年(修讀學分者)','就讀一學期(含)以上未滿一學年(未修讀學分者)','交流期間超過2個月(含)以上，但未滿一學期(修讀學分者)','交流期間超過2個月(含)以上，但未滿一學期(未修讀學分者)','校方正式簽訂協議之短期研習或遊學團(修讀學分者)(包括寒暑假)','校方正式簽訂協議之短期研習或遊學團(未修讀學分者)(包括寒暑假)','個人身份選讀生','其他']
            raw=c['出國進修、交流期間'];date=raw if raw in [f'{i:03}' for i in range(1,11)] else f'{labels.index(raw)+1:03}'
            base.update(nation=c['國別代碼'],cooperationName=c['中文名稱'],cooperationEnglishName=c['英文名稱'],dateType=date,learnChinese='-')
            targets=[dict(gender=g,count=number(c[h])) for g,h in [('Male','男'),('Female','女')]]
        elif kind=='joint':
            degree={'學士':'1','碩士':'2','博士':'3','學士及碩士':'4','碩士及博士':'5','學士及碩士及博士':'6','副學士':'7','副學士及學士':'8'}.get(c['授予學位'],c['授予學位'])
            assert degree in [str(i) for i in range(1,9)] and c['國別名稱']
            base.update(area=c['國別代碼'],cooperationName=c['中文名稱'] or '無',cooperationEnglishName=c['英文名稱'] or 'N/A',degree=degree)
            targets=[dict(gender=g,nativeCount=number(c['修讀本國'+h]),oppositeCount=number(c['修讀對方'+h]),totalNativeCount=number(c['累計本國'+h]),totalOppositeCount=number(c['累計對方'+h])) for g,h in [('Male','男'),('Female','女')]]
        else:
            g=c['性別'];gender={'男':'Male','m':'Male','male':'Male','女':'Female','f':'Female','female':'Female'}.get(g.lower(),g)
            assert gender
            base['gender']=gender
            if kind=='study':targets=[dict(studyKind=t,count=number(c[h],True)) for t,h in [('Interscholastic','校際選課人次'),('Minor','輔系人次'),('DoubleMajor','雙主修人次'),('Coures','學分學程人次')]]
            else:
                base['status']={'原住民族學生':'Y','非原住民族學生':'N','Y':'Y','N':'N'}[c['身份類別']]
                base['delayTime']=number(c['延長修業學期數'])
                targets=[dict(factor=str(i+1),count=number(c[h],True)) for i,h in enumerate(['因畢業學分未修滿因素','因未通過畢業門檻因素','因修讀雙主修因素','因修讀輔系因素','因修讀跨校學位因素','因出國學習因素','其他因素','因修讀教育學程(學分學程)因素','因病因素','因個人因素'])]
        if after and kind=='study':
            for field in ['departmentName']:base[field]=unicodedata.normalize('NFKC',base[field])
        for t in targets:
            index=len(result)
            result.append(dict(base,**t,rptSeq=index,**{'temporary'+key+'Key':f'DRYRUN-{prefix}-{index+1:06}'}))
    return result

def sql_row(plan,kind,index,sequence):
    names={'RPT_MST_KEY':'reportMasterKey','DATA_SOURCE':'dataSource','UNIVERSITY_KEY':'universityKey','ISCED_ID':'iscedId','DEPARTMENT_ID':'departmentId','DEPARTMENT_NAME':'departmentName','SYSTEM_ID':'systemId','GENDER':'gender','HAVE_DATA':'haveData','ACTIVE':'active','TRX_USER_KEY':'transactionUserKey','TRX_USER_SERIAL_KEY':'transactionUserSerialKey'}
    key=PROFILES[kind][2];sqlkey=PROFILES[kind][3]
    names[sqlkey+'_SERIAL_KEY']=key[0].lower()+key[1:]+'SerialKey'
    if kind!='study':names['COLLEGE_NAME']='collegeName'
    if kind!='delay':names['EXTERNAL_DEPARTMENT_ID']='externalDepartmentId'
    if kind=='exchange':names.update(NATION='nation',COOPERATION_NAME='cooperationName',COOPERATION_E_NAME='cooperationEnglishName',DATE_TYPE='dateType',LEARN_CHINESE='learnChinese',COUNT='count')
    elif kind=='joint':names.update(AREA='area',COOPERATION_NAME='cooperationName',COOPERATION_E_NAME='cooperationEnglishName',DEGREE='degree',NATIVE_COUNT='nativeCount',OPPOSITE_COUNT='oppositeCount',T_NATIVE_COUNT='totalNativeCount',T_OPPOSITE_COUNT='totalOppositeCount')
    elif kind=='study':names.update(STUDEY_KIND='studyKind',COUNT='count')
    else:names.update(STATUS='status',DELAY_TIME='delayTime',FACTOR='factor',COUNT='count')
    return {**{name:plan[field] for name,field in names.items()},'RPT_SEQ':index,sqlkey+'_KEY':f'{sequence:012X}'}

def validate_legacy_losses(losses):
    assert len(losses)==44,'exact before loss count drift'
    allowed={}
    for v in losses:
        assert set(v)=={'kind','rptSeq','column','source','actual'},'loss pin field drift'
        assert v['kind']=='study' and v['column']=='DEPARTMENT_NAME','loss scope drift'
        assert isinstance(v['rptSeq'],int) and 0<=v['rptSeq']<64044,'loss row identity drift'
        assert v['source']!=v['actual'] and unicodedata.normalize('NFKC',v['source'])==v['actual'],'loss conversion drift'
        key=(v['kind'],v['rptSeq'],v['column']);assert key not in allowed,'duplicate loss pin';allowed[key]=v
    return allowed

def require_schema_probes(out,phase):
    return {kind:read_json(out/(("before-" if phase=='before' else '')+kind+'-schema-probe.json')) for kind in PROFILES}

def validate_row(actual,expected):
    assert set(actual)==set(expected)|{'TRX_DATE'},'full column set mismatch'
    assert re.fullmatch(r'\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}',actual['TRX_DATE'])
    for field,value in expected.items():assert actual[field]==value,(field,actual[field],value)

def main():
    parser=argparse.ArgumentParser();parser.add_argument('--workdir',type=Path,required=True);parser.add_argument('--before-only',action='store_true');args=parser.parse_args();out=args.workdir
    for phase in (['before'] if args.before_only else ['before','after']):require_schema_probes(out,phase)
    pins=read_json(Path(__file__).with_name('source-manifests.json'));manifests=[read_json(p) for p in (out/'normalized').glob('*.manifest.json')]
    schools={r['UNIVERSITY_ID']:r['UNIVERSITY_KEY'] for r in read_json(out/'reference-snapshot.json')};systems=read_json(out/'system-reference-snapshot.json');masters=read_json(out/'master-reference-snapshot.json')
    plans={};profiles=[]
    for kind,(suffix,table,*_) in PROFILES.items():
        for mode in ['hedb','tvedb']:
            id='student-sird-'+suffix+'-statistics-'+mode
            ms=[m for m in manifests if m['configId']==id];assert len(ms)==1
            m=ms[0];validate_manifest_pin(m,next(p for p in pins if p['configId']==id));rows=literal_rows(m)
            for phase in (['before'] if args.before_only else ['before','after']):
                expected=expected_rows(kind,mode,rows,m['headers'],schools,systems,masters,phase=='after')
                a=read_json(out/(phase+'-'+id+'-plan.json'))
                assert a['schema']=='ipweb.student.student-sird-'+suffix+'-statistics.persistence-artifact.v1'
                whole=dict(tableName=table,dryRun=True,universityResolutionMode='Dapper',educationSystemResolutionMode='Dapper',reportMasterResolutionMode='Dapper',rows=expected)
                assert a['writePlan']==whole,(id,phase,'whole plan differs')
                plans[phase,id]=expected
            profiles.append(dict(id=id,sourceRows=len(rows),targetRows=len(expected),lexical='PASS',wholePlan='PASS'))
    losses=read_json(Path(__file__).with_name('before-text-loss-facts.json'));allowed=validate_legacy_losses(losses)
    used=set()
    for phase,rounds in ([('before',1)] if args.before_only else [('before',1),('after',2)]):
        expected_by_kind={k:[] for k in PROFILES};sequence=0
        for _ in range(rounds):
            for id in sorted(m['configId'] for m in manifests):
                kind=next(k for k,p in PROFILES.items() if id.startswith('student-sird-'+p[0]+'-statistics-'))
                target=expected_by_kind[kind]
                for plan in plans[phase,id]:
                    sequence+=1;target.append(sql_row(plan,kind,len(target),sequence))
        for kind,expected in expected_by_kind.items():
            actual=read_json(out/(phase+'-'+kind+'-db.json'));assert len(actual)==len(expected)
            for i,(a,e) in enumerate(zip(actual,expected)):
                assert set(a)==set(e)|{'TRX_DATE'}
                assert re.fullmatch(r'\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}',a['TRX_DATE'])
                if phase=='after':validate_row(a,e);continue
                for field,value in e.items():
                    if a[field]!=value:
                        exception=allowed.get((kind,i,field)) if phase=='before' else None
                        assert exception and value==exception['source'] and a[field]==exception['actual'],(phase,kind,i,field,a[field],value)
                        used.add((kind,i,field))
            canonical=canonical_schema(Path(__file__).resolve().parents[7]/('Docs/ERD/HEIP_114_PRODUCTION/tables/'+PROFILES[kind][1]+'.md'))
            assert read_json(out/(phase+'-'+kind+'-schema.json'))==canonical
            probe=read_json(out/(("before-" if phase=='before' else '')+kind+'-schema-probe.json'))
            if phase=='before' and kind=='study':
                model=next(v for v in probe['model'] if v['name']=='COUNT');assert model['nullable'] is False,'baseline nullable deviation drift';model['nullable']=True
            if phase=='before' and kind=='delay':
                column=next(v for v in probe['columns'] if v['name']=='COUNT');assert column['nullable'] is True,'baseline DataTable deviation drift';column['nullable']=False
            validate_schema(read_json(out/(phase+'-'+kind+'-schema.json')),canonical,probe)
        seq=read_json(out/(phase+'-sequence.json'));assert next(r['NOW_VALUE'] for r in seq if r['ID']=='SEQ_RPT')==sequence
    assert used==set(allowed),'before exceptions not fully observed'
    print(json.dumps(dict(profiles=profiles,allSourcePlanDbFields='PASS',beforeLosses=len(losses),after='NOT_RUN' if args.before_only else 'PASS',formalReferences='NOT_RUN'),ensure_ascii=False))
if __name__=='__main__':main()
