"""Frozen run_remarks recovery/aggregate oracle, stop=True: no HTTP or SQL."""
import argparse,contextlib,copy,hashlib,io,json,subprocess,sys,tempfile
from pathlib import Path
from types import SimpleNamespace
p=argparse.ArgumentParser();p.add_argument('--baseline',type=Path,required=True);p.add_argument('--fixtures',type=Path,required=True);p.add_argument('--output',type=Path,required=True);a=p.parse_args()
commit=subprocess.check_output(['git','-C',str(a.baseline),'rev-parse','HEAD'],text=True).strip();assert commit=='096546cfc6bd17f29f9f9f1825c03f3f88916daf'
assert not subprocess.check_output(['git','-C',str(a.baseline),'status','--porcelain','--','Scripts/ExpertiseCheck'],text=True).strip()
source=a.baseline/'Scripts/ExpertiseCheck';sys.path.insert(0,str(source));import expertise_check as cli
sources=json.loads((a.fixtures/'python-source.json').read_text());ds=json.loads((a.fixtures/'python-decisions.json').read_text());rs=json.loads((a.fixtures/'python-remarks.json').read_text())
prepared=sources['variants'][0]['prepared'];decisions=[ds['cases'][i]['result'] for i in [0,3]];base=[rs['cases'][i]['result'] for i in [2,4,5]]
def dump(x):return json.dumps(x,ensure_ascii=False)
scenarios=[]
for name in ['none','journal-wins','line-order','truncated-tail','unicode-line-break']:
 records=copy.deepcopy(base);journal=None
 if name=='journal-wins':
  records[0]['note']='較舊結果';journal=dump(base[0])+'\n'
 if name=='line-order':
  newer=dict(base[0],note='時間較晚但行序較早',timestamp='2026-11-04T00:03:00+00:00');journal=dump(newer)+'\n'+dump(base[0])+'\n'
 if name=='truncated-tail':journal=dump(base[0])+'\n'+ '{"job_id":'
 if name=='unicode-line-break':journal=dump(dict(base[0],note='分隔\u2028字元'))+'\n'
 skipped=[]
 for number,line in enumerate((journal or '').splitlines(),1):
  try:json.loads(line)
  except json.JSONDecodeError:skipped.append(dict(line=number,sha256=hashlib.sha256(line.encode()).hexdigest()))
 with tempfile.TemporaryDirectory() as d:
  directory=Path(d)/'openai';rdir=directory/'remarks/per-option';rdir.mkdir(parents=True)
  (rdir/'results.json').write_text(dump(records))
  if journal is not None:(rdir/'results.jsonl').write_text(journal)
  args=SimpleNamespace(remark_method='per-option',method='choice',remark_model='synthetic-remark-model',mode='openai',retry_errors=False,responses_workers=1)
  def no_http(*args,**kwargs):raise AssertionError('HTTP forbidden in oracle')
  cli.REMARK_METHODS['per-option'].post_request=no_http
  with contextlib.redirect_stdout(io.StringIO()):expected=cli.run_remarks(args,prepared,decisions,directory,None,stop=True)
 scenarios.append(dict(name=name,remarks=records,journal=journal,expected=expected,skipped=skipped))
a.output.write_text(json.dumps(dict(baseline_commit=commit,source_sha256=hashlib.sha256((source/'expertise_check.py').read_bytes()).hexdigest(),fixture_hashes={n:hashlib.sha256((a.fixtures/n).read_bytes()).hexdigest() for n in ['python-source.json','python-decisions.json','python-remarks.json']},scenarios=scenarios),ensure_ascii=False,indent=2)+'\n')
print(f'{len(scenarios)} native journal/aggregate scenarios; HTTP prohibited')
