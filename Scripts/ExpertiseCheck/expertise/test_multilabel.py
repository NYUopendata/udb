import contextlib
import copy
import io
import json
import os
from pathlib import Path
import tempfile
import unittest
from unittest.mock import patch

from openpyxl import load_workbook
from test_experiment import cli, prepare, source_fixture
from expertise import decision, remarks
from expertise.predicate import PredicateMethod
from expertise.remark_methods import REMARK_METHODS, PerOptionRemarkMethod
from expertise.report import metrics


class PredicateTests(unittest.TestCase):
    def setUp(self):
        self.method = PredicateMethod()
        self.row = dict(case_id='case_001', previous='機器學習', current_text='機器學習；', teacher_name='私人姓名')
        self.payload = self.method.make_request(self.row, '判準', {'A': '無誤', 'D': '錯字', 'Ｉ': '多餘標點'})

    def raw(self, **values):
        return dict(answers=[dict(type='predicate', name=q['name'],
                                 probability=values.get(q['name'].rsplit('__', 1)[1], 0.05))
                            for q in self.payload['questions']])

    def test_multiple_labels_without_probability_normalization(self):
        result = self.method.parse_response(self.raw(**{'D': 0.9, 'Ｉ': 0.95}), self.payload)
        self.assertEqual(result['codes'], ['D', 'Ｉ'])
        self.assertEqual(result['code'], '')
        self.assertIsNone(result['probability'])
        self.assertIsNone(result['confidence'])
        self.assertFalse(result['needs_review'])
        self.assertGreater(sum(result['probabilities'].values()), 1)
        self.assertEqual(self.method.parse_response(self.raw(A=0.95), self.payload)['codes'], ['A'])
        self.assertEqual(self.method.parse_response(self.raw(D=0.8), self.payload)['codes'], ['D'])

    def test_uncertainty_conflicts_and_partial_refusal_never_pass_as_a(self):
        for raw in [self.raw(A=0.95, D=0.4), self.raw(A=0.95, D=0.95), self.raw(), self.raw(REVIEW=0.8)]:
            with self.subTest(raw=raw):
                result = self.method.parse_response(raw, self.payload)
                self.assertIn('REVIEW', result['codes'])
                self.assertNotIn('A', result['codes'])
                self.assertTrue(result['review_reasons'])
        raw = self.raw(D=0.95)
        raw['answers'][-1] = dict(type='refusal', name=raw['answers'][-1]['name'])
        result = self.method.parse_response(raw, self.payload)
        self.assertIn('D', result['codes'])
        self.assertIn('REVIEW', result['codes'])
        self.assertTrue(result['refused_codes'])

    def test_malformed_answers_and_thresholds_rejected(self):
        raw = self.raw()
        for bad in [None, {}, dict(answers=raw['answers'][:-1]), dict(answers=raw['answers'][::-1]),
                    dict(answers=[raw['answers'][0]]*len(raw['answers']))]:
            with self.subTest(bad=bad), self.assertRaises(decision.DecisionError):
                self.method.parse_response(bad, self.payload)
        for value in [True, None, float('nan'), float('inf'), -0.1, 1.1]:
            bad = copy.deepcopy(raw); bad['answers'][0]['probability'] = value
            with self.assertRaises(decision.DecisionError): self.method.parse_response(bad, self.payload)
        for threshold in [0.5, -1, 1.1, float('nan'), True]:
            with self.assertRaises(ValueError): PredicateMethod(threshold)

    def test_no_labels_or_identity_in_request(self):
        row = dict(self.row, current_text='私人姓名研究', codes=['D'], labels=[dict(comment='人工秘密')])
        payload = self.method.make_request(row, '判準', {'A': '無誤', 'D': '錯字'})
        text = json.dumps(payload, ensure_ascii=False)
        for secret in ['私人姓名', '人工秘密', 'teacher_name', 'labels']:
            self.assertNotIn(secret, text)
        self.assertEqual(len({q['name'] for q in payload['questions']}), 3)


class MultiLabelFlowTests(unittest.TestCase):
    def prepared(self):
        prepared = prepare(source_fixture(), count=8)
        prepared['samples'] = prepared['samples'][:1]
        prepared['options'].update({'D': '填報資料有錯字', 'Ｉ': '多餘標點符號'})
        return prepared

    def api_result(self, payload, key):
        self.assertEqual(key, 'fake-key')
        return dict(id='decision-test', usage={}, answers=[dict(type='predicate', name=q['name'],
            probability=0.95 if q['name'].rsplit('__', 1)[1] in ('D', 'Ｉ') else 0.05)
            for q in payload['questions']])

    def test_per_option_retry_and_complete_report_preserve_both_labels(self):
        prepared = self.prepared(); row = prepared['samples'][0]
        calls = []
        def response(payload, key):
            self.assertEqual(key, 'fake-key')
            code = json.loads(payload['input'][0]['content'])['selected_category']['code']
            calls.append(code)
            if code == 'Ｉ' and calls.count(code) == 1: raise decision.DecisionError('測試失敗')
            return remarks.mock_response(payload, row)
        with tempfile.TemporaryDirectory() as directory:
            path = Path(directory); cli.write_json(path/'prepared.json', prepared)
            command = ['run', '--method', 'predicate', '--output', str(path)]
            with patch.dict(os.environ, OPENAI_API_KEY='fake-key'), \
                 patch.object(decision, 'post_request', side_effect=self.api_result) as classifier, \
                 patch.object(remarks, 'post_request', side_effect=response), \
                 patch('urllib.request.build_opener', side_effect=AssertionError('no network')), \
                 contextlib.redirect_stdout(io.StringIO()):
                self.assertEqual(cli.main(command), 2)
                base = path/'openai/predicate'
                checkpoint = cli.read_json(base/'remarks/per-option/results.json')
                self.assertEqual([r['code'] for r in checkpoint], ['D', 'Ｉ'])
                successful = copy.deepcopy(checkpoint[0])
                self.assertEqual(cli.main(command+['--retry-errors']), 0)
                self.assertEqual(cli.main(command), 0)
                self.assertEqual(classifier.call_count, 1)
                self.assertEqual(calls, ['D', 'Ｉ', 'Ｉ'])
                checkpoint = cli.read_json(base/'remarks/per-option/results.json')
                self.assertEqual(checkpoint[0], successful)
                summary = cli.read_json(base/'reports/per-option/summary.json')
                self.assertEqual(summary['remarks_errors'], 0)
                self.assertEqual(summary['remarks_pending'], 0)
                wb = load_workbook(base/'reports/per-option/results.xlsx')
                self.assertIn('D', wb['回測結果']['G3'].value)
                self.assertIn('Ｉ', wb['回測結果']['G3'].value)
                self.assertIn('D：', wb['回測結果']['I3'].value)
                self.assertIn('Ｉ：', wb['回測結果']['I3'].value)
                option_rows = list(wb['逐選項備註'].iter_rows(min_row=2, values_only=True))
                self.assertEqual({r[1] for r in option_rows if r[3]}, {'D', 'Ｉ'})
                self.assertEqual(wb['回測結果']['A3'].fill.fgColor.rgb, '00FFF2CC')
                with contextlib.redirect_stderr(io.StringIO()):
                    self.assertEqual(cli.main(command+['--predicate-threshold', '0.9']), 1)
                self.assertEqual(classifier.call_count, 1)

    def test_remark_strategy_switch_reuses_decisions_and_isolates_checkpoints(self):
        prepared = self.prepared()
        with tempfile.TemporaryDirectory() as directory:
            path = Path(directory); cli.write_json(path/'prepared.json', prepared)
            command = ['run', '--mode', 'mock', '--output', str(path)]
            with contextlib.redirect_stdout(io.StringIO()), \
                 patch('urllib.request.build_opener', side_effect=AssertionError('no network')):
                self.assertEqual(cli.main(command), 0)
                original = (path/'mock/remarks/results.json').read_bytes()
                with patch.object(decision, 'mock_response', side_effect=AssertionError('must reuse')):
                    self.assertEqual(cli.main(command+['--remark-method', 'per-option']), 0)
                self.assertEqual(original, (path/'mock/remarks/results.json').read_bytes())
                self.assertTrue((path/'mock/reports/per-option/results.xlsx').exists())
                with patch.object(REMARK_METHODS['per-option'], 'version', 2), contextlib.redirect_stderr(io.StringIO()):
                    self.assertEqual(cli.main(command+['--remark-method', 'per-option']), 1)

    def test_aggregate_pending_and_error_not_reported_complete(self):
        method = PerOptionRemarkMethod()
        jobs = [dict(job_id='case__D', code='D'), dict(job_id='case__Ｉ', code='Ｉ')]
        good = dict(status='ok', note='備註', needs_review=False, category_supported=True, evidence=[])
        aggregate = method.aggregate('case', jobs, {'case__D': good})
        self.assertEqual(aggregate['status'], 'pending')
        self.assertTrue(aggregate['needs_review'])
        bad = dict(good, status='error', needs_review=True, category_supported=None)
        aggregate = method.aggregate('case', jobs, {'case__D': good, 'case__Ｉ': bad})
        self.assertEqual(aggregate['status'], 'error')

    def test_metrics_compare_whole_sets(self):
        prepared = self.prepared(); row = prepared['samples'][0]; row['codes'] = ['D', 'Ｉ']
        result = dict(case_id=row['case_id'], status='ok', codes=['Ｉ', 'D'])
        self.assertEqual(metrics(prepared, [result], 'openai')['correct_over_all'], 1)
        result['codes'] = ['D']
        self.assertEqual(metrics(prepared, [result], 'openai')['correct_over_all'], 0)
        result['codes'] = ['D', 'REVIEW']
        self.assertEqual(metrics(prepared, [result], 'openai')['classified'], 0)


if __name__ == '__main__': unittest.main()
