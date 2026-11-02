"""Direct source Excel → isolated SQL row oracle; does not use normalized artifacts."""
from __future__ import annotations
from decimal import Decimal, ROUND_HALF_UP
import hashlib
import json
from pathlib import Path
import sys
from openpyxl import load_workbook
from bootstrap_gate4 import DB, TABLE, isolated

BASE = Path('/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部')
SOURCES = [
    (BASE/'技職司/原始資料/(1階)教19~教21(技職悅音)-回填.xlsx',
     '教21-1', 8, 4215, [1,2,5,6,7,8,9,11,12,13,14,15,16,17,18], 'TVEDB'),
    (BASE/'第二次/2.xlsx', 'Sheet1', 2, 7405, list(range(1,16)), 'MOE'),
]
RANK = {'教授':'Prof','副教授':'Associate Prof','助理教授':'Assistant Prof','講師':'lecturer'}


def digest(obj):
    return hashlib.sha256(json.dumps(obj, ensure_ascii=False, sort_keys=True,
        default=str, separators=(',', ':')).encode()).hexdigest()


def expected_refs(db):
    q = db.cursor(as_dict=True)
    q.execute("SELECT CAST([YEAR] AS varchar(4)) yr,CAST(SEMESTER AS varchar(2)) sem,RPT_MST_KEY keyval FROM dbo.SYS_RPT_MST WHERE ACTIVE='Y'")
    periods = {(x['yr'],x['sem']):x['keyval'] for x in q.fetchall()}
    q.execute("SELECT UNIVERSITY_ID id,UNIVERSITY_KEY keyval FROM dbo.SYS_B_UNIVERSITY WHERE ACTIVE='Y' AND ISNULL(IS_OLD,'N')<>'Y'")
    schools = {x['id']:x['keyval'] for x in q.fetchall()}
    assert len(periods)==2 and len(schools)==149
    return periods, schools


def expected_rows(periods, schools, which=None):
    result = {}
    for source, sheet, first, last, cols, name in SOURCES:
        if which is not None and name != which:
            continue
        ws = load_workbook(source, read_only=True, data_only=True)[sheet]
        for rowno, values in enumerate(ws.iter_rows(min_row=first,max_row=last,
                     max_col=18 if name=='TVEDB' else 15,values_only=True),first):
            flat = [str(values[index-1]) if values[index-1] is not None else '' for index in cols]
            sem = {'上':'1','下':'2'}.get(flat[1],flat[1])
            for reason in range(1,9):
                key = (1,periods[(flat[0],sem)],name,schools[flat[2]],flat[4].strip(),
                       flat[5].strip(),RANK[flat[6].strip()],reason)
                assert key not in result, (name,rowno,'source duplicate',key)
                value = Decimal(flat[6+reason]).quantize(Decimal('0.01'),rounding=ROUND_HALF_UP)
                result[key] = (value,flat[2],rowno)
    return result


def verify(database_name, source=None):
    assert database_name in DB
    db=isolated(DB[database_name], charset='utf8' if database_name.startswith('U') else 'cp950')
    try:
        periods,schools=expected_refs(db)
        expected=expected_rows(periods,schools,source)
        q=db.cursor(as_dict=True)
        if database_name=='UOLD':
            q.execute("SELECT UNIVERSITY_KEY FROM dbo.SYS_B_UNIVERSITY WHERE UNIVERSITY_ID='1036' AND IS_OLD='Y'")
            old_key=q.fetchone()['UNIVERSITY_KEY']
            for key in [x for x,v in expected.items() if v[2]==1050 and x[2]=='TVEDB']:
                value=expected.pop(key)
                historical=key[:3]+(old_key,)+key[4:]
                assert historical not in expected
                expected[historical]=value
        sql=f'''SELECT rpt_seq,serial_number,period_key,data_source,university_key,
                 CONVERT(nvarchar(12),isced_id) AS isced_id,
                 department_name,class,reasons,hours,active,trx_date,trx_user,trx_user_serial_key
                 FROM dbo.[{TABLE}]'''
        if source:
            sql+=" WHERE data_source=%s"
        q.execute(sql,(source,) if source else ())
        actual={}
        ids=set()
        total=Decimal(0)
        active_counts={'Y':0,'N':0}
        for x in q:
            key=(x['serial_number'],x['period_key'],x['data_source'],x['university_key'],
                 x['isced_id'],x['department_name'],x['class'],x['reasons'])
            assert key not in actual and x['rpt_seq'] not in ids, (key,'duplicate')
            ids.add(x['rpt_seq'])
            assert key in expected, (key,'unexpected SQL row')
            assert x['hours']==expected[key][0], (key,'hours',x['hours'],expected[key])
            assert x['active'] in active_counts and len(x['trx_date'])==19
            active_counts[x['active']]+=1
            if x['active']=='Y':
                assert database_name in ('UPARTIAL','UFAULT','UOLD','UTRANS')
                if database_name!='UTRANS':
                    assert x['trx_user']=='Historical' and x['trx_user_serial_key']==7
            else:
                assert x['trx_user']=='Robot' and x['trx_user_serial_key']==1
            actual[key]=str(x['hours']);total+=x['hours']
        assert len(actual)==len(expected), ('missing SQL rows',len(expected),len(actual))
        expected_y=48 if database_name=='UTRANS' else 8 if database_name in ('UPARTIAL','UFAULT','UOLD') else 0
        assert active_counts['Y']==expected_y
        return {'database':DB[database_name],'source':source,'checkedRows':len(actual),
                'totalHours':str(total),'rptSeqUnique':len(ids)==len(actual),
                'activeCounts':active_counts,
                'canonicalValuesSha256':digest(sorted((key,val) for key,val in actual.items()))}
    finally:
        db.close()


if __name__=='__main__':
    print(json.dumps(verify(sys.argv[1],sys.argv[2] if len(sys.argv)>2 else None),
                     ensure_ascii=False,indent=2))
