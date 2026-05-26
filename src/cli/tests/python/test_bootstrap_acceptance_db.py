import sys
import unittest
from pathlib import Path

import yaml


TOOLS_PATH = Path(__file__).resolve().parents[2] / "tools"
if str(TOOLS_PATH) not in sys.path:
    sys.path.insert(0, str(TOOLS_PATH))

import bootstrap_acceptance_db


class BootstrapAcceptanceDbTests(unittest.TestCase):
    def test_gwt_create_database_sql_uses_traditional_chinese_collation(self):
        sql = bootstrap_acceptance_db.render_create_database_sql()

        self.assertIn("Chinese_Taiwan_Stroke_CI_AS", sql)

    def test_gwt_student_internship_contract_supplies_slice_specific_system_det_rows(self):
        contract_path = Path(__file__).resolve().parents[2] / "docs" / "contracts" / "student-internship-institution.contract.yaml"
        with contract_path.open(encoding="utf-8") as handle:
            contract = yaml.safe_load(handle)

        rows = bootstrap_acceptance_db.slice_system_det_seed_rows(contract)

        self.assertEqual(16, len(rows))
        self.assertEqual("二專(日)", rows[0]["system_name"])
        self.assertEqual("進修學士班", rows[-1]["system_name"])

        smoke = bootstrap_acceptance_db.render_lookup_smoke(contract, [])
        self.assertIn("SYS_SYSTEM_DET", smoke)
        self.assertIn("學士班", smoke)


if __name__ == "__main__":
    unittest.main()
