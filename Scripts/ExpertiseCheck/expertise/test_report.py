import tempfile
import unittest
from pathlib import Path

from openpyxl import load_workbook

from test_experiment import prepare, source_fixture
from expertise.report import export


class ReviewReportTests(unittest.TestCase):
    def test_review_reasons_highlight_entire_rows_and_keep_matching_rows_plain(self):
        prepared = prepare(source_fixture(), count=8)
        results, remarks = [], []
        for sample in prepared['samples']:
            results.append(dict(case_id=sample['case_id'], status='ok', code=sample['codes'][0],
                                probability=0.8, confidence=0.7, note='分類判準'))
            remarks.append(dict(case_id=sample['case_id'], status='ok', note='個案備註',
                                category_supported=True, needs_review=False, evidence=[]))
        # 正常一致、類別不一致、待人工分類、備註不支持、分類失敗、備註失敗、未處理、正常一致。
        results[1]['code'] = 'B' if results[1]['code'] == 'A' else 'A'
        results[2]['code'] = 'REVIEW'
        remarks[3].update(category_supported=False, needs_review=True)
        results[4].update(status='error', code='', note='API失敗')
        remarks[5].update(status='error', note='引用不在原文', category_supported=None, needs_review=True)
        del results[6]
        del remarks[6]
        prepared['samples'][0]['current_text'] = '=HYPERLINK("https://example.invalid")'
        with tempfile.TemporaryDirectory() as directory:
            path = Path(directory) / 'review.xlsx'
            export(prepared, results, 'openai', path, remarks)
            wb = load_workbook(path)
            self.assertEqual(wb.sheetnames[0], '回測結果')
            ws = wb['回測結果']
            self.assertEqual([ws.cell(1, c).value for c in (1, 7, 14)], ['中立資料', 'AI處理', '人工處理'])
            self.assertEqual(ws.max_row, 10)
            self.assertEqual(ws.freeze_panes, 'E3')
            self.assertEqual(ws.auto_filter.ref, 'A2:R10')
            self.assertEqual(ws['F3'].data_type, 's')
            headers = [cell.value for cell in ws[2]]
            expected = [False, True, True, True, True, True, True, False]
            for cells, flagged in zip(ws.iter_rows(min_row=3), expected):
                values = dict(zip(headers, [cell.value for cell in cells]))
                self.assertEqual(values['需複核'], '是' if flagged else '否')
                self.assertEqual(bool(values['複核原因']), flagged)
                self.assertTrue(all((cell.fill.fgColor.rgb == '00FFF2CC') == flagged for cell in cells))
            # 比對結果與模型本身的確認標記保持區分。
            self.assertEqual(ws['L4'].value, '否')
            self.assertEqual(ws['P4'].value, '不一致')
            self.assertIn('AI與人工分類不一致', ws['R4'].value)
            self.assertIn('AI分類未完成', ws['R9'].value)
            self.assertEqual(wb['處理明細'].max_row, 9)
            self.assertIn('閱讀說明', wb.sheetnames)
            wb.close()


if __name__ == '__main__':
    unittest.main()
