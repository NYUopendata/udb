import contextlib
import io
import json
import sys
import tempfile
import unittest
from pathlib import Path


TOOLS_PATH = Path(__file__).resolve().parents[2] / "tools"
if str(TOOLS_PATH) not in sys.path:
    sys.path.insert(0, str(TOOLS_PATH))

from student_normalization import main as normalization_main
from accounting_normalization import _openxml as normalization_openxml
from accounting_normalization import _text as normalization_text


class NormalizeStudentExcelTests(unittest.TestCase):
    def test_gwt_stat_student_sheet_is_flattened_from_raw_multirow_header_block(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            temp = Path(temp_dir)
            source = temp / "TO平台PART3_114學年公開指標資料_(學生類及其他).xlsx"
            config = temp / "student-headers.json"
            out_dir = temp / "artifacts"
            normalization_openxml.write_single_sheet_xlsx(source, "學1-1", self.stat_student_rows())
            self.write_config(config, [self.stat_student_mapping()])
            source_hash_before = normalization_text.sha256_file(source)

            exit_code, stdout, stderr = self.run_main("--source", str(source), "--config", str(config), "--out", str(out_dir))

            self.assertEqual(0, exit_code, stderr)
            batch = json.loads(stdout)
            self.assertEqual("ipweb.student.normalization-batch-result.v1", batch["schema"])
            self.assertTrue(batch["success"])
            self.assertEqual([], batch["failed"])
            self.assertEqual(1, len(batch["succeeded"]))

            item = batch["succeeded"][0]
            manifest = json.loads(Path(item["manifestPath"]).read_text(encoding="utf-8"))
            report = json.loads(Path(item["validationReportPath"]).read_text(encoding="utf-8"))
            matrix = self.read_output_matrix(item["outputPath"], "學1-1")

            self.assertEqual("student-stat-student-statistics", item["id"])
            self.assertEqual(source_hash_before, normalization_text.sha256_file(source))
            self.assertEqual("ipweb.student.normalized-sheet.v1", manifest["schema"])
            self.assertEqual("ipweb.student.normalization-validation.v1", report["schema"])
            self.assertEqual([1, 2, 3], manifest["sourceHeaderRows"])
            self.assertEqual(4, manifest["sourceDataStartRow"])
            self.assertEqual(2, manifest["dataRowCount"])
            self.assertEqual(self.stat_student_headers(), manifest["headers"])
            self.assertIn("計", manifest["headers"])
            self.assertEqual(self.stat_student_headers(), matrix[0])
            self.assertEqual(["114", "公立", "一般", "國立政治大學", "教育學系", "D", "B", "216", "58", "158", "0001", "01111001"], matrix[1])
            self.assertEqual(["114", "公立", "一般", "國立政治大學", "教育學系", "D", "D", "103", "47", "56", "0001", "01111001"], matrix[2])

    def run_main(self, *args):
        stdout = io.StringIO()
        stderr = io.StringIO()
        with contextlib.redirect_stdout(stdout), contextlib.redirect_stderr(stderr):
            exit_code = normalization_main(list(args))
        return exit_code, stdout.getvalue().strip(), stderr.getvalue().strip()

    @staticmethod
    def read_output_matrix(path, sheet_name):
        output = Path(path)
        return normalization_openxml.read_sheet_matrix(output, normalization_openxml.read_workbook(output)[sheet_name])

    @staticmethod
    def write_config(path, mappings):
        path.write_text(
            json.dumps({"schema": "ipweb.student.normalization-config.v1", "mappings": mappings}, ensure_ascii=False, indent=2),
            encoding="utf-8",
        )

    @staticmethod
    def stat_student_mapping():
        return {
            "id": "student-stat-student-statistics",
            "fileNamePattern": ".*TO平台PART3.*\\.xlsx$",
            "sheetName": "學1-1",
            "target": {
                "titleZh": "正式學籍在學學生人數-以「系(所)」統計",
                "legacyForm": "FrmStatStudentStatistics.cs",
                "table": "STAT_STUDENT_STATISTICS",
            },
            "output": {
                "fileNamePrefix": "統計處-學生類",
                "reportName": "學1-1-正式學籍在學學生人數-系所統計",
            },
            "sourceHeaders": NormalizeStudentExcelTests.stat_student_source_headers(),
            "headers": NormalizeStudentExcelTests.stat_student_headers(),
            "stopBefore": ["註", "備註", "資料來源"],
        }

    @staticmethod
    def stat_student_headers():
        return [
            "學年度",
            "設立別",
            "學校類別",
            "學校名稱",
            "科系名稱",
            "日夜別",
            "等級別",
            "計",
            "男",
            "女",
            "學校代碼",
            "科系代碼",
        ]

    @staticmethod
    def stat_student_source_headers():
        title = "大專校院(含附設進修學校學制，不含附設空中進修學校)及宗教研修學院學生數"
        unit = "單位：人"
        return [
            [title] * 12,
            [unit] * 12,
            [
                "學年度",
                "設立別",
                "學校類別",
                "學校名稱",
                "系所名稱",
                "日間∕進修別",
                "等級別",
                "計",
                "男",
                "女",
                "學校代號",
                "科系代號",
            ],
        ]

    @classmethod
    def stat_student_rows(cls):
        return [
            *cls.stat_student_source_headers(),
            ["114", "公立", "一般", "國立政治大學", "教育學系", "D", "B", "216", "58", "158", "0001", "01111001"],
            ["114", "公立", "一般", "國立政治大學", "教育學系", "D", "D", "103", "47", "56", "0001", "01111001"],
            [],
            ["註", "測試說明"],
        ]


if __name__ == "__main__":
    unittest.main()
