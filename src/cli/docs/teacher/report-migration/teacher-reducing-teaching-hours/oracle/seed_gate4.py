"""Seed one eight-reason historical group in new allowlisted Unicode acceptance DBs."""
from __future__ import annotations
import json
from pathlib import Path
import sys
from bootstrap_gate4 import DB, TABLE, isolated

ARTIFACTS=Path('/tmp/udb-teacher21-gate3')
CASES={'UOLD':('tvedb','1036'),'UDIFF':('moe','1085'),
       'UFAULT':('moe','1085'),'UPARTIAL':('moe','1085'),
       'UINCOMP':('tvedb','1036'),'UDUAL':('tvedb','1036')}


def seed(name):
    assert name in CASES
    source,code=CASES[name]
    preview=json.loads((ARTIFACTS/source/'cli.stdout.json').read_text())['rows']
    first=next(x for x in preview if x['target']['UniversityId']==code and
               x['target']['Reasons']==1)
    source_row=first['sourceRowNumber']
    rows=[x['target'] for x in preview if x['sourceRowNumber']==source_row]
    assert len(rows)==8
    db=isolated(DB[name],charset='utf8')
    try:
        q=db.cursor(as_dict=True)
        q.execute(f'SELECT COUNT(*) n FROM dbo.[{TABLE}]')
        assert q.fetchone()['n']==0
        old_key=None
        if name in ('UOLD','UDUAL'):
            q.execute('SELECT UNIVERSITY_KEY FROM dbo.SYS_B_UNIVERSITY WHERE UNIVERSITY_ID=%s AND IS_OLD=%s',
                      (code,'Y'))
            values=q.fetchall();assert len(values)==1
            old_key=values[0]['UNIVERSITY_KEY']
        keys=([old_key,rows[0]['UniversityKey']] if name=='UDUAL' else [old_key or rows[0]['UniversityKey']])
        selected=rows[:-1] if name=='UINCOMP' else rows
        for key in keys:
          for row in selected:
            hour=row['Hours']+(1 if name=='UDIFF' and row['Reasons']==1 else 0)
            q.execute(f'''INSERT dbo.[{TABLE}] (serial_number,period_key,data_source,
                    university_key,isced_id,department_name,class,reasons,hours,active,
                    trx_date,trx_user,trx_user_serial_key)
                    VALUES (%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s)''',
                    (1,row['PeriodKey'],row['DataSource'],key,
                     row['IscedId'],row['DepartmentName'],row['Class'],row['Reasons'],hour,
                     'Y','2020/01/02 03:04:05','Historical',7))
        q.execute(f'SELECT COUNT(*) n FROM dbo.[{TABLE}]')
        expected_count=16 if name=='UDUAL' else 7 if name=='UINCOMP' else 8
        assert q.fetchone()['n']==expected_count
        return {'database':DB[name],'source':source,'sourceRow':source_row,'universityId':code,
                'oldUniversityKey':old_key,'seedRows':expected_count,'oneHourChanged':name=='UDIFF',
                'active':'Y','trxUser':'Historical','trxDate':'2020/01/02 03:04:05'}
    finally:
        db.close()


if __name__=='__main__':
    print(json.dumps([seed(x) for x in sys.argv[1:]],ensure_ascii=False,indent=2))
