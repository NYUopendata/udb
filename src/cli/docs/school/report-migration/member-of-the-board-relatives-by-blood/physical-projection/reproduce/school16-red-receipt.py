from pathlib import Path
import json,hashlib,shutil
from xml.etree import ElementTree as ET
r=Path.cwd();d=r/'src/cli/.local/school16-normalization/red';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
old=json.loads((r/'src/cli/.local/school15-normalization/red/receipt.json').read_text());paths=[p.replace('ForeignLanguageTeacherAndStudent','MemberOfTheBoardRelativesByBlood').replace('foreign-language-teacher-and-student','member-of-the-board-relatives-by-blood') for p in old['sourceSnapshots']];paths += ['src/cli/config/school-board-relatives-114-normalization.headers.json','src/cli/tests/python/test_physical_projection_grouped_int32.py']

snap={}
for path in paths:
 p=r/path;target=d/'source-snapshot'/path;target.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(p,target);snap[path]={'sha256':sha(p),'snapshot':str(target.relative_to(r))}
ns={'t':'http://microsoft.com/schemas/VisualStudio/TeamTest/2010'};trx=ET.parse(d/'red.trx');cases=[]
for c in trx.findall('.//t:UnitTestResult',ns):
 cases.append({'id':c.get('testName'),'outcome':c.get('outcome'),'message':c.findtext('.//t:Message','',ns),'stack':c.findtext('.//t:StackTrace','',ns)})
assert len(cases)==26 and all(c['outcome']=='Failed' and ('Assert.' in c['stack'] or 'NormalizedTests' in c['stack']) for c in cases)
px=ET.parse(d/'python.xml');pc=[{'id':c.get('classname')+'.'+c.get('name'),'failure':c.find('failure').get('message') if c.find('failure') is not None else None} for c in px.findall('.//testcase')];assert len(pc)==16 and all(c['failure'] is not None for c in pc);assert not px.findall('.//error')
j={'cwd':str(r),'runner':'sh src/cli/.local/school16-normalization/red/run.sh','classification':'26 actual C# assertion failures; 16 Python assertion failures for opt-in grouped Int32; no runtime fill','exitCodes':{p.name:p.read_text().strip() for p in d.glob('*.exit')},'cases':cases,'pythonCases':pc,'sourceSnapshots':snap,'files':{str(p.relative_to(r)):sha(p) for p in d.rglob('*') if p.is_file() and p.name!='receipt.json'}}
(d/'receipt.json').write_text(json.dumps(j,ensure_ascii=False,indent=2)+'\n');print(len(snap),'snapshots',sha(d/'receipt.json'))
