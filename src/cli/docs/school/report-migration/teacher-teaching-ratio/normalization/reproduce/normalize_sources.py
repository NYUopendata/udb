import hashlib,json,subprocess,sys
from pathlib import Path
repo=Path(sys.argv[1]).resolve(); out=Path(sys.argv[2]).resolve();out.mkdir(parents=True,exist_ok=True)
facts=json.loads((repo/'src/cli/docs/school/report-migration/teacher-teaching-ratio/source-audit-2026-10-06.json').read_text());profiles=[]
for name,index in [('technical_raw',0),('higher_raw_113_2',3),('higher_raw_114_1',4),('technical_base',2),('technical_correction',1),('higher_113_2',6),('higher_114_1',7)]:
 source=Path(facts[index]['path']);assert hashlib.sha256(source.read_bytes()).hexdigest()==facts[index]['sha256']
 command=[sys.executable,str(repo/'src/cli/tools/excel/normalize_excel.py'),'--source',str(source),'--config',str(repo/'src/cli/config/school-normalization.headers.json'),'--out',str(out/name)]
 p=subprocess.run(command,capture_output=True,text=True,cwd=repo);(out/(name+'.log')).write_text(p.stdout+p.stderr);(out/(name+'.command.json')).write_text(json.dumps({'cwd':str(repo),'argv':command,'exit':p.returncode},ensure_ascii=False,indent=2));assert p.returncode==0,(name,p.stdout,p.stderr)
 b=json.loads(p.stdout);manifest=Path(b['succeeded'][0]['manifestPath']);m=json.loads(manifest.read_text());profiles.append({'profile':name,'manifestPath':str(manifest),'sourceRows':len(m['sourceWorksheetLedger']['dataRows']),'retained':m['dataRowCount'],'physicalCells':m['sourceWorksheetLedger']['physicalCellCount']});print(profiles[-1],flush=True)
(out/'profiles.json').write_text(json.dumps(profiles,ensure_ascii=False,indent=2)+'\n')
assert sum(x['sourceRows'] for x in profiles)==746
assert sum(x['retained'] for x in profiles)==596
assert sum(x['physicalCells'] for x in profiles)==13754
