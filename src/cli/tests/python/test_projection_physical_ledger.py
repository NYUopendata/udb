"""Opt-in whole selected-sheet ledger, tested through actual generic CLI."""
import json
from pathlib import Path
import subprocess
import sys
import zipfile
from xml.etree import ElementTree as ET
import pytest
from test_school17_shared_projection import fixture, EXCEL, NS
from workbook_normalization._openxml import write_workbook

def run(tmp_path, policy='all-physical-cells-v1'):
    source,config,headers,rows,payload=fixture(tmp_path)
    payload['mappings'][0]['projection']['ledgerPolicy']=policy
    write_workbook(source,{'Unrelated':[['Not data']], 'Data':[headers,*rows,[],['Footer']]})
    with zipfile.ZipFile(source) as z:parts={n:z.read(n) for n in z.namelist()}
    root=ET.fromstring(parts['xl/worksheets/sheet2.xml']);sd=root.find('{'+NS+'}sheetData')
    row=sd.findall('{'+NS+'}row')[1]
    cell=ET.SubElement(row,'{'+NS+'}c',{'r':'M2','t':'n','s':'0'});ET.SubElement(cell,'{'+NS+'}f',{'t':'shared','si':'7','ref':'M2:M3'}).text='[historic]Other!A1';ET.SubElement(cell,'{'+NS+'}v').text='12.3400'
    row3=sd.findall('{'+NS+'}row')[2];cell=ET.SubElement(row3,'{'+NS+'}c',{'r':'M3','t':'e'});ET.SubElement(cell,'{'+NS+'}f',{'t':'shared','si':'7'});ET.SubElement(cell,'{'+NS+'}v').text='#DIV/0!'
    merges=ET.SubElement(root,'{'+NS+'}mergeCells',{'count':'1'});ET.SubElement(merges,'{'+NS+'}mergeCell',{'ref':'M1:N1'})
    parts['xl/worksheets/sheet2.xml']=ET.tostring(root)
    with zipfile.ZipFile(source,'w') as z:
        for name,value in parts.items():z.writestr(name,value)
    config.write_text(json.dumps(payload))
    p=subprocess.run([sys.executable,str(EXCEL/'normalize_excel.py'),'--source',str(source),'--config',str(config),'--out',str(tmp_path/'out')],capture_output=True,text=True)
    b=json.loads(p.stdout)
    return p,b,source

@pytest.mark.parametrize('check', ['all-rows','all-cells','output-bindings','not-selected','outside-formula','empty-shared-formula','header','quarantine','selection','boundary','scope','schema'])
def test_complete_selected_sheet_original_cell_ledger(tmp_path,check):
    p,b,source=run(tmp_path)
    assert p.returncode==0,b
    m=json.loads(Path(b['succeeded'][0]['manifestPath']).read_text())
    assert 'sourceWorksheetLedger' in m, 'opt-in projection must expose whole selected-sheet ledger'
    ledger=m['sourceWorksheetLedger'];rows=ledger['physicalRows'];cells={c['coordinate']:c for r in rows for c in r['cells']}
    if check=='all-rows':assert [r['sourceRow'] for r in rows]==[1,2,3,4,5,6]
    if check=='all-cells':
        with zipfile.ZipFile(source) as z:raw=ET.fromstring(z.read('xl/worksheets/sheet2.xml'))
        refs=[c.attrib['r'] for c in raw.iter('{'+NS+'}c')]
        assert ledger['physicalCellCount']==len(refs)==len(cells)
        assert set(cells)==set(refs)
    if check=='output-bindings':assert [(c['coordinate'],c['outputColumn']) for c in rows[1]['cells'] if c['disposition']=='retained-output']==[(f'{c}2',i+1) for i,c in enumerate('ABEGHIJKL')]
    if check=='not-selected':assert cells['C2']['rawValue']=='public' and cells['C2']['disposition']=='source-column-not-selected'
    if check=='outside-formula':
        c=cells['M2'];assert (c['rawValue'],c['cachedValue'],c['formula'],c['disposition'])==('12.3400','12.3400','[historic]Other!A1','outside-source-range')
        assert c['formulaPresent'] is True and c['styleIndex']==0
    if check=='empty-shared-formula':
        c=cells['M3'];assert c['formulaPresent'] is True and c['formulaAttributes']=={'t':'shared','si':'7'} and c['rawValue']=='#DIV/0!' and c['type']=='e'
    if check=='header':assert cells['A1']['rawValue']=='year' and cells['A1']['disposition']=='header' and ledger['merges']==['M1:N1']
    if check=='quarantine':assert cells['K3']['rawValue']=='#DIV/0!' and cells['K3']['disposition']=='approved-problem' and ledger['dataRows'][1]['reason']=='Approved exact missing-count row'
    if check=='selection':assert cells['D4']['rawValue']=='technical' and cells['D4']['disposition']=='selection' and ledger['dataRows'][2]['kind']=='excluded'
    if check=='boundary':assert cells['A6']['rawValue']=='Footer' and cells['A6']['disposition']=='after-data-boundary' and len(ledger['dataRows'])==3
    if check=='scope':assert m['scopeExcluded']==[{'sheetName':'Unrelated','sourceSha256':m['sourceSha256'],'reason':'not-selected-worksheet'}]
    if check=='schema':
        from jsonschema import Draft202012Validator
        schema=json.loads((EXCEL.parents[1]/'docs/contracts/schemas/school-normalized-sheet-manifest.schema.json').read_text())
        assert not list(Draft202012Validator(schema).iter_errors(m))

@pytest.mark.parametrize('policy',['unknown',False,{},1])
def test_invalid_opt_in_ledger_policy_is_rejected(tmp_path,policy):
    p,b,_=run(tmp_path,policy)
    assert p.returncode==3, b
    assert b['failed'][0]['code']=='InvalidProjectionConfig'
    assert not b['succeeded']
