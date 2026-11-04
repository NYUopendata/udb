"""Replay pinned context projection without DB or HTTP."""
import argparse, hashlib, json, subprocess, sys
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('--baseline',type=Path,required=True);p.add_argument('--output',type=Path,required=True);a=p.parse_args()
commit=subprocess.check_output(['git','-C',str(a.baseline),'rev-parse','HEAD'],text=True).strip()
assert commit.startswith('096546cfc')
assert not subprocess.check_output(['git','-C',str(a.baseline),'status','--porcelain','--','Scripts/ExpertiseCheck'],text=True).strip()
source=a.baseline/'Scripts/ExpertiseCheck';sys.path.insert(0,str(source))
from expertise.classification import without_length_rule
contexts={
 'plain':'A：無誤\nK：超長\n字數規則\nD：錯字\n',
 'markdown':'# A：無誤\n## K: 超長\n字數\n### REVIEW：複核\n',
 'examples':'K：超長\n字數\n判斷範例\n保留例子\n',
 'remarks':'K：超長\n字數\n備註撰寫原則\n保留備註\n',
 'end':'前言\nK：超長\n字數\n',
 'inline':'前言提到K：文字不是標題\nD：規則\n',
 'multiple':'K：第一段\nD：保留D\nK：第二段\nＩ：保留標點\n',
 'crlf':'A：保留\r\n K：超長\r\n細節\r\nD：保留D\r\n',
}
result={'baseline_commit':commit,'source_sha256':hashlib.sha256((source/'expertise/classification.py').read_bytes()).hexdigest(),
        'cases':[{'name':name,'input':value,'expected':without_length_rule(value)} for name,value in contexts.items()]}
a.output.write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n')
print(f'{len(contexts)} synthetic context cases; no DB or HTTP')
