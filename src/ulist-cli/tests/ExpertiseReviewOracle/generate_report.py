"""Pinned production report oracle, synthetic data, no DB or HTTP."""
import argparse,copy,hashlib,json,subprocess,sys,tempfile
from pathlib import Path
from openpyxl import load_workbook
p=argparse.ArgumentParser();p.add_argument('--baseline',type=Path,required=True);p.add_argument('--output',type=Path,required=True);a=p.parse_args()
commit=subprocess.check_output(['git','-C',str(a.baseline),'rev-parse','HEAD'],text=True).strip()
assert commit=='096546cfc6bd17f29f9f9f1825c03f3f88916daf'
assert not subprocess.check_output(['git','-C',str(a.baseline),'status','--porcelain','--','Scripts/ExpertiseCheck'],text=True).strip()
source=a.baseline/'Scripts/ExpertiseCheck';sys.path.insert(0,str(source));from expertise.report import export_production
row=dict(case_id='case-000001',year=115,university='合成學校',university_id='001',unit='測試系',teacher_name='合成姓名',previous='舊專長',current_text='新專長')
options={'A':'正確無誤','D':'錯字','K':'過長'}
base=dict(status='ok',codes=['A'],probability=.9)
remark=dict(status='ok',note='專長明確',category_supported=True,needs_review=False,evidence=[dict(field='current_expertise',quote='新專長')])
cases=[]
def add(name,result=None,note=None,change=None):cases.append(dict(name=name,row=dict(row,**(change or {})),result=result,remark=note))
add('pending');add('choice',base,remark)
add('predicate',dict(base,codes=['D','REVIEW'],probabilities={'A':.1,'D':.85,'REVIEW':.7}),dict(remark,needs_review=True))
add('length',dict(base,codes=['D','K'],probability=None,probabilities={'D':.9},length_check={'exceeded':True,'reporting_length':36}),remark,dict(current_text='文'*36))
add('refusal',dict(status='refusal',codes=[]));add('error',dict(status='error',codes=[]))
add('remark-pending',base);add('remark-error',base,dict(remark,status='error'))
add('remark-refusal',base,dict(remark,status='refusal'))
add('unsupported',base,dict(remark,category_supported=False,needs_review=True))
add('unknown-support',base,dict(remark,category_supported=None,needs_review=False))
add('formula',base,dict(remark,note='=1+1'),dict(unit='=HYPERLINK("https://invalid")',previous='+SUM(1,2)',current_text='@文字'))
add('quote-field',base,dict(remark,evidence=[dict(field='previous_expertise',quote='舊專長'),dict(field='current_expertise',quote='新專長',code='A')]))
with tempfile.TemporaryDirectory() as d:
 for case in cases:
  output=Path(d)/'report.xlsx';prepared=dict(samples=[case['row']],year=115,operation_id=None,batch_ids=['batch'],options=options)
  result=[] if case['result'] is None else [dict(case['result'],case_id=row['case_id'])]
  remarks=[] if case['remark'] is None else [dict(case['remark'],case_id=row['case_id'])]
  export_production(prepared,result,'openai',output,remarks=remarks)
  wb=load_workbook(output);ws=wb['正式檢核']
  case['expected']=[str(x.value) if x.value is not None else '' for x in ws[3]]
  case['yellow']=ws['A3'].fill.fgColor.rgb=='00FFF2CC'
  headers=[c.value for c in ws[2]];wb.close()
a.output.write_text(json.dumps(dict(baseline_commit=commit,source_sha256=hashlib.sha256((source/'expertise/report.py').read_bytes()).hexdigest(),headers=headers,options=options,cases=cases),ensure_ascii=False,indent=2)+'\n')
print(f'{len(cases)} production report oracle cases')
