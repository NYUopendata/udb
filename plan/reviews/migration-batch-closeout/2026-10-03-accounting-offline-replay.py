"""Task-scoped full accounting source replay against the exact owned local DB."""
import argparse
from collections import OrderedDict
from datetime import datetime
from decimal import Decimal
import hashlib
import importlib
import json
import os
from pathlib import Path
import re
import subprocess
import sys
import pymssql

ROOT = Path(__file__).resolve().parents[3]
OUT = None
DB = None
PORT = None
MODE = None
sys.path.insert(0, str(ROOT / 'src/cli/tools/acceptance'))
from oracles.financial_situation import expected_rows as financial_rows

COMMANDS = {
    'ACCOUNTING_CASH_FLOWS_STATEMENT': ('cash-flows', 'cash_flows'),
    'ACCOUNTING_TUITIONS_FEES_INCOME': ('tuitions-fees-income', 'tuitions_fees_income'),
    'ACCOUNTING_BALANCE_SHEET': ('balance-sheet', 'balance_sheet'),
    'ACCOUNTING_WEB_ADDRESS': ('web-address', 'web_address'),
    'ACCOUNTING_RELATED_RATIO': ('related-ratio', 'related_ratio'),
    'ACCOUNTING_PRIVATE_ALL_INCOMES': ('private-all-incomes', 'private_all_incomes'),
    'ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE': ('private-current-expenditure', 'private_current_expenditure'),
    'ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE': ('private-capital-expenditure', 'private_capital_expenditure'),
    'ACCOUNTING_BALANCE_OF_PAYMENTS': ('balance-of-payments', 'balance_of_payments'),
    'ACCOUNTING_FINANCIAL_SITUATION': ('financial-situation', None),
}

def sha(path): return hashlib.sha256(path.read_bytes()).hexdigest()
def digest(value): return hashlib.sha256(json.dumps(value, sort_keys=True, default=str, ensure_ascii=False).encode()).hexdigest()
def save(path, value): path.write_text(json.dumps(value, ensure_ascii=False, default=str, indent=2))

def json_parity(artifact, expected):
    actual = artifact['writePlan']['rows']
    assert len(actual) == len(expected)
    aliases = {'trxuserkey':'transactionuserkey', 'trxuserserialkey':'transactionuserserialkey'}
    for i,(wanted,row) in enumerate(zip(expected,actual)):
        fields = {k.lower():v for k,v in row.items()}
        consumed = set()
        for column,value in wanted.items():
            if column == '_school': continue
            key = aliases.get(column.replace('_','').lower(), column.replace('_','').lower())
            temporary = 'temporary' + key
            if temporary in fields:
                assert fields[temporary].startswith('DRYRUN-') and fields[temporary].endswith(f'{i+1:06d}')
                consumed.add(temporary); continue
            consumed.add(key)
            got = fields.get(key)
            if isinstance(got, (int, float, Decimal)):
                assert Decimal(str(value)) == Decimal(str(got)), (i,column,value,got)
            elif value is None:
                assert got is None, (i,column,value,got)
            else:
                assert str(value) == str(got), (i,column,value,got)
        assert not set(fields)-consumed, ('Unexpected JSON fields', set(fields)-consumed)

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--phase',required=True);p.add_argument('--reset',action='store_true');args=p.parse_args()
    assert re.fullmatch('[a-z0-9-]+',args.phase) and args.reset
    dest=OUT / args.phase; dest.mkdir(exist_ok=False)
    snapshot=json.loads((OUT/'bootstrap/snapshot.json').read_text())
    assert snapshot['destination']==DB and sha(OUT/'bootstrap/bootstrap.sql')==snapshot['sqlSha256']
    cfg=json.loads((ROOT/('src/cli/.local/udb-acceptance-accounting-offline-' + MODE + '/appsettings.local.json')).read_text())
    cs=cfg['ConnectionStrings']['HEIP_Conn_Test']
    parts={k.strip().lower():v.strip() for t in cs.split(';') if '=' in t for k,v in [t.split('=',1)]}
    assert parts['server']==f'127.0.0.1,{PORT}' and parts['database']==DB
    db=pymssql.connect(server='127.0.0.1',port=PORT,user=parts['user id'],password=parts['password'],database=DB,as_dict=True,autocommit=True)
    cursor=db.cursor()
    def query(sql): cursor.execute(sql);return cursor.fetchall()
    assert query('SELECT DB_NAME() n')[0]['n']==DB
    facts=dict(phase=args.phase, revision=subprocess.check_output(['git','rev-parse','HEAD'],cwd=ROOT,text=True).strip(),
        database=DB, targetSchemaMode='offline_identity_hypothesis', logMode=MODE, evidenceTier='A', formalReplay='NOT_RUN', schema={}, profiles=[])
    schemas={}
    for table in list(COMMANDS)+['ACCOUNTING_FINANCIAL_SITUATION_LOG']:
        ddl=snapshot['tables'][table]['ddl']
        actual=query(f"SELECT c.name,t.name type,c.max_length,c.precision,c.scale,c.is_nullable,c.is_identity FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id WHERE c.object_id=OBJECT_ID('dbo.{table}') ORDER BY c.column_id")
        expected=[]
        for name,typ,size,scale,suffix in re.findall(r'^\s*\[(\w+)\]\s+(INT|VARCHAR|DECIMAL)(?:\((\d+)(?:,\s*(\d+))?\))?([^\n]*)',ddl,re.I|re.M):
            typ=typ.lower();precision=int(size) if typ=='decimal' else 10 if typ=='int' else 0
            length=int(size) if typ=='varchar' else 4 if typ=='int' else 5 if precision<=9 else 9 if precision<=19 else 13 if precision<=28 else 17
            expected.append(dict(name=name,type=typ,max_length=length,precision=precision,scale=int(scale or 0),is_nullable=int('NOT NULL' not in suffix.upper()),is_identity=int('IDENTITY(' in suffix.upper())))
        assert actual==expected,(table,'Schema drift',actual,expected)
        pk=query(f"SELECT c.name FROM sys.indexes i JOIN sys.index_columns ic ON i.object_id=ic.object_id AND i.index_id=ic.index_id JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id WHERE i.object_id=OBJECT_ID('dbo.{table}') AND i.is_primary_key=1 ORDER BY ic.key_ordinal")
        match=re.search(r'PRIMARY KEY\s*\(([^)]+)\)',ddl,re.I)
        assert [r['name'] for r in pk]==(re.findall(r'\[(\w+)\]',match[1]) if match else [])
        identity = snapshot['tables'][table]['offlineIdentity']
        identity_rows = query(f"SELECT CONVERT(bigint,seed_value) seed,CONVERT(bigint,increment_value) increment FROM sys.identity_columns WHERE object_id=OBJECT_ID('dbo.{table}')")
        assert identity_rows == ([dict(seed=identity['seed'],increment=identity['increment'])] if identity['enabled'] else [])
        schemas[table]=actual;facts['schema'][table]=dict(columns=actual,primaryKey=pk,offlineReconstructionMatch=True,identity=identity)
    def rows(table):
        projection=','.join(f"CONVERT(nvarchar(max),[{c['name']}]) AS [{c['name']}]" if c['type']=='varchar' else f"[{c['name']}]" for c in schemas[table])
        order='FINANCIAL_SITUATION_KEY,FINANCIAL_SITUATION_SERIAL_KEY' if 'FINANCIAL_SITUATION' in table else 'RPT_SEQ'
        return query(f'SELECT {projection} FROM dbo.[{table}] ORDER BY {order}')
    def seq(): return query("SELECT NOW_VALUE n FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'")[0]['n']
    def state(table): return dict(main=rows(table),log=rows(table+'_LOG') if table=='ACCOUNTING_FINANCIAL_SITUATION' else [],sequence=seq())
    current="""SELECT RIGHT('00'+CAST(u.UNIVERSITY_ID AS VARCHAR),4) code,u.UNIVERSITY_KEY ukey FROM dbo.SYS_B_UNIVERSITY u WHERE u.ACTIVE='Y' AND u.IS_OLD='N' AND EXISTS (SELECT 1 FROM dbo.OPENDATA_B_SBRD_UNIVERSITY_MTL m WHERE m.STAT_UNIVERSITY_ID=u.UNIVERSITY_ID AND UPPER(LTRIM(RTRIM(m.UNIVERSITY_STATE)))='CURRENT')"""
    lookup_rows=query(current);lookup={r['code']:r['ukey'] for r in lookup_rows}
    assert len(lookup)==len(lookup_rows),'Ambiguous current school'
    # Older CLI validators accepted null IS_OLD; use current policy and expose any corpus difference.
    older=query(current.replace("u.IS_OLD='N'", "ISNULL(u.IS_OLD,'N')<>'Y'"))
    assert {r['code']:r['ukey'] for r in older}==lookup,'Reference predicate corpus differs'
    refs={r['code'] for r in query("SELECT DISTINCT RIGHT('00'+CAST(UNIVERSITY_ID AS VARCHAR),4) code FROM dbo.SYS_B_UNIVERSITY")}
    facts['reference']=dict(currentCount=len(lookup),allCodeCount=len(refs),olderValidatorPredicateSameOnSnapshot=True)
    prepare=json.loads((OUT/'prepare-facts.json').read_text())
    manifests={m['configId']:m for path in (OUT/'normalized').glob('*/*.manifest.json') for m in [json.loads(path.read_text())]}
    env=dict(os.environ,IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT='Test',IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING=cs)
    binary=ROOT/'src/cli/src/IPWeb.AccountingImport.Cli/bin/Debug/net10.0/IPWeb.AccountingImport.Cli.dll'
    facts['binarySha256']=sha(binary)
    for profile in prepare['profiles']:
        config=profile['config_id'];m=manifests[config];path=Path(m['outputPath']);table=profile['target_table'];cmd,modname=COMMANDS[table]
        item=dict(configId=config,table=table,sourceSha256=m['sourceSha256'],normalizedSha256=sha(path),success=False)
        facts['profiles'].append(item)
        try:
            assert sha(Path(m['sourcePath']))==m['sourceSha256'] and sha(path)==m['outputSha256']
            assert m['dataChecksum']==m['expectedDataChecksum']
            if table=='ACCOUNTING_FINANCIAL_SITUATION':cursor.execute('TRUNCATE TABLE dbo.ACCOUNTING_FINANCIAL_SITUATION_LOG;')
            cursor.execute(f"TRUNCATE TABLE dbo.[{table}]; UPDATE dbo.SYS_SEQ SET NOW_VALUE=0 WHERE ID='SEQ_RPT';")
            initial=state(table);assert initial==dict(main=[],log=[],sequence=0)
            sheet=m.get('outputSheet',m['sourceSheet']).strip()
            def capture_financial(before,phase):
                before_path=dest/(config+'-'+phase+'-before.json')
                # Caller invokes this capture before the corresponding import.
                save(before_path,before)
                return before_path
            def check_financial(before_path,phase,main_first):
                argv=[sys.executable,str(ROOT/'src/cli/tools/acceptance/verify_financial_situation_mssql_acceptance.py'),
                    '--xlsx',str(path),'--sheet',sheet,'--before',str(before_path),
                    '--server',f'127.0.0.1,{PORT}','--database',DB,
                    '--expected-first-rpt-seq',str(main_first),'--expected-rpt-seq-increment','3',
                    '--log-mode','identity' if MODE=='identity' else 'copy']
                if MODE=='identity':argv+=['--expected-first-log-rpt-seq','1001','--expected-log-rpt-seq-increment','7']
                checked=subprocess.run(argv,env=dict(os.environ,MSSQL_SA_PASSWORD=parts['password']),capture_output=True,text=True)
                report=json.loads(checked.stdout);save(dest/(config+'-'+phase+'-standalone.json'),report)
                assert checked.returncode==0 and report['success'],('Financial standalone',report.get('mismatches'))
                item[phase+'StandaloneVerifierPassed']=True
            def invoke(target,phase):
                argv=['dotnet',str(binary),cmd,'import','--file',str(path),'--sheet',sheet,'--target',target]
                artifact=dest/(config+'-artifact.json')
                if target=='json':argv+=['--output',str(artifact)]
                proc=subprocess.run(argv,cwd=dest,env=env,capture_output=True,text=True)
                result=json.loads(proc.stdout)
                save(dest/(config+'-'+phase+'.json'),result)
                assert (proc.returncode==0)==result['success']
                return result,artifact
            if modname:
                verifier=importlib.import_module('verify_'+modname+'_mssql_acceptance')
                raw_expected=verifier.read_expected_rows(path,sheet,0)
                expected,count=raw_expected if isinstance(raw_expected,tuple) else (raw_expected,m['dataRowCount'])
                codes={r.university_id for r in expected}
                json_expected=[dict(r.values,UNIVERSITY_KEY=lookup.get(r.university_id,'')) for r in expected]
            else:
                expected,count=financial_rows(path,lookup);codes={r['_school'] for r in expected}
                json_expected=[{k:v for k,v in row.items() if k!='_school'}|{'FINANCIAL_SITUATION_KEY':f'{i+1:012X}'} for i,row in enumerate(expected)]
            item.update(sourceRows=count,expandedRows=len(expected),missingReference=sorted(codes-refs),excludedCurrent=sorted(codes-lookup.keys()))
            assert count==m['dataRowCount']
            assert not codes-refs
            result,artifact=invoke('json','json');item['jsonSuccess']=result['success'];assert result['success']
            assert state(table)==initial
            json_parity(json.loads(artifact.read_text(),parse_float=Decimal),json_expected);item['jsonValuesMatch']=True
            if not modname:first_before=capture_financial(initial,'first')
            first_result,_=invoke('mssql','first');first=state(table);item['firstSuccess']=first_result['success']
            item['firstStateHash']=digest(first)
            if not first_result['success']:
                item['firstFailureRollbackUnchanged']=first==initial
            assert first_result['success']
            if modname:
                def compare(wanted,sourcecount,actual,sequence):
                    db_rows=[{k:str(v) if v is not None else 'NULL' for k,v in row.items()} for row in actual]
                    params=[wanted]+([sourcecount] if isinstance(raw_expected,tuple) else [])+[db_rows,lookup,0,sequence]
                    return verifier.compare(*params)
                sql_source=verifier.read_expected_rows(path,sheet,0,expected_first_rpt_seq=101,expected_rpt_seq_increment=3)
                expected=sql_source[0] if isinstance(sql_source,tuple) else sql_source
                parity=compare(expected,count,first['main'],first['sequence']);save(dest/(config+'-first-parity.json'),parity)
                assert parity['success'],('First source parity',parity['mismatches'][:3])
                # Also exercise the permanent standalone entrypoint and its real SQL transport.
                verify_args=[sys.executable,str(ROOT/'src/cli/tools/acceptance'/('verify_'+modname+'_mssql_acceptance.py')),
                    '--xlsx',str(path),'--sheet',sheet,'--container','udb-acceptance-accounting-offline-'+MODE,
                    '--database',DB,'--expected-first-rpt-seq','101','--expected-rpt-seq-increment','3']
                verified=subprocess.run(verify_args,cwd=dest,env=dict(os.environ,MSSQL_SA_PASSWORD=parts['password']),capture_output=True,text=True)
                standalone=json.loads(verified.stdout);save(dest/(config+'-standalone.json'),standalone)
                item['standaloneVerifierPassed']=verified.returncode==0 and standalone['success']
                assert item['standaloneVerifierPassed'], ('Standalone verifier',standalone.get('mismatches',[])[:3])
            else:
                groups=OrderedDict()
                for row in expected:groups.setdefault((row['YEAR'],row['UNIVERSITY_KEY']),[]).append(row)
                ordered=[r for g in groups.values() for r in g]
                sql_expected=[{k:v for k,v in r.items() if k!='_school'}|{'FINANCIAL_SITUATION_KEY':f'{i+1:012X}', 'RPT_SEQ':101+3*i} for i,r in enumerate(ordered)]
                assert sql_expected==[{k:v for k,v in r.items() if k!='TRX_DATE'} for r in first['main']]
                assert not first['log'] and first['sequence']==len(expected)
                item['numericSums']={c:sum(r[c] for r in first['main']) for c in ['RPT_SEQ','YEAR','COUNT']}
                assert item['numericSums']=={c:sum(r[c] for r in sql_expected) for c in item['numericSums']}
            item['firstValuesMatch']=True
            if not modname:
                check_financial(first_before,'first',101)
                second_before=capture_financial(first,'second')
            second_result,_=invoke('mssql','second');second=state(table)
            item.update(secondSuccess=second_result['success'],secondIssues=second_result['issues'],stateHashes=[digest(first),digest(second)],rollbackStateUnchanged=first==second)
            if second_result['success']:
                if modname:
                    second_by_seq={r['RPT_SEQ']:r for r in second['main']}
                    assert all(second_by_seq.get(r['RPT_SEQ'])==r for r in first['main']), 'Previously committed row changed'
                    item['firstRowsAllColumnsPreserved']=True
                    raw_second=verifier.read_expected_rows(path,sheet,len(expected),expected_first_rpt_seq=101+3*len(expected),expected_rpt_seq_increment=3)
                    expected_second=raw_second[0] if isinstance(raw_second,tuple) else raw_second
                    combined=expected+expected_second
                    combined.sort(key=lambda r:int(r.values['RPT_SEQ']))
                    parity=compare(combined,count*2,second['main'],second['sequence']);save(dest/(config+'-second-parity.json'),parity)
                    assert parity['success'],('Second source parity',parity['mismatches'][:3])
                else:
                    assert len(second['main'])==len(expected)==len(second['log']) and second['sequence']==first['sequence']
                    first_text={key:(g[0]['RESULT'],g[0]['COMMENT']) for key,g in groups.items()}
                    for index,(old,new,log) in enumerate(zip(first['main'],second['main'],second['log'])):
                        result,comment=first_text[(old['YEAR'],old['UNIVERSITY_KEY'])]
                        assert old|dict(FINANCIAL_SITUATION_SERIAL_KEY=2,RESULT=result,COMMENT=comment,TRX_DATE=new['TRX_DATE'])==new
                        # QueryService promises no within-group ordering. Check the independent
                        # LOG identity set separately, and compare snapshots by business key.
                        excluded = {'RPT_SEQ'} if MODE=='identity' else set()
                        assert {k:v for k,v in old.items() if k not in excluded}=={k:v for k,v in log.items() if k not in excluded|{'LOG_DATE'}} and log['LOG_DATE']==new['TRX_DATE']
                    if MODE=='identity':
                        assert sorted(r['RPT_SEQ'] for r in second['log'])==[1001+7*i for i in range(len(expected))]
                    item['logNumericSums']={c:sum(r[c] for r in second['log']) for c in ['RPT_SEQ','YEAR','COUNT']}
                    expected_log_sum = sum(1001+7*i for i in range(len(expected))) if MODE=='identity' else sum(r['RPT_SEQ'] for r in first['main'])
                    assert item['logNumericSums']['RPT_SEQ']==expected_log_sum
                    assert all(item['logNumericSums'][c]==sum(r[c] for r in first['main']) for c in ['YEAR','COUNT'])
                item['secondValuesMatch']=True
                if not modname:check_financial(second_before,'second',101+3*len(first['main']))
            else:
                assert first==second,'Partial mutation on failed second import'
            for r in first['main']+second['main']+second['log']:
                for col in ('TRX_DATE','LOG_DATE'):
                    if col in r: assert len(r[col])==19 and datetime.strptime(r[col],'%Y/%m/%d %H:%M:%S')
            item['datesValid']=True
            item['success']=second_result['success']
        except Exception as exc:
            item['failure']=str(exc)
        save(dest/'facts.json',facts)
        print(json.dumps({k:item[k] for k in ('configId','success','firstSuccess','secondSuccess','failure') if k in item}),flush=True)
    # Public/private profiles share a physical table: no reset between their imports.
    web_profiles=[p for p in prepare['profiles'] if p['target_table']=='ACCOUNTING_WEB_ADDRESS']
    assert len(web_profiles)==2
    cursor.execute("TRUNCATE TABLE dbo.ACCOUNTING_WEB_ADDRESS; UPDATE dbo.SYS_SEQ SET NOW_VALUE=37 WHERE ID='SEQ_RPT';")
    expected_shared=[]; previous=[]; start=37
    shared=dict(success=False,profileCount=2,sequenceStart=37,identitySeed=101,identityIncrement=3)
    facts['sharedWeb']=shared
    try:
        verifier=importlib.import_module('verify_web_address_mssql_acceptance')
        for profile in web_profiles:
            m=manifests[profile['config_id']]; path=Path(m['outputPath']); sheet=m.get('outputSheet',m['sourceSheet']).strip()
            assert sha(Path(m['sourcePath']))==m['sourceSha256'] and sha(path)==m['outputSha256']
            wanted=verifier.read_expected_rows(path,sheet,start,expected_first_rpt_seq=101+3*len(expected_shared),expected_rpt_seq_increment=3)
            argv=['dotnet',str(binary),'web-address','import','--file',str(path),'--sheet',sheet,'--target','mssql']
            proc=subprocess.run(argv,cwd=dest,env=env,capture_output=True,text=True)
            result=json.loads(proc.stdout);save(dest/(profile['config_id']+'-shared.json'),result)
            assert proc.returncode==0 and result['success']
            expected_shared+=wanted;start+=len(wanted)
            actual=rows('ACCOUNTING_WEB_ADDRESS')
            assert actual[:len(previous)]==previous, 'Shared-table old rows changed'
            db_rows=[{k:str(v) if v is not None else 'NULL' for k,v in row.items()} for row in actual]
            parity=verifier.compare(expected_shared,db_rows,lookup,37,seq())
            assert parity['success'], parity['mismatches'][:3]
            save(dest/(profile['config_id']+'-shared-parity.json'),parity)
            previous=actual
        shared.update(success=True,rowCount=len(previous),sequenceEnd=seq(),stateHash=digest(previous))
    except Exception as exc:
        shared['failure']=str(exc)
    facts['sourcesUnchanged']=all(sha(Path(s['path']))==s['sha256'] for s in prepare['sources'])
    facts['success']=len(facts['profiles'])==13 and all(p['success'] for p in facts['profiles']) and facts['sourcesUnchanged'] and shared['success']
    save(dest/'facts.json',facts)
    if not facts['success']:raise SystemExit(2)

if __name__=='__main__':
    if not __debug__:raise SystemExit('Assertions required')
    parser = argparse.ArgumentParser(add_help=False)
    parser.add_argument('--log-mode', choices=['plain','identity'], required=True)
    mode_args, rest = parser.parse_known_args()
    MODE = mode_args.log_mode
    OUT = ROOT / ('src/cli/.local/accounting-offline-20261003-' + MODE)
    DB = 'IPWEB_ACCOUNTING_OFFLINE_20261003_' + MODE.upper()
    PORT = 14343 if MODE == 'plain' else 14344
    sys.argv = [sys.argv[0]] + rest
    main()
