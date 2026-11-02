"""An explicit empty numeric allowlist retains original text without guessing dates."""
import json,subprocess,sys,zipfile
from pathlib import Path
from xml.etree import ElementTree as ET
import pytest
from test_physical_projection_int32 import EXCEL,NS,result
from workbook_normalization._openxml import write_workbook

def fixture(tmp_path,mode='text',number_format=0):
 source=tmp_path/'source.xlsx';config=tmp_path/'mapping.json'
 write_workbook(source,{'Data':[['Name','Date'],['Name','45000']]})
 with zipfile.ZipFile(source) as z:parts={n:z.read(n) for n in z.namelist()}
 root=ET.fromstring(parts['xl/worksheets/sheet1.xml']);rows=root.find(NS+'sheetData');cell=list(list(rows)[1])[1]
 if mode=='numeric':
  cell.clear();cell.set('r','B2');cell.set('s','1');ET.SubElement(cell,NS+'v').text='45000'
  parts['xl/styles.xml']=f'<styleSheet xmlns="{NS[1:-1]}"><cellXfs count="2"><xf numFmtId="0"/><xf numFmtId="{number_format}"/></cellXfs></styleSheet>'.encode()
 if mode=='blank':cell.clear();cell.set('r','B2')
 if mode=='missing':list(rows)[1].remove(cell)
 if mode=='formula':ET.SubElement(cell,NS+'f').text='1+1'
 if mode=='merge':ET.SubElement(ET.SubElement(root,NS+'mergeCells'),NS+'mergeCell',{'ref':'A2:B2'})
 if mode=='inventory':
  rows.append(ET.Element(NS+'row',{'r':'3'}));r=ET.fromstring(ET.tostring(list(rows)[1]));r.set('r','5')
  for c in r:c.set('r',c.get('r')[:-1]+'5')
  rows.append(r)
 parts['xl/worksheets/sheet1.xml']=ET.tostring(root)
 with zipfile.ZipFile(source,'w') as z:
  for n,v in parts.items():z.writestr(n,v)
 policy={'columns':[{'sourceColumn':1,'targetHeader':'name'},{'sourceColumn':2,'targetHeader':'date'}],'sourceRowHeader':'row','sourceRowOrdinalHeader':'ordinal','rowInventoryPolicy':'physical-rows','presenceHeader':'presence','formulaPolicy':'reject','mergedPolicy':'declared-header-only','headerRows':[1],'headerMergedRanges':[],'blankRowPolicy':'stop-and-report-remainder','blankTailPolicy':'stop-when-blank-column-index-exceeds-physical-cell-count','numericFormats':{}}
 mapping={'id':'generic-text-only','fileNamePattern':'source','sheetName':'Data','sourceHeaders':[['Name','Date']],'headers':['row','ordinal','name','date','presence'],'stopBefore':[],'physicalProjection':policy}
 config.write_text(json.dumps({'schema':'ipweb.school.normalization-config.v1','mappings':[mapping]}))
 p=subprocess.run([sys.executable,str(EXCEL/'normalize_excel.py'),'--source',str(source),'--config',str(config),'--out',str(tmp_path/'out')],capture_output=True,text=True)
 return p,json.loads(p.stdout)

def test_text_date_not_coerced_and_full_original_header_data_ledger(tmp_path):
 m,rows=result(*fixture(tmp_path));assert rows[1][3]=='45000';assert m['sourceRowLedger'][0]['sourceCells'][1]['rawValue']=='45000';assert m['sourceRowLedger'][0]['sourceCells'][1]['type']=='inlineStr';assert len(m['sourceHeaderLedger'][0]['sourceCells'])==2
@pytest.mark.parametrize('fmt',[0,49,14])
def test_empty_allowlist_rejects_every_numeric_format(tmp_path,fmt):
 p,b=fixture(tmp_path,'numeric',fmt);assert p.returncode==3;assert b['failed'][0]['code']=='PhysicalProjectionUnsupportedNumericFormat'
@pytest.mark.parametrize('mode,expected',[('blank',['name','date']),('missing',['name'])])
def test_blank_and_absent_have_distinct_semantic_presence(tmp_path,mode,expected):
 m,rows=result(*fixture(tmp_path,mode));assert rows[1][3]=='';assert json.loads(rows[1][4])==expected;assert len(m['sourceRowLedger'][0]['sourceCells'])==len(expected)
@pytest.mark.parametrize('mode,code',[('formula','PhysicalProjectionFormulaNotAllowed'),('merge','PhysicalProjectionMergedCellsNotAllowed')])
def test_unsupported_source_structure_has_precise_error(tmp_path,mode,code):
 p,b=fixture(tmp_path,mode);assert p.returncode==3;assert b['failed'][0]['code']==code

def test_stopped_original_rows_are_preserved_in_full_inventory(tmp_path):
 m,rows=result(*fixture(tmp_path,'inventory'));assert len(rows)==2;assert m['sourceRowCount']==3;assert [r['sourceRow'] for r in m['excludedRows']]==[3,5];assert m['excludedRows'][1]['sourceValues']==['Name','45000']

def test_actual_config_and_output_manifest_match_schemas(tmp_path):
 from jsonschema import Draft202012Validator
 m,_=result(*fixture(tmp_path));schemas=EXCEL.parents[1]/'docs/contracts/schemas'
 for name,value in [('school-normalization-config.schema.json',json.loads((tmp_path/'mapping.json').read_text())),('school-normalized-sheet-manifest.schema.json',m)]:
  assert list(Draft202012Validator(json.loads((schemas/name).read_text())).iter_errors(value))==[]
