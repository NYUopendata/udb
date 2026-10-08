"""教10 mapping 驅動的前置說明列略過與原件列追溯。"""

import json
import sys
import unittest
from pathlib import Path


CLI = Path(__file__).resolve().parents[2]
sys.path.insert(0, str(CLI / 'tools/excel'))

from workbook_normalization._config import load_config  # noqa: E402
from workbook_normalization._normalization import normalize_with_rule  # noqa: E402


DOC = CLI / 'docs/teacher/report-migration/teacher-nonregular-salary'
SCHEMA = 'ipweb.teacher.normalization-config.v1'


def rule_and_matrix(source: str):
    config = DOC / f'normalization-{source}.json'
    rule = load_config(config, SCHEMA)[0]
    headers = json.loads(config.read_text())['mappings'][0]['sourceHeaders']
    row = ['114', '公立', '技專校院' if source == 'tvedb' else '一般大學',
           '0022' if source == 'tvedb' else '0001', '測試學校', '專案教學人員',
           '100000', '100', '90000', '90.25', '80000', '89.06', '70000', '88.50']
    if source == 'tvedb':
        matrix = [['標題'], *headers, ['114'],
                  ['比率欄位之格式：請以「數值」格式提供，至小數點第2位，如：86.37。'],
                  row, []]
    else:
        matrix = [['標題'], *headers, row, []]
    return rule, matrix, row


class TeacherNonRegularSalaryNormalizationTests(unittest.TestCase):
    def test_tvedb_declared_two_leading_rows_are_skipped_without_consuming_data(self):
        rule, matrix, source_row = rule_and_matrix('tvedb')
        result = normalize_with_rule(matrix, rule)
        self.assertEqual(7, result.source_data_start_row)
        self.assertEqual([source_row], result.data_rows)
        self.assertEqual([[7]], result.source_row_numbers)
        self.assertIn('skipLeadingSourceRows', result.applied_data_row_transforms)

    def test_tvedb_skipped_rows_keep_original_values_and_reasons(self):
        rule, matrix, _ = rule_and_matrix('tvedb')
        result = normalize_with_rule(matrix, rule)
        skipped = result.skipped_source_rows or []
        self.assertEqual([5, 6], [item['sourceRowNumber'] for item in skipped])
        self.assertEqual('114', skipped[0]['sourceValues'][0])
        self.assertIn('比率欄位之格式', skipped[1]['sourceValues'][0])
        self.assertTrue(all(item['reason'] for item in skipped))

    def test_mapping_without_declared_skip_preserves_existing_data_start(self):
        rule, matrix, source_row = rule_and_matrix('hedb')
        result = normalize_with_rule(matrix, rule)
        self.assertEqual(5, result.source_data_start_row)
        self.assertEqual([source_row], result.data_rows)
        self.assertEqual([[5]], result.source_row_numbers)
        self.assertFalse(result.skipped_source_rows)


if __name__ == '__main__':
    unittest.main()
