from pathlib import Path
import json,subprocess,sys,hashlib
from openpyxl import Workbook,load_workbook
r=Path('/home/cys/core/projects/udb-school');out=r/'src/cli/.local/school10-normalization/db-render';out.mkdir(exist_ok=False)
facts=json.loads((r/'src/cli/docs/school/report-migration/sird-assistances-for-student/source-facts-2026-10-06.json').read_text());codes=set()
for i in [0,3]:
 w=load_workbook(facts[i]['path'],read_only=True,data_only=False);rows=iter(w['工作表1'].values);headers=list(next(rows));codes.update(str(row[headers.index('學校代碼')]).strip().zfill(4) for row in rows);w.close()
assert '9999' not in codes;codes.add('9999')
ref=out/'simulated-reference';ref.mkdir();w=Workbook();s=w.active;s.title='學校清單';s.append(['序號','設立別','學校類型','學校代碼','學校名稱'])
for i,c in enumerate(sorted(codes),1):s.append([i,'公立','一般大學',c,'模擬校'+c])
w.save(ref/'simulated-schools.xlsx');w.close()
db='IPWEB_SCHOOL1011_SCHOOL10_FIXED_20261006';cmd=[sys.executable,str(r/'src/cli/tools/acceptance/bootstrap_acceptance_db.py'),'render','--output-dir',str(out),'--database',db,'--university-source-dir',str(ref),'--period','113/1=RPTMST1131','--target-table','SIRD_ASSISTANCES_FOR_STUDENT'];p=subprocess.run(cmd,capture_output=True,text=True,cwd=r);(out/'render.log').write_text(p.stdout+p.stderr);assert p.returncode==0
p=out/'02-slice-target-schema.sql';s=p.read_text();assert '[RPT_SEQ] INT NOT NULL' in s;s=s.replace('[RPT_SEQ] INT NOT NULL','[RPT_SEQ] INT IDENTITY(1,1) NOT NULL');s+='\nALTER TABLE dbo.SIRD_ASSISTANCES_FOR_STUDENT ADD CONSTRAINT UK_SIRD_ASSISTANCES_FORMAL UNIQUE(DATA_SOURCE,RPT_MST_KEY,UNIVERSITY_KEY,MEASURES_KIND,GENDER);\n';p.write_text(s)
# New-database-only materialization: no reset/drop/delete SQL is retained.
import re
(out/'04-reset-target-tables.sql').unlink()
(out/'00-create-database.sql').write_text("IF DB_ID(N'"+db+"') IS NOT NULL THROW 51000, 'New isolated database already exists', 1;\nCREATE DATABASE ["+db+"] COLLATE Chinese_Taiwan_Stroke_CI_AS;\nGO\n")
for script in out.glob('*.sql'):
 text=script.read_text().replace('$(DB_NAME)',db)
 text=re.sub(r"IF OBJECT_ID\(.*?\nBEGIN\n    DROP TABLE .*?\nEND;\nGO\n",'',text,flags=re.S)
 text=re.sub(r'^DELETE FROM .*?;\n','',text,flags=re.M)
 script.write_text(text)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest();p=out/'bootstrap-summary.json';summary=json.loads(p.read_text());summary['artifacts'].pop('04-reset-target-tables.sql',None);
for name in list(summary['artifacts']):
 if (out/name).is_file():summary['artifacts'][name]['sha256']=sha(out/name)
summary['formalShape']=dict(identity='1,1',uniqueColumns=['DATA_SOURCE','RPT_MST_KEY','UNIVERSITY_KEY','MEASURES_KIND','GENDER'],authority='existing_readonly_formal_snapshot',references='SIMULATED_SOURCE_DERIVED',syntheticMixedSchool='9999');p.write_text(json.dumps(summary,indent=2)+'\n')
(out/'scope.json').write_text(json.dumps(dict(endpoint='127.0.0.1,14382',database=db,oldDatabase='IPWEB_SCHOOL1011_CORRECTION_20261006',containerId='9162c26e934a2f34f50a69086be98a8269feb0c116397a05782155ef7ca53e56',sourceSHA256=[facts[i]['sha256'] for i in [0,3]],files={p.name:sha(p) for p in out.glob('*.sql')},sqlApplied=False),indent=2)+'\n');print((out/'scope.json').read_text())
