from pathlib import Path
import json,subprocess
r=Path.cwd();b=r/'src/cli/.local/school15-normalization';f=json.loads((r/'src/cli/docs/school/report-migration/foreign-language-teacher-and-student/source-facts-2026-10-06.json').read_text())['inventory'];f=[x for x in f if x['selected']];commands=[]
for profile,x in zip(['tvedb','hedb'],f):
 args=['/tmp/udb-school12-relocate-venv/bin/python','src/cli/tools/excel/normalize_excel.py','--source',x['path'],'--config','src/cli/config/school-normalization.headers.json','--out',str(b/'normalized'/profile)];p=subprocess.run(args,capture_output=True,text=True);(b/(profile+'-normalize.log')).write_text(p.stdout+p.stderr);commands.append({'argv':args,'exit':p.returncode,'cwd':str(r)});assert p.returncode==0
(b/'normalize-commands.json').write_text(json.dumps(commands,ensure_ascii=False,indent=2)+'\n')
