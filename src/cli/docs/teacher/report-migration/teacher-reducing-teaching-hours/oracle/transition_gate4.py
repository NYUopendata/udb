"""Local-only trial: preserve 48 formal historical rows, repair six names from source."""
from __future__ import annotations
import hashlib
import json
from pathlib import Path
import sys
import xml.etree.ElementTree as ET
import pymssql
from bootstrap_gate4 import DB, ROOT, TABLE, isolated

SIX=[('tvedb',1172),('tvedb',1173),('tvedb',3275),('tvedb',3276),('moe',1669),('moe',5413)]
ALL=['rpt_seq','serial_number','period_key','data_source','university_key','isced_id',
     'department_name','class','reasons','hours','active','trx_date','trx_user','trx_user_serial_key']


def formal_cp950():
    app=ET.parse(ROOT/'ImportExcel/App.config').getroot()
    cs=next(x.attrib['connectionString'] for x in app.findall('.//connectionStrings/add')
            if x.attrib.get('name')=='HEIP_Conn')
    p=dict((k.strip().lower(),v.strip()) for k,v in
           (part.split('=',1) for part in cs.strip(';').split(';') if '=' in part))
    assert p['initial catalog']=='HEIP_114_PRODUCTION'
    return pymssql.connect(server=p['data source'],user=p['user id'],password=p['password'],
                           database=p['initial catalog'],charset='cp950')


def source_groups():
    result=[]
    for source,row in SIX:
        items=json.loads(Path(f'/tmp/udb-teacher21-gate3/{source}/cli.stdout.json').read_text())['rows']
        first=(row-(8 if source=='tvedb' else 2))*8
        targets=[x['target'] for x in items[first:first+8]]
        assert len(targets)==8
        result.append((source,row,targets))
    return result


def digest(rows):
    return hashlib.sha256(json.dumps(rows,ensure_ascii=False,sort_keys=True,default=str,
                                 separators=(',',':')).encode()).hexdigest()


def copy_formal_48():
    formal=formal_cp950()
    isolated_db=isolated(DB['UTRANS'],charset='utf8')
    copied=[]
    try:
        fq=formal.cursor(as_dict=True);iq=isolated_db.cursor(as_dict=True)
        iq.execute(f'SELECT COUNT(*) n FROM dbo.[{TABLE}]')
        assert iq.fetchone()['n']==0
        iq.execute(f'SET IDENTITY_INSERT dbo.[{TABLE}] ON')
        for source,row,targets in source_groups():
            t=targets[0]
            fq.execute(f'''SELECT {','.join('r.['+x+']' for x in ALL)}
                FROM dbo.[{TABLE}] r JOIN dbo.SYS_B_UNIVERSITY u ON u.UNIVERSITY_KEY=r.university_key
                WHERE r.period_key=%s AND r.data_source=%s AND u.UNIVERSITY_ID=%s
                    AND r.isced_id=%s AND r.class=%s ORDER BY r.reasons''',
                (t['PeriodKey'],t['DataSource'],t['UniversityId'],t['IscedId'],t['Class']))
            historical=fq.fetchall()
            assert len(historical)==8
            assert all(x['department_name']!=t['DepartmentName'] for x in historical)
            assert all(x['reasons']==expected['Reasons'] and x['hours']==expected['Hours']
                       for x,expected in zip(historical,targets))
            for x in historical:
                iq.execute(f'''INSERT dbo.[{TABLE}] ({','.join('['+k+']' for k in ALL)})
                    VALUES ({','.join(['%s']*len(ALL))})''',tuple(x[k] for k in ALL))
                copied.append({k:x[k] for k in ALL})
        iq.execute(f'SET IDENTITY_INSERT dbo.[{TABLE}] OFF')
        iq.execute(f'SELECT COUNT(*) n FROM dbo.[{TABLE}]')
        assert iq.fetchone()['n']==48
        return {'database':DB['UTRANS'],'sourceRows':len(SIX),'historicalRowsCopied':48,
                'historicalFullRowsSha256':digest(copied),
                'identityMin':min(x['rpt_seq'] for x in copied),
                'identityMax':max(x['rpt_seq'] for x in copied)}
    finally:
        formal.rollback();formal.close();isolated_db.close()


def repair_names():
    db=isolated(DB['UTRANS'],charset='utf8')
    changes=[]
    try:
        q=db.cursor(as_dict=True)
        for source,row,targets in source_groups():
            ids=[]
            t=targets[0]
            q.execute(f'''SELECT rpt_seq,department_name FROM dbo.[{TABLE}]
                WHERE period_key=%s AND data_source=%s AND university_key=%s
                AND isced_id=%s AND class=%s ORDER BY reasons''',
                (t['PeriodKey'],t['DataSource'],t['UniversityKey'],t['IscedId'],t['Class']))
            historical=q.fetchall();assert len(historical)==8
            assert len({x['department_name'] for x in historical})==1
            original_name=historical[0]['department_name']
            assert original_name!=t['DepartmentName']
            for x in historical:
                q.execute(f'''UPDATE dbo.[{TABLE}] SET department_name=%s
                    WHERE rpt_seq=%s AND department_name=%s''',
                    (t['DepartmentName'],x['rpt_seq'],original_name))
                assert q.rowcount==1
                ids.append(x['rpt_seq'])
            changes.append({'source':source,'sourceRow':row,'rptSeq':ids,
                            'oldName':original_name,'newName':t['DepartmentName']})
        q.execute(f'SELECT COUNT(*) n FROM dbo.[{TABLE}]')
        assert q.fetchone()['n']==48
        return {'database':DB['UTRANS'],'repairedRows':48,'groups':changes}
    finally:
        db.close()


if __name__=='__main__':
    action=sys.argv[1]
    value=copy_formal_48() if action=='copy' else repair_names() if action=='repair' else None
    assert value is not None
    print(json.dumps(value,ensure_ascii=False,indent=2,default=str))
