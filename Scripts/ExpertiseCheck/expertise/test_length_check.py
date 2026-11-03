import contextlib
import io
import json
import os
from pathlib import Path
import tempfile
import unittest
from unittest.mock import patch

from test_experiment import cli, prepare, source_fixture
from expertise import decision, remarks
from expertise.length_check import reporting_length, check_length, merge_length_result
from expertise.classification import without_length_rule


class LengthCheckTests(unittest.TestCase):
    def test_exact_boundaries_and_unmodified_text(self):
        for text, length, exceeded in [('', 0, False), ('研'*35, 35, False),
                ('研'*36, 36, True), ('A'*70, 35, False), ('a'*71, 35.5, True),
                ('研'*34+'AB', 35, False), ('研'*34+'ABC', 35.5, True),
                ('研'*34+'1 ', 36, True), ('Ａ'*36, 36, True), ('é'*36, 36, True)]:
            with self.subTest(text=text):
                self.assertEqual(reporting_length(text), length)
                self.assertEqual(check_length({'current_text': text})['exceeded'], exceeded)

    def test_both_methods_continue_decisions_merge_k_and_resume(self):
        for method in ('choice', 'predicate'):
            with self.subTest(method=method), tempfile.TemporaryDirectory() as directory:
                path = Path(directory)
                prepared = prepare(source_fixture(), count=8)
                prepared['samples'] = prepared['samples'][:1]
                row = prepared['samples'][0]
                row['current_text'] = '研'*36
                prepared['options']['K'] = '超過35個字'
                prepared['context'] += '\nK：超過35個字\nASCII英文字母每字0.5，其餘每字1。\n\nREVIEW：待人工確認\n證據不足時複核。'
                def classify(payload, key):
                    text = json.dumps(payload, ensure_ascii=False)
                    self.assertNotIn('K：', text)
                    self.assertNotIn('ASCII英文字母', text)
                    if method == 'choice':
                        choices = payload['questions'][0]['choices']
                        self.assertNotIn('K', [c['value'] for c in choices])
                        return dict(id='api-test', usage={'input_tokens': 10}, answers=[dict(
                            type='choice', name=row['case_id'], choice='B', confidence=0.8,
                            probabilities=[dict(value=c['value'], probability=1 if c['value']=='B' else 0) for c in choices])])
                    self.assertFalse(any(q['name'].endswith('__K') for q in payload['questions']))
                    return dict(id='api-test', usage={'input_tokens': 10}, answers=[dict(
                        type='predicate', name=q['name'], probability=0.95 if q['name'].endswith('__B') else 0.05)
                        for q in payload['questions']])
                cli.write_json(path/'prepared.json', prepared)
                command = ['run', '--method', method, '--output', str(path)]
                with contextlib.redirect_stdout(io.StringIO()), \
                     patch.dict(os.environ, OPENAI_API_KEY='fake-key'), \
                     patch.object(decision, 'post_request', side_effect=classify) as classifier, \
                     patch.object(remarks, 'post_request', side_effect=lambda payload, key: remarks.mock_response(payload, row)) as response, \
                     patch('urllib.request.build_opener', side_effect=AssertionError('no network')):
                    self.assertEqual(cli.main(command), 0)
                    self.assertEqual(cli.main(command), 0)
                    self.assertEqual(response.call_count, 2)
                    self.assertEqual(classifier.call_count, 1)
                base = path/'openai' if method == 'choice' else path/'openai/predicate'
                result = cli.read_json(base/'results.json')[0]
                self.assertEqual(result['codes'], ['B', 'K'])
                self.assertEqual(result['classification_source'], 'decisions+local_length_check')
                self.assertEqual(result['length_check']['reporting_length'], 36)
                self.assertIsNone(result['probability'])
                self.assertEqual(result['usage'], {'input_tokens': 10})
                self.assertNotIn('K', result['probabilities'])
                self.assertTrue((base/f"{row['case_id']}.request.json").exists())
                data = response.call_args.args[0]['input'][0]['content']
                self.assertIn('"code":"K"', data)
                self.assertIn('"reporting_length":36', data)

    def test_merge_a_and_failed_model_preserves_local_k_without_fake_success(self):
        check = check_length({'current_text': '研'*36})
        result = merge_length_result(dict(status='ok', code='A', probability=0.9), check)
        self.assertEqual(result['codes'], ['K'])
        self.assertEqual(result['model_result']['code'], 'A')
        for status in ('error', 'refusal'):
            result = merge_length_result(dict(status=status, code='', note='失敗'), check)
            self.assertEqual(result['status'], status)
            self.assertEqual(set(result['codes']), {'K', 'REVIEW'})

    def test_remove_k_section_keeps_following_context(self):
        for prefix in ('', '### '):
            context = f'A：無誤\n內容\n{prefix}K：超過35字\n\n計數說明\n\n{prefix}判斷範例\n保留範例'
            cleaned = without_length_rule(context)
            self.assertNotIn('K：', cleaned)
            self.assertNotIn('計數說明', cleaned)
            self.assertIn('保留範例', cleaned)

    def test_exactly_35_continues_to_decisions(self):
        with tempfile.TemporaryDirectory() as directory:
            path = Path(directory)
            prepared = prepare(source_fixture(), count=8)
            prepared['samples'] = prepared['samples'][:1]
            row = prepared['samples'][0]; row['current_text'] = '研'*35
            prepared['options']['K'] = '超過35個字'
            cli.write_json(path/'prepared.json', prepared)
            with contextlib.redirect_stdout(io.StringIO()), \
                 patch.object(decision, 'mock_response', wraps=decision.mock_response) as classifier:
                self.assertEqual(cli.main(['run', '--mode', 'mock', '--decisions-only', '--output', str(path)]), 0)
                self.assertEqual(classifier.call_count, 1)
            self.assertFalse(cli.read_json(path/'mock/results.json')[0]['length_check']['exceeded'])


if __name__ == '__main__': unittest.main()
