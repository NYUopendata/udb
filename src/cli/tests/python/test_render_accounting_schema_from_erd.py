import importlib.util
import sys
import tempfile
import unittest
from pathlib import Path


REPO_ROOT = Path(__file__).resolve().parents[4]
TOOLS_PATH = REPO_ROOT / "src" / "cli" / "tools"
SCRIPT_PATH = REPO_ROOT / "docker" / "accounting-import-mssql" / "scripts" / "render-accounting-schema-from-erd.py"
ERD_TABLES_DIR = REPO_ROOT / "Docs" / "ERD" / "HEIP_114_PRODUCTION" / "tables"


def load_generator_module():
    spec = importlib.util.spec_from_file_location("render_accounting_schema_from_erd", SCRIPT_PATH)
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


def load_tool_module(file_name: str):
    if str(TOOLS_PATH) not in sys.path:
        sys.path.insert(0, str(TOOLS_PATH))
    path = TOOLS_PATH / file_name
    spec = importlib.util.spec_from_file_location(path.stem, path)
    module = importlib.util.module_from_spec(spec)
    sys.modules[path.stem] = module
    spec.loader.exec_module(module)
    return module


class RenderAccountingSchemaFromErdTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.generator = load_generator_module()

    def test_gwt_rendered_schema_uses_heip_erd_column_shape(self):
        sql = self.generator.render_schema(ERD_TABLES_DIR)

        self.assertIn("CREATE TABLE [dbo].[ACCOUNTING_FINANCIAL_SITUATION]", sql)
        self.assertIn("[YEAR] INT NOT NULL", sql)
        self.assertIn("CREATE TABLE [dbo].[ACCOUNTING_CASH_FLOWS_STATEMENT]", sql)
        self.assertIn("[RPT_SEQ] INT NOT NULL", sql)
        self.assertIn("CREATE TABLE [dbo].[ACCOUNTING_FINANCIAL_SITUATION_LOG]", sql)
        self.assertIn("[LOG_DATE] VARCHAR(19) NOT NULL", sql)

        self.assertNotIn("[YEAR] int NULL", sql)
        self.assertNotIn("nvarchar(64)", sql)

    def test_gwt_missing_erd_doc_fails_fast(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)

            with self.assertRaisesRegex(self.generator.SchemaRenderError, "ERD table document not found"):
                self.generator.extract_create_table(temp, "ACCOUNTING_CASH_FLOWS_STATEMENT")

    def test_gwt_w1_acceptance_verifiers_compare_erd_rpt_seq(self):
        verifier_files = [
            "verify_cash_flows_mssql_acceptance.py",
            "verify_tuitions_fees_income_mssql_acceptance.py",
            "verify_balance_sheet_mssql_acceptance.py",
            "verify_web_address_mssql_acceptance.py",
        ]

        for verifier_file in verifier_files:
            with self.subTest(verifier_file=verifier_file):
                module = load_tool_module(verifier_file)
                self.assertEqual("RPT_SEQ", module.OUTPUT_COLUMNS[0])


if __name__ == "__main__":
    unittest.main()
