import contextlib
import io
import json
import sys
import tempfile
import unittest
from pathlib import Path


TOOLS_PATH = Path(__file__).resolve().parents[2] / "tools" / "excel"
if str(TOOLS_PATH) not in sys.path:
    sys.path.insert(0, str(TOOLS_PATH))

from workbook_normalization import main as normalization_main
from workbook_normalization import _models as normalization_models
from workbook_normalization import _normalization as normalization_core
from workbook_normalization import _openxml as normalization_openxml
from workbook_normalization import _text as normalization_text


class NormalizeAccountingExcelTests(unittest.TestCase):
    def test_gwt_config_matching_sheet_succeeds_and_preserves_data(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "會計處私校財2-1.xlsx"
            config = temp / "headers.json"
            out_dir = temp / "artifacts"
            normalization_openxml.write_single_sheet_xlsx(source, "財2-1", self.cash_flows_rows())
            self.write_config(config, [self.cash_flows_mapping()])
            source_hash_before = normalization_text.sha256_file(source)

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
            self.assertEqual(source_hash_before, normalization_text.sha256_file(source))

            manifest = json.loads(Path(item["manifestPath"]).read_text(encoding="utf-8"))
            report = json.loads(Path(item["validationReportPath"]).read_text(encoding="utf-8"))
            self.assert_manifest_contract(manifest)
            self.assert_report_contract(report)
            self.assertEqual("cash-flows", manifest["configId"])
            self.assertEqual(self.cash_flows_headers(), manifest["headers"])
            self.assertEqual([2, 3], manifest["sourceHeaderRows"])
            self.assertEqual(4, manifest["sourceDataStartRow"])
            self.assertEqual(2, manifest["dataRowCount"])
            self.assertEqual([], manifest["allowedDataRowTransforms"])
            self.assertEqual([], manifest["appliedDataRowTransforms"])

            matrix = self.read_output_matrix(item["outputPath"], "財2-1")
            self.assertEqual(3, len(matrix))
            self.assertEqual(self.cash_flows_headers(), matrix[0])
            self.assertEqual(["113", "私立", "一般大學", "0001", "測試大學", "1,000", "200", "(50)", "30", "5", "185"], matrix[1])
            self.assertFalse(any(normalization_text.is_metadata_row(row) for row in matrix))

    def test_gwt_unconfigured_sheet_is_ignored_when_another_sheet_matches(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "會計處私校多表.xlsx"
            config = temp / "headers.json"
            out_dir = temp / "artifacts"
            normalization_openxml.write_workbook(source, {"財2-1": self.cash_flows_rows(), "未設定": [["A"], ["B"]]})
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
            normalization_openxml.write_single_sheet_xlsx(source, "財2-1", rows)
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
            normalization_openxml.write_workbook(source, {"財2-1": self.cash_flows_rows(), "財X": invalid_rows})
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
            normalization_openxml.write_single_sheet_xlsx(source, "財2-1", self.cash_flows_rows())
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
            normalization_openxml.write_single_sheet_xlsx(source, "財2-1", [["說明"], ["不是標題"], ["113"]])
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
            normalization_openxml.write_single_sheet_xlsx(source, "財2-1", rows)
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
            normalization_openxml.write_single_sheet_xlsx(source, "其他", self.cash_flows_rows())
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
            normalization_openxml.write_single_sheet_xlsx(source, "小表", [["A", "B", "C"], ["1", "2"]])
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
            self.assertEqual(normalization_text.checksum_rows([["1", "2", ""]]), manifest["dataChecksum"])

    def test_gwt_output_filename_uses_mapping_policy(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "會計處私校財2-1.xlsx"
            config = temp / "headers.json"
            out_dir = temp / "artifacts"
            mapping = self.cash_flows_mapping()
            mapping["output"] = {
                "fileNamePrefix": "私立學校-會計處",
                "reportName": "私立學校可用資金",
            }
            normalization_openxml.write_single_sheet_xlsx(source, "財2-1", self.cash_flows_rows())
            self.write_config(config, [mapping])

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(0, exit_code, stderr)
            batch = json.loads(stdout)
            output_name = Path(batch["succeeded"][0]["outputPath"]).name
            self.assertTrue(output_name.startswith("私立學校-會計處-私立學校可用資金-財2-1-cash-flows-"))
            self.assertNotIn(source.stem, output_name)
            manifest = json.loads(Path(batch["succeeded"][0]["manifestPath"]).read_text(encoding="utf-8"))
            self.assertEqual("私立學校-會計處", manifest["outputFileNamePrefix"])
            self.assertEqual("私立學校可用資金", manifest["outputReportName"])

    def test_gwt_data_row_merge_materialization_requires_mapping_policy(self):
        matrix = [["A", "B"], ["1", "2"]]
        rule = normalization_models.NormalizationRule(
            "small-table",
            ".*",
            "小表",
            [["A", "B"]],
            ["A", "B"],
            ["統計說明"],
        )
        merged_ranges = [normalization_models.MergedCellRange(1, 0, 1, 1)]

        with self.assertRaises(normalization_models.NormalizationError) as error:
            normalization_core.normalize_with_rule(matrix, rule, merged_ranges)

        self.assertEqual("DataRowTransformNotAllowed", error.exception.code)

    def test_gwt_declared_data_row_merge_materialization_is_recorded(self):
        matrix = [["A", "B"], ["1", "2"]]
        rule = normalization_models.NormalizationRule(
            "small-table",
            ".*",
            "小表",
            [["A", "B"]],
            ["A", "B"],
            ["統計說明"],
            allowed_data_row_transforms=["materializeMergedCells"],
        )
        merged_ranges = [normalization_models.MergedCellRange(1, 0, 1, 1)]

        normalized = normalization_core.normalize_with_rule(matrix, rule, merged_ranges)

        self.assertEqual(["materializeMergedCells"], normalized.applied_data_row_transforms)
        self.assertEqual(normalized.source_data_rows, normalized.expected_data_rows)
        self.assertEqual(normalized.expected_data_rows, normalized.data_rows)

    def test_gwt_declared_paired_result_explanation_rows_are_merged(self):
        headers = [
            "檢查年度",
            "設立別",
            "學校類別",
            "學校名稱",
            "學校代碼",
            "受查範圍(學年度)",
            "未發現重大異常情形",
            "須持續追蹤改善明細",
            "備註",
            "須持續追蹤改善件數",
            "持續追蹤改善結果說明",
        ]
        matrix = [
            ["檢查年度", "設立別", "學校類別", "學校名稱", "學校代碼", "受查範圍(學年度)", "未發現重大異常情形", "須持續追蹤改善明細"],
            ["114", "私立", "一般大學", "東海大學", "1001", "112.113", "", "改善事項：5件。", "", "", "5"],
            ["114", "私立", "一般大學", "東海大學", "1001", "112.113", "", "本部尚在追蹤中。"],
            ["114", "私立", "一般大學", "玄奘大學", "1039", "112.113", "V", ""],
            ["114", "私立", "一般大學", "玄奘大學", "1039", "112.113", "V", ""],
            ["合計:2校"],
            ["說明：", "不得進入輸出"],
        ]
        rule = normalization_models.NormalizationRule(
            "paired-table",
            ".*",
            "114年全部畫面",
            [matrix[0]],
            headers,
            ["合計", "說明", "統計說明"],
            allowed_data_row_transforms=["mergePairedResultExplanationRows"],
        )

        normalized = normalization_core.normalize_with_rule(matrix, rule, [])

        self.assertEqual(2, len(normalized.data_rows))
        self.assertEqual(headers, normalized.headers)
        self.assertEqual("改善事項：5件。", normalized.data_rows[0][7])
        self.assertEqual("5", normalized.data_rows[0][9])
        self.assertEqual("本部尚在追蹤中。", normalized.data_rows[0][-1])
        self.assertEqual("V", normalized.data_rows[1][6])
        self.assertEqual("", normalized.data_rows[1][-1])
        self.assertEqual(["mergePairedResultExplanationRows"], normalized.applied_data_row_transforms)
        self.assertEqual(4, len(normalized.source_data_rows))

    def test_gwt_paired_result_explanation_requires_even_data_rows(self):
        headers = [
            "檢查年度",
            "設立別",
            "學校類別",
            "學校名稱",
            "學校代碼",
            "受查範圍(學年度)",
            "未發現重大異常情形",
            "須持續追蹤改善明細",
            "備註",
            "須持續追蹤改善件數",
            "持續追蹤改善結果說明",
        ]
        matrix = [
            ["檢查年度", "設立別", "學校類別", "學校名稱", "學校代碼", "受查範圍(學年度)", "未發現重大異常情形", "須持續追蹤改善明細"],
            ["114", "私立", "一般大學", "東海大學", "1001", "112.113", "", "改善事項：5件。"],
        ]
        rule = normalization_models.NormalizationRule(
            "paired-table",
            ".*",
            "114年全部畫面",
            [matrix[0]],
            headers,
            ["統計說明"],
            allowed_data_row_transforms=["mergePairedResultExplanationRows"],
        )

        with self.assertRaises(normalization_models.NormalizationError) as error:
            normalization_core.normalize_with_rule(matrix, rule, [])

        self.assertEqual("PairedResultExplanationRowMismatch", error.exception.code)

    def test_gwt_target_year_prepend_requires_mapping_policy(self):
        matrix = [["設立別", "學校名稱"], ["私立", "測試大學"]]
        rule = normalization_models.NormalizationRule(
            "year-table",
            ".*",
            "小表",
            [["設立別", "學校名稱"]],
            ["設立別", "學校名稱"],
            ["統計說明"],
            year=113,
        )

        with self.assertRaises(normalization_models.NormalizationError) as error:
            normalization_core.normalize_with_rule(matrix, rule, [])

        self.assertEqual("DataRowTransformNotAllowed", error.exception.code)

    def test_gwt_declared_target_year_prepend_is_recorded(self):
        matrix = [["設立別", "學校名稱"], ["私立", "測試大學"]]
        rule = normalization_models.NormalizationRule(
            "year-table",
            ".*",
            "小表",
            [["設立別", "學校名稱"]],
            ["設立別", "學校名稱"],
            ["統計說明"],
            allowed_data_row_transforms=["prependTargetYear"],
            year=113,
        )

        normalized = normalization_core.normalize_with_rule(matrix, rule, [])

        self.assertEqual(["年度", "設立別", "學校名稱"], normalized.headers)
        self.assertEqual([["113", "私立", "測試大學"]], normalized.data_rows)
        self.assertEqual(["prependTargetYear"], normalized.applied_data_row_transforms)

    def run_main(self, *args):
        stdout = io.StringIO()
        stderr = io.StringIO()
        with contextlib.redirect_stdout(stdout), contextlib.redirect_stderr(stderr):
            exit_code = normalization_main(list(args))
        return exit_code, stdout.getvalue().strip(), stderr.getvalue().strip()

    def read_output_matrix(self, path, sheet_name):
        output = Path(path)
        return normalization_openxml.read_sheet_matrix(output, normalization_openxml.read_workbook(output)[sheet_name])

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
            "configSha256",
            "generatedUtc",
            "sourcePath",
            "sourceSha256",
            "sourceSheet",
            "outputSheet",
            "sourceHeaderRows",
            "sourceDataStartRow",
            "sourceDataEndRow",
            "sourceDataChecksum",
            "outputPath",
            "outputSha256",
            "outputFileNamePrefix",
            "outputReportName",
            "headers",
            "dataRowCount",
            "dataChecksum",
            "expectedDataChecksum",
            "allowedDataRowTransforms",
            "appliedDataRowTransforms",
            "sourceRowMapping",
            "normalizationSuccess",
            "inputContractStatus",
            "inputContract",
            "importReadiness",
        }
        self.assertEqual(required, set(manifest))
        self.assertEqual("ipweb.accounting.normalized-sheet.v2", manifest["schema"])
        self.assertRegex(manifest["sourceSha256"], r"^[a-f0-9]{64}$")
        self.assertRegex(manifest["configSha256"], r"^[a-f0-9]{64}$")
        self.assertRegex(manifest["outputSha256"], r"^[a-f0-9]{64}$")
        self.assertRegex(manifest["dataChecksum"], r"^[a-f0-9]{64}$")

    def assert_report_contract(self, report):
        self.assertEqual({"schema", "success", "checks", "manifestPath", "normalizationSuccess",
                          "inputContractStatus", "inputContract", "importReadiness"}, set(report))
        self.assertEqual("ipweb.accounting.normalization-validation.v1", report["schema"])
        self.assertIs(report["success"], True)
        self.assertIs(report["normalizationSuccess"], True)
        self.assertEqual("unchecked", report["inputContractStatus"])
        self.assertEqual("requires_cli_validation", report["importReadiness"])
        for check in report["checks"]:
            self.assertEqual({"name", "passed", "expected", "actual"}, set(check))

    def assert_batch_contract(self, batch):
        self.assertEqual({"schema", "success", "sourcePath", "sourceSha256", "succeeded", "failed"}, set(batch))
        self.assertEqual("ipweb.accounting.normalization-batch-result.v1", batch["schema"])
        self.assertRegex(batch["sourceSha256"], r"^[a-f0-9]{64}$")


if __name__ == "__main__":
    unittest.main()
