from pathlib import Path
import json,hashlib,shutil
from xml.etree import ElementTree as ET
r=Path.cwd();d=r/'src/cli/.local/school14-normalization/red';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
old=json.loads((r/'src/cli/.local/school13-normalization/red/receipt.json').read_text());paths=[p.replace('SirdDirectorAndSupervisorList','SirdOpenDataWebsiteList').replace('sird-director-and-supervisor-list','sird-opendata-website-list') for p in old['sourceSnapshots'] if not p.endswith('LegacyDate.cs')];paths += ['src/cli/src/IPWeb.AccountingImport.Cli/School/SirdOpenDataWebsiteListExcelReportExporter.cs','src/cli/src/IPWeb.AccountingImport.Cli/School/SirdOpenDataWebsiteListHttpUrlChecker.cs']
snap={}
for path in paths:
 p=r/path;target=d/'source-snapshot'/path;target.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(p,target);snap[path]={'sha256':sha(p),'snapshot':str(target.relative_to(r))}
ns={'t':'http://microsoft.com/schemas/VisualStudio/TeamTest/2010'};trx=ET.parse(d/'red.trx');cases=[]
for c in trx.findall('.//t:UnitTestResult',ns):
 cases.append({'id':c.get('testName'),'outcome':c.get('outcome'),'message':c.findtext('.//t:Message','',ns),'stack':c.findtext('.//t:StackTrace','',ns)})
assert len(cases)==31 and all(c['outcome']=='Failed' and ('Assert.' in c['stack'] or 'NormalizedTests' in c['stack']) for c in cases)
px=ET.parse(d/'python.xml');pc=[{'id':c.get('classname')+'.'+c.get('name'),'failure':c.find('failure').get('message') if c.find('failure') is not None else None} for c in px.findall('.//testcase')];assert len(pc)==10 and all(c['failure'] is None for c in pc);assert not px.findall('.//error')
j={'cwd':str(r),'runner':'sh src/cli/.local/school14-normalization/red/run.sh','classification':'31 actual C# assertion failures; 10 existing Python text-only controls PASS; DTO report-passthrough shape stub only; no runtime fill','exitCodes':{p.name:p.read_text().strip() for p in d.glob('*.exit')},'cases':cases,'pythonCases':pc,'sourceSnapshots':snap,'files':{str(p.relative_to(r)):sha(p) for p in d.rglob('*') if p.is_file() and p.name!='receipt.json'}}
(d/'receipt.json').write_text(json.dumps(j,ensure_ascii=False,indent=2)+'\n');print(len(snap),'snapshots',sha(d/'receipt.json'))
