"""Frozen Python production prepare and run signatures, synthetic source, no DB/HTTP."""
import argparse,contextlib,copy,hashlib,io,json,math,random,struct,subprocess,sys,tempfile
from pathlib import Path
from types import SimpleNamespace
p=argparse.ArgumentParser();p.add_argument('--baseline',type=Path,required=True);p.add_argument('--output',type=Path,required=True);a=p.parse_args()
commit=subprocess.check_output(['git','-C',str(a.baseline),'rev-parse','HEAD'],text=True).strip()
assert commit=='096546cfc6bd17f29f9f9f1825c03f3f88916daf'
assert not subprocess.check_output(['git','-C',str(a.baseline),'status','--porcelain','--','Scripts/ExpertiseCheck'],text=True).strip()
source=a.baseline/'Scripts/ExpertiseCheck';sys.path.insert(0,str(source))
import expertise_check as cli
from expertise.dataset import digest,dumps
from expertise.methods import get_method,run_configuration
rows=[dict(qc_key='qc1',teacher_key='teacher1',year=115,university_id='001',university='合成學校',unit='合成單位',teacher_name='合成姓名',previous='舊專長\\\"\t\n𠀀',current_text='量子𠀀研究',import_type='FIRST',provider='HEDB',batch_id='batch1',target_table='SYS_B_TEACHER'),
      dict(qc_key='qc2',teacher_key='teacher2',year=115,university_id='002',university='測試學校',unit='測試單位',teacher_name='測試姓名',previous='原研究',current_text='文'*36,import_type='WRONG',provider='TVEDB',batch_id='batch2',target_table='SYS_B_TEACHER_WRONG')]
options=[dict(code=c,name=n,kind='SKILL_ERROR_CODE',active='Y') for c,n in [('A','填報資料無誤'),('D','錯字'),('K','超過35個字')]]
variants=[]
with tempfile.TemporaryDirectory() as temp:
 for index,(kind,method_name,threshold) in enumerate([('batch','choice',None),('batch','predicate',.8),('batch','predicate',1.0),('operation','choice',None),('batch','choice',None),('batch','choice',None)]):
  data=copy.deepcopy(rows)
  if index==4:data[0]["current_text"]=None
  if index==5:data[0]["current_text"]="文"*201
  if kind=='operation':
   for i,row in enumerate(data):
    for key in ['provider','batch_id','target_table']:row.pop(key)
    row.update(source_row_id='row'+str(i+1),pair_id='pair'+str(i+1),current_period_key='period115')
  raw=dict(target_year=115,rows=data,options=options)
  if kind=='batch':raw['batch_ids']=['batch1','batch2']
  else:raw['operation']={'operation_id':'synthetic-operation'}
  cli.extract_batches=lambda *args,**kwargs:copy.deepcopy(raw)
  cli.extract_operation=lambda *args,**kwargs:copy.deepcopy(raw)
  output=Path(temp)/str(index)
  args=SimpleNamespace(output=output,batches=raw.get('batch_ids'),year=115,expected_count=2,config=None,operation=None if kind=='batch' else 'synthetic-operation')
  with contextlib.redirect_stdout(io.StringIO()):assert cli.prepare_production_command(args)==0
  prepared=json.loads((output/'prepared.json').read_text());method=get_method(method_name,threshold)
  # Same native functions used by run_command to write run.json; deliberately no API invocation.
  run=dict(signature=digest(run_configuration(prepared,'openai',method)),mode='openai',model=method.model,method=method.name,
           method_version=method.version,settings=getattr(method,'settings',{}),started_at='2026-11-04T00:00:00+00:00')
  variants.append(dict(name=f'{kind}-{method_name}-{threshold}-{index}',prepared=prepared,run=run,
                       rules_hash=digest({k:prepared[k] for k in ['context','context_version','options','standards']})))
values=[{'𠀀':'非BMP','\ue000':'BMP','text':'<>/&\u2028\u2029\x00\b\f\n\r\t\\"'},
        [0,-0.0,1,1.0,1e-7,1e-4,1e15,1e16,1e20,1e21,-1e-5,.8,.5000000000000001,1.2345678901234567,2.2250738585072014e-308,5e-324],
        {'large':10**40,'negative':-(10**30),'nil':None,'bool':True}]
rng=random.Random(115)
floats=[]
while len(floats)<128:
 value=struct.unpack("!d",rng.getrandbits(64).to_bytes(8,"big"))[0]
 if math.isfinite(value):floats.append(value)
values.append(floats)
result=dict(baseline_commit=commit,source_hashes={name:hashlib.sha256((source/name).read_bytes()).hexdigest() for name in ['expertise_check.py','expertise/methods.py','expertise/dataset.py']},
            variants=variants,canonical=[dict(value=value,text=dumps(value),sha256=digest(value)) for value in values])
a.output.write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n')
print(f'{len(variants)} native production source/signature cases; {len(values)} Python canonical JSON cases')
