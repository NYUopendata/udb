import runpy
import unittest
from pathlib import Path


class StatStatusAcceptanceOracleTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        path = Path(__file__).resolve().parents[2] / 'docs/student/report-migration/stage-role-audit-2026-10-01/stat-status/verify-acceptance.py'
        module = runpy.run_path(str(path))
        cls.validate = staticmethod(module['_validate_db_row'])
        cls.validate_schema = staticmethod(module['_validate_schema_column'])

    def setUp(self):
        self.columns = ['RPT_SEQ', 'SUSPEND_KEY', 'TRX_DATE', 'COUNT', 'CLASS']
        self.want = {'count': 49, 'class': None}
        self.mapping = {'COUNT': 'count', 'CLASS': 'class'}
        self.row = {'RPT_SEQ': 0, 'SUSPEND_KEY': '000000000001', 'TRX_DATE': '2026/10/01 12:00:00', 'COUNT': 49, 'CLASS': None}

    def test_complete_row_with_null_value_is_accepted(self):
        self.validate(self.row, self.want, self.columns, 'SUSPEND_KEY', self.mapping, 0)

    def test_replaced_column_is_rejected_even_when_column_count_is_unchanged(self):
        self.row['UNEXPECTED'] = self.row.pop('COUNT')
        self.assertEqual(len(self.row), len(self.columns))
        with self.assertRaisesRegex(AssertionError, 'SQL column names'):
            self.validate(self.row, self.want, self.columns, 'SUSPEND_KEY', self.mapping, 0)

    def test_null_value_column_must_still_exist(self):
        self.row.pop('CLASS')
        with self.assertRaisesRegex(AssertionError, 'SQL column names'):
            self.validate(self.row, self.want, self.columns, 'SUSPEND_KEY', self.mapping, 0)

    def test_present_column_with_wrong_value_is_rejected(self):
        self.row['COUNT'] = 48
        with self.assertRaisesRegex(AssertionError, 'COUNT'):
            self.validate(self.row, self.want, self.columns, 'SUSPEND_KEY', self.mapping, 0)

    def test_canonical_varchar_schema_is_accepted(self):
        expected = {'name': 'DEPARTMENT_NAME', 'sqlType': 'varchar', 'maxLength': 100, 'nullable': False}
        actual = dict(expected, precision=0, scale=0)
        table = {'name': 'DEPARTMENT_NAME', 'clrType': 'String', 'nullable': False, 'maxLength': 100}
        self.validate_schema(actual, table, table, expected)

    def test_unicode_type_swap_is_rejected_even_with_matching_character_capacity(self):
        expected = {'name': 'DEPARTMENT_NAME', 'sqlType': 'varchar', 'maxLength': 100, 'nullable': False}
        actual = dict(expected, sqlType='nvarchar', maxLength=200, precision=0, scale=0)
        table = {'name': 'DEPARTMENT_NAME', 'clrType': 'String', 'nullable': False, 'maxLength': 100}
        with self.assertRaisesRegex(AssertionError, 'SQL type'):
            self.validate_schema(actual, table, table, expected)
