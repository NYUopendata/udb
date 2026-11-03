"""教8 flat mapping and source row provenance."""

import hashlib
import json
import subprocess
import sys
import tempfile
import unittest
from pathlib import Path

from openpyxl import Workbook, load_workbook


CLI = Path(__file__).resolve().parents[2]
CONFIG = CLI / 'docs/teacher/report-migration/teacher-employment-counselor/normalization.json'
TOOL = CLI / 'tools/excel/normalize_excel.py'
HEADERS = ('學年度', '學期', '學校代碼', '學校名稱', '專兼任', '是否具有專業證照', '輔導人員數', '就業輔導人員數')
SOURCES = (
    ('113技專專、兼任輔導人員數.xlsx', '工作表1', ('113', '上', '0022', '測試技專', '專任', '是', '6', '2')),
    ('113-高教專、兼任輔導人員數.xlsx', '工作表2', ('113', '1', '0001', '測試高教', 'Full', 'Y', 0, 11)),
)


def normalize(tmp: Path, name: str, sheet_name: str, row: tuple, headers=HEADERS):
    source = tmp / name
    book = Workbook()
    sheet = book.active
    sheet.title = sheet_name
    sheet.append(headers)
    sheet.append(row)
    book.save(source)
    result = subprocess.run(
        [sys.executable, str(TOOL), '--source', str(source), '--config', str(CONFIG),
         '--out', str(tmp / 'output')], text=True, capture_output=True, check=False)
    return source, result


class TeacherEmploymentCounselorNormalizationTests(unittest.TestCase):
    def test_both_sources_preserve_lexical_values_and_original_row_mapping(self):
        for name, sheet, row in SOURCES:
            with self.subTest(name=name), tempfile.TemporaryDirectory() as directory:
                source, result = normalize(Path(directory), name, sheet, row)
                self.assertEqual(0, result.returncode, result.stderr)
                batch = json.loads(result.stdout)
                self.assertTrue(batch['success'])
                self.assertEqual(1, len(batch['succeeded']))
                item = batch['succeeded'][0]
                flat = Path(item['outputPath'])
                manifest = json.loads(Path(item['manifestPath']).read_text())
                rows = list(load_workbook(flat, read_only=True, data_only=True)[sheet].values)
                self.assertEqual(HEADERS, rows[0])
                self.assertEqual(tuple(str(value) for value in row), rows[1])
                self.assertEqual({'kind': 'contiguous', 'outputStartRow': 2,
                                  'sourceStartRow': 2, 'count': 1}, manifest['sourceRowMapping'])
                self.assertEqual(list(range(1, 9)), manifest['columnMapping'])
                self.assertEqual(hashlib.sha256(source.read_bytes()).hexdigest(), manifest['sourceSha256'])
                self.assertEqual(hashlib.sha256(CONFIG.read_bytes()).hexdigest(), manifest['configSha256'])
                self.assertEqual(hashlib.sha256(flat.read_bytes()).hexdigest(), manifest['outputSha256'])

    def test_both_sources_reject_wrong_same_width_header(self):
        for name, sheet, row in SOURCES:
            with self.subTest(name=name), tempfile.TemporaryDirectory() as directory:
                wrong = list(HEADERS)
                wrong[5] = '證照'
                _, result = normalize(Path(directory), name, sheet, row, tuple(wrong))
                self.assertTrue(result.returncode != 0 or not json.loads(result.stdout)['success'])


if __name__ == '__main__':
    unittest.main()
