from pathlib import Path
from types import SimpleNamespace
import sys,json,hashlib,openpyxl
r=Path.cwd();sys.path.insert(0,str(r/'src/cli/tools/acceptance'));from school_sird_assistances_acceptance import LocalSql,save,sha
b=r/'src/cli/.local/school11-normalization';out=b/'db-baseline';out.mkdir(exist_ok=False);args=SimpleNamespace(output=out,settings=r/'src/cli/.local/school10-normalization/appsettings.isolated.local.json',endpoint='127.0.0.1,14382',database='IPWEB_SCHOOL1011_SCHOOL10_FIXED_20261006',container='udb-acceptance-school1011-correction-20261006');sql=LocalSql(args);assert sql.container=='9162c26e934a2f34f50a69086be98a8269feb0c116397a05782155ef7ca53e56';state=sql.state();state['identity']=sql.execute("SELECT CONVERT(bigint,last_value) v FROM sys.identity_columns WHERE object_id=OBJECT_ID('dbo.SIRD_ASSISTANCES_FOR_STUDENT') FOR JSON PATH",True)[0]['v'];assert len(state['rows'])==281 and state['sequence']==281 and state['identity']==707;save(out/'state.json',state)
refs=sql.execute('SELECT * FROM SYS_B_UNIVERSITY ORDER BY UNIVERSITY_ID FOR JSON PATH,INCLUDE_NULL_VALUES',True);save(out/'university-reference.json',refs);save(out/'master-reference.json',sql.execute('SELECT * FROM SYS_RPT_MST ORDER BY RPT_MST_KEY FOR JSON PATH,INCLUDE_NULL_VALUES',True))
facts=json.loads((r/'src/cli/docs/school/report-migration/sird-assistances-for-student/source-facts-2026-10-06.json').read_text());codes={}
for i in [1,4]:
 f=facts[i];w=openpyxl.load_workbook(f['path'],data_only=False);s=w[f['sheet']];rows=list(s.values);headers=rows[0]
 for row in rows[1:]:codes[str(row[headers.index('學校代碼')]).zfill(4)]=str(row[headers.index('學校名稱')])
 w.close()
existing={x['UNIVERSITY_ID'] for x in refs};missing={k:v for k,v in codes.items() if k not in existing};print('missing',missing)
render=b/'db-render';render.mkdir();save(render/'missing-universities.json',missing);save(render/'scope.json',dict(endpoint=args.endpoint,database=args.database,containerId=sql.container,sourceSHA256=[facts[i]['sha256'] for i in [1,4]],baselineSHA256=sha(out/'state.json'),missingUniversities=missing));print('reference columns',list(refs[0]))
