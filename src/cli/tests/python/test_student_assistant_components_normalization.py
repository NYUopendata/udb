"""兩來源只由mapping展為同一標準長格式，空白與完整原列不得遺失。"""
from pathlib import Path
import sys
import unittest
from dataclasses import replace

CLI=Path(__file__).resolve().parents[2]
sys.path.insert(0,str(CLI/'tools/excel'))
from workbook_normalization._config import load_config
from workbook_normalization._normalization import normalize_with_rule
from workbook_normalization._models import NormalizationError,MergedCellRange

class StudentAssistantComponentsNormalizationTests(unittest.TestCase):
    def setUp(self):
        self.rules={r.id:r for r in load_config(CLI/'config/student-assistant-components.headers.json','ipweb.student.normalization-config.v1')}
    def call(self,rule,data,facts=None,merged=None):
        try:return normalize_with_rule(rule.source_headers+data,rule,merged or [],facts or {})
        except NormalizationError as ex:self.fail('Expected declared-column unpivot behavior, got '+ex.code)
    def test_both_mappings_emit_same_seven_headers_and_do_not_sum(self):
        h=self.rules['student-assistant-hedb-long-v1'];t=self.rules['student-assistant-tvedb-long-v1']
        high=['11510','114','1R03','學校','私立','研究','NULL','研究助理','2','3','999','888','777',' 說明 ']
        tech=['114','0022','學校']+[str(i) for i in range(1,18)]
        hr=self.call(h,[high]);tr=self.call(t,[tech]);self.assertEqual(hr.headers,tr.headers);self.assertEqual(7,len(hr.headers));self.assertEqual(3,len(hr.data_rows));self.assertEqual(8,len(tr.data_rows))
        self.assertEqual(['AWARD','LABOR','LABOR'],[r[3] for r in hr.data_rows]);self.assertEqual(['NULL','2','3'],[r[4] for r in hr.data_rows]);self.assertEqual(high,hr.projection_metadata['sourceRowLedger'][0]['sourceValues'])
    def test_missing_physical_cell_and_empty_string_are_preserved_not_dropped(self):
        r=self.rules['student-assistant-hedb-long-v1'];row=['11510','114','1R03','學校','私立','研究','','研究助理','','0','1','2','3','']
        result=self.call(r,[row]);self.assertEqual(['','','0'],[x[4] for x in result.data_rows]);self.assertEqual(['7','9','10'],[x[6] for x in result.data_rows]);self.assertEqual([[6],[6],[6]],result.source_row_numbers)
    def test_header_merges_are_allowed_and_data_merges_rejected(self):
        r=self.rules['student-assistant-hedb-long-v1'];row=['11510','114','1R03','學校','私立','研究','1','研究助理','2','3','1','2','3','']
        result=self.call(r,[row],merged=[MergedCellRange(0,0,0,6)]);self.assertEqual(3,len(result.data_rows))
        try:normalize_with_rule(r.source_headers+[row],r,[MergedCellRange(5,0,5,1)],{})
        except NormalizationError as ex:self.assertEqual('UnpivotDataMergedCellsNotAllowed',ex.code)
        else:self.fail('data merges must be rejected')
    def test_data_formula_is_rejected_even_in_unselected_insurance_column(self):
        r=self.rules['student-assistant-hedb-long-v1'];row=['11510','114','1R03','學校','私立','研究','1','研究助理','2','3','1','2','3','']
        try:normalize_with_rule(r.source_headers+[row],r,[],{'K6':{'formula':'1+1','decodedRawValue':'2'}})
        except NormalizationError as ex:self.assertEqual('UnpivotFormulaNotAllowed',ex.code)
        else:self.fail('formula must be rejected')
    def test_generic_mode_is_not_tied_to_report_or_source_header_names(self):
        r=self.rules['student-assistant-hedb-long-v1'];u=dict(r.unpivot);u['idColumns']=[{'sourceColumn':1,'outputHeader':'key'}];u['valueColumns']=[{'sourceColumn':2,'labels':{'kind':'a'}},{'sourceColumn':3,'labels':{'kind':'b'}}];u.update(valueHeader='value',sourceRowHeader='row',sourceColumnHeader='column')
        r=replace(r,id='unrelated-report',source_headers=[['id','left','right']],headers=['key','kind','value','row','column'],unpivot=u)
        result=self.call(r,[['X','','7']]);self.assertEqual([['X','a','','2','2'],['X','b','7','2','3']],result.data_rows)

    def test_actual_xlsx_absent_cell_still_emits_empty_standard_row(self):
        import tempfile,zipfile
        from xml.etree import ElementTree as ET
        from workbook_normalization._openxml import write_single_sheet_xlsx,read_workbook,read_sheet_matrix,read_cell_facts
        r=self.rules['student-assistant-hedb-long-v1'];row=['11510','114','1R03','學校','私立','研究','','研究助理','','0','1','2','3','']
        with tempfile.TemporaryDirectory() as directory:
            source=Path(directory)/'source.xlsx';write_single_sheet_xlsx(source,r.sheet_name,r.source_headers+[row])
            with zipfile.ZipFile(source) as archive:parts={n:archive.read(n) for n in archive.namelist()}
            sheet_xml=ET.fromstring(parts['xl/worksheets/sheet1.xml']);ns='{http://schemas.openxmlformats.org/spreadsheetml/2006/main}'
            data_row=sheet_xml.find('.//'+ns+'row[@r="6"]');data_row.remove(next(c for c in data_row if c.get('r')=='G6'))
            parts['xl/worksheets/sheet1.xml']=ET.tostring(sheet_xml)
            with zipfile.ZipFile(source,'w') as archive:
                for name,content in parts.items():archive.writestr(name,content)
            sheet=read_workbook(source)[r.sheet_name];facts=read_cell_facts(source,sheet);self.assertNotIn('G6',facts)
            result=normalize_with_rule(read_sheet_matrix(source,sheet),r,[],facts)
            self.assertEqual(['','','0'],[x[4] for x in result.data_rows]);self.assertEqual('7',result.data_rows[0][6]);self.assertEqual('',result.projection_metadata['sourceRowLedger'][0]['sourceValues'][6])

    def test_extra_original_columns_preserved_and_boolean_error_cells_rejected(self):
        r=self.rules['student-assistant-hedb-long-v1'];row=['11510','114','1R03','學校','私立','研究','1','研究助理','2','3','1','2','3','',' 原件額外欄 ']
        result=self.call(r,[row]);self.assertEqual(row,result.projection_metadata['sourceRowLedger'][0]['sourceValues'])
        for cell_type in ['b','e']:
            with self.assertRaises(NormalizationError) as error:normalize_with_rule(r.source_headers+[row],r,[],{'K6':{'type':cell_type}})
            self.assertEqual('UnpivotUnsupportedCellType',error.exception.code)
    def test_config_and_generated_manifests_validate_against_student_schemas(self):
        import json,tempfile
        from jsonschema import Draft202012Validator
        from workbook_normalization._artifacts import write_normalized_artifacts
        from workbook_normalization._openxml import write_single_sheet_xlsx
        from workbook_normalization._readiness import evaluate_input_contract
        from workbook_normalization._text import sha256_file
        from workbook_normalization.orchestrator import STUDENT_PROFILE
        schemas=CLI/'docs/contracts/schemas';config=CLI/'config/student-assistant-components.headers.json'
        Draft202012Validator(json.loads((schemas/'student-normalization-config.schema.json').read_text())).validate(json.loads(config.read_text()))
        for r in self.rules.values():
            row=['114','0022','學校']+['1']*17 if r.data_source=='TVEDB' else ['11510','114','1R03','學校','私立','研究','','研究助理','2','3','1','2','3','']
            with tempfile.TemporaryDirectory() as directory:
                root=Path(directory);source=root/'source.xlsx';out=root/'out';out.mkdir();write_single_sheet_xlsx(source,r.sheet_name,r.source_headers+[row]);normalized=self.call(r,[row])
                result=write_normalized_artifacts(source,out,STUDENT_PROFILE,r,normalized,sha256_file(source),config_sha256=sha256_file(config),input_contract=evaluate_input_contract(normalized,r))
                manifest=json.loads(Path(result['manifestPath']).read_text());Draft202012Validator(json.loads((schemas/'student-normalized-sheet-manifest.schema.json').read_text())).validate(manifest)
                self.assertEqual('passed',manifest['inputContractStatus'])

    def test_real_orchestrator_manifest_provenance_validates_student_schema(self):
        import json,tempfile,subprocess
        from jsonschema import Draft202012Validator
        from workbook_normalization._openxml import write_single_sheet_xlsx
        config=CLI/'config/student-assistant-components.headers.json';schemas=CLI/'docs/contracts/schemas'
        schema=json.loads((schemas/'student-normalized-sheet-manifest.schema.json').read_text());validator=Draft202012Validator(schema)
        mappings=json.loads(config.read_text())['mappings']
        for rule in self.rules.values():
            with self.subTest(source=rule.data_source),tempfile.TemporaryDirectory() as directory:
                root=Path(directory);source=root/'學生類.xlsx'
                row=['114','0022','學校']+['1']*17 if rule.data_source=='TVEDB' else ['11510','114','1R03','學校','私立','研究','','研究助理','2','3','1','2','3','']
                write_single_sheet_xlsx(source,rule.sheet_name,rule.source_headers+[row])
                process=subprocess.run([sys.executable,str(CLI/'tools/excel/normalize_excel.py'),'--source',str(source),'--config',str(config),'--mapping-id',rule.id,'--out',str(root/'out'),'--require-input-contract'],capture_output=True,text=True)
                self.assertEqual(0,process.returncode,process.stdout+process.stderr)
                batch=json.loads(process.stdout);manifest=json.loads(Path(batch['succeeded'][0]['manifestPath']).read_text())
                self.assertEqual(str(config),manifest['configPath']);self.assertEqual(next(m for m in mappings if m['id']==rule.id),manifest['configMapping'])
                self.assertEqual([],list(validator.iter_errors(manifest)))
                bad=dict(manifest,unexpectedProvenance=True);self.assertTrue(list(validator.iter_errors(bad)))
                bad=dict(manifest,configPath=123);self.assertTrue(list(validator.iter_errors(bad)))
                bad=dict(manifest,configMapping={'id':rule.id});self.assertTrue(list(validator.iter_errors(bad)))
        self.assertEqual(json.loads((schemas/'student-normalization-config.schema.json').read_text())['properties']['mappings']['items'],schema['properties']['configMapping'])

if __name__=='__main__':unittest.main()
