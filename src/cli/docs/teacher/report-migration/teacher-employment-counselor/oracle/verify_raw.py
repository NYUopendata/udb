"""Independent original XLSX -> process JSON -> isolated SQL row oracle."""

import argparse
import hashlib
import json
from pathlib import Path

import openpyxl
import pymssql


ROOT = Path(__file__).resolve().parents[7]
BASE = ROOT / 'src/cli/.local/teacher-employment-counselor-sql-acceptance-20261008'
HEADERS = ['學年度','學期','學校代碼','學校名稱','專兼任','是否具有專業證照','輔導人員數','就業輔導人員數']
SOURCES = [
    ('TVEDB','工作表1','/home/cys/external/plan-work/匯入資料/11410/資訊公開/技專/第三次/教職類/113技專專、兼任輔導人員數.xlsx'),
    ('HEDB','工作表2','/home/cys/external/plan-work/匯入資料/11410/資訊公開/高教/第三次/教職類/113-高教專、兼任輔導人員數.xlsx')]


def connect(config):
    raw = json.loads(Path(config).read_text())['ConnectionStrings']['Opendata']
    p = {k.strip().lower():v.strip() for k,v in
         (piece.split('=',1) for piece in raw.split(';') if '=' in piece)}
    assert p['server']=='127.0.0.1,14349' and p['database'].startswith('IPWEB_TEACHER8_')
    return pymssql.connect(server='127.0.0.1',port=14349,user=p['user id'],
                           password=p['password'],database=p['database'])


def lexical(cell):
    return '' if cell.value is None else str(cell.value)


def original_rows():
    for source,sheet,path in SOURCES:
        book=openpyxl.load_workbook(path,read_only=True,data_only=True)
        ws=book[sheet]
        rows=ws.iter_rows(min_row=1,max_col=8)
        assert [lexical(c) for c in next(rows)]==HEADERS
        for row,cells_raw in enumerate(rows,start=2):
            cells=[lexical(c) for c in cells_raw]
            if not any(cells):break
            yield source,row,dict(zip(HEADERS,cells))
        book.close()


def natural(row):
    return tuple(row[k] for k in ('DATA_SOURCE','RPT_MST_KEY','UNIVERSITY_KEY','SERVICE_KIND','HAVE_LICENSE'))


def digest(rows):
    lines=sorted(json.dumps(r,ensure_ascii=False,sort_keys=True,default=str) for r in rows)
    return hashlib.sha256('\n'.join(lines).encode()).hexdigest()


def main():
    ap=argparse.ArgumentParser()
    ap.add_argument('--config',required=True)
    ap.add_argument('--process-result',required=True)
    ap.add_argument('--expect-status',required=True)
    ap.add_argument('--expect-sql-rows',required=True,type=int)
    args=ap.parse_args()
    conn=connect(args.config)
    q=conn.cursor(as_dict=True)
    q.execute("SELECT UNIVERSITY_ID,UNIVERSITY_KEY FROM dbo.SYS_B_UNIVERSITY WHERE ACTIVE='Y' AND ISNULL(IS_OLD,'N')<>'Y'")
    schools={}
    for r in q.fetchall():
        code=str(r['UNIVERSITY_ID']).zfill(4)
        assert code not in schools or schools[code]==r['UNIVERSITY_KEY']
        schools[code]=r['UNIVERSITY_KEY']
    q.execute("SELECT SEMESTER,RPT_MST_KEY FROM dbo.SYS_RPT_MST WHERE [YEAR]=113 AND ACTIVE='Y'")
    periods={str(r['SEMESTER']):r['RPT_MST_KEY'] for r in q.fetchall()}
    q.execute('SELECT * FROM dbo.SIRD_EMPLOYMENT_COUNSELOR')
    sql=q.fetchall();conn.close()
    assert len(sql)==args.expect_sql_rows
    assert len({r['RPT_SEQ'] for r in sql})==len(sql)
    assert all(isinstance(r['RPT_SEQ'],int) and r['RPT_SEQ']>0 for r in sql)
    assert len({r['EMPLOYMENT_COUNSELOR_KEY'] for r in sql})==len(sql)
    assert all(len(r['EMPLOYMENT_COUNSELOR_KEY'])==12 for r in sql)
    conn=connect(args.config)
    q=conn.cursor()
    q.execute("SELECT is_identity FROM sys.columns WHERE object_id=OBJECT_ID('dbo.SIRD_EMPLOYMENT_COUNSELOR') AND name='RPT_SEQ'")
    assert q.fetchone()[0] is True
    conn.close()
    by_key={natural(r):r for r in sql}
    assert len(by_key)==len(sql)
    process=json.loads(Path(args.process_result).read_text())
    assert process['schema']=='teacher8.process-result.v1'
    assert len(process['rows'])==1034
    by_source_row={(r['source'],r['sourceRowNumber']):r for r in process['rows']}
    assert len(by_source_row)==1034
    mismatches=[]; cell_count=0; count_sums={'TVEDB':[0,0],'HEDB':[0,0]}
    status_counts={}
    for source,rownum,raw in original_rows():
        item=by_source_row[(source,rownum)]
        status_counts[item['status']]=status_counts.get(item['status'],0)+1
        if item['status']!=args.expect_status:
            mismatches.append((source,rownum,'status',item['status']))
        for key,value in raw.items():
            cell_count+=1
            if item['originalValues'][key]!=value:
                mismatches.append((source,rownum,key,'JSON lexical mismatch'))
        semester={'上':'1','下':'2','1':'1','2':'2'}[raw['學期']]
        kind=({'專任':'Full','兼任':'Part'} if source=='TVEDB' else {'Full':'Full','Part':'Part'})[raw['專兼任']]
        license=({'是':'Y','否':'N'} if source=='TVEDB' else {'Y':'Y','N':'N'})[raw['是否具有專業證照']]
        target={'DATA_SOURCE':source,'RPT_MST_KEY':periods[semester],
                'UNIVERSITY_KEY':schools[raw['學校代碼']], 'SERVICE_KIND':kind,
                'HAVE_LICENSE':license,'COUNSELOR':int(raw['輔導人員數']),
                'EMPLOYMENT_COUNSELOR':int(raw['就業輔導人員數'])}
        count_sums[source][0]+=target['COUNSELOR'];count_sums[source][1]+=target['EMPLOYMENT_COUNSELOR']
        actual=by_key.get(natural(target))
        if actual is None:
            mismatches.append((source,rownum,'SQL','missing'));continue
        for key,value in target.items():
            if actual[key]!=value:
                mismatches.append((source,rownum,key,'SQL target mismatch'))
        for key,value in [('HAVE_DATA','Y'),('ACTIVE','N'),('TRX_USER_KEY','Robot'),
                          ('TRX_USER_SERIAL_KEY',1),('EMPLOYMENT_COUNSELOR_SERIAL_KEY',1)]:
            if actual[key]!=value:mismatches.append((source,rownum,key,'SQL fixed value mismatch'))
        if len(actual['EMPLOYMENT_COUNSELOR_KEY'])!=12 or len(actual['TRX_DATE'])!=19:
            mismatches.append((source,rownum,'SQL metadata','invalid length'))
        proc_target=item['target']
        for key,field in [('DataSource','DATA_SOURCE'),('PeriodKey','RPT_MST_KEY'),
                          ('UniversityKey','UNIVERSITY_KEY'),('ServiceKind','SERVICE_KIND'),
                          ('HaveLicense','HAVE_LICENSE'),('Counselor','COUNSELOR'),
                          ('EmploymentCounselor','EMPLOYMENT_COUNSELOR')]:
            if proc_target[key]!=target[field]:mismatches.append((source,rownum,key,'JSON target mismatch'))
    assert cell_count==1034*8
    assert not mismatches, mismatches[:20]
    print(json.dumps({'schema':'teacher8.raw-oracle.v1','result':'PASS',
      'originalRows':1034,'originalCellsCompared':cell_count,'processStatusCounts':status_counts,
      'sqlRows':len(sql),'sqlBusinessFieldsCompared':1034*8,'sqlFixedFieldsCompared':1034*5,
      'rawKeysUniqueAndTwelveCharacters':True,'rptSeqUniqueAndIdentity':True,
      'sourceCountSums':count_sums,'sqlFullRowDigest':digest(sql),'differences':0},ensure_ascii=False))


if __name__=='__main__':main()
