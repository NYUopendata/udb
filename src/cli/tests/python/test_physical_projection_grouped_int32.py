"""Opt-in actual row inventory and General-only finite Int32 display policy."""
import json
from pathlib import Path
import subprocess
import sys
import zipfile
from xml.etree import ElementTree as ET
import pytest
EXCEL=Path(__file__).resolve().parents[2]/'tools/excel'
sys.path.insert(0,str(EXCEL))
from workbook_normalization._openxml import write_workbook,read_workbook,read_sheet_matrix
NS='{http://schemas.openxmlformats.org/spreadsheetml/2006/main}'
HEADERS=['row','ordinal','name','credit','presence']
PROFILE='finite-int32-integer'
def fixture(tmp_path,value='1E3',text=False,inventory=False,number_format=3):
 source=tmp_path/'source.xlsx';config=tmp_path/'mapping.json'
 write_workbook(source,{'Data':[['Name','Credit'],['Dept',value]]})
 with zipfile.ZipFile(source) as z:parts={n:z.read(n) for n in z.namelist()}
 root=ET.fromstring(parts['xl/worksheets/sheet1.xml']);data=root.find(NS+'sheetData');row=list(data)[1];credit=list(row)[1]
 if not text:
  credit.clear();credit.set('r','B2');ET.SubElement(credit,NS+'v').text=value
 if number_format:
  credit.set('s','1')
  parts['xl/styles.xml']=f'<styleSheet xmlns="{NS[1:-1]}"><cellXfs count="2"><xf numFmtId="0"/><xf numFmtId="{number_format}"/></cellXfs></styleSheet>'.encode()
 if inventory:
  other=ET.fromstring(ET.tostring(row));other.set('r','5')
  for c in other:c.set('r',c.get('r')[:-1]+'5')
  data.append(other);data.append(ET.Element(NS+'row',{'r':'6'}))
  later=ET.fromstring(ET.tostring(row));later.set('r','8')
  for c in later:c.set('r',c.get('r')[:-1]+'8')
  data.append(later);data.append(ET.Element(NS+'row',{'r':'9'}))
  root.insert(0,ET.Element(NS+'dimension',{'ref':'A1:XFD99999'}))
 parts['xl/worksheets/sheet1.xml']=ET.tostring(root)
 with zipfile.ZipFile(source,'w') as z:
  for n,c in parts.items():z.writestr(n,c)
 policy={'columns':[{'sourceColumn':1,'targetHeader':'name'},{'sourceColumn':2,'targetHeader':'credit'}],'sourceRowHeader':'row','sourceRowOrdinalHeader':'ordinal','rowInventoryPolicy':'physical-rows','presenceHeader':'presence','formulaPolicy':'reject','mergedPolicy':'reject','blankRowPolicy':'stop-and-report-remainder','blankTailPolicy':'stop-when-blank-column-index-exceeds-physical-cell-count','numericFormats':{'0':PROFILE,'3':'integer-grouped'}}
 mapping={'id':'generic-inventory','fileNamePattern':'source','sheetName':'Data','sourceHeaders':[['Name','Credit']],'headers':HEADERS,'stopBefore':[],'physicalProjection':policy}
 config.write_text(json.dumps({'schema':'ipweb.school.normalization-config.v1','mappings':[mapping]}))
 p=subprocess.run([sys.executable,str(EXCEL/'normalize_excel.py'),'--source',str(source),'--config',str(config),'--out',str(tmp_path/'out')],capture_output=True,text=True)
 return p,json.loads(p.stdout)
def result(proc,batch):
 assert proc.returncode==0,proc.stdout+proc.stderr
 item=batch['succeeded'][0];p=Path(item['outputPath']);m=json.loads(Path(item['manifestPath']).read_text());return m,read_sheet_matrix(p,read_workbook(p)['Data'])

@pytest.mark.parametrize('value,display',[('0','0'),('1E3','1,000'),('-1000','-1,000'),('-2147483648','-2,147,483,648'),('2147483647','2,147,483,647')])
def test_grouped_numeric_display_preserves_raw_lexeme(tmp_path,value,display):
 m,rows=result(*fixture(tmp_path,value));assert rows[1][3]==display;cell=m['sourceRowLedger'][0]['sourceCells'][1];assert cell['rawValue']==value and cell['value']==display
@pytest.mark.parametrize('value',['1.5','2147483648','-2147483649','NaN','Infinity'])
def test_grouped_fraction_nonfinite_overflow_rejected(tmp_path,value):
 p,b=fixture(tmp_path,value);assert p.returncode==3;assert b['failed'][0]['code']=='PhysicalProjectionUnsupportedNumericPrecision'
@pytest.mark.parametrize('value',['1,000','001000','-1000'])
def test_formatted_text_is_never_numeric_reformatted(tmp_path,value):
 m,rows=result(*fixture(tmp_path,value,text=True));assert rows[1][3]==value
@pytest.mark.parametrize('number_format',[4,49])
def test_unreviewed_numeric_format_rejected(tmp_path,number_format):
 p,b=fixture(tmp_path,number_format=number_format);assert p.returncode==3;assert b['failed'][0]['code']=='PhysicalProjectionUnsupportedNumericFormat'
def test_actual_grouped_manifest_and_config_match_schema(tmp_path):
 from jsonschema import Draft202012Validator
 m,_=result(*fixture(tmp_path));schemas=EXCEL.parents[1]/'docs/contracts/schemas'
 for f,v in [('school-normalized-sheet-manifest.schema.json',m),('school-normalization-config.schema.json',json.loads((tmp_path/'mapping.json').read_text()))]:assert list(Draft202012Validator(json.loads((schemas/f).read_text())).iter_errors(v))==[]
