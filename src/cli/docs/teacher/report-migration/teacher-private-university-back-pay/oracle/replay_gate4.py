"""教18 Gate4 independent original/flat/CLI/isolated-SQL replay."""
import hashlib
import json
import os
import re
import subprocess
from pathlib import Path

from openpyxl import load_workbook

from bootstrap_gate4 import ROOT, SOURCE, TABLE, ALLOWED, isolated, digest

DOC = ROOT / 'src/cli/docs/teacher/report-migration/teacher-private-university-back-pay'
EVIDENCE = DOC / 'evidence'
LOCAL = Path('/tmp/udb-teacher18-gate4'); LOCAL.mkdir(exist_ok=True)
DB = {x: f'IPWEB_TEACHER18_{x}_20261013' for x in
      ('MAIN','YBOOT','PARTIAL','DIFF','OLDKEY','FAULT')}
BUSINESS = ('serial_number','year','data_source','university_key')
FIVE = ('back_pay','start_date','last_date','improvement_date','reason')


def sha(path): return hashlib.sha256(Path(path).read_bytes()).hexdigest()


def source_oracle(database):
    source = list(load_workbook(SOURCE, read_only=True, data_only=True)['工作表1'].values)
    assert len(source)==101 and len(source[0])==10
    command=json.loads((EVIDENCE/'gate3-preview.command.json').read_text())['argv']
    flat=Path(command[command.index('--file')+1])
    normalized=list(load_workbook(flat, read_only=True, data_only=True).active.values)
    assert len(normalized)==101
    for i in range(101):
        assert ['' if x is None else str(x) for x in source[i][:10]] == \
               ['' if x is None else str(x) for x in normalized[i][:10]]
    db=isolated(database);q=db.cursor(as_dict=True)
    q.execute("SELECT UNIVERSITY_ID,UNIVERSITY_KEY FROM dbo.SYS_B_UNIVERSITY WHERE ACTIVE='Y' AND IS_OLD='N'")
    refs={r['UNIVERSITY_ID']:r['UNIVERSITY_KEY'] for r in q.fetchall()};db.close()
    assert len(refs)==100
    originals=[];expected=[]
    for n,row in enumerate(source[1:],2):
        cells=['' if x is None else str(x) for x in row[:10]]
        assert cells[0]=='114' and cells[3] in refs and cells[5]=='否' and cells[6:10]==['-']*4
        originals.append((n,cells))
        expected.append({'SerialNumber':1,'Year':114,'DataSource':'MOE',
            'UniversityId':cells[3],'UniversityKey':refs[cells[3]],
            'BackPay':'N','StartDate':cells[6],'LastDate':cells[7],
            'ImprovementDate':cells[8],'Reason':cells[9],'Active':'N'})
    assert len(expected)==100 and len({x['UniversityKey'] for x in expected})==100
    return originals,expected,{'sourceSha256':sha(SOURCE),'flatSha256':sha(flat),
        'sourceRows':100,'headerCellsCompared':10,'sourceCellsCompared':1000,
        'sourceToFlatDifferences':0,'expectedSha256':digest(expected)}


def scan(database):
    assert database in ALLOWED
    db=isolated(database);q=db.cursor(as_dict=True)
    q.execute(f'SELECT * FROM dbo.[{TABLE}] ORDER BY rpt_seq');rows=q.fetchall();db.close()
    return {'database':database,'count':len(rows),'rowsSha256':digest(rows),
        'activeY':sum(r['active']=='Y' for r in rows),
        'activeN':sum(r['active']=='N' for r in rows),
        'uniqueBusinessKeys':len({tuple(r[k] for k in BUSINESS) for r in rows})},rows


def cli(database,label,target='mssql'):
    assert database in ALLOWED
    command=json.loads((EVIDENCE/'gate3-preview.command.json').read_text())['argv'][:]
    command[command.index('--target')+1]=target
    issue=LOCAL/f'{label}.issues.xlsx'
    command[command.index('--error-output')+1]=str(issue)
    item=json.loads(subprocess.check_output(['docker','inspect','udb-acceptance-teacher12-20261012']))[0]
    password=next(x.split('=',1)[1] for x in item['Config']['Env']
                  if x.startswith('MSSQL_SA_PASSWORD='))
    env=os.environ.copy(); env['IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING']=(
        f'Server=127.0.0.1,14352;Database={database};User Id=sa;Password={password};'
        'Encrypt=False;TrustServerCertificate=True')
    run=subprocess.run(command,cwd=ROOT,env=env,capture_output=True,text=True,timeout=240)
    (LOCAL/f'{label}.stdout.json').write_text(run.stdout)
    (LOCAL/f'{label}.stderr.txt').write_text(run.stderr)
    (LOCAL/f'{label}.exit').write_text(str(run.returncode)+'\n')
    parsed=json.loads(run.stdout) if run.stdout.strip() else None
    assert issue.exists()
    rows=list(load_workbook(issue,read_only=True,data_only=True).active.values)
    assert len(rows[0])==15
    return {'case':label,'database':database,'target':target,'exit':run.returncode,
        'stdoutSha256':hashlib.sha256(run.stdout.encode()).hexdigest(),
        'issueXlsxSha256':sha(issue),'issueRows':len(rows)-1,
        'transactionStatus':parsed.get('transactionStatus') if parsed else None,
        'totals':parsed.get('totals') if parsed else None,
        'code':parsed.get('code') if parsed else None,
        '_parsed':parsed,'_issues':rows[1:]}


def pub(run): return {k:v for k,v in run.items() if not k.startswith('_')}


def preview_compare(originals,expected,run):
    assert run['exit']==0 and run['target']=='json'
    result=run['_parsed'];assert result['success'] and not result['committable']
    assert result['existingConflictCheck']=='not_run' and result['totals']['written']==0
    assert len(result['rows'])==100
    for actual,(n,cells),model in zip(result['rows'],originals,expected):
        assert actual['sourceRowNumber']==n and actual['originalCells']==cells
        assert actual['target']==model and actual['status']=='preview'
    return {'sourceCellsCompared':1000,'targetCellsCompared':1100,'differences':0}


def sql_compare(expected,rows,active_y=0):
    lookup={tuple(r[k] for k in BUSINESS):r for r in rows}
    assert len(rows)==len(lookup)==len(expected)==100
    assert len({r['rpt_seq'] for r in rows})==100
    assert all(len(r)==14 for r in rows)
    for e in expected:
        r=lookup[(1,114,'MOE',e['UniversityKey'])]
        assert [r[k] for k in FIVE]==[e[x] for x in
            ('BackPay','StartDate','LastDate','ImprovementDate','Reason')]
        assert r['active'] in ('Y','N')
        assert r['trx_user']=='Robot' and r['trx_user_serial_key']==1
        assert re.fullmatch(r'\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}',r['trx_date'])
    assert sum(r['active']=='Y' for r in rows)==active_y
    return {'rowsCompared':100,'businessCellsCompared':100*9,
            'schemaColumnsCompared':14,'activeY':active_y,
            'activeN':100-active_y,'differences':0}


def seed(database,candidates,old_key=None):
    assert database in {DB[x] for x in ('YBOOT','PARTIAL','DIFF','OLDKEY')}
    db=isolated(database);q=db.cursor()
    q.executemany(f'''INSERT dbo.[{TABLE}] (serial_number,[year],data_source,university_key,
        back_pay,start_date,last_date,improvement_date,reason,active,trx_date,trx_user,trx_user_serial_key)
        VALUES (1,114,'MOE',%s,'N','-','-','-','-','Y','2026/10/13 00:00:00','Robot',1)''',
        [(old_key or x['UniversityKey'],) for x in candidates]);db.close()


def case(result,label,run,before,after,comparison=None):
    result['cases'].append({'case':label,'before':{k:v for k,v in before.items() if k!='identity'},
                            'run':pub(run),'after':{k:v for k,v in after.items() if k!='identity'},
                            'oracle':comparison})


def main():
    result={'schema':'teacher18.gate4.replay.v1','formalWrites':0,'cases':[]}
    originals,expected,source=source_oracle(DB['MAIN']);result['sourceOracle']=source
    preview=cli(DB['MAIN'],'preview','json')
    result['previewOracle']=preview_compare(originals,expected,preview)
    result['preview']=pub(preview)
    before,rows=scan(DB['MAIN']);assert before['count']==0
    run=cli(DB['MAIN'],'main-first');after,rows=scan(DB['MAIN'])
    assert run['exit']==0 and run['totals']['written']==100
    case(result,'first_import',run,before,after,sql_compare(expected,rows))
    run=cli(DB['MAIN'],'main-repeat');again,rows=scan(DB['MAIN'])
    assert run['exit']==0 and run['totals']['ignored']==100 and again==after
    case(result,'same_value_repeat',run,after,again,sql_compare(expected,rows))
    seed(DB['YBOOT'],expected);before,_=scan(DB['YBOOT'])
    run=cli(DB['YBOOT'],'yboot');after,rows=scan(DB['YBOOT'])
    assert run['exit']==0 and run['totals']['ignored']==100 and after==before
    case(result,'preserve_existing_y',run,before,after,sql_compare(expected,rows,100))
    seed(DB['PARTIAL'],expected[:50]);before,_=scan(DB['PARTIAL'])
    run=cli(DB['PARTIAL'],'partial');after,rows=scan(DB['PARTIAL'])
    assert run['exit']==0 and run['totals']['ignored']==50 and run['totals']['written']==50
    case(result,'partial_fill',run,before,after,sql_compare(expected,rows,50))
    seed(DB['DIFF'],expected[:1]);
    for field,value in [('back_pay','Y'),('start_date','x'),('last_date','x'),
                        ('improvement_date','x'),('reason','x')]:
        db=isolated(DB['DIFF']);q=db.cursor();q.execute(f'UPDATE dbo.[{TABLE}] SET [{field}]=%s',(value,));db.close()
        before,_=scan(DB['DIFF']);run=cli(DB['DIFF'],'diff-'+field);after,_=scan(DB['DIFF'])
        assert run['exit']==2 and run['issueRows']>=1 and after==before
        assert any(str(r[0])=='2' and any(str(v)==field or str(v) in ('是否積欠專任教師薪資情形',
            '開始積欠時間','最後積欠時間','完成改善時間','欠薪理由') for v in r[11:]) for r in run['_issues'])
        case(result,'existing_difference_'+field,run,before,after)
        db=isolated(DB['DIFF']);q=db.cursor();q.execute(f'UPDATE dbo.[{TABLE}] SET [{field}]=%s',('N' if field=='back_pay' else '-',));db.close()
    school=next(e for e in expected if e['UniversityId']=='1036')
    db=isolated(DB['OLDKEY']);q=db.cursor(as_dict=True)
    q.execute("SELECT UNIVERSITY_KEY FROM dbo.SYS_B_UNIVERSITY WHERE UNIVERSITY_ID='1036' AND IS_OLD='Y'")
    olds=q.fetchall();db.close();assert len(olds)==1
    seed(DB['OLDKEY'],[school],old_key=olds[0]['UNIVERSITY_KEY'])
    before,_=scan(DB['OLDKEY']);run=cli(DB['OLDKEY'],'oldkey');after,_=scan(DB['OLDKEY'])
    assert run['exit']==2 and run['issueRows']>=1 and after==before
    case(result,'old_school_key_rejected',run,before,after)
    before,_=scan(DB['FAULT']);db=isolated(DB['FAULT']);db.cursor().execute(
        f"ALTER TABLE dbo.[{TABLE}] ADD CONSTRAINT CK_T18_FAULT CHECK (start_date<>'-')");db.close()
    run=cli(DB['FAULT'],'sql-fault');after,_=scan(DB['FAULT'])
    assert run['exit']==2 and run['issueRows']>=1 and after==before
    case(result,'sql_fault_rollback',run,before,after)
    db=isolated(DB['FAULT']);db.cursor().execute(f'ALTER TABLE dbo.[{TABLE}] DROP CONSTRAINT CK_T18_FAULT');db.close()
    before,_=scan(DB['FAULT']);run=cli(DB['FAULT'],'sql-retry');after,rows=scan(DB['FAULT'])
    assert run['exit']==0 and run['totals']['written']==100
    case(result,'retry_after_sql_fault',run,before,after,sql_compare(expected,rows))
    (EVIDENCE/'gate4-replay-summary.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n')
    print(json.dumps({'cases':len(result['cases']),'source':source,
        'preview':result['previewOracle'],'formalWrites':0},ensure_ascii=False))


if __name__=='__main__': main()
