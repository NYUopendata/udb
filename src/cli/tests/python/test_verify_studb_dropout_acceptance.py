import sys
import unittest
from pathlib import Path
sys.path.insert(0,str(Path(__file__).resolve().parents[2]/'tools' / "acceptance"))
import verify_studb_dropout_mssql_acceptance as oracle

class DropoutOracleTests(unittest.TestCase):
    def test_identical_degree_duplicates_are_not_ambiguous_but_conflicts_fail(self):
        rows=[{'N':'博士班','K':'D'}, {'N':'博士班','K':' D '}]
        self.assertEqual({'博士班':'D'},oracle.degree_lookup(rows))
        self.assertEqual(2,len(rows))
        with self.assertRaises(ValueError):
            oracle.degree_lookup(rows+[{'N':'博士班','K':'OTHER'}])

    def test_strict_int32_signed_values_and_failures(self):
        self.assertEqual(-3,oracle.legacy_int(' -3 '))
        self.assertEqual(12,oracle.legacy_int('+12'))
        for value in ['1,000','2.0','2.5','2147483648','1e3','']:
            with self.assertRaises(ValueError):oracle.legacy_int(value)

    def test_reference_snapshot_keys_and_original_year(self):
        row=['公立','一般大學','0001','學校','博士班','20','7','5','8','6','1','4','1']
        planned=oracle.project(row,113,0,{'0001':'REALUNI'},{'博士班':'REALDEG'})
        self.assertEqual(113,planned['year'])
        self.assertEqual('REALUNI',planned['universityKey'])
        self.assertEqual('REALDEG',planned['educationSystemId'])
        self.assertEqual(20,planned['totalDropOutByYear'])

    def test_missing_degree_blocks_formal_signoff_but_preserves_empty_runtime_value(self):
        status=oracle.reference_status('real',{'博士班','五專'},{'博士班':'REAL1'})
        self.assertEqual('INCOMPLETE',status['realReferenceAcceptance'])
        self.assertEqual(['五專'],status['missingEducationSystemNames'])
        row=['公立','一般大學','0001','學校','未知','0','0','0','0','0','0','0','0']
        self.assertEqual('',oracle.project(row,113,0,{'0001':'U'}, {})['educationSystemId'])
        self.assertEqual('NOT_RUN',oracle.reference_status('simulated',{'博士班'},{'博士班':'SIM1'})['realReferenceAcceptance'])

    def test_missing_source_typo_decision_cannot_pass(self):
        with self.assertRaises(ValueError):oracle.require_source_decision({}, 'source-sha', '原始表頭')

    def test_source_sha_mismatch_cannot_pass(self):
        decision = {'sourceSha256':'expected-sha','sheet':'退學(全)', 'sourceConflict':{'state':'APPROVED_BY_USER_HEADER_TYPO','literalTotalHeader':'原始表頭'}, 'alternateLegacy':{'state':'SUPERSEDED_BY_CANONICAL_DROPOUT'}}
        with self.assertRaises(ValueError):oracle.require_source_decision(decision, 'changed-sha', '原始表頭')
        oracle.require_source_decision(decision, 'expected-sha', '原始表頭')
        with self.assertRaises(ValueError):oracle.require_source_decision(decision, 'expected-sha', '改過的表頭')

    def test_source_reader_preserves_outer_whitespace(self):
        import tempfile
        from openpyxl import Workbook
        with tempfile.TemporaryDirectory() as folder:
            path=Path(folder)/'source.xlsx';workbook=Workbook();sheet=workbook.active;sheet.title='data';sheet.append(['header']);sheet.append([' 0012 ',' 20 ']);workbook.save(path)
            self.assertEqual(oracle.rows(path,'data',1),[[' 0012 ',' 20 ']])
