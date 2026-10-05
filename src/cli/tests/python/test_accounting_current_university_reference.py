import sys
import unittest
from pathlib import Path
from types import SimpleNamespace
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parents[2] / 'tools' / "acceptance"))
import verify_cash_flows_mssql_acceptance as cash
import verify_financial_situation_mssql_acceptance as financial


class AccountingCurrentSchoolTests(unittest.TestCase):
    def test_both_oracles_require_source_non_old_master_without_state(self):
        for module in (cash, financial):
            with patch.object(cash, 'run_sqlcmd', return_value=['0007\tNEW\tNAME']) as run:
                self.assertEqual({'0007': 'NEW'}, module.read_university_map(SimpleNamespace()))
            query = run.call_args.args[1]
            self.assertIn('IS_OLD', query)
            self.assertNotIn('CURRENT', query)
            self.assertNotIn('OPENDATA_B_SBRD_UNIVERSITY_MTL', query)

    def test_two_current_keys_do_not_use_first_or_last_row(self):
        for module in (cash, financial):
            with patch.object(cash, 'run_sqlcmd', return_value=['0007\tFIRST\tNAME', '0007\tLAST\tNAME']):
                with self.assertRaises(ValueError):
                    module.read_university_map(SimpleNamespace())

    def test_same_key_different_names_are_distinct_candidates(self):
        with patch.object(cash, 'run_sqlcmd', return_value=['0007\tKEY\tFIRST', '0007\tKEY\tOTHER']):
            with self.assertRaisesRegex(ValueError, 'ambiguous'):
                cash.read_university_map(SimpleNamespace())
