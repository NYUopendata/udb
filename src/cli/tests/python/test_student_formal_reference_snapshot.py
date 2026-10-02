import sys
import unittest
from unittest.mock import patch
from decimal import Decimal
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[2] / 'tools' / "acceptance"))
import snapshot_student_references as snapshot


class SnapshotTests(unittest.TestCase):
    def test_literals_preserve_null_unicode_quotes_and_decimal(self):
        self.assertEqual('NULL', snapshot.literal(None))
        self.assertEqual("N'學校''甲'", snapshot.literal("學校'甲"))
        self.assertEqual('1.2300', snapshot.literal(Decimal('1.2300')))
        self.assertEqual('0x00ff', snapshot.literal(b'\x00\xff'))

    def test_reject_nonfinite_and_unknown_values(self):
        for value in (float('nan'), float('inf'), object()):
            with self.assertRaises(ValueError):
                snapshot.literal(value)

    def test_destination_rejects_production_and_injection(self):
        for name in ('HEIP_114_PRODUCTION', 'master', 'IPWEB_STUDENT_REAL_X];DROP'):
            with self.assertRaises(ValueError):
                snapshot.destination(name)
        self.assertEqual('IPWEB_STUDENT_REAL_20261002', snapshot.destination('IPWEB_STUDENT_REAL_20261002'))

    def test_sql_identifiers_are_escaped(self):
        self.assertEqual('[a]]b]', snapshot.ident('a]b'))

    def test_types_preserve_unicode_width_and_decimal(self):
        self.assertEqual('nvarchar(12)', snapshot.sql_type(dict(type='nvarchar', length=24)))
        self.assertEqual('varchar(max)', snapshot.sql_type(dict(type='varchar', length=-1)))
        self.assertEqual('decimal(10,4)', snapshot.sql_type(dict(type='decimal', precision=10, scale=4)))
        with self.assertRaises(ValueError):
            snapshot.sql_type(dict(type='unknown'))

    def test_all_targets_are_contract_bound_student_reports(self):
        tables = snapshot.target_tables(Path(__file__).resolve().parents[2] / 'docs/contracts')
        self.assertIn('STUDB_STUDENT_STATISTICS', tables)
        self.assertIn('STAT_ACCOMMODATION_STATUS', tables)
        self.assertFalse(any(x.startswith('ACCOUNTING') for x in tables))

    def test_capture_preserves_identity_collation_and_duplicate_reference_rows(self):
        columns = [dict(name='ID', type='nvarchar', length=24, precision=0,
            scale=0, nullable=False, collation='Chinese_Taiwan_Stroke_CI_AS',
            default_sql=None, is_identity=False, is_computed=False,
            identity_seed=None, identity_increment=None)]
        with patch.object(snapshot, 'query', side_effect=[columns, [{'n': 0}],
            [{'name': 'notify'}], [], [], [{'ID': '甲'}, {'ID': '甲'}]]):
            actual = snapshot.capture(None, 'SYS_B_UNIVERSITY', True)
        self.assertIn('COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL', actual['ddl'])
        self.assertEqual(["N'甲'", "N'甲'"], actual['rows'])
        self.assertEqual([{'name': 'notify'}], actual['omittedReferenceTriggers'])
        columns[0].update(type='int', is_identity=True, collation=None,
            identity_seed=1, identity_increment=1)
        with patch.object(snapshot, 'query', side_effect=[columns, [{'n': 0}], [], [], []]):
            actual = snapshot.capture(None, 'STUDENT_TARGET', False)
        self.assertIn('[ID] int IDENTITY(1,1) NOT NULL', actual['ddl'])
        self.assertEqual([], actual['rows'])

    def test_target_trigger_fails_schema_gate(self):
        columns = [dict(is_identity=False, is_computed=False)]
        with patch.object(snapshot, 'query', side_effect=[columns, [{'n': 0}], [{'name': 'audit'}]]):
            with self.assertRaises(snapshot.SchemaGateError):
                snapshot.capture(None, 'STUDENT_TARGET', False)

    def test_varchar_snapshot_keeps_big5_bytes_and_trailing_space(self):
        column = dict(name='NAME', type='varchar', length=80, precision=0,
            scale=0, nullable=True, collation='Chinese_Taiwan_Stroke_CI_AS',
            default_sql=None, is_identity=False, is_computed=False,
            identity_seed=None, identity_increment=None)
        raw = '臺灣 '.encode('big5')
        with patch.object(snapshot, 'query', side_effect=[[column], [{'n': 0}],
            [], [], [], [{'NAME': raw}]]) as query:
            actual = snapshot.capture(None, 'LOOKUP', True)
        self.assertIn('CONVERT(varbinary(max),[NAME]) AS [NAME]', query.call_args.args[1])
        self.assertEqual(['0x' + raw.hex()], actual['rows'])
