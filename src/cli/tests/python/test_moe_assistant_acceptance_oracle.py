"""Adversarial controls for independent all-column, precision and literal acceptance checks."""
import importlib.util
from pathlib import Path
import unittest
from decimal import Decimal

PATH = Path(__file__).resolve().parents[2] / 'docs/student/report-migration/stage-role-audit-2026-10-01/moe-assistant/verify-acceptance.py'
spec = importlib.util.spec_from_file_location('moe_oracle', PATH)
oracle = importlib.util.module_from_spec(spec)
spec.loader.exec_module(oracle)

class MoeAcceptanceOracleTests(unittest.TestCase):
    def test_missing_nullable_sql_column_is_rejected(self):
        with self.assertRaises(AssertionError):
            oracle.validate_db_row({'TRX_DATE': '2026/10/01 00:00:00'}, {'COUNT': None})

    def test_same_count_missing_and_unexpected_sql_column_is_rejected(self):
        with self.assertRaises(AssertionError):
            oracle.validate_db_row({'OTHER': 1, 'TRX_DATE': '2026/10/01 00:00:00'}, {'COUNT': 1})

    def test_present_nullable_value_and_decimal_value_are_checked(self):
        oracle.validate_db_row({'COUNT': None, 'NT': Decimal('1'), 'TRX_DATE': '2026/10/01 00:00:00'}, {'COUNT': None, 'NT': Decimal('1')})
        with self.assertRaises(AssertionError):
            oracle.validate_db_row({'COUNT': None, 'NT': Decimal('2'), 'TRX_DATE': '2026/10/01 00:00:00'}, {'COUNT': None, 'NT': Decimal('1')})

    def test_unicode_same_byte_capacity_type_swap_is_rejected(self):
        canonical = [{'name': 'CATEGORY', 'sql_type': 'nvarchar', 'max_length': 40, 'is_nullable': False, 'precision': 0, 'scale': 0}]
        probe = {'columns': [{'name': 'CATEGORY', 'clrType': 'String', 'nullable': False, 'maxLength': 20}], 'model': [{'name': 'CATEGORY', 'clrType': 'String', 'nullable': False}]}
        oracle.validate_schema(canonical, canonical, probe)
        swapped = [dict(canonical[0], sql_type='varchar')]
        with self.assertRaises(AssertionError):
            oracle.validate_schema(swapped, canonical, probe)

    def test_decimal_precision_scale_swap_is_rejected(self):
        canonical = [{'name': 'HOUR', 'sql_type': 'decimal', 'max_length': 9, 'is_nullable': False, 'precision': 10, 'scale': 2}]
        probe = {'columns': [{'name': 'HOUR', 'clrType': 'Decimal', 'nullable': False, 'maxLength': -1}], 'model': [{'name': 'HOUR', 'clrType': 'Decimal', 'nullable': False}]}
        oracle.validate_schema(canonical, canonical, probe)
        with self.assertRaises(AssertionError):
            oracle.validate_schema([dict(canonical[0], scale=0)], canonical, probe)

    def test_rounding_after_range_policy_has_real_boundary(self):
        self.assertEqual(Decimal('9999999999'), oracle.number('9999999999.49', 0))
        self.assertEqual(Decimal('99999999.99'), oracle.number('99999999.994', 2))
        for literal, scale in [('9999999999.5', 0), ('99999999.995', 2)]:
            with self.assertRaises(AssertionError):
                oracle.number(literal, scale)

if __name__ == '__main__':
    unittest.main()
