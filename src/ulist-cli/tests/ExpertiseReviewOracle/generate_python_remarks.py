"""Frozen Python remark jobs, requests, signatures and results. No HTTP or SQL."""
import argparse,copy,hashlib,json,subprocess,sys
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('--baseline',type=Path,required=True);p.add_argument('--sources',type=Path,required=True);p.add_argument('--decisions',type=Path,required=True);p.add_argument('--output',type=Path,required=True);a=p.parse_args()
commit=subprocess.check_output(['git','-C',str(a.baseline),'rev-parse','HEAD'],text=True).strip();assert commit=='096546cfc6bd17f29f9f9f1825c03f3f88916daf'
assert not subprocess.check_output(['git','-C',str(a.baseline),'status','--porcelain','--','Scripts/ExpertiseCheck'],text=True).strip()
source=a.baseline/'Scripts/ExpertiseCheck';sys.path.insert(0,str(source))
from expertise.remark_methods import get_remark_method
from expertise.classification import without_length_rule
from expertise.dataset import dumps,digest
from expertise.decision import DecisionError
from expertise.methods import get_method,run_configuration
from expertise.length_check import check_length,merge_length_result
sources=json.loads(a.sources.read_text())['variants'];decisions=json.loads(a.decisions.read_text())['cases'];cases=[]
variants=[(0,'single','A','200'),(0,'single','A','nonbmp'),(0,'per-option','A','76'),(0,'per-option','A','symbol'),
 (3,'per-option','D','valid'),(3,'per-option','K','valid'),(10,'per-option','REVIEW','valid'),(0,'single','A','201'),
 (0,'single','A','quote'),(0,'single','A','unsupported'),(0,'single','A','refusal'),(0,'single','A','incomplete'),
 (0,'single','A','missing-usage'),(3,'per-option','D','missing-current'),(0,'single','A','missing-flag'),(0,'single','A','blank'),(3,'per-option','K','ascii')]
for di,method_name,code,kind in variants:
 decision=copy.deepcopy(decisions[di]);source_pack=copy.deepcopy(sources[decision['source_index']]);prepared=source_pack['prepared'];row=next(x for x in prepared['samples'] if x['case_id']==decision['case_id'])
 if kind=='ascii':
  row['current_text']='AB'+'文'*35
  prepared['source_hash']=digest(dict(operation_id=prepared['operation_id'],rows=[{k:v for k,v in x.items() if k!='case_id'} for x in prepared['samples']]))
  dm=get_method('choice');source_pack['run']['signature']=digest(run_configuration(prepared,'openai',dm))
  standards={k:v for k,v in prepared['standards'].items() if k!='K'}
  decision['request']=dm.make_request(row,without_length_rule(prepared['context']),{k:v for k,v in prepared['options'].items() if k!='K'},standards=standards)
  dr=dm.parse_response(decision['response'],decision['request'],standards=standards);dr.update(response_id=decision['response'].get('id',''),usage=decision['response'].get('usage',{}))
  dr=merge_length_result(dr,check_length(row));dr.update({k:decision['result'][k] for k in ['case_id','mode','method','method_version','executor','elapsed_seconds','timestamp']});decision['result']=dr
 method=get_remark_method(method_name,decision['result']['method']);model='synthetic-remark-model'
 jobs=method.jobs(row,decision['result'],without_length_rule(prepared['context']),prepared['options'],model=model,standards=prepared['standards']);job=next(x for x in jobs if x['code']==code);request=job['payload']
 data=json.loads(request['input'][0]['content']);content=dict(remark='內容可辨識',category_supported=True,needs_review=code=='REVIEW',evidence=[dict(field='current_expertise',quote=data['current_expertise'])])
 if kind in ('200','201','76'):content['remark']='文'*int(kind)
 if kind=='nonbmp':content['remark']='𠀀'*200
 if kind=='symbol':content['remark']='舊符號'+chr(0x1f600)
 if kind=='quote':content['evidence'][0]['quote']='不存在的引用'
 if kind=='unsupported':content.update(category_supported=False,needs_review=False)
 if kind=='missing-current':content['evidence']=[dict(field='previous_expertise',quote=data['previous_expertise'])]
 if kind=='missing-flag':content.pop('needs_review')
 if kind=='blank':content['remark']='\x1c'
 raw=dict(id='synthetic-remark-response',status='completed',usage={'input_tokens':10,'output_tokens':5},output=[dict(type='message',status='completed',content=[dict(type='output_text',text=dumps(content))])])
 if kind=='refusal':raw['output'][0]['content']=[dict(type='refusal')]
 if kind=='incomplete':raw['status']='incomplete'
 if kind=='missing-usage':raw.pop('usage')
 try:
  result=method.parse_response(raw,request);result.update(response_id=raw.get('id',''),usage=raw.get('usage',{}))
 except DecisionError as exc:result=dict(status='error',note=str(exc),category_supported=None,needs_review=True,evidence=[])
 signature=digest(request if method_name=='single' else dict(payload=request,method=method_name,version=1))
 result.update(case_id=row['case_id'],job_id=job['job_id'],code=code,method=method_name,method_version=1,request_signature=signature,mode='openai',executor='OpenAI/Responses/'+model,elapsed_seconds=.125,timestamp='2026-11-04T00:02:00+00:00')
 case=dict(name=f'{method_name}-{code}-{kind}',decision_index=di,request=request,response=raw,result=result)
 if kind=='ascii':case.update(inline_source=source_pack,inline_decision=decision)
 cases.append(case)
a.output.write_text(json.dumps(dict(baseline_commit=commit,sources_sha256=hashlib.sha256(a.sources.read_bytes()).hexdigest(),decisions_sha256=hashlib.sha256(a.decisions.read_bytes()).hexdigest(),source_hashes={name:hashlib.sha256((source/name).read_bytes()).hexdigest() for name in ['expertise/remarks.py','expertise/remark_methods.py']},cases=cases),ensure_ascii=False,indent=2)+'\n')
print(f'{len(cases)} native remark job/signature/result cases')
