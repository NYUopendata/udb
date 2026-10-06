"""Declared source-independent profile metadata and absent-column accounting."""
import json,subprocess,sys,zipfile
from pathlib import Path
from xml.etree import ElementTree as ET
import pytest
EXCEL=Path(__file__).resolve().parents[2]/'tools/excel';sys.path.insert(0,str(EXCEL))
from workbook_normalization._openxml import write_workbook,read_workbook,read_sheet_matrix
NS='{http://schemas.openxmlformats.org/spreadsheetml/2006/main}'
def run(tmp_path,mode='valid'):
 source=tmp_path/'source.xlsx';config=tmp_path/'mapping.json';write_workbook(source,{'Data':[['Name','Value'],['Dept','1200']]})
 with zipfile.ZipFile(source) as z:parts={n:z.read(n) for n in z.namelist()}
 if mode=='format3':
  x=ET.fromstring(parts['xl/worksheets/sheet1.xml']);c=x.find(NS+'sheetData')[1][1];c.clear();c.set('r','B2');c.set('s','1');ET.SubElement(c,NS+'v').text='1200';parts['xl/worksheets/sheet1.xml']=ET.tostring(x)
  x=ET.Element(NS+'styleSheet');f=ET.SubElement(x,NS+'cellXfs');ET.SubElement(f,NS+'xf',{'numFmtId':'0'});ET.SubElement(f,NS+'xf',{'numFmtId':'3'});parts['xl/styles.xml']=ET.tostring(x)
  with zipfile.ZipFile(source,'w') as z:
   for n,v in parts.items():z.writestr(n,v)
 constants=[dict(targetHeader='semester',value='1',reason='profile-metadata')];absent=['money']
 if mode=='constant-conflict':constants[0]['targetHeader']='name'
 if mode=='constant-duplicate':constants.append(dict(constants[0]))
 if mode=='constant-unknown':constants[0]['targetHeader']='bad'
 if mode=='constant-row':constants[0]['targetHeader']='row'
 if mode=='constant-not-text':constants[0]['value']=1
 if mode=='constant-reason':constants[0]['reason']=''
 if mode=='absent-conflict':absent=['value']
 if mode=='absent-constant':absent=['semester']
 if mode=='absent-duplicate':absent=['money','money']
 if mode=='absent-unknown':absent=['bad']
 policy=dict(columns=[dict(sourceColumn=1,targetHeader='name'),dict(sourceColumn=2,targetHeader='value')],sourceRowHeader='row',sourceRowOrdinalHeader='ordinal',rowInventoryPolicy='physical-rows',presenceHeader='presence',formulaPolicy='reject',mergedPolicy='declared-header-only',headerRows=[1],headerMergedRanges=[],blankRowPolicy='stop-and-report-remainder',blankTailPolicy='stop-when-blank-column-index-exceeds-physical-cell-count',numericFormats={'0':dict(policy='finite-raw-lexeme',formatCode='General'),'3':dict(policy='finite-raw-lexeme',formatCode='#,##0')},constantColumns=constants,absentColumns=absent)
 mapping=dict(id='generic-constants',fileNamePattern='source',sheetName='Data',sourceHeaders=[['Name','Value']],headers=['row','ordinal','name','value','semester','money','presence'],physicalProjection=policy)
 config.write_text(json.dumps(dict(schema='ipweb.school.normalization-config.v1',mappings=[mapping])))
 p=subprocess.run([sys.executable,str(EXCEL/'normalize_excel.py'),'--source',str(source),'--config',str(config),'--out',str(tmp_path/'out')],capture_output=True,text=True);return p,json.loads(p.stdout),config

def test_constant_is_materialized_with_derived_ledger_and_not_physical_presence(tmp_path):
 p,b,_=run(tmp_path);assert p.returncode==0,p.stdout+p.stderr
 item=b['succeeded'][0];m=json.loads(Path(item['manifestPath']).read_text());rows=read_sheet_matrix(Path(item['outputPath']),read_workbook(Path(item['outputPath']))['Data']);ledger=m['sourceRowLedger'][0]
 assert rows[1][4]=='1'
 assert json.loads(rows[1][6])==['name','value']
 assert ledger['derivedColumns']==[dict(outputRow=2,targetHeader='semester',value='1',reason='profile-metadata')]
 assert ledger['missingColumns']==[dict(targetHeader='money',reason='source-column-absent')]
 assert len(ledger['sourceCells'])==len(ledger['outputs'])==2
 report=json.loads(Path(item['validationReportPath']).read_text());assert report['sourceRowLedger']==m['sourceRowLedger']

@pytest.mark.parametrize('mode',['constant-conflict','constant-duplicate','constant-unknown','constant-row','constant-not-text','constant-reason','absent-conflict','absent-constant','absent-duplicate','absent-unknown'])
def test_invalid_derived_or_absent_targets_are_rejected(tmp_path,mode):
 p,b,_=run(tmp_path,mode);assert p.returncode==3;assert b['failed'][0]['code']=='PhysicalProjectionInvalidConfig'

def test_builtin_format3_original_lexeme_and_code_are_preserved(tmp_path):
 p,b,_=run(tmp_path,'format3');assert p.returncode==0,p.stdout+p.stderr
 m=json.loads(Path(b['succeeded'][0]['manifestPath']).read_text());c=m['sourceRowLedger'][0]['sourceCells'][1];assert (c['rawValue'],c['value'],c['numberFormatCode'])==('1200','1200','#,##0')

def test_real_derived_manifest_and_config_pass_schema(tmp_path):
 from jsonschema import Draft202012Validator
 p,b,config=run(tmp_path);assert p.returncode==0,p.stdout+p.stderr
 m=json.loads(Path(b['succeeded'][0]['manifestPath']).read_text());schemas=EXCEL.parents[1]/'docs/contracts/schemas'
 for name,value in [('school-normalization-config.schema.json',json.loads(config.read_text())),('school-normalized-sheet-manifest.schema.json',m)]:
  assert not list(Draft202012Validator(json.loads((schemas/name).read_text())).iter_errors(value))
