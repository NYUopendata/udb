import sys
import unittest
from pathlib import Path
from types import SimpleNamespace
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parents[2] / 'tools' / "acceptance"))
import verify_cash_flows_mssql_acceptance as cash
import verify_financial_situation_mssql_acceptance as financial


class AccountingCurrentSchoolTests(unittest.TestCase):
    def test_both_oracles_require_current_non_old_master(self):
        for module in (cash, financial):
            with patch.object(cash, 'run_sqlcmd', return_value=['0007\tNEW']) as run:
                self.assertEqual({'0007': 'NEW'}, module.read_university_map(SimpleNamespace()))
            query = run.call_args.args[1]
            self.assertIn('IS_OLD', query)
            self.assertIn('CURRENT', query)
            self.assertIn('OPENDATA_B_SBRD_UNIVERSITY_MTL', query)

    def test_two_current_keys_do_not_use_first_or_last_row(self):
        for module in (cash, financial):
            with patch.object(cash, 'run_sqlcmd', return_value=['0007\tFIRST', '0007\tLAST']):
                with self.assertRaises(ValueError):
                    module.read_university_map(SimpleNamespace())
