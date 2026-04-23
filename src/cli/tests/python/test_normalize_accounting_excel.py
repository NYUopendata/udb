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

    def test_gwt_source_workbook_normalizes_to_one_header_row_and_preserves_data(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "會計處私校財2-1.xlsx"
            out_dir = temp / "artifacts"
            self.module.write_single_sheet_xlsx(source, "財2-1", self.sample_source_rows())
            source_hash_before = self.module.sha256_file(source)

            exit_code, stdout, stderr = self.run_main(
                "--source",
                str(source),
                "--sheet",
                "財2-1",
                "--out",
                str(out_dir),
            )

            self.assertEqual(0, exit_code, stderr)
            payload = json.loads(stdout)
            self.assertTrue(payload["success"])
            manifest = json.loads(Path(payload["manifest"]).read_text(encoding="utf-8"))
            report = json.loads(Path(payload["report"]).read_text(encoding="utf-8"))
            self.assert_manifest_contract(manifest)
            self.assert_report_contract(report)
            self.assertEqual(source_hash_before, self.module.sha256_file(source))
            self.assertEqual(["source_file_unchanged", "data_row_count_preserved", "data_cell_checksum_preserved", "single_header_row", "definition_sections_removed"], [check["name"] for check in report["checks"]])
            self.assertTrue(all(check["passed"] for check in report["checks"]))
            self.assertEqual(2, manifest["dataRowCount"])
            self.assertEqual(
                [
                    "學年度",
                    "設立別",
                    "學校類別",
                    "學校統計處代碼",
                    "學校名稱",
                    "私立學校可用資金(單位:千元)",
                    "營運活動淨現金流入(出)",
                    "投資活動淨現金流入(出)",
                    "籌資活動淨現金流入(出)",
                    "匯率變動影響數",
                    "小計",
                ],
                manifest["headers"],
            )

            normalized_path = Path(manifest["outputPath"])
            matrix = self.module.read_sheet_matrix(normalized_path, self.module.read_workbook(normalized_path)["財2-1"])
            self.assertEqual(3, len(matrix))
            self.assertEqual(manifest["headers"], matrix[0])
            self.assertEqual(["113", "私立", "一般大學", "0001", "測試大學", "1,000", "200", "(50)", "30", "5", "185"], matrix[1])
            self.assertFalse(any(self.module.is_metadata_row(row) for row in matrix))

    def test_aaa_normalize_financial_2_1_flattens_headers_and_stops_before_metadata(self):
        normalized = self.module.normalize_financial_2_1(self.sample_source_rows())

        self.assertEqual([2, 3], normalized.source_header_rows)
        self.assertEqual(4, normalized.source_data_start_row)
        self.assertEqual(5, normalized.source_data_end_row)
        self.assertEqual("營運活動淨現金流入(出)", normalized.headers[6])
        self.assertEqual("小計", normalized.headers[10])
        self.assertEqual(2, len(normalized.data_rows))
        self.assertEqual("測試大學", normalized.data_rows[0][4])

    def test_aaa_formula_like_values_are_preserved_as_literal_text(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "會計處私校財2-1.xlsx"
            out_dir = temp / "artifacts"
            rows = self.sample_source_rows()
            rows[3][4] = '=HYPERLINK("http://example.test","測試")'
            self.module.write_single_sheet_xlsx(source, "財2-1", rows)

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--sheet", "財2-1", "--out", str(out_dir))

            self.assertEqual(0, exit_code, stderr)
            manifest = json.loads(Path(json.loads(stdout)["manifest"]).read_text(encoding="utf-8"))
            normalized_path = Path(manifest["outputPath"])
            matrix = self.module.read_sheet_matrix(normalized_path, self.module.read_workbook(normalized_path)["財2-1"])
            self.assertEqual('=HYPERLINK("http://example.test","測試")', matrix[1][4])

    def test_gwt_missing_required_header_fails_without_traceback(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "missing-header.xlsx"
            out_dir = temp / "artifacts"
            self.module.write_single_sheet_xlsx(source, "財2-1", [["說明"], ["不是標題"], ["113"]])

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--sheet", "財2-1", "--out", str(out_dir))

            self.assertEqual(2, exit_code)
            self.assertEqual("", stdout)
            self.assertIn("normalization failed", stderr)
            self.assertNotIn("Traceback", stderr)
            self.assertFalse(list(out_dir.glob("*.normalized.xlsx")))

    def test_gwt_missing_sheet_fails_before_acceptance_artifacts(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "會計處私校財2-1.xlsx"
            out_dir = temp / "artifacts"
            self.module.write_single_sheet_xlsx(source, "財2-1", self.sample_source_rows())

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--sheet", "不存在", "--out", str(out_dir))

            self.assertEqual(2, exit_code)
            self.assertEqual("", stdout)
            self.assertIn("sheet not found", stderr)
            self.assertFalse(list(out_dir.glob("*.normalized.xlsx")))

    def run_main(self, *args):
        stdout = io.StringIO()
        stderr = io.StringIO()
        with contextlib.redirect_stdout(stdout), contextlib.redirect_stderr(stderr):
            exit_code = self.module.main(list(args))
        return exit_code, stdout.getvalue().strip(), stderr.getvalue().strip()

    @staticmethod
    def sample_source_rows():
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

    def assert_manifest_contract(self, manifest):
        required = {
            "schema",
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
        self.assertEqual("ipweb.accounting.normalized-sheet.v1", manifest["schema"])
        self.assertRegex(manifest["sourceSha256"], r"^[a-f0-9]{64}$")
        self.assertRegex(manifest["outputSha256"], r"^[a-f0-9]{64}$")
        self.assertRegex(manifest["dataChecksum"], r"^[a-f0-9]{64}$")

    def assert_report_contract(self, report):
        self.assertEqual({"schema", "success", "checks", "manifestPath"}, set(report))
        self.assertEqual("ipweb.accounting.normalization-validation.v1", report["schema"])
        self.assertIs(report["success"], True)
        for check in report["checks"]:
            self.assertEqual({"name", "passed", "expected", "actual"}, set(check))


if __name__ == "__main__":
    unittest.main()
