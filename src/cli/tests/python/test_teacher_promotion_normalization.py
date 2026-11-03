"""教7 two-source flat mapping and original text provenance."""

import hashlib
import json
import subprocess
import sys
import tempfile
import unittest
from pathlib import Path

from openpyxl import Workbook, load_workbook


CLI = Path(__file__).resolve().parents[2]
CONFIG = CLI / 'docs/teacher/report-migration/teacher-promotion/normalization.json'
TOOL = CLI / 'tools/excel/normalize_excel.py'
HEADERS = (
    '學年度', '學校代碼', '學校名稱', '是否為教育部全部授權自審學校',
    '升等方式', '申請升等人數', '升等教授人數', '升等副教授人數', '升等助理教授人數',
)
NAMES = (
    '113技專教7.專任教師升等通過人數及其通過比率.xlsx',
    '113-高教教7.專任教師升等通過人數及其通過比率.xlsx',
)


def run_source(tmp_path, name, headers=HEADERS):
    source = tmp_path / name
    book = Workbook()
    sheet = book.active
    sheet.title = '工作表1'
    sheet.append(headers)
    sheet.append(('113', '0001', '測試大學', '是',
                  '專門著作(教學實踐研究) ', '5', '0', '2', '1'))
    book.save(source)
    result = subprocess.run(
        [sys.executable, str(TOOL), '--source', str(source), '--config', str(CONFIG),
         '--out', str(tmp_path / 'output')], text=True, capture_output=True, check=False)
    return source, result


class TeacherPromotionNormalizationTests(unittest.TestCase):
    def test_each_source_keeps_whitespace_values_and_row_provenance(self):
        for name in NAMES:
            with self.subTest(name=name), tempfile.TemporaryDirectory() as directory:
                source, result = run_source(Path(directory), name)
                self.assertEqual(0, result.returncode, result.stderr)
                batch = json.loads(result.stdout)
                self.assertTrue(batch['success'])
                self.assertEqual(1, len(batch['succeeded']))
                item = batch['succeeded'][0]
                flat = Path(item['outputPath'])
                manifest = json.loads(Path(item['manifestPath']).read_text())
                report = json.loads(Path(item['validationReportPath']).read_text())
                rows = list(load_workbook(flat, read_only=True, data_only=True)['工作表1'].values)
                self.assertEqual(HEADERS, rows[0])
                self.assertEqual('專門著作(教學實踐研究) ', rows[1][4])
                self.assertEqual(('5', '0', '2', '1'), rows[1][5:])
                self.assertEqual({'kind': 'contiguous', 'outputStartRow': 2,
                                  'sourceStartRow': 2, 'count': 1}, manifest['sourceRowMapping'])
                self.assertEqual(list(range(1, 10)), manifest['columnMapping'])
                self.assertEqual(hashlib.sha256(source.read_bytes()).hexdigest(), manifest['sourceSha256'])
                self.assertEqual(hashlib.sha256(CONFIG.read_bytes()).hexdigest(), manifest['configSha256'])
                self.assertEqual(hashlib.sha256(flat.read_bytes()).hexdigest(), manifest['outputSha256'])
                self.assertTrue(report['schema'])
                self.assertEqual(1, manifest['dataRowCount'])

    def test_each_source_rejects_wrong_same_width_header(self):
        for name in NAMES:
            with self.subTest(name=name), tempfile.TemporaryDirectory() as directory:
                wrong = list(HEADERS)
                wrong[4] = '升等類別'
                _, result = run_source(Path(directory), name, tuple(wrong))
                self.assertTrue(result.returncode != 0 or not json.loads(result.stdout)['success'])


if __name__ == '__main__':
    unittest.main()
