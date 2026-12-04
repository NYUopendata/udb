"""Native Python decision/request/result oracle; fixed responses, no API or SQL."""
import argparse,copy,hashlib,json,subprocess,sys
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('--baseline',type=Path,required=True);p.add_argument('--sources',type=Path,required=True);p.add_argument('--output',type=Path,required=True);a=p.parse_args()
commit=subprocess.check_output(['git','-C',str(a.baseline),'rev-parse','HEAD'],text=True).strip();assert commit=='096546cfc6bd17f29f9f9f1825c03f3f88916daf'
assert not subprocess.check_output(['git','-C',str(a.baseline),'status','--porcelain','--','Scripts/ExpertiseCheck'],text=True).strip()
source=a.baseline/'Scripts/ExpertiseCheck';sys.path.insert(0,str(source))
from expertise.methods import get_method
from expertise.classification import without_length_rule
from expertise.length_check import check_length,merge_length_result
from expertise.decision import DecisionError
sources=json.loads(a.sources.read_text())['variants'];cases=[]
variants=[(0,0,'A'),(0,0,'D'),(0,1,'A'),(0,1,'D'),(0,0,'refusal'),(0,1,'refusal'),(0,0,'invalid'),(0,1,'invalid'),(1,0,'A'),(1,1,'D'),(1,0,'uncertain'),(1,0,'refusal'),(0,0,'missing-usage')]
for index,row_index,kind in variants:
 prepared=sources[index]['prepared'];run=sources[index]['run'];row=prepared['samples'][row_index]
 method=get_method(run['method'],run['settings'].get('threshold'));standards={c:v for c,v in prepared['standards'].items() if c!='K'}
 request=method.make_request(row,without_length_rule(prepared['context']),{c:v for c,v in prepared['options'].items() if c!='K'},standards=standards)
 raw=dict(id='synthetic-response',usage={'input_tokens':10,'output_tokens':5})
 if method.name=='choice':
  selected='A' if kind=='missing-usage' else kind
  q=request['questions'][0]
  raw['answers']=[dict(name=q['name'],type='choice',choice=selected,confidence=.9,probabilities=[dict(value=c['value'],probability=1.0 if c['value']==selected else 0.0) for c in q['choices']])]
  if kind=='refusal':raw['answers']=[dict(name=q['name'],type='refusal')]
 else:
  raw['answers']=[dict(name=q['name'],type='predicate',probability=.95 if q['name'].rsplit('__',1)[1]==kind else .05) for q in request['questions']]
  if kind=='uncertain':raw['answers'][1]['probability']=.5
  if kind=='refusal':raw['answers'][1]=dict(name=request['questions'][1]['name'],type='refusal')
 if kind=='invalid':raw['answers']=[]
 if kind=='missing-usage':raw.pop('usage')
 try:
  result=method.parse_response(raw,request,standards=standards);result.update(response_id=raw.get('id',''),usage=raw.get('usage',{}))
 except DecisionError as exc:result=dict(status='error',code='',probability=None,confidence=None,note=str(exc))
 result=merge_length_result(result,check_length(row))
 result.update(executor='OpenAI/'+method.model,case_id=row['case_id'],mode='openai',method=method.name,method_version=method.version,elapsed_seconds=.125,timestamp='2026-11-04T00:01:00+00:00')
 cases.append(dict(name=f'{method.name}-{row_index}-{kind}',source_index=index,case_id=row['case_id'],request=request,response=raw,result=result,expected_codes=result.get('codes',[result['code']] if result.get('code') else [])))
a.output.write_text(json.dumps(dict(baseline_commit=commit,sources_sha256=hashlib.sha256(a.sources.read_bytes()).hexdigest(),source_hashes={name:hashlib.sha256((source/name).read_bytes()).hexdigest() for name in ['expertise/decision.py','expertise/predicate.py','expertise/length_check.py','expertise/methods.py']},cases=cases),ensure_ascii=False,indent=2)+'\n')
print(f'{len(cases)} native decision/request/result cases')
