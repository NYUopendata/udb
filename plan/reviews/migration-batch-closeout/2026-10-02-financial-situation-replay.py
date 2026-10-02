"""Local-only source oracle for three FinancialSituation profiles, two rounds each."""
import argparse
from collections import OrderedDict
from decimal import Decimal
import hashlib
import json
from pathlib import Path
import os
import re
import subprocess
import openpyxl
import pymssql

ROOT = Path(__file__).resolve().parents[3]
OUT = ROOT / 'src/cli/.local/accounting-sh01-financial-situation'
DB = 'IPWEB_ACCOUNTING_SH01_FINANCIAL_SITUATION'
MAIN = 'ACCOUNTING_FINANCIAL_SITUATION'
KINDS = ['NONE', 'IMPROVE', 'REVISE', 'RECOVER', 'INQUIRY', 'OTHER']
HEADERS = ['未發現重大異常情形', '建議改進事項(件)', '更正事項(件)', '收回事項(件)', '查明事項(件)', '其他事項(件)']
LABELS = ['建議改進事項','更正事項','收回事項','查明事項','其他事項']

def expected_rows(path, lookup):
    book = openpyxl.load_workbook(path, data_only=True, read_only=True)
    matrix = list(book.active.values); book.close()
    headers = [str(v or '') for v in matrix[0]]
    private = '檢查年度' in headers
    rows = []; source_count = 0
    for cells in matrix[1:]:
        if not any(v is not None for v in cells): continue
        source_count += 1
        values = {h: str(v).strip() if v is not None else '' for h,v in zip(headers,cells)}
        school = values['學校代碼'].zfill(4)
        year = int(values['檢查年度' if private else '查核年度'])
        detail = values.get('須持續追蹤改善明細', '') if private else values.get('本部持續追蹤改善結果說明','')
        result = values.get('持續追蹤改善結果說明','') if private else values.get('結果','') or detail
        base = dict(FINANCIAL_SITUATION_SERIAL_KEY=1,YEAR=year,DATA_SOURCE='ACCOUNTING',UNIVERSITY_KEY=lookup.get(school,''),
            AUDIT_RANGE=values['受查範圍(學年度)' if private else '受查範圍(年度)'],RESULT=result or None,
            COMMENT=values.get('備註','') or None,HAVE_DATA='Y',ACTIVE='N',TRX_USER_KEY='Robot',TRX_USER_SERIAL_KEY=1)
        expanded = []
        def count(text):
            number = Decimal(text.replace('，',',').replace(',','').replace('−','-').replace(' ','').replace('\u3000',''))
            if number != number.to_integral(): raise ValueError('Nonintegral source count')
            return int(number)
        if private:
            expanded.append(('NONE', 1 if values.get('未發現重大異常情形','').upper() == 'V' else 0, None))
            total = count(values['須持續追蹤改善件數']) if values.get('須持續追蹤改善件數') else 0
            if total > 0:
                counts = [sum(int(x) for x in re.findall(label+r'[：:︰]?\s*(\d+)件',detail)) for label in LABELS]
                if sum(counts) == 0: counts = [total,0,0,0,0]
                if sum(counts) != total: raise ValueError('Private count mismatch')
                expanded.extend((kind,n,None) for kind,n in zip(KINDS[1:],counts) if n>0)
        else:
            expanded.extend((kind,count(values[h]),None) for kind,h in zip(KINDS,HEADERS) if values.get(h))
        if detail: expanded.append(('TRACE',0,detail if private else None))
        for kind,n,factor in expanded:
            rows.append(dict(base,RPT_SEQ=len(rows),SITUATION=kind,COUNT=n,FACTOR=factor,_school=school))
    return rows, source_count

def main():
    parser=argparse.ArgumentParser(description=__doc__); parser.add_argument('--phase', choices=['before','after','date-fix','materialization','maintenance','capacity'], required=True); parser.add_argument('--reset',action='store_true'); args=parser.parse_args()
    if not __debug__: raise RuntimeError('Assertions required')
    cfg=json.loads((ROOT/'src/cli/.local/udb-acceptance-accounting-financial/appsettings.local.json').read_text())
    cs=cfg['ConnectionStrings']['HEIP_Conn_Test']; parts={k.strip().lower():v.strip() for t in cs.split(';') if '=' in t for k,v in [t.split('=',1)]}
    assert parts['server']=='127.0.0.1,14341' and parts['database']==DB
    db=pymssql.connect(server='127.0.0.1',port=14341,user=parts['user id'],password=parts['password'],database=DB,as_dict=True,autocommit=True)
    cur=db.cursor()
    def query(sql): cur.execute(sql); return cur.fetchall()
    assert query('SELECT DB_NAME() n')[0]['n']==DB
    def read_table(table):
        columns=query(f"SELECT c.name,t.name type FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id WHERE c.object_id=OBJECT_ID('dbo.{table}') ORDER BY c.column_id")
        projection=','.join(f"CONVERT(nvarchar(max),[{c['name']}]) AS [{c['name']}]" if c['type']=='varchar' else f"[{c['name']}]" for c in columns)
        return query(f'SELECT {projection} FROM dbo.{table} ORDER BY FINANCIAL_SITUATION_KEY,FINANCIAL_SITUATION_SERIAL_KEY')
    def state():
        return dict(main=read_table(MAIN),
                    log=read_table(MAIN+'_LOG'),
                    sequence=query("SELECT NOW_VALUE n FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'")[0]['n'])
    def digest(value): return hashlib.sha256(json.dumps(value,ensure_ascii=False,sort_keys=True,default=str).encode()).hexdigest()
    def reset():
        assert args.reset, 'Explicit --reset is required for fixed local acceptance DB'
        cur.execute(f"DELETE FROM dbo.{MAIN}_LOG; DELETE FROM dbo.{MAIN}; UPDATE dbo.SYS_SEQ SET NOW_VALUE=0 WHERE ID='SEQ_RPT';")
        assert state()==dict(main=[],log=[],sequence=0)
    lookup={r['code']:r['ukey'] for r in query("""SELECT RIGHT('00'+CAST(u.UNIVERSITY_ID AS VARCHAR),4) code,u.UNIVERSITY_KEY ukey
        FROM dbo.SYS_B_UNIVERSITY u WHERE u.ACTIVE='Y' AND u.IS_OLD='N' AND EXISTS
        (SELECT 1 FROM dbo.OPENDATA_B_SBRD_UNIVERSITY_MTL m WHERE m.STAT_UNIVERSITY_ID=u.UNIVERSITY_ID
        AND UPPER(LTRIM(RTRIM(m.UNIVERSITY_STATE)))='CURRENT')""")}
    refs={r['code'] for r in query("SELECT DISTINCT RIGHT('00'+CAST(UNIVERSITY_ID AS VARCHAR),4) code FROM dbo.SYS_B_UNIVERSITY")}
    env=dict(os.environ,IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT='Test',IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING=cs)
    binary=OUT/'before-bin/IPWeb.AccountingImport.Cli.dll' if args.phase=='before' else ROOT/'src/cli/src/IPWeb.AccountingImport.Cli/bin/Debug/net10.0/IPWeb.AccountingImport.Cli.dll'
    facts=dict(phase=args.phase,database=DB,sourceTier='A',runs=[],schema={})
    for table in (MAIN,MAIN+'_LOG'):
        actual=query(f"SELECT c.name,t.name type,c.max_length,c.is_nullable,c.is_identity FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id WHERE c.object_id=OBJECT_ID('dbo.{table}') ORDER BY c.column_id")
        snapshot=json.loads((OUT/'bootstrap/snapshot.json').read_text()); ddl=snapshot['tables'][table]['ddl']
        expected=[dict(name=n,type=t.lower(),max_length=int(length) if length else 4,is_nullable=0 if 'NOT NULL' in suffix else 1,is_identity=0)
            for n,t,length,suffix in re.findall(r'\[(\w+)\]\s+(INT|VARCHAR)(?:\((\d+)\))?([^,\n]*)',ddl,re.I)]
        assert actual==expected, (table,actual,expected)
        facts['schema'][table]=dict(columns=actual,documentedErdMatch=True)
    for manifest in sorted((OUT/'normalized').glob('*.manifest.json')):
        m=json.loads(manifest.read_text()); path=Path(m['outputPath']); sheet=m.get('outputSheet',m['sourceSheet']).strip()
        reset(); expected,source_count=expected_rows(path,lookup)
        codes={r['_school'] for r in expected}; assert not codes-refs
        groups=OrderedDict()
        for row in expected: groups.setdefault((row['YEAR'],row['UNIVERSITY_KEY']),[]).append(row)
        ordered=[row for g in groups.values() for row in g]
        expected=[{k:v for k,v in row.items() if k!='_school'} | {'FINANCIAL_SITUATION_KEY':f'{i+1:012X}'} for i,row in enumerate(ordered)]
        stem=m['configId']; runs=[]
        def invoke(target,run):
            command=['dotnet',str(binary),'financial-situation','import','--file',str(path),'--sheet',sheet,'--target',target]
            artifact=OUT/(args.phase+'-'+stem+'-artifact.json')
            if target=='json': command+=['--output',str(artifact)]
            process=subprocess.run(command,env=env,cwd=OUT,capture_output=True,text=True)
            outcome=json.loads(process.stdout); (OUT/(args.phase+'-'+stem+'-'+run+'.json')).write_text(json.dumps(outcome,ensure_ascii=False,indent=2))
            assert (process.returncode==0)==outcome['success'], outcome
            if run != 'second': assert outcome['success'], outcome
            runs.append(outcome)
            return artifact
        artifact=invoke('json','json'); assert state()==dict(main=[],log=[],sequence=0)
        invoke('mssql','first'); first=state(); assert len(first['main'])==len(expected) and not first['log'] and first['sequence']==len(expected)
        for e,a in zip(expected,first['main']):
            assert e=={k:v for k,v in a.items() if k!='TRX_DATE'}, (stem,e,a)
            assert re.fullmatch(r'\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}',a['TRX_DATE'])
        invoke('mssql','second'); second=state()
        if runs[-1]['success']:
            assert len(second['main'])==len(expected)==len(second['log']) and second['sequence']==first['sequence']
            first_text={key:(g[0]['RESULT'],g[0]['COMMENT']) for key,g in groups.items()}
            for old,new,log in zip(first['main'],second['main'],second['log']):
                result,comment=first_text[(old['YEAR'],old['UNIVERSITY_KEY'])]
                wanted=old | dict(FINANCIAL_SITUATION_SERIAL_KEY=2,RESULT=result,COMMENT=comment,TRX_DATE=new['TRX_DATE'])
                assert wanted==new
                assert old=={k:v for k,v in log.items() if k!='LOG_DATE'}
                assert re.fullmatch(r'\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}',log['LOG_DATE']) and log['LOG_DATE']==new['TRX_DATE']
        else:
            assert second==first, 'Failed second round must rollback all main/log/sequence state'
            assert [i['code'] for i in runs[-1]['issues']]==['UnexpectedImportError']
            assert 'colid 15' in runs[-1]['issues'][0]['message']
        sums={col:sum(r[col] for r in first['main']) for col in ('RPT_SEQ','YEAR','COUNT')}
        assert sums=={col:sum(r[col] for r in expected) for col in sums}
        item=dict(configId=stem,sourceRows=source_count,expandedRows=len(expected),sourceSha256=m['sourceSha256'],normalizedSha256=hashlib.sha256(path.read_bytes()).hexdigest(),
            sourceCodes=len(codes),missingReference=sorted(codes-refs),excludedCurrent=sorted(codes-lookup.keys()),firstMain=len(first['main']),secondLog=len(second['log']),sequence=second['sequence'],sums=sums,orderedValues=True,logAllColumns=runs[-1]['success'],secondSuccess=runs[-1]['success'],secondIssues=runs[-1]['issues'],rollbackStateUnchanged=second==first,
            stateHashes=[digest(first),digest(second)],traces=[r['stageTraces'] for r in runs],summaries=[r.get('persistence') for r in runs])
        if args.phase in ('after','date-fix','materialization','maintenance','capacity'):
            before=json.loads((OUT/('before-'+stem+'-artifact.json')).read_text()); after=json.loads(artifact.read_text())
            before['persistence'].pop('artifactPath');after['persistence'].pop('artifactPath');assert before==after
            item['jsonArtifactUnchanged']=True
        facts['runs'].append(item)
    facts['roleParitySuccess']=True
    facts['fullAcceptanceSuccess']=all(r['secondSuccess'] for r in facts['runs'])
    (OUT/(args.phase+'-facts.json')).write_text(json.dumps(facts,ensure_ascii=False,indent=2))
    print(json.dumps(dict(roleParitySuccess=True,fullAcceptanceSuccess=facts['fullAcceptanceSuccess'],phase=args.phase,runs=[{k:r[k] for k in ['configId','sourceRows','expandedRows','secondLog','sequence']} for r in facts['runs']]),ensure_ascii=False))
    if args.phase in ('date-fix','materialization','maintenance','capacity') and not facts['fullAcceptanceSuccess']:
        raise SystemExit(2)

if __name__=='__main__': main()
