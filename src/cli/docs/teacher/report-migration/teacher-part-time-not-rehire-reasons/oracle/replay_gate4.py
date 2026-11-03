"""教16 Gate4：獨立原件 oracle、JSON、隔離 SQL 交易情境。"""
import csv
import hashlib
import json
import os
import re
import subprocess
from collections import Counter
from pathlib import Path
from openpyxl import load_workbook
from bootstrap_gate4 import ROOT, FLAT, TABLE, ALLOWED, isolated, digest

DOC=ROOT/'src/cli/docs/teacher/report-migration/teacher-part-time-not-rehire-reasons'
LOCAL=Path('/tmp/udb-teacher16-gate4'); LOCAL.mkdir(exist_ok=True)
DB={x:f'IPWEB_TEACHER16_{x}_20261012' for x in ('MAIN','YBOOT','PARTIAL','DIFF','OLDKEY','FAULT','SOURCE')}
KEY=('serial_number','year','data_source','university_key','reasons')

def refs(database):
    assert database in ALLOWED
    db=isolated(database); q=db.cursor(as_dict=True)
    q.execute("SELECT UNIVERSITY_ID,UNIVERSITY_KEY FROM dbo.SYS_B_UNIVERSITY WHERE ACTIVE='Y' AND IS_OLD='N'")
    rows=q.fetchall(); db.close()
    lookup={r['UNIVERSITY_ID']:r['UNIVERSITY_KEY'] for r in rows}
    assert len(lookup)==147
    assert lookup['0007']=='00001820B2E6'
    return lookup

def oracle(database):
    school=refs(database)
    ws=load_workbook(FLAT,read_only=True,data_only=True)['工作表1']
    originals=[]; expected=[]
    for n,row in enumerate(ws.iter_rows(min_row=2,max_row=148,max_col=24,values_only=True),2):
        cells=['' if v is None else str(v) for v in row]
        assert len(cells)==24 and cells[0]=='114' and cells[3] in school
        numbers=[int(v) for v in cells[5:]]
        assert all(v>=0 for v in numbers) and numbers[0]==sum(numbers[1:])
        originals.append((n,cells))
        for reason in range(1,19):
            expected.append({'SerialNumber':1,'Year':114,'DataSource':'MOE',
                'UniversityId':cells[3],'UniversityKey':school[cells[3]],
                'Reason':str(reason),'Count':numbers[reason],'Active':'N'})
    assert len(originals)==147 and len(expected)==2646
    assert sum(x['Count'] for x in expected)==9480
    return originals,expected

def scan(database):
    assert database in ALLOWED
    db=isolated(database); q=db.cursor(as_dict=True)
    q.execute(f'SELECT * FROM dbo.[{TABLE}] ORDER BY rpt_seq')
    rows=q.fetchall(); db.close()
    return {'database':database,'count':len(rows),'rowsSha256':digest(rows),
            'activeY':sum(r['active']=='Y' for r in rows),
            'activeN':sum(r['active']=='N' for r in rows),
            'uniqueBusinessKeys':len({tuple(r[k] for k in KEY) for r in rows})},rows

def cli(database,label,target='mssql',overrides=None):
    assert database in ALLOWED
    command=json.loads((DOC/'evidence/gate3-preview.command.json').read_text())
    command[command.index('--target')+1]=target
    error_path=LOCAL/f'{label}.errors.csv'
    command[command.index('--error-output')+1]=str(error_path)
    for flag,value in (overrides or {}).items():
        command[command.index(flag)+1]=str(value)
    item=json.loads(subprocess.check_output(['docker','inspect','udb-acceptance-teacher12-20261012']))[0]
    password=next(x.split('=',1)[1] for x in item['Config']['Env'] if x.startswith('MSSQL_SA_PASSWORD='))
    env=os.environ.copy()
    env['IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING']=(
        f'Server=127.0.0.1,14352;Database={database};User Id=sa;Password={password};Encrypt=False;TrustServerCertificate=True')
    run=subprocess.run(command,cwd=ROOT,env=env,capture_output=True,text=True,timeout=240)
    (LOCAL/f'{label}.stdout.json').write_text(run.stdout)
    (LOCAL/f'{label}.stderr.txt').write_text(run.stderr)
    parsed=json.loads(run.stdout) if run.stdout.strip() else None
    with error_path.open(encoding='utf-8-sig',newline='') as f: issues=list(csv.DictReader(f))
    return {'label':label,'database':database,'exit':run.returncode,
            'stdoutSha256':hashlib.sha256(run.stdout.encode()).hexdigest(),
            'csvSha256':hashlib.sha256(error_path.read_bytes()).hexdigest(),
            'csvRows':len(issues),'transactionStatus':parsed.get('transactionStatus') if parsed else None,
            'totals':parsed.get('totals') if parsed else None,
            'code':parsed.get('code') if parsed else None,
            '_parsed':parsed,'_issues':issues}

def pub(run): return {k:v for k,v in run.items() if not k.startswith('_')}

def compare_preview(originals,expected,parsed):
    rows=parsed['rows']; assert len(rows)==2646
    for i,(actual,candidate) in enumerate(zip(rows,expected)):
        n,cells=originals[i//18]
        assert actual['sourceRowNumber']==n and actual['originalCells']==cells
        assert actual['target']==candidate and actual['status']=='preview'
    assert parsed['existingConflictCheck']=='not_run' and parsed['committable'] is False
    return {'sourceRows':147,'sourceCells':3528,'targetRows':2646,
            'targetCells':2646*8,'mismatches':0,'expectedSha256':digest(expected)}

def compare_sql(expected,rows,active_y=0):
    lookup={tuple(r[k] for k in KEY):r for r in rows}
    assert len(rows)==len(lookup)==len(expected)==2646
    assert len({r['rpt_seq'] for r in rows})==2646
    names={'rpt_seq','serial_number','year','data_source','university_key','reasons','count',
           'active','trx_date','trx_user','trx_user_serial_key'}
    assert all(set(r)==names for r in rows)
    for candidate in expected:
        k=(1,114,'MOE',candidate['UniversityKey'],candidate['Reason'])
        actual=lookup[k]
        assert actual['count']==candidate['Count'] and actual['active'] in ('Y','N')
        assert actual['trx_user']=='Robot' and actual['trx_user_serial_key']==1
        assert re.fullmatch(r'\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}',actual['trx_date'])
    assert sum(r['active']=='Y' for r in rows)==active_y
    assert sum(r['count'] for r in rows)==9480
    assert Counter(r['reasons'] for r in rows)=={str(i):147 for i in range(1,19)}
    return {'rowsCompared':2646,'businessCellsCompared':2646*6,'schemaColumnsCompared':11,
            'sum':9480,'activeY':active_y,'activeN':2646-active_y,'mismatches':0}

def seed(database,candidates,old_key=False,delta=0):
    assert database in {DB[x] for x in ('YBOOT','PARTIAL','DIFF','OLDKEY')}
    db=isolated(database); q=db.cursor()
    q.executemany(f'''INSERT dbo.[{TABLE}] (serial_number,[year],data_source,university_key,
                 reasons,[count],active,trx_date,trx_user,trx_user_serial_key)
                 VALUES (1,114,'MOE',%s,%s,%s,'Y','2026/10/12 00:00:00','Robot',1)''',
        [('0000000A4983' if old_key else r['UniversityKey'],r['Reason'],r['Count']+delta)
         for r in candidates])
    db.close()

def case(result,name,run,before,after,oracle_result=None):
    result['cases'].append({'case':name,'before':before,'run':pub(run),'after':after,'oracle':oracle_result})

def main():
    result={'schema':'teacher16.gate4.replay.v1','formalWrites':0,'cases':[]}
    originals,expected=oracle(DB['MAIN'])
    preview=cli(DB['MAIN'],'preview','json')
    assert preview['exit']==0 and preview['totals']['written']==0
    result['previewOracle']=compare_preview(originals,expected,preview['_parsed'])
    result['preview']=pub(preview)
    before,_=scan(DB['MAIN']); assert before['count']==0
    run=cli(DB['MAIN'],'main-first'); after,rows=scan(DB['MAIN'])
    assert run['exit']==0 and run['totals']['written']==2646
    case(result,'first_import',run,before,after,compare_sql(expected,rows))
    run=cli(DB['MAIN'],'main-repeat'); again,rows=scan(DB['MAIN'])
    assert run['exit']==0 and run['totals']['ignored']==2646 and again==after
    case(result,'same_value_repeat',run,after,again,compare_sql(expected,rows))
    seed(DB['YBOOT'],expected); before,_=scan(DB['YBOOT'])
    run=cli(DB['YBOOT'],'yboot'); after,rows=scan(DB['YBOOT'])
    assert run['exit']==0 and run['totals']['ignored']==2646 and after==before
    case(result,'preserve_existing_y',run,before,after,compare_sql(expected,rows,2646))
    seed(DB['PARTIAL'],expected[:1323]); before,_=scan(DB['PARTIAL'])
    run=cli(DB['PARTIAL'],'partial'); after,rows=scan(DB['PARTIAL'])
    assert run['exit']==0 and run['totals']['ignored']==1323 and run['totals']['written']==1323
    case(result,'partial_fill',run,before,after,compare_sql(expected,rows,1323))
    seed(DB['DIFF'],expected[:1],delta=1); before,_=scan(DB['DIFF'])
    run=cli(DB['DIFF'],'diff'); after,_=scan(DB['DIFF'])
    assert run['exit']==2 and after==before and run['csvRows']>=1
    case(result,'existing_difference_rejected',run,before,after)
    school=[r for r in expected if r['UniversityId']=='0007']; assert len(school)==18
    seed(DB['OLDKEY'],school,old_key=True); before,_=scan(DB['OLDKEY'])
    run=cli(DB['OLDKEY'],'oldkey'); after,_=scan(DB['OLDKEY'])
    assert run['exit']==2 and after==before and run['csvRows']>=1
    assert any('0000000A4983' in r['reason'] and '00001820B2E6' in r['reason']
               and '18 筆' in r['reason'] for r in run['_issues'])
    case(result,'old_key_0007_rejected',run,before,after)
    before,_=scan(DB['FAULT']); db=isolated(DB['FAULT']); q=db.cursor()
    q.execute(f"ALTER TABLE dbo.[{TABLE}] ADD CONSTRAINT CK_T16_FAULT CHECK (reasons<>'18')")
    db.close()
    run=cli(DB['FAULT'],'sql-fault'); after,_=scan(DB['FAULT'])
    assert run['exit']==2 and after==before and run['csvRows']>=1
    case(result,'sql_fault_rollback',run,before,after)
    db=isolated(DB['FAULT']); db.cursor().execute(f'ALTER TABLE dbo.[{TABLE}] DROP CONSTRAINT CK_T16_FAULT'); db.close()
    before,_=scan(DB['FAULT']); run=cli(DB['FAULT'],'sql-retry'); after,rows=scan(DB['FAULT'])
    assert run['exit']==0 and run['totals']['written']==2646
    case(result,'retry_after_sql_fault',run,before,after,compare_sql(expected,rows))
    (DOC/'evidence/gate4-replay-summary.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n')
    print(json.dumps({'cases':len(result['cases']),'preview':result['previewOracle'],
                      'formalWrites':0},ensure_ascii=False))
if __name__=='__main__': main()
