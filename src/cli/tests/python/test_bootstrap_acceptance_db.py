import sys
import tempfile
import unittest
from pathlib import Path

from openpyxl import Workbook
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
        self.assertIn("S210013", smoke)

    def test_gwt_lookup_smoke_and_seed_sql_support_sys_rpt_mst(self):
        contract = {
            "acceptance_db": {
                "actual_callsite_dependencies": [
                    {
                        "object_name": "SYS_RPT_MST",
                        "required_by_callsite": True,
                    },
                    {
                        "object_name": "SYS_SYSTEM_DET",
                        "required_by_callsite": True,
                    },
                ],
                "reference_seed_overrides": {
                    "system_det_rows": [
                        {
                            "system_det_key": "SYSDET150001",
                            "system_det_serial_key": "150001",
                            "school_system": "RD1",
                            "system_name": "博士班",
                            "system_type": "STUDENT15",
                            "data_id": "RD1",
                        }
                    ]
                },
            }
        }
        periods = [bootstrap_acceptance_db.PeriodSeed(year=113, semester=2, period_key="RPTMST1132")]

        smoke = bootstrap_acceptance_db.render_lookup_smoke(contract, periods)
        seed_sql = bootstrap_acceptance_db.render_reference_seed_sql(
            periods=periods,
            university_rows=[
                bootstrap_acceptance_db.university_seed.SchoolRow(
                    source_file="school-list.xlsx",
                    source_mtime_ns=0,
                    row_number=2,
                    build_type="公立",
                    university_type="一般大學",
                    university_id="0001",
                    university_name="國立政治大學",
                )
            ],
            combobox_rows=[
                {"data_type": "build_type", "data_id": "公立", "data_name": "公立"},
                {"data_type": "university_type", "data_id": "一般大學", "data_name": "一般大學"},
            ],
            system_det_rows=bootstrap_acceptance_db.slice_system_det_seed_rows(contract),
            university_key_prefix="UNI-",
        )

        self.assertIn("SYS_RPT_MST", smoke)
        self.assertIn("RPTMST1132", seed_sql)
        self.assertIn("INSERT INTO dbo.SYS_RPT_MST", seed_sql)
        self.assertIn("DELETE FROM dbo.SYS_RPT_MST", seed_sql)

    def test_gwt_parse_school_list_supports_openpyxl_generated_workbook(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            path = Path(temp_dir) / "school-list.xlsx"
            workbook = Workbook()
            worksheet = workbook.active
            worksheet.title = "學校清單"
            worksheet.append(["序號", "設立別", "學校類別", "學校代碼", "學校名稱"])
            worksheet.append([1, "私立", "技專校院", "1148", "大漢技術學院"])
            workbook.save(path)

            rows = bootstrap_acceptance_db.university_seed.parse_school_list(path)

        self.assertEqual(1, len(rows))
        self.assertEqual("1148", rows[0].university_id)
        self.assertEqual("大漢技術學院", rows[0].university_name)


if __name__ == "__main__":
    unittest.main()
