"""教9 mapping-driven ratio conversion behavior and shared no-op regression."""

import json
import subprocess
import sys
import tempfile
import unittest
from pathlib import Path

from openpyxl import Workbook, load_workbook


CLI = Path(__file__).resolve().parents[2]
CONFIG = CLI / 'docs/teacher/report-migration/teacher-private-inside-salary/normalization.json'
UNCHANGED_CONFIG = CLI / 'docs/teacher/report-migration/teacher-employment-counselor/normalization.json'
TOOL = CLI / 'tools/excel/normalize_excel.py'
HEADERS = tuple(json.loads(CONFIG.read_text())['mappings'][0]['sourceHeaders'][0])
SOURCE_NAME = '教9.編制內專任教師平均支給數額與公立學校支給數額比較表.xlsx'


def run_teacher9(tmp: Path, ratio_values, source_name=SOURCE_NAME):
    book = Workbook()
    sheet = book.active
    sheet.title = '工作表1'
    sheet.append(HEADERS)
    sheet.append((114, '私立', '一般大學', '1001', '測試大學', '編制內', '一般教師',
                  118770, ratio_values[0], 95420, ratio_values[1], 83720, ratio_values[2],
                  64850, ratio_values[3]))
    source = tmp / source_name
    book.save(source)
    result = subprocess.run([sys.executable, str(TOOL), '--source', str(source),
                             '--config', str(CONFIG), '--out', str(tmp / 'output')],
                            text=True, capture_output=True, check=False)
    assert result.returncode == 0, result.stderr
    batch = json.loads(result.stdout)
    assert batch['success'], batch
    item = batch['succeeded'][0]
    flat = list(load_workbook(item['outputPath'], read_only=True, data_only=True)['工作表1'].values)
    report = json.loads(Path(item['validationReportPath']).read_text())
    manifest = json.loads(Path(item['manifestPath']).read_text())
    return flat, report, manifest


class TeacherPrivateInsideSalaryNormalizationTests(unittest.TestCase):
    def test_declared_fractional_ratio_columns_become_percentage_points(self):
        with tempfile.TemporaryDirectory() as directory:
            flat, _, _ = run_teacher9(Path(directory), (0.6350930369621959, 0.95435, 0.876911132345915, 1.0581341557440247))
            self.assertEqual(('63.51', '95.44', '87.69', '105.81'),
                             tuple(flat[1][index] for index in (8, 10, 12, 14)))

    def test_integral_source_ratio_and_rounded_near_one_have_distinct_rendering(self):
        with tempfile.TemporaryDirectory() as directory:
            flat, _, _ = run_teacher9(Path(directory), (1, 0.999999, 0.9, 0.80004))
            self.assertEqual(('100', '100.00', '90.00', '80.00'),
                             tuple(flat[1][index] for index in (8, 10, 12, 14)))

    def test_halfway_ratio_rounds_away_from_zero(self):
        with tempfile.TemporaryDirectory() as directory:
            flat, _, _ = run_teacher9(Path(directory), (0.90005, 0.80005, 0.70005, 0.60005))
            self.assertEqual(('90.01', '80.01', '70.01', '60.01'),
                             tuple(flat[1][index] for index in (8, 10, 12, 14)))

    def test_invalid_ratio_is_preserved_and_reported_with_source_row(self):
        with tempfile.TemporaryDirectory() as directory:
            flat, report, _ = run_teacher9(Path(directory), ('bad', '', -0.2, 1))
            self.assertEqual(('bad', '', '-0.2', '100'),
                             tuple(flat[1][index] for index in (8, 10, 12, 14)))
            issues = report.get('valueConversionIssues', [])
            self.assertEqual({(2, 9), (2, 11), (2, 13)},
                             {(item['sourceRowNumber'], item['sourceColumn']) for item in issues})
            self.assertTrue(all(item.get('reason') for item in issues))

    def test_report_records_original_and_normalized_ratio_values(self):
        with tempfile.TemporaryDirectory() as directory:
            flat, report, manifest = run_teacher9(Path(directory), (1, 0.9, 0.8, 0.7))
            changes = report.get('valueTransformations', [])
            self.assertEqual(4, len(changes))
            self.assertEqual({9, 11, 13, 15}, {item['sourceColumn'] for item in changes})
            self.assertTrue(all(item['sourceRowNumber'] == 2 for item in changes))
            self.assertEqual('1', next(item['sourceValue'] for item in changes if item['sourceColumn'] == 9))
            self.assertEqual('100', flat[1][8])
            self.assertNotEqual(manifest['sourceDataChecksum'], manifest['dataChecksum'])

    def test_existing_mapping_without_value_transforms_is_unchanged(self):
        with tempfile.TemporaryDirectory() as directory:
            tmp = Path(directory)
            book = Workbook()
            sheet = book.active
            sheet.title = '工作表1'
            values = ('113', '上', '0022', '測試學校', '專任', '是', '0', '1')
            sheet.append(('學年度', '學期', '學校代碼', '學校名稱', '專兼任', '是否具有專業證照', '輔導人員數', '就業輔導人員數'))
            sheet.append(values)
            source = tmp / '113技專專、兼任輔導人員數.xlsx'
            book.save(source)
            result = subprocess.run([sys.executable, str(TOOL), '--source', str(source),
                                     '--config', str(UNCHANGED_CONFIG), '--out', str(tmp / 'output')],
                                    text=True, capture_output=True, check=False)
            self.assertEqual(0, result.returncode, result.stderr)
            item = json.loads(result.stdout)['succeeded'][0]
            flat = list(load_workbook(item['outputPath'], read_only=True, data_only=True)['工作表1'].values)
            self.assertEqual(values, flat[1])


if __name__ == '__main__':
    unittest.main()
