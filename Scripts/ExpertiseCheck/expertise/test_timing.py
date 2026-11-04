import contextlib
import io
import tempfile
import unittest
from pathlib import Path
from unittest.mock import patch

from test_experiment import cli, prepare, source_fixture
from expertise import remarks, decision
from openpyxl import load_workbook


class TimingTests(unittest.TestCase):
    def test_stage_and_export_durations_exclude_reused_work(self):
        now = [100.0]
        original_decision, original_remark, original_export = decision.mock_response, remarks.mock_response, cli.export

        def timed_decision(payload, row):
            now[0] += 2
            return original_decision(payload, row)

        def remark(payload, row):
            now[0] += 3
            return original_remark(payload, row)

        def export(*args, **kwargs):
            result = original_export(*args, **kwargs)
            now[0] += 5
            return result

        with tempfile.TemporaryDirectory() as directory:
            path = Path(directory)
            cli.write_json(path/'prepared.json', prepare(source_fixture(), count=8))
            command = ['run', '--responses-workers', '1', '--mode', 'mock', '--output', str(path)]
            console = io.StringIO()
            with patch.object(cli.time, 'monotonic', side_effect=lambda: now[0]), \
                 patch.object(decision, 'mock_response', side_effect=timed_decision), \
                 patch.object(remarks, 'mock_response', side_effect=remark), \
                 patch.object(cli, 'export', side_effect=export), \
                 patch('urllib.request.build_opener', side_effect=AssertionError('offline')), \
                 contextlib.redirect_stdout(console):
                self.assertEqual(cli.main(command), 0)
                timing = cli.read_json(path/'mock/summary.json')['timing']
                self.assertEqual(timing, dict(decisions_processed=8, decisions_reused=0,
                    responses_processed=8, responses_reused=0, decisions_seconds=16.0,
                    responses_seconds=24.0, processing_seconds=40.0, export_seconds=5.0, total_seconds=45.0))
                wb = load_workbook(path/'mock/results.xlsx')
                times = dict(wb['執行耗時'].iter_rows(min_row=2, values_only=True))
                self.assertEqual(times['本次處理耗時（秒，不含Excel輸出）'], 40)
                self.assertEqual(times['本次Responses階段耗時（秒）'], 24)
                for row in wb['處理明細'].iter_rows(min_row=2):
                    self.assertEqual(row[25].value, 2)
                    self.assertEqual(row[34].value, 3)
                before = (path/'mock/results.json').read_bytes()
                self.assertEqual(cli.main(command), 0)
                resumed = cli.read_json(path/'mock/summary.json')['timing']
                self.assertEqual(resumed['total_seconds'], 5)
                for field in ('decisions_seconds','responses_seconds','decisions_processed','responses_processed'):
                    self.assertEqual(resumed[field], 0)
                self.assertEqual(resumed['decisions_reused'], 8)
                self.assertEqual(resumed['responses_reused'], 8)
                self.assertEqual(before, (path/'mock/results.json').read_bytes())
            self.assertIn('耗時 2.000 秒', console.getvalue())
            self.assertIn('本次總耗時 45.000 秒', console.getvalue())


if __name__ == '__main__': unittest.main()
