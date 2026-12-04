"""Generate synthetic replay evidence using the pinned Python implementation; no DB/HTTP."""
import argparse, copy, hashlib, itertools, json, subprocess, sys
from pathlib import Path
parser = argparse.ArgumentParser()
parser.add_argument('--baseline', type=Path, required=True)
parser.add_argument('--output', type=Path, required=True)
a = parser.parse_args()
commit = subprocess.check_output(['git', '-C', str(a.baseline), 'rev-parse', 'HEAD'], text=True).strip()
if not commit.startswith('096546cfc'):
    raise SystemExit('Expected pinned Python commit 096546cfc')
source = a.baseline / 'Scripts/ExpertiseCheck'
tracked = subprocess.check_output(['git','-C',str(a.baseline),'status','--porcelain','--','Scripts/ExpertiseCheck'],text=True)
if tracked.strip(): raise SystemExit('Python baseline must be clean')
sys.path.insert(0, str(source))
from expertise import length_check, decision, remarks, remark_methods, dataset
from expertise.predicate import PredicateMethod
from expertise.classification import RULES
cases=[]
def add(group, name, inputs, operation):
    try: expected={'value':operation()}
    except (decision.DecisionError, ValueError) as e: expected={'error':str(e)}
    cases.append(dict(group=group, name=name, input=inputs, expected=expected))
for i,text in enumerate(['',None,'中'*35,'中'*35+'A','A'*70,'A'*71,'Zaz09 ，','机器學習','😀'*35,'😀'*35+'A','e\u0301'*24,'\t A\n','Ａ'*36]):
    add('length',f'length-{i}',{'text':text},lambda: length_check.check_length({'current_text':text}))
for status,code in itertools.product(['ok','error','refusal'],['A','D','REVIEW']):
    for text in ['短文','中'*36]:
        result=dict(status=status,code=code,probability=0.9 if status=='ok' else None,confidence=0.8,note='合成固定說明')
        add('merge',f'{status}-{code}-{len(text)}',dict(text=text,result=result),lambda:length_check.merge_length_result(result,length_check.check_length({'current_text':text})))
result=dict(status='ok',code='',codes=['A','D','K','Ｉ'],probabilities={'A':0.2,'D':0.9,'Ｉ':0.85},note='合成多選',needs_review=True)
add('merge','multi',dict(text='中'*36,result=result),lambda:length_check.merge_length_result(result,length_check.check_length({'current_text':'中'*36})))
row=dict(case_id='synthetic-001',previous='研究甲與研究乙',current_text='研究甲研究乙',teacher_name='合成姓名',teacher_source_id='SYNTHETIC-ID',university='合成學校')
options={'A':'無誤','D':'錯字','Ｉ':'標點'}
for probs in itertools.product([0.2,0.5,0.8], repeat=4):
    method=PredicateMethod(0.8); payload=method.make_request(row,'合成準則',options)
    raw={'answers':[dict(type='predicate',name=q['name'],probability=p) for q,p in zip(payload['questions'],probs)]}
    add('predicate','-'.join(map(str,probs)),dict(threshold=0.8,payload=payload,raw=raw),lambda:method.parse_response(raw,payload))
for threshold in [0.5,0.5001,1,1.1,True]:
    add('threshold',str(threshold),dict(threshold=threshold),lambda:PredicateMethod(threshold).settings)
method=PredicateMethod(); payload=method.make_request(row,'合成準則',options)
for variant in ['refusal','wrong-order','invalid-probability','boolean-probability','missing-answer']:
    raw=method.mock_response(payload,row)
    if variant=='refusal': raw['answers'][1]={'type':'refusal','name':payload['questions'][1]['name']}
    if variant=='wrong-order': raw['answers'].reverse()
    if variant=='invalid-probability': raw['answers'][0]['probability']=1.1
    if variant=='boolean-probability': raw['answers'][0]['probability']=True
    if variant=='missing-answer': raw['answers'].pop()
    add('predicate',variant,dict(threshold=0.8,payload=payload,raw=raw),lambda:method.parse_response(raw,payload))
payload=decision.make_request(row,'合成準則',options)
for variant in ['ok','refusal','unknown','duplicate','wrong-name','bad-sum','boolean-probability']:
    raw=decision.mock_response(payload,row)
    if variant=='refusal': raw['answers'][0]={'type':'refusal','name':row['case_id']}
    if variant=='unknown': raw['answers'][0]['choice']='UNKNOWN'
    if variant=='duplicate': raw['answers'][0]['probabilities'].append(raw['answers'][0]['probabilities'][0])
    if variant=='wrong-name': raw['answers'][0]['name']='wrong'
    if variant=='bad-sum': raw['answers'][0]['probabilities'][0]['probability']=0.1
    if variant=='boolean-probability': raw['answers'][0]['probabilities'][0]['probability']=True
    add('choice',variant,dict(payload=payload,raw=raw),lambda:decision.parse_response(raw,payload))
for variant in ['ok','changed-quote','spliced-quote','wrong-field','empty-quote','missing-current','needs-review','200-codepoints','201-codepoints','200-nonbmp','empty-note','missing-field','refusal']:
    payload=remarks.make_request(row,dict(status='ok',code='D'),'合成準則',options)
    content=dict(remark='合成備註',category_supported=True,needs_review=False,evidence=[dict(field='current_expertise',quote='研究甲')])
    if variant=='changed-quote': content['evidence'][0]['quote']='不存在'
    if variant=='spliced-quote': content['evidence'][0]['quote']='甲乙'
    if variant=='wrong-field': content['evidence'][0]={'field':'current_expertise','quote':'與'}
    if variant=='empty-quote': content['evidence'][0]['quote']=''
    if variant=='missing-current': content['evidence']=[]
    if variant=='needs-review': content['category_supported']=False
    if variant=='200-codepoints': content['remark']='字'*200
    if variant=='201-codepoints': content['remark']='字'*201
    if variant=='200-nonbmp': content['remark']='😀'*200
    if variant=='empty-note': content['remark']='  '
    if variant=='missing-field': del content['needs_review']
    raw=dict(status='completed',output=[dict(type='message',status='completed',content=[dict(type='output_text',text=dataset.dumps(content))])])
    if variant=='refusal': raw['output'][0]['content']=[dict(type='refusal')]
    add('remark',variant,dict(payload=payload,raw=raw),lambda:remarks.parse_response(raw,payload))
for statuses in itertools.product(['ok','error','pending','refusal'],repeat=2):
    jobs=[dict(job_id='jD',code='D'),dict(job_id='jK',code='K')]
    results={j['job_id']:dict(status=status,note='合成備註',category_supported=status=='ok',needs_review=status!='ok',evidence=[]) for j,status in zip(jobs,statuses) if status!='pending'}
    add('aggregate','-'.join(statuses),dict(case_id='synthetic-001',jobs=jobs,results=results),lambda:remark_methods.PerOptionRemarkMethod().aggregate('synthetic-001',jobs,results))
text='合成姓名：SYNTHETIC-ID 合成學校 研究甲'
add('redact','sensitive-markers',dict(text=text,row=row),lambda:dataset.redact(text,row))
out={'schema_version':1,'baseline_commit':commit,'source_sha256':{str(p.relative_to(a.baseline)):hashlib.sha256(p.read_bytes()).hexdigest() for p in sorted(source.rglob('*.py')) if '__pycache__' not in p.parts},'standards':RULES,'cases':cases}
a.output.parent.mkdir(parents=True,exist_ok=True); a.output.write_text(json.dumps(out,ensure_ascii=False,indent=2)+'\n')
print(f'{len(cases)} synthetic oracle cases written; no DB or API access')
