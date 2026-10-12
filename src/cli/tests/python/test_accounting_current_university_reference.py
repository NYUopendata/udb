import sys
import sqlite3
import unittest
from pathlib import Path
from types import SimpleNamespace
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parents[2] / 'tools' / "acceptance"))
import verify_cash_flows_mssql_acceptance as cash
import verify_financial_situation_mssql_acceptance as financial


class AccountingCurrentSchoolTests(unittest.TestCase):
    def financial_lookup(self, schools, materials=None):
        # Fixed four-digit IDs isolate predicate/DISTINCT behavior. Only the
        # SQL Server ID formatting expression and schema prefix are adapted.
        with sqlite3.connect(':memory:') as db:
            db.row_factory = sqlite3.Row
            db.execute('CREATE TABLE SYS_B_UNIVERSITY (UNIVERSITY_ID, UNIVERSITY_KEY, UNIVERSITY_NAME, ACTIVE, IS_OLD)')
            db.execute('CREATE TABLE OPENDATA_B_SBRD_UNIVERSITY_MTL (STAT_UNIVERSITY_ID, UNIVERSITY_STATE)')
            db.executemany('INSERT INTO SYS_B_UNIVERSITY VALUES (?,?,?,?,?)', schools)
            db.executemany('INSERT INTO OPENDATA_B_SBRD_UNIVERSITY_MTL VALUES (?,?)',
                           [('0007', ' current ')] if materials is None else materials)
            def query(args, sql):
                sql = sql.replace("RIGHT('00'+CAST(u.UNIVERSITY_ID AS varchar),4)", 'u.UNIVERSITY_ID').replace('dbo.', '')
                return [dict(row) for row in db.execute(sql)]
            with patch.object(financial, 'read_query', side_effect=query):
                return financial.read_university_map(SimpleNamespace())

    def test_financial_accepts_null_and_all_non_old_flags(self):
        for flag in (None, 'N', 'X', ''):
            with self.subTest(flag=flag):
                self.assertEqual({'0007': 'KEY'}, self.financial_lookup([('0007', 'KEY', 'School', 'Y', flag)]))

    def test_financial_excludes_old_and_inactive_schools(self):
        for active, old, materials in [('Y', 'Y', None), ('N', 'N', None)]:
            with self.subTest(active=active, old=old, materials=materials):
                self.assertEqual({}, self.financial_lookup([('0007', 'KEY', 'School', active, old)], materials))

    def test_financial_preserves_source_without_current_state(self):
        for materials in ([], [('0007', 'Closed')], [('0007', 'Reorganized')]):
            with self.subTest(materials=materials):
                self.assertEqual({'0007': 'KEY'}, self.financial_lookup([('0007', 'KEY', 'School', 'Y', 'N')], materials))

    def test_financial_collapses_identical_rows_and_duplicate_current_materials(self):
        row = ('0007', 'KEY', 'School', 'Y', 'N')
        self.assertEqual({'0007': 'KEY'}, self.financial_lookup([row, row], [('0007', 'CURRENT')] * 2))

    def test_financial_preserves_key_and_name_ambiguity(self):
        for key, name in [('OTHER', 'School'), ('KEY', 'Other school')]:
            with self.subTest(key=key, name=name):
                with self.assertRaisesRegex(ValueError, 'Ambiguous'):
                    self.financial_lookup([('0007', 'KEY', 'School', 'Y', 'N'), ('0007', key, name, 'Y', 'N')])

    def test_both_oracles_require_source_non_old_master(self):
        for module in (cash, financial):
            target, method, rows = (cash, 'run_sqlcmd', ['0007\tNEW\tNAME']) if module is cash else (financial, 'read_query', [{'code':'0007','ukey':'NEW'}])
            with patch.object(target, method, return_value=rows) as run:
                self.assertEqual({'0007': 'NEW'}, module.read_university_map(SimpleNamespace()))
            query = run.call_args.args[1]
            self.assertIn('IS_OLD', query)
            self.assertNotIn('CURRENT', query)
            self.assertNotIn('OPENDATA_B_SBRD_UNIVERSITY_MTL', query)

    def test_two_current_keys_do_not_use_first_or_last_row(self):
        for module in (cash, financial):
            target, method, rows = (cash, 'run_sqlcmd', ['0007\tFIRST\tNAME','0007\tLAST\tNAME']) if module is cash else (financial, 'read_query', [{'code':'0007','ukey':'FIRST'},{'code':'0007','ukey':'LAST'}])
            with patch.object(target, method, return_value=rows):
                with self.assertRaises(ValueError):
                    module.read_university_map(SimpleNamespace())

    def test_cash_same_key_different_names_are_distinct_candidates(self):
        with patch.object(cash, 'run_sqlcmd', return_value=['0007\tKEY\tFIRST', '0007\tKEY\tOTHER']):
            with self.assertRaisesRegex(ValueError, 'ambiguous'):
                cash.read_university_map(SimpleNamespace())
