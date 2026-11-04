import contextlib
import io
import tempfile
import unittest
from pathlib import Path
from unittest.mock import patch

from test_experiment import cli, source_fixture
from expertise import remarks
from expertise.decision import FatalAPIError
from openpyxl import load_workbook


class ProductionTests(unittest.TestCase):
    def prepare_batch(self, path):
        source = source_fixture()
        source['rows'] = source['rows'][:2]
        source.update(batch_ids=['test-batch'], target_year=114)
        with patch.object(cli, 'extract_batches', return_value=source):
            self.assertEqual(cli.main(['prepare', '--batch', 'test-batch', '--year', '114',
                                      '--expected-count', '2', '--output', str(path)]), 0)
        return source

    def test_production_export_has_no_historical_answers_and_resumes(self):
        with tempfile.TemporaryDirectory() as directory, contextlib.redirect_stdout(io.StringIO()):
            path = Path(directory) / 'batch'
            self.prepare_batch(path)
            prepared = cli.read_json(path / 'prepared.json')
            self.assertEqual(prepared['profile'], 'production')
            self.assertNotIn('labels', prepared)
            self.assertIn('ULIST_IMPORT_ROW_MAP', prepared['source'])
            command = ['run', '--mode', 'mock', '--output', str(path), '--responses-workers', '2']
            self.assertEqual(cli.main(command), 0)
            with patch.object(remarks, 'mock_response', side_effect=AssertionError('must reuse')):
                self.assertEqual(cli.main(command), 0)
            workbook = load_workbook(path / 'mock/results.xlsx')
            self.assertIn('正式檢核', workbook.sheetnames)
            self.assertNotIn('混淆矩陣', workbook.sheetnames)
            self.assertTrue(all(row[15] is None and row[16] is None
                                for row in workbook['正式檢核'].iter_rows(min_row=3, values_only=True)))
            workbook.close()

    def test_fatal_decision_does_not_start_response_jobs(self):
        with tempfile.TemporaryDirectory() as directory, contextlib.redirect_stdout(io.StringIO()):
            path = Path(directory) / 'batch'
            self.prepare_batch(path)
            from expertise import decision
            original = decision.mock_response
            calls = []
            def fail_second(payload, row):
                calls.append(row)
                if len(calls) == 2:
                    raise FatalAPIError('stop')
                return original(payload, row)
            with patch.object(decision, 'mock_response', side_effect=fail_second), \
                 patch.object(remarks, 'mock_response', side_effect=AssertionError('must stop')):
                self.assertEqual(cli.main(['run', '--mode', 'mock', '--output', str(path)]), 2)
