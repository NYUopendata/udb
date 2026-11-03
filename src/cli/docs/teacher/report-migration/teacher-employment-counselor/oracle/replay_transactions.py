"""Run isolated real SQL repeat, partial-existing, fault, and retry scenarios."""

import hashlib
import json
import subprocess
from pathlib import Path

import pymssql

from verify_raw import BASE, ROOT, connect, digest


PRE = json.loads((ROOT/'src/cli/docs/teacher/report-migration/teacher-employment-counselor/preprocessing-evidence.json').read_text())
SOURCES = PRE['sources']
CLI = ROOT/'src/cli/src/IPWeb.AccountingImport.Cli/bin/Debug/net10.0/IPWeb.AccountingImport.Cli.dll'
CONFIG = ROOT/'src/cli/docs/teacher/report-migration/teacher-employment-counselor/normalization.json'
COLS = ['EMPLOYMENT_COUNSELOR_KEY','EMPLOYMENT_COUNSELOR_SERIAL_KEY','DATA_SOURCE','RPT_MST_KEY',
        'UNIVERSITY_KEY','SERVICE_KIND','HAVE_LICENSE','COUNSELOR','EMPLOYMENT_COUNSELOR',
        'HAVE_DATA','ACTIVE','TRX_DATE','TRX_USER_KEY','TRX_USER_SERIAL_KEY']


def state(name):
    conn=connect(BASE/name/'appsettings.local.json')
    q=conn.cursor(as_dict=True)
    q.execute('SELECT * FROM dbo.SIRD_EMPLOYMENT_COUNSELOR')
    rows=q.fetchall()
    q.execute("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'")
    value=q.fetchone()['NOW_VALUE']
    conn.close()
    return {'rows':len(rows),'fullRowDigest':digest(rows),'seqRpt':value}


def command(name, label):
    args=['dotnet',str(CLI),'teacher-employment-counselor','import',
          '--tech-file',str(ROOT/SOURCES[0]['outputPath']),
          '--tech-manifest',str(ROOT/SOURCES[0]['outputPath']).replace('.normalized.xlsx','.manifest.json'),
          '--hedb-file',str(ROOT/SOURCES[1]['outputPath']),
          '--hedb-manifest',str(ROOT/SOURCES[1]['outputPath']).replace('.normalized.xlsx','.manifest.json'),
          '--config',str(CONFIG),'--target','mssql']
    p=subprocess.run(args,cwd=BASE/name,text=True,capture_output=True)
    (BASE/f'{label}.stdout.json').write_text(p.stdout)
    (BASE/f'{label}.stderr.log').write_text(p.stderr)
    (BASE/f'{label}.exit').write_text(str(p.returncode)+'\n')
    return p.returncode,json.loads(p.stdout)


def result_summary(result):
    rows=result['rows']
    assert len(rows)==1034 and result['totals']['sourceRows']==1034
    assert sum(result['totals'][n] for n in ('written','ignored','rejected','rolledBack'))==1034
    assert len({(r['source'],r['sourceRowNumber']) for r in rows})==1034
    return {'transactionStatus':result['transactionStatus'],'totals':result['totals']}


def seed(name, change_first):
    conn=connect(BASE/name/'appsettings.local.json')
    conn.autocommit(True)
    q=conn.cursor()
    col=','.join(COLS)
    q.execute(f'''INSERT INTO dbo.SIRD_EMPLOYMENT_COUNSELOR ({col})
                  SELECT {col} FROM [IPWEB_TEACHER8_20261008].dbo.SIRD_EMPLOYMENT_COUNSELOR
                  WHERE RPT_SEQ IN (1,2)''')
    assert q.rowcount==2
    if change_first:
        q.execute('UPDATE dbo.SIRD_EMPLOYMENT_COUNSELOR SET COUNSELOR=COUNSELOR+7 WHERE RPT_SEQ=1')
    conn.close()


def main():
    report={'schema':'teacher8.transaction-replay.v1','formalWrites':0}
    before=state('main')
    code,process=command('main','main-repeat-verified')
    after=state('main')
    assert code==0 and process['totals']['ignored']==1034 and before==after
    report['fullRepeat']={'exitCode':code,'before':before,'after':after,
                          **result_summary(process)}

    seed('partial',True)
    before=state('partial')
    code,process=command('partial','partial-import')
    after=state('partial')
    assert code==0 and process['totals']['written']==1032 and process['totals']['ignored']==2
    assert after['rows']==1034 and after['seqRpt']==before['seqRpt']+1032
    ignored=[r for r in process['rows'] if r['status']=='ignored']
    assert len(ignored)==2 and any('不同，保留既存值' in r['錯誤原因'] for r in ignored)
    conn=connect(BASE/'partial'/'appsettings.local.json')
    q=conn.cursor()
    q.execute('SELECT COUNSELOR FROM dbo.SIRD_EMPLOYMENT_COUNSELOR WHERE RPT_SEQ=1')
    changed=q.fetchone()[0]
    q.execute('SELECT COUNSELOR FROM [IPWEB_TEACHER8_20261008].dbo.SIRD_EMPLOYMENT_COUNSELOR WHERE RPT_SEQ=1')
    original=q.fetchone()[0]
    conn.close()
    assert changed==original+7
    report['partialExisting']={'exitCode':code,'before':before,'after':after,
                               'existingCountDifferencePreserved':True,
                               'differentCountReasonReported':True,**result_summary(process)}

    seed('rollback',False)
    conn=connect(BASE/'rollback'/'appsettings.local.json');conn.autocommit(True)
    conn.cursor().execute('ALTER TABLE dbo.SIRD_EMPLOYMENT_COUNSELOR WITH NOCHECK ADD CONSTRAINT CK_T8_ForceFail CHECK (COUNSELOR < 0)')
    conn.close()
    before=state('rollback')
    code,process=command('rollback','fault-import')
    after=state('rollback')
    assert code==2 and process['totals']['ignored']==2 and process['totals']['rolledBack']==1032
    assert process['transactionStatus']=='rolled_back' and before==after
    report['fault']={'exitCode':code,'before':before,'after':after,**result_summary(process)}
    conn=connect(BASE/'rollback'/'appsettings.local.json');conn.autocommit(True)
    conn.cursor().execute('ALTER TABLE dbo.SIRD_EMPLOYMENT_COUNSELOR DROP CONSTRAINT CK_T8_ForceFail')
    conn.close()
    code,process=command('rollback','fault-retry')
    after_retry=state('rollback')
    assert code==0 and process['totals']['ignored']==2 and process['totals']['written']==1032
    assert after_retry['rows']==1034 and after_retry['seqRpt']==before['seqRpt']+1032
    report['retry']={'exitCode':code,'after':after_retry,**result_summary(process)}
    print(json.dumps(report,ensure_ascii=False))


if __name__=='__main__':main()
