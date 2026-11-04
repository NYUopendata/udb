import contextlib
import copy
import io
import json
import os
from pathlib import Path
import tempfile
import unittest
from unittest.mock import MagicMock, patch

from test_experiment import source_fixture, cli, prepare
from expertise import remarks, decision
from expertise.decision import DecisionError, FatalAPIError, make_request, mock_response, parse_response
from openpyxl import load_workbook


class RemarkTests(unittest.TestCase):
    def setUp(self):
        self.prepared = prepare(source_fixture(), count=8)
        self.row = self.prepared['samples'][0]
        self.decision = dict(status='ok', code='B', probability=0.98)
        self.payload = remarks.make_request(self.row, self.decision, self.prepared['context'], self.prepared['options'])

    def raw(self, **changes):
        raw = remarks.mock_response(self.payload, self.row)
        content = raw['output'][0]['content'][0]
        value = json.loads(content['text'])
        value.update(changes)
        content['text'] = json.dumps(value)
        return raw

    def test_request_is_private_and_has_only_semantic_context(self):
        request = json.dumps(self.payload, ensure_ascii=False)
        for secret in ('人工機密答案', '私人姓名', 'private-user', 'teacher_key', 'probability', '0.98',
                       '筆數', '年度分布', 'history_', '代表案例索引'):
            self.assertNotIn(secret, request)
        self.assertFalse(self.payload['store'])
        self.assertTrue(self.payload['text']['format']['strict'])
        personal = dict(self.row, current_text=self.row['teacher_name']+'研究')
        self.assertNotIn(self.row['teacher_name'], json.dumps(remarks.make_request(
            personal, self.decision, '判準', self.prepared['options']), ensure_ascii=False))
        changed = dict(self.row, codes=['OTHER'], labels=[{'comment': '答案洩漏'}])
        self.assertEqual(remarks.mock_response(self.payload, self.row), remarks.mock_response(self.payload, changed))

    def test_unsupported_prediction_is_flagged_without_changing_decision(self):
        original = copy.deepcopy(self.decision)
        result = remarks.parse_response(self.raw(remark='文字不足以確認闕漏，需人工確認。'), self.payload)
        self.assertFalse(result['category_supported'])
        self.assertTrue(result['needs_review'])
        self.assertEqual(original, self.decision)
        self.assertNotIn('code', result)
        with self.assertRaises(DecisionError):
            remarks.parse_response(self.raw(needs_review=False), self.payload)

    def test_validate_quotes_types_and_incomplete_refusal(self):
        for changes in [dict(evidence=[dict(field='current_expertise',quote='原文沒有這段')]),
                        dict(evidence=[dict(field='teacher_key',quote='private')]),
                        dict(category_supported='true'), dict(remark=''), dict(remark='字'*201),
                        dict(category_supported=True, needs_review=False, evidence=[])]:
            with self.subTest(changes=changes), self.assertRaises(DecisionError):
                remarks.parse_response(self.raw(**changes), self.payload)
        raw = self.raw(); raw['status']='incomplete'
        with self.assertRaises(DecisionError): remarks.parse_response(raw, self.payload)
        raw = self.raw(); raw['output'][0]['content']=[dict(type='refusal', refusal='拒答')]
        result = remarks.parse_response(raw, self.payload)
        self.assertEqual(result['status'], 'refusal')
        self.assertTrue(result['needs_review'])

    def test_post_responses_fixed_endpoint_and_structured_result(self):
        response = MagicMock()
        response.__enter__.return_value = io.StringIO(json.dumps(self.raw()))
        opener = MagicMock(); opener.open.return_value = response
        with patch('urllib.request.build_opener', return_value=opener):
            raw = remarks.post_request(self.payload, 'fake-key')
        req = opener.open.call_args.args[0]
        self.assertEqual(req.full_url, 'https://api.openai.com/v1/responses')
        self.assertEqual(json.loads(req.data), self.payload)
        self.assertEqual(remarks.parse_response(raw, self.payload)['status'], 'ok')

    def test_default_run_uses_key_for_both_apis_and_resumes_failed_remarks(self):
        with tempfile.TemporaryDirectory() as directory:
            path = Path(directory)
            cli.write_json(path/'prepared.json', self.prepared)
            rows = self.prepared['samples']
            by_id = {r['case_id']:r for r in rows}
            decision_calls, remark_calls = [], []
            def decision_api(payload, key):
                self.assertEqual(key, 'fake-key')
                case_id = payload['questions'][0]['name']; decision_calls.append(case_id)
                return mock_response(payload, by_id[case_id])
            def remark_api(payload, key):
                self.assertEqual(key, 'fake-key')
                data = json.loads(payload['input'][0]['content'])
                row = next(r for r in rows if r['current_text']==data['current_expertise'])
                remark_calls.append(row['case_id'])
                if len(remark_calls)==3: raise FatalAPIError('HTTP 401')
                return remarks.mock_response(payload, row)
            command = ['run', '--responses-workers', '1','--output',str(path)]
            with patch.dict(os.environ, {'OPENAI_API_KEY':'fake-key'}), contextlib.redirect_stdout(io.StringIO()), \
                 patch.object(decision,'post_request', side_effect=decision_api), \
                 patch.object(remarks,'post_request', side_effect=remark_api):
                self.assertEqual(cli.main(command), 2)
                before = (path/'openai/results.json').read_bytes()
                summary = cli.read_json(path/'openai/summary.json')
                self.assertEqual((summary['remarks_pending'],summary['remarks_errors']), (5,1))
                self.assertEqual(cli.main(command+['--retry-errors']), 0)
                self.assertEqual(before, (path/'openai/results.json').read_bytes())
                self.assertEqual(cli.main(command), 0)
            self.assertEqual(len(decision_calls), 8)
            self.assertEqual(len(remark_calls), 9)
            self.assertFalse((path/'mock').exists())
            wb = load_workbook(path/'openai/results.xlsx')
            headers = [c.value for c in wb['處理明細'][1]]
            for row in wb['處理明細'].iter_rows(min_row=2):
                self.assertEqual(row[headers.index('備註處理狀態')].value, 'ok')
                self.assertTrue(row[headers.index('需人工確認')].value)
                self.assertIn('去年「', row[13].value)
                self.assertEqual(row[14].value, 0.8)

    def test_existing_decisions_only_mock_can_add_remarks_offline(self):
        with tempfile.TemporaryDirectory() as directory:
            path = Path(directory); cli.write_json(path/'prepared.json',self.prepared)
            command = ['run', '--responses-workers', '1','--mode','mock','--output',str(path)]
            with patch('urllib.request.build_opener', side_effect=AssertionError('no network')), contextlib.redirect_stdout(io.StringIO()):
                self.assertEqual(cli.main(command+['--decisions-only']),0)
                before = (path/'mock/results.json').read_bytes()
                with patch.object(decision,'mock_response', side_effect=AssertionError('no repeat decisions')):
                    self.assertEqual(cli.main(command),0)
                self.assertEqual(before,(path/'mock/results.json').read_bytes())
                notes = (path/'mock/remarks/results.json').read_bytes()
                with patch.object(remarks,'mock_response',side_effect=AssertionError('no repeat remarks')):
                    self.assertEqual(cli.main(command),0)
                self.assertEqual(notes,(path/'mock/remarks/results.json').read_bytes())
                with contextlib.redirect_stderr(io.StringIO()):
                    self.assertEqual(cli.main(command+['--remark-model','changed-model']),1)


if __name__ == '__main__': unittest.main()
