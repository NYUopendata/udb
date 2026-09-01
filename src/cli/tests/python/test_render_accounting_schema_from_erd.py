import importlib.util
import sys
import tempfile
import unittest
from pathlib import Path


REPO_ROOT = Path(__file__).resolve().parents[4]
TOOLS_PATH = REPO_ROOT / "src" / "cli" / "tools"
ACCOUNTING_SCRIPT_PATH = REPO_ROOT / "docker" / "accounting-import-mssql" / "scripts" / "render-accounting-schema-from-erd.py"
INSTITUTIONAL_EVALUATION_SCRIPT_PATH = REPO_ROOT / "docker" / "accounting-import-mssql" / "scripts" / "render-institutional-evaluation-schema-from-authority.py"
QUERYSERVICE_SCRIPT_PATH = REPO_ROOT / "docker" / "accounting-import-mssql" / "scripts" / "render-queryservice-schema-from-erd.py"
UNIVERSITY_SEED_SCRIPT_PATH = REPO_ROOT / "docker" / "accounting-import-mssql" / "scripts" / "generate-university-seed.py"
REFERENCE_SEED_SQL_PATH = REPO_ROOT / "docker" / "accounting-import-mssql" / "sql" / "03-reference-seed.sql"
CREATE_DATABASE_SQL_PATH = REPO_ROOT / "docker" / "accounting-import-mssql" / "sql" / "00-create-database.sql"
CLEAR_REPORT_TABLES_SQL_PATH = REPO_ROOT / "docker" / "accounting-import-mssql" / "sql" / "04-clear-report-tables.sql"
VERIFY_SQL_PATH = REPO_ROOT / "docker" / "accounting-import-mssql" / "sql" / "90-verify.sql"
ERD_TABLES_DIR = REPO_ROOT / "Docs" / "ERD" / "HEIP_114_PRODUCTION" / "tables"
ERD_VIEWS_DIR = REPO_ROOT / "Docs" / "ERD" / "HEIP_114_PRODUCTION" / "views"
INSTITUTIONAL_EVALUATION_LOG_AUTHORITY = REPO_ROOT / "Docs" / "DatabasePatches" / "20260113_sird_institutional_evaluation_cycle3_fix.sql"


def load_module_from_path(module_name: str, path: Path):
    spec = importlib.util.spec_from_file_location(module_name, path)
    module = importlib.util.module_from_spec(spec)
    sys.modules[module_name] = module
    spec.loader.exec_module(module)
    return module


def load_generator_module():
    return load_module_from_path("render_accounting_schema_from_erd", ACCOUNTING_SCRIPT_PATH)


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
        self.assertIn("CREATE TABLE [dbo].[ACCOUNTING_FINANCIAL_RATIO]", sql)
        self.assertIn("[RATIO] DECIMAL(6, 2) NOT NULL", sql)
        self.assertIn("CREATE TABLE [dbo].[ACCOUNTING_FINANCIAL_SITUATION_LOG]", sql)
        self.assertIn("[LOG_DATE] VARCHAR(19) NOT NULL", sql)
        self.assertIn("ACCOUNTING_FINANCIAL_SITUATION_LOG is sourced from ACCOUNTING_FINANCIAL_SITUATION.md", sql)
        self.assertNotIn("derived from the main-table ERD", sql)

        self.assertNotIn("[YEAR] int NULL", sql)
        self.assertNotIn("nvarchar(64)", sql)

    def test_gwt_financial_situation_log_is_read_from_same_erd_document(self):
        sql = self.generator.extract_create_table_from_document(
            ERD_TABLES_DIR,
            "ACCOUNTING_FINANCIAL_SITUATION",
            "ACCOUNTING_FINANCIAL_SITUATION_LOG",
        )

        self.assertIn("CREATE TABLE [dbo].[ACCOUNTING_FINANCIAL_SITUATION_LOG]", sql)
        self.assertIn("[LOG_DATE] VARCHAR(19) NOT NULL", sql)
        self.assertIn("[FINANCIAL_SITUATION_KEY] VARCHAR(12) NOT NULL", sql)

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


class RenderQueryServiceSchemaFromErdTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.generator = load_module_from_path("render_queryservice_schema_from_erd", QUERYSERVICE_SCRIPT_PATH)

    def test_gwt_rendered_queryservice_schema_uses_heip_erd_base_tables(self):
        sql = self.generator.render_schema(ERD_TABLES_DIR, ERD_VIEWS_DIR)

        self.assertIn("CREATE TABLE [dbo].[SSYS_COMBOBOX_LIST]", sql)
        self.assertIn("[COMBOBOX_KEY] VARCHAR(12) NOT NULL", sql)
        self.assertIn("[SORTING_CODE] INT", sql)
        self.assertIn("CREATE TABLE [dbo].[SYS_B_UNIVERSITY]", sql)
        self.assertIn("[UNIVERSITY_SERIAL_KEY] INT NOT NULL", sql)
        self.assertIn("[UNIVERSITY_NAME] NVARCHAR(80) NOT NULL", sql)

        self.assertNotIn("SORT_ORDER", sql)
        self.assertNotIn("datetime2", sql)
        self.assertNotIn("CREATE UNIQUE INDEX", sql)
        self.assertNotIn("FOREIGN KEY", sql)

    def test_gwt_view_projection_is_derived_from_heip_view_schema(self):
        sql = self.generator.render_schema(ERD_TABLES_DIR, ERD_VIEWS_DIR)

        self.assertIn("CREATE TABLE [dbo].[OPENDATA_B_SBRD_UNIVERSITY_MTL]", sql)
        self.assertIn("[UNIVERSITY_GROUP_KEY] VARCHAR(12) NOT NULL", sql)
        self.assertIn("[UNIVERSITY_CHT_NAME] VARCHAR(120) NOT NULL", sql)
        self.assertIn("[IS_OLD] VARCHAR(1) NOT NULL", sql)
        self.assertIn("OPENDATA_B_SBRD_UNIVERSITY_MTL is a HEIP view", sql)

    def test_gwt_missing_queryservice_erd_doc_fails_fast(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)

            with self.assertRaisesRegex(self.generator.SchemaRenderError, "ERD table document not found"):
                self.generator.extract_create_table(temp, "SSYS_COMBOBOX_LIST")


class RenderInstitutionalEvaluationSchemaFromAuthorityTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.generator = load_module_from_path(
            "render_institutional_evaluation_schema_from_authority",
            INSTITUTIONAL_EVALUATION_SCRIPT_PATH,
        )

    def test_gwt_rendered_schema_uses_main_erd_and_governed_log_ddl(self):
        sql = self.generator.render_schema(ERD_TABLES_DIR, INSTITUTIONAL_EVALUATION_LOG_AUTHORITY)

        self.assertIn("CREATE TABLE [dbo].[SIRD_INSTITUTIONAL_EVALUATION]", sql)
        self.assertIn("[rpt_seq] INT NOT NULL", sql)
        self.assertIn("CONSTRAINT [PK_SIRD_INSTITUTIONAL_EVALUATION] PRIMARY KEY ([rpt_seq])", sql)
        self.assertIn("CREATE TABLE dbo.sird_institutional_evaluation_log", sql)
        self.assertIn("institutional_evaluation_log_key varchar(12) NOT NULL", sql)
        self.assertIn("patch_id varchar(50) NOT NULL", sql)
        self.assertIn("DROP TABLE [dbo].[sird_institutional_evaluation_log]", sql)
        self.assertIn("DROP TABLE [dbo].[SIRD_INSTITUTIONAL_EVALUATION]", sql)

    def test_gwt_missing_log_authority_fails_fast(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            missing = Path(temp_dir) / "missing.sql"
            with self.assertRaisesRegex(self.generator.SchemaRenderError, "log authority document not found"):
                self.generator.render_schema(ERD_TABLES_DIR, missing)

    def test_gwt_container_reset_and_bootstrap_verification_cover_evaluation_tables(self):
        create_database_sql = CREATE_DATABASE_SQL_PATH.read_text(encoding="utf-8")
        clear_sql = CLEAR_REPORT_TABLES_SQL_PATH.read_text(encoding="utf-8")
        verify_sql = VERIFY_SQL_PATH.read_text(encoding="utf-8")

        self.assertIn("COLLATE Chinese_Taiwan_Stroke_CI_AS", create_database_sql)
        self.assertIn("Chinese_Taiwan_Stroke_CI_AS", verify_sql)
        self.assertIn("DELETE FROM dbo.sird_institutional_evaluation_log", clear_sql)
        self.assertIn("DELETE FROM dbo.SIRD_INSTITUTIONAL_EVALUATION", clear_sql)
        self.assertIn("SIRD_INSTITUTIONAL_EVALUATION", verify_sql)
        self.assertIn("sird_institutional_evaluation_log", verify_sql)
        self.assertIn("SIRD_INSTITUTIONAL_EVALUATION is not empty", verify_sql)
        self.assertIn("sird_institutional_evaluation_log is not empty", verify_sql)


class QueryServiceSeedSqlTests(unittest.TestCase):
    def test_gwt_reference_seed_uses_erd_combobox_columns(self):
        sql = REFERENCE_SEED_SQL_PATH.read_text(encoding="utf-8")

        self.assertIn("COMBOBOX_KEY", sql)
        self.assertIn("COMBOBOX_SERIAL_KEY", sql)
        self.assertIn("SORTING_CODE", sql)
        self.assertNotIn("SORT_ORDER", sql)
        self.assertNotIn("ID, DATA_TYPE", sql)

    def test_gwt_university_seed_uses_erd_university_columns_and_view_projection_columns(self):
        generator = load_module_from_path("generate_university_seed", UNIVERSITY_SEED_SCRIPT_PATH)
        row = generator.SchoolRow(
            source_file="sample.xlsx",
            source_mtime_ns=1,
            row_number=2,
            build_type="公立",
            university_type="一般大學",
            university_id="0001",
            university_name="測試大學",
        )

        sql = generator.render_sql([row])

        self.assertIn("UNIVERSITY_SERIAL_KEY", sql)
        self.assertIn("UNIVERSITY_SORT", sql)
        self.assertIn("CUSTOMIEZ_UNIVERSITY_ID", sql)
        self.assertIn("UNIVERSITY_GROUP_KEY", sql)
        self.assertIn("UNIVERSITY_CHT_NAME", sql)
        self.assertNotIn("SORT_ORDER", sql)


if __name__ == "__main__":
    unittest.main()
