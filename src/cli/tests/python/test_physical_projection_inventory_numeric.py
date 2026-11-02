"""Opt-in actual row inventory and limited binary64 display policy."""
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
PROFILE='binary64-g15-finite-abs-lt-1e8-scale-lte-2'
def fixture(tmp_path,value='154.19999999999999',text=False,inventory=False):
 source=tmp_path/'source.xlsx';config=tmp_path/'mapping.json'
 write_workbook(source,{'Data':[['Name','Credit'],['Dept',value]]})
 with zipfile.ZipFile(source) as z:parts={n:z.read(n) for n in z.namelist()}
 root=ET.fromstring(parts['xl/worksheets/sheet1.xml']);data=root.find(NS+'sheetData');row=list(data)[1];credit=list(row)[1]
 if not text:
  credit.clear();credit.set('r','B2');ET.SubElement(credit,NS+'v').text=value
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
 policy={'columns':[{'sourceColumn':1,'targetHeader':'name'},{'sourceColumn':2,'targetHeader':'credit'}],'sourceRowHeader':'row','sourceRowOrdinalHeader':'ordinal','rowInventoryPolicy':'physical-rows','presenceHeader':'presence','formulaPolicy':'reject','mergedPolicy':'reject','blankRowPolicy':'stop-and-report-remainder','blankTailPolicy':'stop-when-blank-column-index-exceeds-physical-cell-count','numericFormats':{'0':PROFILE,'49':PROFILE}}
 mapping={'id':'generic-inventory','fileNamePattern':'source','sheetName':'Data','sourceHeaders':[['Name','Credit']],'headers':HEADERS,'stopBefore':[],'physicalProjection':policy}
 config.write_text(json.dumps({'schema':'ipweb.school.normalization-config.v1','mappings':[mapping]}))
 p=subprocess.run([sys.executable,str(EXCEL/'normalize_excel.py'),'--source',str(source),'--config',str(config),'--out',str(tmp_path/'out')],capture_output=True,text=True)
 return p,json.loads(p.stdout)
def result(proc,batch):
 assert proc.returncode==0,proc.stdout+proc.stderr
 item=batch['succeeded'][0];p=Path(item['outputPath']);m=json.loads(Path(item['manifestPath']).read_text());return m,read_sheet_matrix(p,read_workbook(p)['Data'])
def test_numeric_display_reports_raw_separately(tmp_path):
 m,rows=result(*fixture(tmp_path));assert rows[1]==['2','0','Dept','154.2','["name","credit"]']
 c=m['sourceRowLedger'][0]['sourceCells'][1];assert c['rawValue']=='154.19999999999999' and c['value']=='154.2'
@pytest.mark.parametrize('value',['1.234','100000000','-100000000','NaN','Infinity'])
def test_unreviewed_numeric_precision_is_rejected(tmp_path,value):
 p,b=fixture(tmp_path,value);assert p.returncode==3
 assert b['failed'][0]['code']=='PhysicalProjectionUnsupportedNumericPrecision'
@pytest.mark.parametrize('value',['1.234','100000000'])
def test_text_credit_not_subject_to_numeric_display_limits(tmp_path,value):
 m,rows=result(*fixture(tmp_path,value,text=True));assert rows[1][3]==value
 assert m['normalizationMode']=='physicalProjection'
def test_actual_rows_ordinal_extent_ignore_matrix_gaps_and_dimension(tmp_path):
 m,rows=result(*fixture(tmp_path,inventory=True))
 assert [r[:2] for r in rows[1:]]==[['2','0'],['5','1']]
 assert m['sourcePhysicalRowNumbers']==[1,2,5,6,8,9]
 assert m['sourceLastRowNumber']==9 and m['sourceRowCount']==5
 assert [(r['sourceRow'],r['sourceRowOrdinal']) for r in m['sourceRowLedger']]==[(2,0),(5,1),(6,2),(8,3),(9,4)]
 assert [r['sourceRow'] for r in m['excludedRows']]==[6,8,9]
 assert m['excludedRows'][0]['sourceCells']==[]
def test_inventory_and_numeric_manifest_and_config_schema(tmp_path):
 from jsonschema import Draft202012Validator
 m,_=result(*fixture(tmp_path,inventory=True))
 schemas=EXCEL.parents[1]/'docs/contracts/schemas'
 for filename,payload in [('school-normalized-sheet-manifest.schema.json',m),('school-normalization-config.schema.json',json.loads((tmp_path/'mapping.json').read_text()))]:
  assert list(Draft202012Validator(json.loads((schemas/filename).read_text())).iter_errors(payload))==[]
