"""Fixed wide projection keeps physical presence separate from empty text."""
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
HEADERS=['row','credit','name','code','presence']
def fixture(tmp_path,mutation=None):
 source=tmp_path/'source.xlsx';config=tmp_path/'mapping.json'
 raw=['name','unused','credit','code']
 write_workbook(source,{'Data':[raw,['N','keep','1.25','C'],['N2','zero','','']]})
 with zipfile.ZipFile(source) as z:parts={n:z.read(n) for n in z.namelist()}
 root=ET.fromstring(parts['xl/worksheets/sheet1.xml']);rows=root.findall('.//'+NS+'row')
 for c in list(rows[2]):
  if c.get('r')!='B3':rows[2].remove(c)
 credit=next(c for c in rows[1] if c.get('r')=='C2')
 if mutation=='missing':rows[1].remove(credit)
 if mutation=='blank':credit.clear();credit.set('r','C2')
 if mutation in ('numeric','format','formula'):
  credit.clear();credit.set('r','C2');ET.SubElement(credit,NS+'v').text='1.2500'
  if mutation=='formula':ET.SubElement(credit,NS+'f').text='1.25'
  if mutation=='format':
   credit.set('s','1');parts['xl/styles.xml']=(f'<styleSheet xmlns="{NS[1:-1]}"><cellXfs count="2"><xf numFmtId="0"/><xf numFmtId="3"/></cellXfs></styleSheet>').encode()
 if mutation=='reverse':
  a=next(c for c in rows[1] if c.get('r')=='A2');rows[1].remove(a);rows[1].append(a)
 if mutation=='blank-row':
  for c in rows[1]: c.clear();c.set('r',chr(65+list(rows[1]).index(c))+'2')
 parts['xl/worksheets/sheet1.xml']=ET.tostring(root)
 with zipfile.ZipFile(source,'w') as z:
  for n,c in parts.items():z.writestr(n,c)
 policy={'columns':[{'sourceColumn':1,'targetHeader':'name'},{'sourceColumn':3,'targetHeader':'credit'},{'sourceColumn':4,'targetHeader':'code'}],'sourceRowHeader':'row','presenceHeader':'presence','formulaPolicy':'reject','mergedPolicy':'reject','blankRowPolicy':'stop-and-report-remainder','blankTailPolicy':'stop-when-blank-column-index-exceeds-physical-cell-count','numericFormats':{'0':'invariant-general','49':'text'}}
 mapping={'id':'generic-wide','fileNamePattern':'source','sheetName':'Data','sourceHeaders':[raw],'headers':HEADERS,'stopBefore':[],'physicalProjection':policy}
 config.write_text(json.dumps({'schema':'ipweb.school.normalization-config.v1','mappings':[mapping]}))
 proc=subprocess.run([sys.executable,str(EXCEL/'normalize_excel.py'),'--source',str(source),'--config',str(config),'--out',str(tmp_path/'out')],text=True,capture_output=True)
 return proc,json.loads(proc.stdout)
def result(proc,batch):
 assert proc.returncode==0,proc.stdout+proc.stderr
 item=batch['succeeded'][0];p=Path(item['outputPath']);manifest=json.loads(Path(item['manifestPath']).read_text())
 rows=read_sheet_matrix(p,read_workbook(p)['Data']);return manifest,[r+['']*(5-len(r)) for r in rows]
@pytest.mark.parametrize('mutation,expected_presence,credit',[(None,['name','credit','code'],'1.25'),('missing',['name','code'],''),('blank',['name','credit','code'],''),('numeric',['name','credit','code'],'1.25'),('reverse',['credit','code','name'],'1.25')])
def test_values_presence_and_semantic_order(tmp_path,mutation,expected_presence,credit):
 manifest,rows=result(*fixture(tmp_path,mutation))
 assert rows[0]==HEADERS
 assert rows[1][:4]==['2',credit,'N','C']
 assert json.loads(rows[1][4])==expected_presence
 assert manifest['normalizationMode']=='physicalProjection'
def test_zero_projected_row_and_unused_value_remain_accounted(tmp_path):
 manifest,rows=result(*fixture(tmp_path))
 assert rows[2]==['3','','','', '[]']
 ledger=manifest.get('sourceRowLedger',[]);assert len(ledger)==2
 assert ledger[1]['sourceCells'][0]['rawValue']=='zero'
 assert ledger[1]['outputs']==[]
 assert ledger[1]['omittedCells'][0]['reason']=='not-selected-column'
@pytest.mark.parametrize('mutation,code',[('formula','PhysicalProjectionFormulaNotAllowed'),('format','PhysicalProjectionUnsupportedNumericFormat')])
def test_unreviewed_shapes_rejected(tmp_path,mutation,code):
 proc,batch=fixture(tmp_path,mutation);assert proc.returncode==3
 assert batch['failed'][0]['code']==code
def test_first_blank_row_retains_all_remaining_original_rows(tmp_path):
 manifest,rows=result(*fixture(tmp_path,'blank-row'))
 assert rows==[HEADERS]
 assert manifest['sourceRowCount']==2
 assert [x['sourceRow'] for x in manifest['excludedRows']]==[2,3]
 assert all(x['sourceCells'] and x['reason']=='after-first-physical-blank-row' for x in manifest['excludedRows'])
def test_generated_manifest_conforms_shared_schema(tmp_path):
 from jsonschema import Draft202012Validator
 manifest,_=result(*fixture(tmp_path))
 assert manifest.get('normalizationMode')=='physicalProjection'
 schema=json.loads((EXCEL.parents[1]/'docs/contracts/schemas/school-normalized-sheet-manifest.schema.json').read_text())
 assert list(Draft202012Validator(schema).iter_errors(manifest))==[]
