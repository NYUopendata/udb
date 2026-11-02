"""Raw format metadata only; no new numeric conversion policy."""
import zipfile
from xml.etree import ElementTree as ET
import json
from pathlib import Path
import pytest
from test_projection_physical_ledger import run
from test_school17_shared_projection import NS
from workbook_normalization._openxml import write_workbook,read_workbook,read_cell_facts

@pytest.mark.parametrize('format_id,code',[(9,'0%'),(10,'0.00%')])
def test_builtin_percent_format_metadata_is_not_lost(tmp_path,format_id,code):
    path=tmp_path/'format.xlsx';write_workbook(path,{'Data':[['value'],['0.5']]})
    with zipfile.ZipFile(path) as z:parts={n:z.read(n) for n in z.namelist()}
    root=ET.fromstring(parts['xl/worksheets/sheet1.xml']);cell=list(root.iter('{'+NS+'}c'))[-1];cell.set('s','1');cell.set('t','n');cell.clear();cell.attrib.update(r='A2',s='1',t='n');ET.SubElement(cell,'{'+NS+'}v').text='0.5000'
    parts['xl/worksheets/sheet1.xml']=ET.tostring(root)
    parts['xl/styles.xml']=f'<styleSheet xmlns="{NS}"><cellXfs count="2"><xf numFmtId="0"/><xf numFmtId="{format_id}"/></cellXfs></styleSheet>'.encode()
    with zipfile.ZipFile(path,'w')as z:
        for name,data in parts.items():z.writestr(name,data)
    fact=read_cell_facts(path,read_workbook(path)['Data'])['A2']
    assert fact['numberFormatCode']==code
    assert fact['numberFormatId']==format_id
    assert fact['decodedRawValue']=='0.5000'

def test_ledger_keeps_original_number_format_id(tmp_path):
    p,b,_=run(tmp_path);assert p.returncode==0,b
    m=json.loads(Path(b['succeeded'][0]['manifestPath']).read_text())
    for row in m['sourceWorksheetLedger']['physicalRows']:
        for cell in row['cells']:assert 'numberFormatId' in cell and cell['numberFormatId']==0
