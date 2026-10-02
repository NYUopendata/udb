import sys
import unittest
from decimal import Decimal
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parents[2] / 'tools' / "acceptance"))
import verify_stat_accommodation_mssql_acceptance as oracle

class AccommodationOracleTests(unittest.TestCase):
    def test_signed_integral_decimal_and_invalid_fields(self):
        for raw, expected in [('(1,234)', -1234), ('2.000', 2), ('-7', -7), ('2.5', 0), ('2147483648', 0), ('1e3', 0), ('-', 0)]:
            self.assertEqual(expected, oracle.legacy_int(raw))

    def test_source_percent_is_preserved_and_rounds_away(self):
        self.assertEqual(Decimal('66.7'), oracle.legacy_decimal('66.7'))
        self.assertEqual(Decimal('-1.2346'), oracle.round4(oracle.legacy_decimal('(1.23455)')))
        self.assertEqual(Decimal(0), oracle.legacy_decimal('66.7%'))

    def test_expected_keys_come_from_actual_reference_snapshot(self):
        row = ['', '', '', '', '01-臺北市', '10', '4', '2', '2', '2', '1', '1', '4', '3', '1', '60', '0001']
        expected = oracle.project(row, 'N', 0, {'0001':'REALUNI123'}, {'臺北市':'REALCITY7'}, 'REALMASTER1')
        self.assertEqual('REALUNI123', expected['universityKey'])
        self.assertEqual('REALCITY7', expected['countyId'])
        self.assertEqual('REALMASTER1', expected['reportMasterKey'])
        self.assertEqual(Decimal('60.0000'), expected['residencePercent'])

    def test_missing_county_retains_legacy_empty_string(self):
        row = ['', '', '', '', '未知', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '-', '0001']
        self.assertEqual('', oracle.project(row, '1', 0, {'0001':'U'}, {}, 'M')['countyId'])

    def test_excel_numeric_representation_parity_does_not_loosen_identifiers(self):
        left = ['0001'] * 17; right = list(left)
        left[15] = '74.07'; right[15] = '74.069999999999993'
        self.assertTrue(oracle.cells_equal(left, right))
        right[16] = '1'
        self.assertFalse(oracle.cells_equal(left, right))
        right = list(left); right[15] = '74.07001'
        self.assertFalse(oracle.cells_equal(left, right))

    def test_real_reference_missing_county_is_not_signed_off(self):
        status = oracle.reference_status('real', {'臺北市', '高雄市'}, {'臺北市':'REAL1'})
        self.assertEqual('INCOMPLETE', status['realReferenceAcceptance'])
        self.assertEqual(['高雄市'], status['missingCountyNames'])
        self.assertFalse(status['referenceCoverageComplete'])
        self.assertEqual('PASS', oracle.reference_status('real', {'臺北市'}, {'臺北市':'REAL1'})['realReferenceAcceptance'])
        self.assertEqual('NOT_RUN', oracle.reference_status('simulated', {'臺北市'}, {'臺北市':'SIM1'})['realReferenceAcceptance'])
