import contextlib
import copy
import io
import json
import os
from pathlib import Path
import sys
import tempfile
import unittest
from unittest.mock import patch, MagicMock
import urllib.error

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
import expertise_check as cli
from expertise import decision
from expertise.dataset import attach_labels, digest, prepare
from expertise.decision import (DecisionError, FatalAPIError, make_request, mock_response,
                                parse_response, post_request)
from expertise.report import export
from expertise.corpus import analyze, observations, render, themes, training_rows
from expertise.classification import RULES
from openpyxl import load_workbook


def source_fixture():
    rows, labels, prior = [], [], []
    for i in range(20):
        code = "A" if i % 2 == 0 else "B"
        row = dict(seq=i, qc_key=f"qc{i}", teacher_key=f"t{i}", year=114 if i<12 else 113,
                   university_id="u1", university="測試學校", unit="測試系",
                   teacher_name=f"私人姓名{i}", teacher_source_id=f"source{i}",
                   previous=f"人工智慧與研究{i}", current_text=f"人工智慧{i}", checked="Y",
                   import_type="FIRST", review_date="2025/12/01", teacher_date="2025/11/01")
        rows.append(row)
        labels.append(dict(seq=i, link_key=f"qc{i}" if code=="A" else f"t{i}", code=code,
                           column_code="CORRECT" if code=="A" else "EXPERTISE", comment="人工機密答案",
                           date="2025/12/01", reviewer="private-user"))
        prior.append(dict(teacher_key=f"prior{i}", university_id="u1", teacher_name=row["teacher_name"],
                          teacher_source_id=row["teacher_source_id"], expertise=row["previous"]))
    return dict(target_year=114, baseline_year=113, rows=rows, labels=labels, prior=prior, source_counts=[],
                options=[dict(code="A", name="填報資料無誤", kind="SKILL_ERROR_CODE", active="Y"),
                         dict(code="B", name="填報資料闕漏", kind="SKILL_ERROR_CODE", active="Y")])


class DatasetTests(unittest.TestCase):
    def test_both_legacy_key_paths_and_duplicate_label_are_preserved_once(self):
        src = source_fixture()
        rows = attach_labels(src)
        self.assertEqual(rows[0]["codes"], ["A"])
        self.assertEqual(rows[1]["codes"], ["B"])
        src["rows"][0]["teacher_key"] = "qc0"
        self.assertEqual(len(attach_labels(src)[0]["labels"]), 1)

    def test_sample_reproducible_and_no_target_or_identity_leakage(self):
        src = source_fixture()
        first = prepare(src, count=8)
        self.assertEqual(digest(first), digest(prepare(src, count=8)))
        self.assertEqual(first["sample_counts"], {"A":4, "B":4})
        chosen = first["samples"][0]
        src["rows"][12]["teacher_source_id"] = chosen["teacher_source_id"]
        src["rows"][13]["current_text"] = chosen["current_text"]
        result = prepare(src, count=8)
        self.assertNotIn('"reference":"history_12"', result["context"])
        self.assertNotIn('"reference":"history_13"', result["context"])
        for entry in result["analysis"]:
            self.assertTrue(all(x["year"]<114 for x in entry["examples"]))

    def test_baseline_mismatch_multilabel_and_post_review_change_excluded(self):
        src = source_fixture()
        src["prior"][0]["expertise"] = "不同的113年資料"
        src["labels"].append(dict(src["labels"][1], seq=99, code="A"))
        src["rows"][2]["teacher_date"] = "2026/01/01"
        result = prepare(src,count=6)
        ids = {r["seq"] for r in result["samples"]}
        self.assertFalse(ids & {0,1,2})
        self.assertEqual(result["exclusions"]["檢核歷史專長與去年SECOND不符"],1)
        with self.assertRaises(ValueError): prepare(src,count=100)
        with self.assertRaises(ValueError): prepare(src,year=113,baseline=112,count=6)


class DecisionTests(unittest.TestCase):
    def setUp(self):
        self.prepared = prepare(source_fixture(),count=8)
        self.row = self.prepared["samples"][0]
        self.payload = make_request(self.row, "固定判例", self.prepared["options"])

    def test_request_has_only_expertise_and_mock_does_not_read_truth(self):
        request = json.dumps(self.payload,ensure_ascii=False)
        for secret in ("人工機密答案", "私人姓名", "private-user", '"codes"', '"teacher_key"'):
            self.assertNotIn(secret, request)
        raw = mock_response(self.payload,self.row)
        changed = dict(self.row,codes=["OTHER"],labels=[{"comment":"答案洩漏"}])
        self.assertEqual(raw,mock_response(self.payload,changed))
        personal=dict(self.row,current_text=self.row['teacher_name']+'專長資訊工程')
        self.assertNotIn(self.row['teacher_name'],json.dumps(make_request(personal,'判例',self.prepared['options']),ensure_ascii=False))

    def test_official_choice_shape_and_selected_probability_not_confidence(self):
        raw = dict(answers=[dict(type="choice",name=self.row["case_id"],choice="B",confidence=0.6,
            probabilities=[dict(value="A",probability=0.1),dict(value="B",probability=0.8),dict(value="REVIEW",probability=0.1)])])
        result = parse_response(raw,self.payload)
        self.assertEqual(result["probability"],0.8)
        self.assertEqual(result["confidence"],0.6)
        for alteration in [None, {}, dict(raw,answers=None)]:
            with self.assertRaises(DecisionError): parse_response(alteration,self.payload)
        for key,value in [("choice","unknown"),("name","wrong-case"),("confidence",float('nan'))]:
            bad=copy.deepcopy(raw);bad["answers"][0][key]=value
            with self.assertRaises(DecisionError): parse_response(bad,self.payload)
        bad=copy.deepcopy(raw);bad["answers"][0]["probabilities"].pop()
        with self.assertRaises(DecisionError): parse_response(bad,self.payload)

    def test_refusal_and_http_auth_failure_not_marked_correct(self):
        result=parse_response(dict(answers=[dict(type="refusal",name=self.row["case_id"])]),self.payload)
        self.assertEqual(result["code"],"REVIEW")
        self.assertIsNone(result["probability"])
        opener=MagicMock()
        opener.open.side_effect=urllib.error.HTTPError("https://api.openai.com/v1/decisions",401,
            "private-secret",{},io.BytesIO(b'{"error":{"code":"invalid_api_key"}}'))
        with patch("urllib.request.build_opener",return_value=opener), self.assertRaises(FatalAPIError) as failure:
            post_request(self.payload,"test-secret")
        self.assertNotIn("secret",str(failure.exception))
        self.assertEqual(opener.open.call_count,1)

    def test_retry_transient_and_send_official_endpoint(self):
        raw=mock_response(self.payload,self.row)
        response=MagicMock()
        response.__enter__.return_value=io.StringIO(json.dumps(raw))
        opener=MagicMock()
        opener.open.side_effect=[urllib.error.HTTPError("url",503,"down",{},io.BytesIO(b'{}')),response]
        with patch("urllib.request.build_opener",return_value=opener), patch("time.sleep"):
            self.assertEqual(post_request(self.payload,"test-key"),raw)
        request=opener.open.call_args.args[0]
        self.assertEqual(request.full_url,"https://api.openai.com/v1/decisions")
        self.assertEqual(json.loads(request.data),self.payload)


class CorpusTests(unittest.TestCase):
    def test_exact_input_conflicts_are_separate_from_representatives(self):
        src=source_fixture()
        rows=attach_labels(src)[:4]
        rows[1]['previous']=rows[0]['previous']
        rows[1]['current_text']=rows[0]['current_text']
        # 同今年、不同去年不算完全相同輸入異判。
        rows[3]['current_text']=rows[2]['current_text']
        facts=analyze(rows,{'A':'填報資料無誤','B':'闕漏'},{})
        self.assertEqual(facts['conflicting_pairs'],1)
        self.assertEqual(facts['conflicting_rows'],2)
        refs={e['reference'] for c in facts['categories'] for e in c['examples']}
        self.assertFalse(refs & {'history_0','history_1'})
        self.assertEqual(facts['conflicts'][0]['counts'],{'A':1,'B':1})
        self.assertNotIn('history_',render(facts))

    def test_all_notes_kept_and_empty_multilabel_notes_are_empty(self):
        row=attach_labels(source_fixture())[0]
        row['labels']=[dict(row['labels'][0],comment=''),dict(row['labels'][0],comment='  ')]
        self.assertEqual(themes(row),['無備註'])
        row['labels'][0]['comment']='不可歸類的新理由'
        facts=analyze([row],{'A':'無誤'},{})
        self.assertEqual(facts['categories'][0]['all_note_frequencies'],[('不可歸類的新理由',1)])

    def test_observable_features_do_not_determine_error_labels(self):
        self.assertIn('問號或替代字元',observations('企業','？業'))
        self.assertIn('英文原空格減少',observations('Financial Management','FinancialManagement'))
        self.assertIn('現存字元數恰好35',observations('', '研'*35))
        self.assertNotIn('現存加權字數超過35',observations('', '研'*35))
        row=dict(case_id='case_001',previous='行銷與流通',current_text='行銷與流')
        payload=make_request(row,'context',{'A':'無誤','E':'斷字'},standards=RULES)
        self.assertIn('末端截斷',payload['questions'][0]['choices'][1]['description'])

    def test_summarize_reuses_frozen_samples_without_changing_v1(self):
        with tempfile.TemporaryDirectory() as directory:
            base=Path(directory);source=base/'source.json';frozen=base/'prepared.json';out=base/'v2'
            src=source_fixture()
            src['options'].append(dict(code='K',name='超過35個字',kind='SKILL_ERROR_CODE',active='Y'))
            prepared=prepare(src,count=8)
            source.write_text(json.dumps(src));frozen.write_text(json.dumps(prepared))
            before=frozen.read_bytes()
            with contextlib.redirect_stdout(io.StringIO()):
                self.assertEqual(cli.main(['backtest-summarize','--snapshot',str(source),'--prepared',str(frozen),'--output',str(out)]),0)
                self.assertEqual(cli.main(['run','--mode','mock','--output',str(out)]),0)
            revised=json.loads((out/'prepared.json').read_text())
            self.assertEqual(prepared['samples'],revised['samples'])
            self.assertEqual(before,frozen.read_bytes())
            self.assertEqual(revised['context_version'],4)
            guide=(out/'classification-guide.md').read_text()
            self.assertIn(guide,revised['context'])
            request=json.loads((out/'mock/case_001.request.json').read_text())
            prompt=json.dumps(request,ensure_ascii=False)
            for forbidden in ['筆數','統計','年度分布','history_','代表案例索引','執行過程','歷史標籤']:
                self.assertNotIn(forbidden,prompt)
            self.assertNotIn('ASCII英文字母每字0.5',revised['context'])
            for code in [c for c in prepared['options'] if c != 'K']+['REVIEW']:
                self.assertIn(code+'：',guide)
            rows,_=training_rows(src,prepared)
            self.assertTrue(all(r['year']<114 for r in rows))
            src['rows'][0]['current_text']='tampered'
            with self.assertRaises(ValueError): training_rows(src,prepared)


class EndToEndTests(unittest.TestCase):
    def test_live_adapter_failure_checkpoint_and_retry_only_unfinished(self):
        with tempfile.TemporaryDirectory() as directory:
            path=Path(directory)
            prepared=prepare(source_fixture(),count=8)
            (path/'prepared.json').write_text(json.dumps(prepared))
            calls=[]
            def simulated_api(payload,key):
                case_id=payload['questions'][0]['name']
                calls.append(case_id)
                if len(calls)==3: raise FatalAPIError('HTTP 401')
                choices=[c['value'] for c in payload['questions'][0]['choices']]
                return dict(id='test-api-'+case_id,answers=[dict(type='choice',name=case_id,
                    choice='A',confidence=0.7,probabilities=[dict(value=c,probability=0.8 if c=='A' else 0.2/(len(choices)-1)) for c in choices])])
            command=['run','--mode','openai','--decisions-only','--output',str(path)]
            with patch.dict(os.environ,{'OPENAI_API_KEY':'fake-test-key'}), patch.object(decision,'post_request',side_effect=simulated_api), contextlib.redirect_stdout(io.StringIO()):
                self.assertEqual(cli.main(command),2)
                summary=json.loads((path/'openai/summary.json').read_text())
                self.assertEqual((summary['pending'],summary['errors']),(5,1))
                self.assertEqual(cli.main(command+['--retry-errors']),0)
            self.assertEqual(len(calls),9)
            self.assertEqual(calls.count(prepared['samples'][0]['case_id']),1)
            self.assertEqual(calls.count(prepared['samples'][2]['case_id']),2)
            self.assertEqual(len(json.loads((path/'openai/results.json').read_text())),8)

    def test_offline_prepare_excel_resume_and_configuration_guard(self):
        with tempfile.TemporaryDirectory() as directory:
            path=Path(directory);source=path/'source.json';output=path/'out'
            source.write_text(json.dumps(source_fixture(),ensure_ascii=False))
            with contextlib.redirect_stdout(io.StringIO()), patch("urllib.request.build_opener", side_effect=AssertionError("mock cannot use network")):
                self.assertEqual(cli.main(["backtest-prepare","--snapshot",str(source),"--count","8","--output",str(output)]),0)
                command=["run","--mode","mock","--output",str(output)]
                self.assertEqual(cli.main(command),0)
                before=(output/'mock/results.json').read_bytes()
                self.assertEqual(cli.main(command),0)
                self.assertEqual(before,(output/'mock/results.json').read_bytes())
            wb=load_workbook(output/'mock/results.xlsx')
            self.assertEqual(wb['處理明細'].max_row,9)
            self.assertTrue(all(r[16].value=='MOCK/rules-v1' for r in wb['處理明細'].iter_rows(min_row=2)))
            self.assertIsNone(json.loads((output/'mock/summary.json').read_text())["accuracy_among_classified"])
            data=json.loads((output/'prepared.json').read_text());data['context']+='changed'
            (output/'prepared.json').write_text(json.dumps(data))
            with contextlib.redirect_stderr(io.StringIO()): self.assertEqual(cli.main(command),1)

    def test_excel_external_text_is_not_formula(self):
        prepared=prepare(source_fixture(),count=8)
        prepared['samples'][0]['current_text']='=HYPERLINK("https://example.invalid")'
        with tempfile.TemporaryDirectory() as directory:
            path=Path(directory)/'x.xlsx'
            export(prepared,[],"mock",path)
            wb=load_workbook(path)
            self.assertEqual(wb['處理明細']['J2'].data_type,'s')

    def test_default_run_without_key_fails_without_falling_back_to_mock(self):
        with tempfile.TemporaryDirectory() as directory:
            path=Path(directory)
            (path/'prepared.json').write_text(json.dumps(prepare(source_fixture(),count=8)))
            with patch.dict(os.environ,{"OPENAI_API_KEY":""}), contextlib.redirect_stderr(io.StringIO()):
                self.assertEqual(cli.main(["run","--output",str(path)]),1)
            self.assertFalse((path/'openai').exists())
            self.assertFalse((path/'mock').exists())


if __name__ == '__main__': unittest.main()
