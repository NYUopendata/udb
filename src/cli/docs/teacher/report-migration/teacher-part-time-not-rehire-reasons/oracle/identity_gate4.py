"""教16 Gate4 後置唯讀 identity 快照；不重跑或修改資料。"""
import csv
import hashlib
import json
from pathlib import Path
from bootstrap_gate4 import TABLE, isolated
from replay_gate4 import DB, DOC, LOCAL

def main():
    replay=json.loads((DOC/'evidence/gate4-replay-summary.json').read_text())
    negative=json.loads((DOC/'evidence/gate4-negative-summary.json').read_text())
    summary={'schema':'teacher16.gate4.identity-supplement.v1','mode':'post hoc SELECT only',
             'historicalIdentityBeforeAfterCaptured':False,'databases':[],
             'csvChecks':{},'formalWrites':0}
    for kind,name in DB.items():
        db=isolated(name); q=db.cursor(as_dict=True)
        q.execute(f'''SELECT COUNT(*) AS row_count,MIN(rpt_seq) AS min_id,MAX(rpt_seq) AS max_id,
                    COUNT(DISTINCT rpt_seq) AS distinct_id FROM dbo.[{TABLE}]''')
        stat=q.fetchone()
        q.execute(f'''SELECT CONVERT(bigint,last_value) AS last_value,
                    CONVERT(bigint,seed_value) AS seed_value,
                    CONVERT(bigint,increment_value) AS increment_value
                    FROM sys.identity_columns WHERE object_id=OBJECT_ID('dbo.{TABLE}')''')
        identity=q.fetchone(); db.close()
        assert stat['row_count']==stat['distinct_id']
        assert stat['row_count']==0 or 0 < stat['min_id'] <= stat['max_id'] <= identity['last_value']
        report={'database':name,'case':kind,'rows':stat['row_count'],
                'distinctIdentity':stat['distinct_id'],'minRptSeq':stat['min_id'],
                'maxRptSeq':stat['max_id'],'lastValue':identity['last_value'],
                'seedValue':identity['seed_value'],'incrementValue':identity['increment_value'],
                'identityUnique':True,
                'historicalBeforeAfterIdentity':'not captured during original run'}
        # Historical row snapshots are available, but identity counters were not recorded then.
        relevant=[c for c in replay['cases'] if c['before']['database']==name]
        related=[c for c in negative['cases'] if c['before']['database']==name]
        if relevant or related:
            last=(relevant+related)[-1]['after']
            assert stat['row_count']==last['count']
            report['currentRowsMatchLastCapturedRowSnapshot']=True
        summary['databases'].append(report)
    checks={
      'oldkey':('oldkey.errors.csv',1),
      'multi_invalid':('negative-multi_invalid.errors.csv',5),
    }
    for key,(filename,count) in checks.items():
        path=LOCAL/filename
        with path.open(encoding='utf-8-sig',newline='') as stream:
            rows=list(csv.DictReader(stream))
        assert len(rows)==count
        assert all(set(r)=={'source_row','university_id','column_name','raw_value','reason'} for r in rows)
        if key=='oldkey':
            r=rows[0]
            assert (r['source_row'],r['university_id'],r['column_name'],r['raw_value'])==('8','0007','學校代碼','0007')
            assert all(x in r['reason'] for x in ('00001820B2E6','0000000A4983','18 筆','整批拒絕'))
            detail={'sourceRows':[8],'columns':['學校代碼'],'reasonTokens':
                ['00001820B2E6','0000000A4983','18 筆','整批拒絕']}
        else:
            assert [(r['source_row'],r['university_id'],r['column_name'],r['raw_value']) for r in rows]==[
                ('2','0001','僅規劃單一學期開課',''),
                ('2','0001','課程調整無開課需求','1.5'),
                ('2','0001','兼任教師專業與課程不符','-1'),
                ('2','0001','原開設課程改由專任教師授課','2147483648'),
                ('3','0002','總計','999999')]
            assert all('須為 SQL int 範圍的非負整數'==r['reason'] for r in rows[:4])
            assert rows[4]['reason']=='總計不等於 18 個理由之和'
            detail={'sourceRows':[2,2,2,2,3],
                    'columns':[r['column_name'] for r in rows],
                    'reasons':['int_nonnegative']*4+['total_mismatch']}
        summary['csvChecks'][key]={'rows':len(rows),'sha256':hashlib.sha256(path.read_bytes()).hexdigest(),**detail}
    destination=DOC/'evidence/gate4-identity-supplement.json'
    destination.write_text(json.dumps(summary,ensure_ascii=False,indent=2)+'\n')
    print(json.dumps({'databases':len(summary['databases']),'identityValues':
      {r['case']:{'rows':r['rows'],'max':r['maxRptSeq'],'last':r['lastValue']} for r in summary['databases']},
      'csvChecks':{k:v['rows'] for k,v in summary['csvChecks'].items()},'formalWrites':0},ensure_ascii=False))
if __name__=='__main__': main()
