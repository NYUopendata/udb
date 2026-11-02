"""Existing shared projection retains subtotal as a reasoned original cell."""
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
@pytest.mark.parametrize('mode',['value','missing','blank'])
def test_shared_projection_preserves_six_items_and_subtotal_disposition(tmp_path,mode):
 config=EXCEL.parents[1]/'config/school-normalization.headers.json'
 mapping=next(m for m in json.loads(config.read_text())['mappings'] if m['id']=='school-stat-university-area-of-land-stat-114')
 headers=mapping['sourceHeaders'][0]
 values=['114','公立','一般','1','原校名','01-臺北市','1','2','999','3','4','5','6']
 source=tmp_path/'114學年度統計處大專校院校舍及校地面積.xlsx'
 write_workbook(source,{'工作表1':[headers,values]})
 with zipfile.ZipFile(source) as z:parts={n:z.read(n) for n in z.namelist()}
 root=ET.fromstring(parts['xl/worksheets/sheet1.xml']);row=root.find(NS+'sheetData')[1]
 if mode=='missing':row.remove(row[-1])
 elif mode=='blank':row[-1].clear();row[-1].set('r','M2')
 parts['xl/worksheets/sheet1.xml']=ET.tostring(root)
 with zipfile.ZipFile(source,'w') as z:
  for n,v in parts.items():z.writestr(n,v)
 p=subprocess.run([sys.executable,str(EXCEL/'normalize_excel.py'),'--source',str(source),'--config',str(config),'--out',str(tmp_path/'out')],capture_output=True,text=True)
 assert p.returncode==0,p.stdout+p.stderr
 item=json.loads(p.stdout)['succeeded'][0];m=json.loads(Path(item['manifestPath']).read_text());output=Path(item['outputPath'])
 flat=read_sheet_matrix(output,read_workbook(output)['工作表1'])
 assert len(flat[0])==len(flat[1])==12
 assert flat[1][4:10]==['01-臺北市','1','2','3','4','5']
 assert flat[1][10]==('6' if mode=='value' else '')
 presence=json.loads(flat[1][11]);assert len(presence)==(8 if mode=='missing' else 9)
 assert (headers[-1] in presence)==(mode!='missing')
 ledger=m['sourceRowLedger'][0]
 assert [c['rawValue'] for c in ledger['sourceCells'] if c['column'] in (2,3,5,9)]==['公立','一般','原校名','999']
 assert {'coordinate':'I2','reason':'not-selected-column'} in ledger['omittedCells']
 assert len(ledger['sourceCells'])==(12 if mode=='missing' else 13)
 assert len(ledger['outputs'])+len(ledger['omittedCells'])==len(ledger['sourceCells'])
 from jsonschema import Draft202012Validator
 schemas=EXCEL.parents[1]/'docs/contracts/schemas'
 for schema,value in [('school-normalization-config.schema.json',json.loads(config.read_text())),('school-normalized-sheet-manifest.schema.json',m)]:
  assert not list(Draft202012Validator(json.loads((schemas/schema).read_text())).iter_errors(value))
