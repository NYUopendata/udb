"""教11 平面來源仍經共用 normalizer，保留原列及業務排除候選。"""

import sys
import unittest
from pathlib import Path


CLI = Path(__file__).resolve().parents[2]
sys.path.insert(0, str(CLI / 'tools/excel'))

from workbook_normalization._config import load_config  # noqa: E402
from workbook_normalization._normalization import normalize_with_rule  # noqa: E402


DOC = CLI / 'docs/teacher/report-migration/teacher-nonregular-count'
SCHEMA = 'ipweb.teacher.normalization-config.v1'


class TeacherNonRegularCountNormalizationTests(unittest.TestCase):
    def test_three_mappings_preserve_structure_and_source_rows(self):
        for source in ('tvedb', 'hedb-main', 'hedb-correction'):
            with self.subTest(source=source):
                rule = load_config(DOC / f'normalization-{source}.json', SCHEMA)[0]
                row = ['114', '私立', '一般大學', '1195', '來源學校', '專案教學人員',
                       '60', '16', '0', '0', '8', '8', '26.666666666666668']
                result = normalize_with_rule([list(rule.source_headers[0]), row, []], rule)
                self.assertEqual([row], result.data_rows)
                self.assertEqual([[2]], result.source_row_numbers)
                self.assertEqual(2, result.source_data_start_row)
                self.assertFalse(result.skipped_source_rows)


if __name__ == '__main__':
    unittest.main()
