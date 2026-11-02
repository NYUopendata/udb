"""Opt-in declared header merges and lossless finite numeric lexemes."""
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
FORMAT='###,##0.00'
def fixture(tmp_path,mode='valid'):
 source=tmp_path/'source.xlsx';config=tmp_path/'mapping.json'
 write_workbook(source,{'Data':[['Title',''],['Name','Value'],['Dept','66.700000000000003']]})
 with zipfile.ZipFile(source) as z:parts={n:z.read(n) for n in z.namelist()}
 root=ET.fromstring(parts['xl/worksheets/sheet1.xml']);data=root.find(NS+'sheetData');cell=data[2][1];cell.clear();cell.set('r','B3');cell.set('s','1');ET.SubElement(cell,NS+'v').text={'nan':'NaN','infinity':'Infinity'}.get(mode,'66.700000000000003')
 if mode in ('formula','header-formula'):ET.SubElement(cell if mode=='formula' else data[0][0],NS+'f').text='1+1'
 merge=ET.SubElement(root,NS+'mergeCells');ET.SubElement(merge,NS+'mergeCell',{'ref':'A1:B1'})
 if mode=='data-merge':ET.SubElement(merge,NS+'mergeCell',{'ref':'A3:B3'})
 if mode=='wrong-header':data[1][0].find(NS+'is/'+NS+'t').text='wrong'
 if mode=='inventory':
  other=ET.fromstring(ET.tostring(data[2]));other.set('r','5')
  for c in other:c.set('r',c.get('r')[:-1]+'5')
  data.append(other);data.append(ET.Element(NS+'row',{'r':'7'}));later=ET.fromstring(ET.tostring(other));later.set('r','9')
  for c in later:c.set('r',c.get('r')[:-1]+'9')
  data.append(later)
 parts['xl/worksheets/sheet1.xml']=ET.tostring(root)
 styles=ET.Element(NS+'styleSheet');formats=ET.SubElement(styles,NS+'numFmts');ET.SubElement(formats,NS+'numFmt',{'numFmtId':'164','formatCode':'0.0' if mode=='wrong-format-code' else FORMAT});xfs=ET.SubElement(styles,NS+'cellXfs');ET.SubElement(xfs,NS+'xf',{'numFmtId':'0'});ET.SubElement(xfs,NS+'xf',{'numFmtId':'165' if mode=='unknown-format' else '164'});parts['xl/styles.xml']=ET.tostring(styles)
 with zipfile.ZipFile(source,'w') as z:
  for n,v in parts.items():z.writestr(n,v)
 policy={'columns':[{'sourceColumn':1,'targetHeader':'name'},{'sourceColumn':2,'targetHeader':'value'}],'sourceRowHeader':'row','sourceRowOrdinalHeader':'ordinal','rowInventoryPolicy':'physical-rows','presenceHeader':'presence','formulaPolicy':'reject','mergedPolicy':'declared-header-only','headerRows':[1,2],'headerMergedRanges':[] if mode=='undeclared-header-merge' else ['A1:B1'],'blankRowPolicy':'stop-and-report-remainder','blankTailPolicy':'stop-when-blank-column-index-exceeds-physical-cell-count','numericFormats':{'0':{'policy':'finite-raw-lexeme','formatCode':'General'},'164':{'policy':'finite-raw-lexeme','formatCode':FORMAT}}}
 mapping={'id':'generic-header-lexeme','fileNamePattern':'source','sheetName':'Data','sourceHeaders':[['Title','Title'],['Name','Value']],'headers':['row','ordinal','name','value','presence'],'stopBefore':[],'physicalProjection':policy}
 config.write_text(json.dumps({'schema':'ipweb.school.normalization-config.v1','mappings':[mapping]}))
 p=subprocess.run([sys.executable,str(EXCEL/'normalize_excel.py'),'--source',str(source),'--config',str(config),'--out',str(tmp_path/'out')],capture_output=True,text=True)
 return p,json.loads(p.stdout),config

def success(tmp_path,mode='valid'):
 p,b,c=fixture(tmp_path,mode);assert p.returncode==0,p.stdout+p.stderr
 item=b['succeeded'][0];m=json.loads(Path(item['manifestPath']).read_text());report=json.loads(Path(item['validationReportPath']).read_text());output=Path(item['outputPath']);return m,report,read_sheet_matrix(output,read_workbook(output)['Data']),c

def test_numeric_lexeme_preserved_without_float_recalculation(tmp_path):
 m,report,rows,_=success(tmp_path)
 assert rows[1][3]=='66.700000000000003'
 assert m['sourceRowLedger'][0]['sourceCells'][1]['rawValue']==m['sourceRowLedger'][0]['sourceCells'][1]['value']=='66.700000000000003'
 assert m['sourceRowLedger'][0]['sourceCells'][1]['numberFormatCode']==FORMAT

def test_header_original_cells_and_merge_inventory_reported(tmp_path):
 m,report,_,_=success(tmp_path)
 assert m['sourceHeaderRows']==[1,2] and m['sourceDataStartRow']==3
 assert m['sourceHeaderMergedRanges']==['A1:B1']
 assert [x['sourceRow'] for x in m['sourceHeaderLedger']]==[1,2]
 assert m['sourceHeaderLedger'][0]['sourceCells'][1]['rawValue']==''
 assert report['sourceHeaderLedger']==m['sourceHeaderLedger']
 assert report['sourceHeaderMergedRanges']==m['sourceHeaderMergedRanges']

@pytest.mark.parametrize('mode,code',[('data-merge','PhysicalProjectionMergedCellsNotAllowed'),('undeclared-header-merge','PhysicalProjectionHeaderMergeMismatch'),('wrong-header','HeaderRowNotFound'),('formula','PhysicalProjectionFormulaNotAllowed'),('header-formula','PhysicalProjectionFormulaNotAllowed'),('unknown-format','PhysicalProjectionUnsupportedNumericFormat'),('wrong-format-code','PhysicalProjectionUnsupportedNumericFormat'),('nan','PhysicalProjectionUnsupportedNumericPrecision'),('infinity','PhysicalProjectionUnsupportedNumericPrecision')])
def test_reject_unapproved_structure_or_numeric_profile(tmp_path,mode,code):
 p,b,_=fixture(tmp_path,mode);assert p.returncode==3;assert b['failed'][0]['code']==code

def test_all_actual_rows_after_header_have_a_disposition(tmp_path):
 m,_,rows,_=success(tmp_path,'inventory');assert [r[:2] for r in rows[1:]]==[['3','0'],['5','1']]
 assert m['sourcePhysicalRowNumbers']==[1,2,3,5,7,9]
 assert m['sourceRowCount']==4 and [r['sourceRow'] for r in m['sourceRowLedger']]==[3,5,7,9]
 assert [r['sourceRow'] for r in m['excludedRows']]==[7,9]

def test_real_artifacts_and_config_satisfy_schemas(tmp_path):
 from jsonschema import Draft202012Validator
 m,_,_,c=success(tmp_path);schemas=EXCEL.parents[1]/'docs/contracts/schemas'
 for name,payload in [('school-normalized-sheet-manifest.schema.json',m),('school-normalization-config.schema.json',json.loads(c.read_text()))]:
  assert not list(Draft202012Validator(json.loads((schemas/name).read_text())).iter_errors(payload))
