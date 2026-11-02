"""Declarative projection behavior; fixtures are unrelated generic 12-column reports."""
import copy
import json
from pathlib import Path
import subprocess
import sys
import zipfile
from xml.etree import ElementTree as ET
import pytest
EXCEL = Path(__file__).resolve().parents[2] / 'tools/excel'
sys.path.insert(0, str(EXCEL))
from workbook_normalization._openxml import write_workbook
NS = 'http://schemas.openxmlformats.org/spreadsheetml/2006/main'
HEADERS = ['year','semester','id','full-required','full-elective','part-required','part-elective','full-ratio','part-ratio']

def fixture(tmp_path):
    source = tmp_path / 'input.xlsx'
    config = tmp_path / 'mapping.json'
    headers = ['year','semester','owner','class','id','name','FR','FE','PR','PE','RF','RP']
    rows = [['113','下','public','higher','0001','One','1','2','3','4','.3','.7'],
            ['114','上','private','higher','1148','Closed','','','','','#DIV/0!','#DIV/0!'],
            ['113','下','private','technical','0002','Other','2','3','4','1','.5','.5']]
    mapping = {'id':'generic-example','fileNamePattern':'^input.xlsx$','sheetName':'Data','sourceHeaders':[headers],'headers':HEADERS,'stopBefore':[],
        'projection':{'sourceColumns':list(range(1,13)),'outputColumns':[1,2,5,7,8,9,10,11,12],
            'expectedPeriods':[['113','下'],['114','上']], 'formulaPolicy':'cached-value-required',
            'rowSelection':{'column':4,'values':['higher']},'requiredNumericColumns':[7,8,9,10,11,12],
            'ratioChecks':[{'column':11,'numeratorColumns':[7,8],'denominatorColumns':[7,8,9,10],'percentageDecimalPlaces':2}, {'column':12,'numeratorColumns':[9,10],'denominatorColumns':[7,8,9,10],'percentageDecimalPlaces':2}],
            'rowExclusions':[{'key':{'1':'114','2':'上','5':'1148'},'expectedValues':{str(i+1):v for i,v in enumerate(rows[1])},'reason':'Approved exact missing-count row'}]}}
    payload = {'schema':'ipweb.school.normalization-config.v1','mappings':[mapping]}
    return source,config,headers,rows,payload

def invoke(tmp_path, *, change=None, formula=None):
    source,config,headers,rows,payload=fixture(tmp_path)
    if change:change(rows,payload['mappings'][0])
    write_workbook(source,{'Unrelated':[['Not data']], 'Data':[headers,*rows]})
    if formula is not None:
        with zipfile.ZipFile(source) as z:parts={n:z.read(n) for n in z.namelist()}
        root=ET.fromstring(parts['xl/worksheets/sheet2.xml']);cell=next(c for c in root.iter('{'+NS+'}c') if c.attrib['r']=='K2');cell.attrib.pop('t',None);cell.clear();cell.set('r','K2');ET.SubElement(cell,'{'+NS+'}f').text=formula[0]
        if formula[1] is not None:ET.SubElement(cell,'{'+NS+'}v').text=formula[1]
        parts['xl/worksheets/sheet2.xml']=ET.tostring(root)
        with zipfile.ZipFile(source,'w')as z:
            for n,data in parts.items():z.writestr(n,data)
    config.write_text(json.dumps(payload))
    proc=subprocess.run([sys.executable,str(EXCEL/'normalize_excel.py'),'--source',str(source),'--config',str(config),'--out',str(tmp_path/'out')],capture_output=True,text=True)
    batch=json.loads(proc.stdout)
    return proc,batch,source,config

def test_projection_preserves_values_original_rows_and_both_exclusion_reasons(tmp_path):
    p,b,s,c=invoke(tmp_path)
    assert p.returncode==0,b
    m=json.loads(Path(b['succeeded'][0]['manifestPath']).read_text())
    assert m['projectionVersion']==1
    assert m['sourceRowNumbers']==[2]
    assert len(m['excludedRows'])==2
    assert m['excludedRows'][0]['sourceRow']==3 and m['excludedRows'][0]['sourceValues'][10]=='#DIV/0!'
    assert m['excludedRows'][1]['kind']=='selection'
    assert m['configPath']==str(c) and len(m['configSha256'])==64
    assert m['configMapping']['id']=='generic-example'

@pytest.mark.parametrize('formula,cache', [('(G2+H2)/(G2+H2+I2+J2)','.3000000000000000'), ('(G2+H2)/(G2+H2+I2+J2)','0.3')])
def test_explicit_formula_cache_preserves_raw_precision_and_records_audit(tmp_path,formula,cache):
    p,b,_,_=invoke(tmp_path,formula=(formula,cache))
    assert p.returncode==0,b
    m=json.loads(Path(b['succeeded'][0]['manifestPath']).read_text())
    assert m['formulaChecks'][0]['cachedValue']==cache
    assert m['formulaChecks'][0]['coordinate']=='K2'

@pytest.mark.parametrize('mode,code', [
    ('missing-cache','FormulaCacheMissing'),('foreign-row','FormulaNotApproved'),('external','FormulaNotApproved'),('stale-cache','RatioCacheMismatch'),
    ('unknown-error','InvalidProjectedNumber'),('missing-count','InvalidProjectedNumber'),('period','ProjectionPeriodMismatch'),
    ('exclusion-drift','ExclusionValueMismatch'),('exclusion-missing','ExclusionNotMatched'),('exclusion-duplicate','ExclusionMultipleMatches'),
    ('unknown-zero','RatioDenominatorZero'),('negative-count','InvalidProjectedNumber')])
def test_bad_source_is_rejected_without_success_artifacts(tmp_path,mode,code):
    def change(rows,m):
        if mode=='unknown-error':rows[0][10]='#VALUE!'
        if mode=='missing-count':rows[0][6]=''
        if mode=='period':rows[0][0]='115'
        if mode=='exclusion-drift':rows[1][6]='0'
        if mode=='exclusion-missing':rows.pop(1)
        if mode=='exclusion-duplicate':rows.insert(2,list(rows[1]))
        if mode=='unknown-zero':rows[0][6:10]=['0']*4
        if mode=='negative-count':rows[0][6]='-1'
    formulas={'missing-cache':('(G2+H2)/(G2+H2+I2+J2)',None),'foreign-row':('(G3+H3)/(G3+H3+I3+J3)','.3'),'external':('[external]Sheet!A1','.3'),'stale-cache':('(G2+H2)/(G2+H2+I2+J2)','.4')}
    p,b,_,_=invoke(tmp_path,change=change,formula=formulas.get(mode))
    assert p.returncode==3
    assert b['failed'][0]['code']==code,b
    assert not b['succeeded']

@pytest.mark.parametrize('field,value',[('sourceColumns',[0]),('sourceColumns',[1,1]),('outputColumns',[99]),('outputColumns',[1]),('formulaPolicy','evaluate'),('requiredNumericColumns',[0]),('expectedPeriods',[])])
def test_invalid_projection_config_fails_before_output(tmp_path,field,value):
    def change(rows,m):m['projection'][field]=value
    p,b,_,_=invoke(tmp_path,change=change)
    assert b['failed'][0]['code']=='InvalidProjectionConfig',b
    assert not b['succeeded']

def test_committed_school_mapping_has_seven_explicit_profiles_and_raw_1195_unchanged():
    config=json.loads((EXCEL.parents[1]/'config/school-normalization.headers.json').read_text())
    selected=[m for m in config['mappings']if m['id'].startswith('school17-')]
    assert len(selected)==7
    assert all('projection'in m for m in selected)
    assert all('valueReplacements'not in m['projection']for m in selected)

def test_formula_without_declared_ratio_check_is_not_accepted(tmp_path):
    def change(rows,m):m['projection']['ratioChecks']=[]
    p,b,_,_=invoke(tmp_path,change=change,formula=('(G2+H2)/(G2+H2+I2+J2)','.3'))
    assert p.returncode==3
    assert b['failed'][0]['code']=='FormulaNotApproved',b

def test_shared_formula_cache_uses_relative_anchor_without_recalculation(tmp_path):
    from workbook_normalization._openxml import read_cell_facts, read_workbook
    p=tmp_path/'shared.xlsx'
    write_workbook(p,{'Data':[['']*12,['']*12,['']*12]})
    with zipfile.ZipFile(p)as z:parts={n:z.read(n)for n in z.namelist()}
    root=ET.fromstring(parts['xl/worksheets/sheet1.xml'])
    for reference,formula,cache in [('K2','(G2+H2)/(G2+H2+I2+J2)','.3000000000000000'),('K3',None,'.4000000000000000')]:
        c=next(c for c in root.iter('{'+NS+'}c')if c.attrib['r']==reference);c.clear();c.set('r',reference)
        f=ET.SubElement(c,'{'+NS+'}f',{'t':'shared','si':'0'});f.text=formula
        if reference=='K2':f.set('ref','K2:K3')
        ET.SubElement(c,'{'+NS+'}v').text=cache
    parts['xl/worksheets/sheet1.xml']=ET.tostring(root)
    with zipfile.ZipFile(p,'w')as z:
        for n,data in parts.items():z.writestr(n,data)
    facts=read_cell_facts(p,read_workbook(p)['Data'])
    assert facts['K3']['formula']=='(G3+H3)/(G3+H3+I3+J3)'
    assert facts['K3']['cachedValue']=='.4000000000000000'
    assert facts['K3']['sharedFormulaAnchor']=='K2'

@pytest.mark.parametrize('mode',['missing-anchor','wrong-si','outside-ref'])
def test_invalid_shared_formula_link_is_rejected(tmp_path,mode):
    from workbook_normalization._openxml import read_cell_facts, read_workbook
    from workbook_normalization._models import NormalizationError
    p=tmp_path/'invalid-shared.xlsx'
    write_workbook(p,{'Data':[['']*12,['']*12,['']*12]})
    with zipfile.ZipFile(p)as z:parts={n:z.read(n)for n in z.namelist()}
    root=ET.fromstring(parts['xl/worksheets/sheet1.xml'])
    for reference in ['K2','K3']:
        c=next(c for c in root.iter('{'+NS+'}c')if c.attrib['r']==reference);c.clear();c.set('r',reference)
        f=ET.SubElement(c,'{'+NS+'}f',{'t':'shared','si':'9'if mode=='wrong-si'and reference=='K3'else'0'})
        if reference=='K2'and mode!='missing-anchor':f.text='(G2+H2)/(G2+H2+I2+J2)';f.set('ref','K2:K2'if mode=='outside-ref'else'K2:K3')
        ET.SubElement(c,'{'+NS+'}v').text='.3'
    parts['xl/worksheets/sheet1.xml']=ET.tostring(root)
    with zipfile.ZipFile(p,'w')as z:
        for n,data in parts.items():z.writestr(n,data)
    with pytest.raises(NormalizationError,match='shared formula'):
        read_cell_facts(p,read_workbook(p)['Data'])

def test_projection_exclusive_create_preserves_competing_output(tmp_path,monkeypatch):
    from workbook_normalization.orchestrator import main
    source,config,headers,rows,payload=fixture(tmp_path)
    write_workbook(source,{'Data':[headers,*rows]});config.write_text(json.dumps(payload))
    original=Path.exists;created=[]
    def racing_exists(path):
        if str(path).endswith('.normalized.xlsx')and not created:
            path.write_text('KEEP');created.append(path);return False
        return original(path)
    monkeypatch.setattr(Path,'exists',racing_exists)
    exit_code=main(['--source',str(source),'--config',str(config),'--out',str(tmp_path/'out')])
    assert exit_code==3
    assert created[0].read_text()=='KEEP'

@pytest.mark.parametrize('kind',['source','config','out'])
def test_projection_rejects_symlink_paths(tmp_path,kind):
    from workbook_normalization.orchestrator import main
    source,config,headers,rows,payload=fixture(tmp_path)
    write_workbook(source,{'Data':[headers,*rows]});config.write_text(json.dumps(payload));out=tmp_path/'out';out.mkdir()
    paths={'source':source,'config':config,'out':out};link=tmp_path/('link.xlsx'if kind=='source'else'link')
    link.symlink_to(paths[kind],target_is_directory=kind=='out');paths[kind]=link
    assert main(['--source',str(paths['source']),'--config',str(paths['config']),'--out',str(paths['out'])])==3
    assert not list(out.iterdir())

def test_validation_report_contains_complete_excluded_rows_and_reasons(tmp_path):
    p,b,source,_=invoke(tmp_path)
    assert p.returncode==0
    report=json.loads(Path(b['succeeded'][0]['validationReportPath']).read_text())
    assert 'excludedRows'in report
    assert report['sourcePath']==str(source) and report['sourceSheet']=='Data'
    assert len(report['excludedRows'])==2
    excluded=report['excludedRows'][0]
    assert excluded['sourceRow']==3 and excluded['sourceValues']==['114','上','private','higher','1148','Closed','','','','','#DIV/0!','#DIV/0!']
    assert excluded['reason']=='Approved exact missing-count row'
