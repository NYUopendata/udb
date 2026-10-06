from pathlib import Path
import json,subprocess
r=Path.cwd();b=r/'src/cli/.local/school16-normalization';facts=json.loads((r/'src/cli/docs/school/report-migration/member-of-the-board-relatives-by-blood/source-facts-2026-10-06.json').read_text());print(list(facts));commands=[]
for profile,x in zip(['hedb113','mixed114'],facts['profiles']):
 config='school-normalization.headers.json';mapping_id='school-member-of-the-board-relatives-by-blood-'+('hedb-113' if profile=='hedb113' else 'mixed-114');args=['/tmp/udb-school12-relocate-venv/bin/python','src/cli/tools/excel/normalize_excel.py','--source',x['path'],'--config','src/cli/config/'+config,'--mapping-id',mapping_id,'--out',str(b/'normalized'/profile)];p=subprocess.run(args,capture_output=True,text=True);(b/(profile+'-normalize.log')).write_text(p.stdout+p.stderr);commands.append({'argv':args,'exit':p.returncode,'cwd':str(r)});assert p.returncode==0
(b/'normalize-commands.json').write_text(json.dumps(commands,ensure_ascii=False,indent=2)+'\n')
