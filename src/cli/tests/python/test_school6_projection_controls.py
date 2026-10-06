"""Controls for existing generic physicalProjection for the approved year-specific semantic projection."""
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
def test_existing_shared_projection_preserves_period_mapping_and_presence(tmp_path,mode):
 config=EXCEL.parents[1]/'config/school-normalization.headers.json'
 mapping=next(m for m in json.loads(config.read_text())['mappings'] if m['id']=='school-stat-university-libeary-avg-fee-stat-114')
 headers=mapping['sourceHeaders'][0]
 values=['114','公立','一般','1','原校名']+[str(n) for n in range(1,11)]
 source=tmp_path/'近三年學校購買圖書資料費及其每生平均經費.xlsx'
 write_workbook(source,{'工作表4':[headers,values]})
 with zipfile.ZipFile(source) as z:parts={n:z.read(n) for n in z.namelist()}
 root=ET.fromstring(parts['xl/worksheets/sheet1.xml']);row=root.find(NS+'sheetData')[1]
 assert [c.get('r') for c in row][-3:]==['M2','N2','O2']
 if mode=='missing':row.remove(row[-1])
 elif mode=='blank':row[-1].clear();row[-1].set('r','O2')
 parts['xl/worksheets/sheet1.xml']=ET.tostring(root)
 with zipfile.ZipFile(source,'w') as z:
  for n,v in parts.items():z.writestr(n,v)
 p=subprocess.run([sys.executable,str(EXCEL/'normalize_excel.py'),'--source',str(source),'--config',str(config),'--out',str(tmp_path/'out')],capture_output=True,text=True)
 assert p.returncode==0,p.stdout+p.stderr
 item=json.loads(p.stdout)['succeeded'][0];m=json.loads(Path(item['manifestPath']).read_text());output=Path(item['outputPath'])
 flat=read_sheet_matrix(output,read_workbook(output)['工作表4'])
 assert len(flat[0])==len(flat[1])==15
 assert flat[1][13]==('10' if mode=='value' else '')
 presence=json.loads(flat[1][14]);assert len(presence)==(11 if mode=='missing' else 12)
 assert ('NEARLY_3_BOOK_FEE' in presence)==(mode!='missing')
 assert flat[1][4:13]==['7','8','9','4','5','6','1','2','3']
 assert presence[:5]==['學年度','學校代碼','NEARLY_2_BOOK_FEE','NEARLY_2_STUDENT_COUNT','NEARLY_2_STUDENT_AVG_FEE']
 ledger=m['sourceRowLedger'][0]
 assert [c['rawValue'] for c in ledger['sourceCells'] if c['column'] in (2,3,5)]==['公立','一般','原校名']
 assert len(ledger['sourceCells'])==(14 if mode=='missing' else 15)
 assert len(ledger['outputs'])+len(ledger['omittedCells'])==len(ledger['sourceCells'])
 with zipfile.ZipFile(output) as z:
  row=ET.fromstring(z.read('xl/worksheets/sheet1.xml')).find(NS+'sheetData')[1]
  assert [c.get('r') for c in row][-3:]==['M2','N2','O2']
 from jsonschema import Draft202012Validator
 schemas=EXCEL.parents[1]/'docs/contracts/schemas'
 for schema,value in [('school-normalization-config.schema.json',json.loads(config.read_text())),('school-normalized-sheet-manifest.schema.json',m)]:
  assert not list(Draft202012Validator(json.loads((schemas/schema).read_text())).iter_errors(value))
