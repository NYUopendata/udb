import importlib.util
import sys
from pathlib import Path
import unittest
path=Path(__file__).parents[2]/'tools/acceptance/verify_studb_student_mssql_acceptance.py'
sys.path.insert(0, str(path.parent))
spec=importlib.util.spec_from_file_location('studb_student_oracle',path);oracle=importlib.util.module_from_spec(spec);spec.loader.exec_module(oracle)
class StudentOracleTests(unittest.TestCase):
    def test_legacy_conversion_blank_signed_hex_quote_order(self):
        for raw,want in [(None,0),('',0),('""',0),('-3',-3),('+4',4),('0x10',16),('&h10',16),('" 12 "',12)]:self.assertEqual(oracle.legacy_count(raw),want)
        for raw in [' "12" ','2.5','1,000','1e3','2147483648','bad']:
            with self.assertRaises(ValueError):oracle.legacy_count(raw)
    def test_fixed_codes_school_major_zeros_actual_university_keys(self):
        raw=[['公立','一般','0001','甲','1','0','3','4','5','6','7','8'],['私立','技專','0002','乙','0','0','0','0','0','0','0','0']]
        rows=oracle.project(raw,114,{'0001':'actual-A','0002':'actual-B'})
        self.assertEqual(len(rows),16);self.assertEqual([r['educationSystemId'] for r in rows],oracle.CODES*2)
        self.assertEqual([r['universityKey'] for r in rows],['actual-A']*8+['actual-B']*8)
        self.assertEqual([r['count'] for r in rows[8:]],[0]*8);self.assertEqual(rows[0]['studentKey'],'000000000001')
    def test_unknown_university_does_not_invent_key(self):
        with self.assertRaises(KeyError):oracle.project([['','','0001','']+['0']*8],114,{})

    def test_source_rows_preserve_outer_whitespace_lexically(self):
        import tempfile
        from openpyxl import Workbook
        with tempfile.TemporaryDirectory() as folder:
            path=Path(folder)/'source.xlsx';workbook=Workbook();sheet=workbook.active;sheet.title='data';sheet.append(['header']);sheet.append([' "12" ']);workbook.save(path)
            self.assertEqual(oracle.rows(path,'data',1),[[' "12" ']])
            with self.assertRaises(ValueError):oracle.legacy_count(oracle.rows(path,'data',1)[0][0])
