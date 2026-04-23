import contextlib
import importlib.util
import io
import json
import sys
import tempfile
import unittest
from pathlib import Path


SCRIPT_PATH = Path(__file__).resolve().parents[2] / "tools" / "normalize_accounting_excel.py"


def load_module():
    spec = importlib.util.spec_from_file_location("normalize_accounting_excel", SCRIPT_PATH)
    module = importlib.util.module_from_spec(spec)
    assert spec.loader is not None
    sys.modules[spec.name] = module
    spec.loader.exec_module(module)
    return module


class NormalizeAccountingExcelTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.module = load_module()

    def test_gwt_config_matching_sheet_succeeds_and_preserves_data(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "會計處私校財2-1.xlsx"
            config = temp / "headers.json"
            out_dir = temp / "artifacts"
            self.module.write_single_sheet_xlsx(source, "財2-1", self.cash_flows_rows())
            self.write_config(config, [self.cash_flows_mapping()])
            source_hash_before = self.module.sha256_file(source)

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(0, exit_code, stderr)
            batch = json.loads(stdout)
            self.assert_batch_contract(batch)
            self.assertTrue(batch["success"])
            self.assertEqual([], batch["failed"])
            self.assertEqual(1, len(batch["succeeded"]))
            item = batch["succeeded"][0]
            self.assertEqual("cash-flows", item["id"])
            self.assertEqual("財2-1", item["sheetName"])
            self.assertEqual(source_hash_before, self.module.sha256_file(source))

            manifest = json.loads(Path(item["manifestPath"]).read_text(encoding="utf-8"))
            report = json.loads(Path(item["validationReportPath"]).read_text(encoding="utf-8"))
            self.assert_manifest_contract(manifest)
            self.assert_report_contract(report)
            self.assertEqual("cash-flows", manifest["configId"])
            self.assertEqual(self.cash_flows_headers(), manifest["headers"])
            self.assertEqual([2, 3], manifest["sourceHeaderRows"])
            self.assertEqual(4, manifest["sourceDataStartRow"])
            self.assertEqual(2, manifest["dataRowCount"])

            matrix = self.read_output_matrix(item["outputPath"], "財2-1")
            self.assertEqual(3, len(matrix))
            self.assertEqual(self.cash_flows_headers(), matrix[0])
            self.assertEqual(["113", "私立", "一般大學", "0001", "測試大學", "1,000", "200", "(50)", "30", "5", "185"], matrix[1])
            self.assertFalse(any(self.module.is_metadata_row(row) for row in matrix))

    def test_gwt_unconfigured_sheet_is_ignored_when_another_sheet_matches(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "會計處私校多表.xlsx"
            config = temp / "headers.json"
            out_dir = temp / "artifacts"
            self.module.write_workbook(source, {"財2-1": self.cash_flows_rows(), "未設定": [["A"], ["B"]]})
            self.write_config(config, [self.cash_flows_mapping()])

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(0, exit_code, stderr)
            batch = json.loads(stdout)
            self.assertEqual(1, len(batch["succeeded"]))
            self.assertEqual([], batch["failed"])
            self.assertEqual(1, len(list(out_dir.glob("*.normalized.xlsx"))))

    def test_gwt_column_count_mismatch_is_failed_without_acceptance_artifacts(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "會計處私校財2-1.xlsx"
            config = temp / "headers.json"
            out_dir = temp / "artifacts"
            rows = self.cash_flows_rows()
            rows[3] = [*rows[3], "unexpected"]
            self.module.write_single_sheet_xlsx(source, "財2-1", rows)
            self.write_config(config, [self.cash_flows_mapping()])

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(3, exit_code)
            self.assertEqual("", stderr)
            batch = json.loads(stdout)
            self.assertFalse(batch["success"])
            self.assertEqual([], batch["succeeded"])
            self.assertEqual("ColumnCountMismatch", batch["failed"][0]["code"])
            self.assertIn("expected 11", batch["failed"][0]["message"])
            self.assertFalse(list(out_dir.glob("*.normalized.xlsx")))
            self.assertFalse(list(out_dir.glob("*.manifest.json")))
            self.assertFalse(list(out_dir.glob("*.validation-report.json")))

    def test_gwt_multiple_matching_sheets_are_classified_independently(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "會計處私校多表.xlsx"
            config = temp / "headers.json"
            out_dir = temp / "artifacts"
            invalid_rows = self.small_table_rows()
            invalid_rows[2] = ["A1", "B1", "overflow"]
            self.module.write_workbook(source, {"財2-1": self.cash_flows_rows(), "財X": invalid_rows})
            self.write_config(
                config,
                [
                    self.cash_flows_mapping(),
                    {"id": "small-table", "fileNamePattern": "會計處私校.*\\.xlsx", "sheetName": "財X", "sourceHeaders": [["A", "B"]], "headers": ["A", "B"]},
                ],
            )

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(3, exit_code, stderr)
            batch = json.loads(stdout)
            self.assertFalse(batch["success"])
            self.assertEqual(["cash-flows"], [item["id"] for item in batch["succeeded"]])
            self.assertEqual(["small-table"], [item["id"] for item in batch["failed"]])
            self.assertEqual("ColumnCountMismatch", batch["failed"][0]["code"])
            self.assertEqual(1, len(list(out_dir.glob("*.normalized.xlsx"))))

    def test_gwt_no_matching_config_returns_failed_batch_result(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "其他檔案.xlsx"
            config = temp / "headers.json"
            out_dir = temp / "artifacts"
            self.module.write_single_sheet_xlsx(source, "財2-1", self.cash_flows_rows())
            self.write_config(config, [self.cash_flows_mapping()])

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(2, exit_code)
            self.assertEqual("", stderr)
            batch = json.loads(stdout)
            self.assertFalse(batch["success"])
            self.assertEqual([], batch["succeeded"])
            self.assertEqual("NoMatchingConfig", batch["failed"][0]["code"])

    def test_gwt_missing_configured_header_fails_without_traceback_or_artifacts(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "會計處私校財2-1.xlsx"
            config = temp / "headers.json"
            out_dir = temp / "artifacts"
            self.module.write_single_sheet_xlsx(source, "財2-1", [["說明"], ["不是標題"], ["113"]])
            self.write_config(config, [self.cash_flows_mapping()])

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(3, exit_code)
            self.assertEqual("", stderr)
            batch = json.loads(stdout)
            self.assertEqual([], batch["succeeded"])
            self.assertEqual("HeaderRowNotFound", batch["failed"][0]["code"])
            self.assertNotIn("Traceback", stdout + stderr)
            self.assertFalse(list(out_dir.glob("*.normalized.xlsx")))

    def test_aaa_formula_like_values_are_preserved_as_literal_text(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "會計處私校財2-1.xlsx"
            config = temp / "headers.json"
            out_dir = temp / "artifacts"
            rows = self.cash_flows_rows()
            rows[3][4] = '=HYPERLINK("http://example.test","測試")'
            self.module.write_single_sheet_xlsx(source, "財2-1", rows)
            self.write_config(config, [self.cash_flows_mapping()])

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(0, exit_code, stderr)
            batch = json.loads(stdout)
            matrix = self.read_output_matrix(batch["succeeded"][0]["outputPath"], "財2-1")
            self.assertEqual('=HYPERLINK("http://example.test","測試")', matrix[1][4])

    def test_gwt_missing_requested_sheet_fails_without_traceback(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "會計處私校財2-1.xlsx"
            config = temp / "headers.json"
            out_dir = temp / "artifacts"
            self.module.write_single_sheet_xlsx(source, "其他", self.cash_flows_rows())
            self.write_config(config, [self.cash_flows_mapping()])

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(3, exit_code)
            self.assertEqual("", stderr)
            batch = json.loads(stdout)
            self.assertEqual("SheetNotFound", batch["failed"][0]["code"])
            self.assertNotIn("Traceback", stdout + stderr)
            self.assertFalse(list(out_dir.glob("*.normalized.xlsx")))

    def test_gwt_trailing_blank_cells_are_materialized_to_configured_width(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "會計處私校小表.xlsx"
            config = temp / "headers.json"
            out_dir = temp / "artifacts"
            self.module.write_single_sheet_xlsx(source, "小表", [["A", "B", "C"], ["1", "2"]])
            self.write_config(
                config,
                [
                    {
                        "id": "small-table",
                        "fileNamePattern": "會計處私校.*\\.xlsx",
                        "sheetName": "小表",
                        "sourceHeaders": [["A", "B", "C"]],
                        "headers": ["A", "B", "C"],
                    }
                ],
            )

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(0, exit_code, stderr)
            batch = json.loads(stdout)
            manifest = json.loads(Path(batch["succeeded"][0]["manifestPath"]).read_text(encoding="utf-8"))
            self.assertEqual(1, manifest["dataRowCount"])
            self.assertEqual(self.module.checksum_rows([["1", "2", ""]]), manifest["dataChecksum"])

    def run_main(self, *args):
        stdout = io.StringIO()
        stderr = io.StringIO()
        with contextlib.redirect_stdout(stdout), contextlib.redirect_stderr(stderr):
            exit_code = self.module.main(list(args))
        return exit_code, stdout.getvalue().strip(), stderr.getvalue().strip()

    def read_output_matrix(self, path, sheet_name):
        output = Path(path)
        return self.module.read_sheet_matrix(output, self.module.read_workbook(output)[sheet_name])

    @staticmethod
    def write_config(path, mappings):
        path.write_text(
            json.dumps({"schema": "ipweb.accounting.normalization-config.v1", "mappings": mappings}, ensure_ascii=False, indent=2),
            encoding="utf-8",
        )

    @staticmethod
    def cash_flows_headers():
        return [
            "年度",
            "設立別",
            "學校類別",
            "學校代碼",
            "學校名稱",
            "學校可用資金",
            "業務活動之淨現金流入(出)",
            "投資活動淨現金流入(出)",
            "融資活動之淨現金流入(出)",
            "匯率變動影響數",
            "合計",
        ]

    @classmethod
    def cash_flows_mapping(cls):
        return {
            "id": "cash-flows",
            "fileNamePattern": "會計處私校.*\\.xlsx",
            "sheetName": "財2-1",
            "sourceHeaders": cls.cash_flows_source_headers(),
            "headers": cls.cash_flows_headers(),
        }

    @staticmethod
    def cash_flows_source_headers():
        return [
            ["學年度", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "私立學校可用資金(單位：千元)", "私立學校本學年現金增減情形(單位：千元)", "私立學校本學年現金增減情形(單位：千元)", "私立學校本學年現金增減情形(單位：千元)", "私立學校本學年現金增減情形(單位：千元)", "私立學校本學年現金增減情形(單位：千元)"],
            ["學年度", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "私立學校可用資金(單位：千元)", "營運活動淨現金流入(出)", "投資活動淨現金流入(出)", "籌資活動淨現金流入(出)", "匯率變動影響數", "小計"],
        ]

    @staticmethod
    def cash_flows_rows():
        return [
            ["財2-1.私立學校可用資金、本學年現金增減情形-以「校」統計"],
            ["學年度", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "私立學校可用資金(單位：千元)", "私立學校本學年現金增減情形(單位：千元)", "私立學校本學年現金增減情形(單位：千元)", "私立學校本學年現金增減情形(單位：千元)", "私立學校本學年現金增減情形(單位：千元)", "私立學校本學年現金增減情形(單位：千元)"],
            ["學年度", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "私立學校可用資金(單位：千元)", "營運活動淨現金流入(出)", "投資活動淨現金流入(出)", "籌資活動淨現金流入(出)", "匯率變動影響數", "小計"],
            ["113", "私立", "一般大學", "0001", "測試大學", "1,000", "200", "(50)", "30", "5", "185"],
            ["113", "私立", "一般大學", "0002", "第二大學", "2,000", "300", "60", "-20", "0", "340"],
            [],
            ["統計說明", "不得進入驗收檔"],
            ["資料來源", "會計處"],
        ]

    @staticmethod
    def small_table_rows():
        return [
            ["title"],
            ["A", "B"],
            ["A1", "B1"],
        ]

    def assert_manifest_contract(self, manifest):
        required = {
            "schema",
            "configId",
            "generatedUtc",
            "sourcePath",
            "sourceSha256",
            "sourceSheet",
            "sourceHeaderRows",
            "sourceDataStartRow",
            "sourceDataEndRow",
            "outputPath",
            "outputSha256",
            "headers",
            "dataRowCount",
            "dataChecksum",
        }
        self.assertEqual(required, set(manifest))
        self.assertEqual("ipweb.accounting.normalized-sheet.v2", manifest["schema"])
        self.assertRegex(manifest["sourceSha256"], r"^[a-f0-9]{64}$")
        self.assertRegex(manifest["outputSha256"], r"^[a-f0-9]{64}$")
        self.assertRegex(manifest["dataChecksum"], r"^[a-f0-9]{64}$")

    def assert_report_contract(self, report):
        self.assertEqual({"schema", "success", "checks", "manifestPath"}, set(report))
        self.assertEqual("ipweb.accounting.normalization-validation.v1", report["schema"])
        self.assertIs(report["success"], True)
        for check in report["checks"]:
            self.assertEqual({"name", "passed", "expected", "actual"}, set(check))

    def assert_batch_contract(self, batch):
        self.assertEqual({"schema", "success", "sourcePath", "sourceSha256", "succeeded", "failed"}, set(batch))
        self.assertEqual("ipweb.accounting.normalization-batch-result.v1", batch["schema"])
        self.assertRegex(batch["sourceSha256"], r"^[a-f0-9]{64}$")


if __name__ == "__main__":
    unittest.main()
