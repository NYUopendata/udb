#!/usr/bin/env python3
"""Independent real-source oracle; SQLCMDPASSWORD supplies credentials.

University keys are read from actual reference snapshots. Eight education
codes are literal legacy constants and require no education-system lookup.
"""
import argparse
from collections import defaultdict
import hashlib
import json
from pathlib import Path
import re
import subprocess
from openpyxl import load_workbook
from acceptance_db.current_university import snapshot_current_universities

CODES=['D','MR','MT','4R','4T','2R','2T','5']
HEADERS=['設立別','學校類別','學校代碼','學校名稱','博士班','碩士班(日間)','碩士在職專班','學士班(日間)','學士班(進修)','二專(日間)','二專(進修)','五專']
COLUMNS=dict(RPT_SEQ='rptSeq',STUDB_STUDENT_KEY='studentKey',STUDB_STUDENT_SERIAL_KEY='studentSerialKey',YEAR='year',DATA_SOURCE='dataSource',UNIVERSITY_KEY='universityKey',EDU_SYSTEM_ID='educationSystemId',COUNT='count',HAVE_DATA='haveData',ACTIVE='active',TRX_DATE=None,TRX_USER_KEY='transactionUserKey',TRX_USER_SERIAL_KEY='transactionUserSerialKey')


def legacy_count(raw):
    text='' if raw is None else str(raw).strip('"').strip()
    if not text:return 0
    if re.fullmatch(r'(?:0[xX]|&[hH]|#)[0-9a-fA-F]+',text):
        prefix=1 if text.startswith('#') else 2;number=int(text[prefix:],16)
        if 2**31<=number<=2**32-1:number-=2**32
    elif re.fullmatch(r'[+-]?[0-9]+',text):number=int(text)
    else:raise ValueError('Invalid converter integer')
    if not -(2**31)<=number<=2**31-1:raise ValueError('Int32 overflow')
    return number


def project(source,year,universities):
    result=[]
    for row in source:
        for code,cell in zip(CODES,row[4:12]):
            index=len(result)
            result.append(dict(rptSeq=index,studentKey=f'{index+1:012X}',studentSerialKey=1,year=year,dataSource='STUDB',universityKey=universities[row[2].zfill(4)],educationSystemId=code,count=legacy_count(cell),haveData='Y',active='N',transactionUserKey='Robot',transactionUserSerialKey=1))
    return result


def rows(path,sheet,skip):
    workbook=load_workbook(path,read_only=True,data_only=True)
    try:return [['' if v is None else str(v) for v in row] for row in list(workbook[sheet].values)[skip:] if any(v is not None for v in row)]
    finally:workbook.close()


def sql(args,query):
    result=subprocess.run(['sqlcmd','-S',args.server,'-U','sa','-C','-b','-d',args.database,'-h','-1','-y','0','-w','65535','-Q','SET NOCOUNT ON; '+query],capture_output=True,text=True)
    if result.returncode:raise RuntimeError('Isolated SQL verification failed; credentials omitted')
    return result.stdout.strip()


def sql_json(args,query):
    return json.loads(''.join(sql(args,query).splitlines()))


def main():
    parser=argparse.ArgumentParser()
    for name in ['source','normalized','run-dir','ddl','output']:parser.add_argument('--'+name,required=True,type=Path)
    for name in ['server','database']:parser.add_argument('--'+name,required=True)
    args=parser.parse_args()
    original=rows(args.source,'114在學生',1);normalized=rows(args.normalized,'114在學生',1)
    assert original==normalized and len(original)==147 and all(len(r)==12 for r in original)
    assert rows(args.normalized,'114在學生',0)[0]==HEADERS
    source_headers=rows(args.source,'114在學生',0)[0]
    assert source_headers==HEADERS[:2]+['學校統計處代碼']+HEADERS[3:]
    year=114
    university_raw=snapshot_current_universities(args,sql_json)
    assert len({r['ID'] for r in university_raw})==len(university_raw),'Ambiguous university reference'
    universities={r['ID']:r['K'] for r in university_raw}
    snapshot=dict(degreeSource='fixed_legacy_codes_no_lookup_no_simulation',universities=university_raw)
    (args.run_dir/'reference-snapshot.json').write_text(json.dumps(snapshot,ensure_ascii=False,indent=2)+'\n')
    expected=project(original,year,universities)
    assert len(expected)==1176
    artifact=json.loads((args.run_dir/'write-plan.json').read_text())
    assert artifact['writePlan']['rows']==expected
    assert artifact['persistence']['hasDatabaseSideEffects'] is False
    for label in ['full-json','full-mssql','second-mssql']:
        outcome=json.loads((args.run_dir/(label+'-outcome.json')).read_text())
        assert outcome['success'] and outcome['sourceRowCount']==147 and outcome['preparedRowCount']==1176
        assert [t['stage'] for t in outcome['stageTraces']]==['ReadSource','Validate','ApplyBusinessRules','ShapeTarget','PrepareWrite','Commit','ProjectResult']
    failed=json.loads((args.run_dir/'bulk-failure-outcome.json').read_text())
    assert not failed['success'] and failed['sourceRowCount']==147
    assert any(i['code']=='UnexpectedImportError' for i in failed['issues'])
    exported=sql(args,'SELECT (SELECT r.* FOR JSON PATH,WITHOUT_ARRAY_WRAPPER,INCLUDE_NULL_VALUES) FROM STUDB_STUDENT_STATISTICS r ORDER BY RPT_SEQ')
    (args.run_dir/'db-ordered.jsonl').write_text(exported+'\n')
    database=[json.loads(line) for line in exported.splitlines() if line.strip()];assert len(database)==2352
    expected_groups=defaultdict(lambda:[0]*2);actual_groups=defaultdict(lambda:[0]*2)
    for index,actual in enumerate(database):
        planned=expected[index%1176];assert list(actual)==list(COLUMNS)
        for column,field in COLUMNS.items():
            wanted=index if column=='RPT_SEQ' else f'{index+1:012X}' if column=='STUDB_STUDENT_KEY' else planned.get(field)
            if column=='TRX_DATE':assert re.fullmatch(r'\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}',actual[column])
            else:assert actual[column]==wanted,(index,column,actual[column],wanted)
        bucket=(planned['year'],planned['educationSystemId'])
        expected_groups[bucket]=[x+y for x,y in zip(expected_groups[bucket],[1,planned['count']])]
        actual_groups[bucket]=[x+y for x,y in zip(actual_groups[bucket],[1,actual['COUNT']])]
    assert expected_groups==actual_groups
    sequence=int(sql(args,"SELECT NOW_VALUE FROM SYS_SEQ WHERE ID='SEQ_RPT'"));assert sequence==2352
    schema=sql_json(args,"SELECT c.name,t.name AS sqlType,c.max_length AS maxLength,c.precision,c.scale,c.is_nullable AS nullable FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id WHERE c.object_id=OBJECT_ID('dbo.STUDB_STUDENT_STATISTICS') ORDER BY c.column_id FOR JSON PATH")
    ddl_columns=re.findall(r'^\s*\[([A-Z_]+)\]\s+(INT|NVARCHAR|VARCHAR)(?:\((\d+)\))?(\s+NOT NULL)?',args.ddl.read_text(),re.M)
    probe=json.loads((args.run_dir/'datatable-model-schema.json').read_text())
    assert len(ddl_columns)==len(schema)==len(probe['columns'])==len(probe['model'])==13
    for (name,typ,length,required),db,table,model in zip(ddl_columns,schema,probe['columns'],probe['model']):
        assert name==db['name']==table['name']==model['name']
        assert (not bool(required))==bool(db['nullable'])==table['nullable']==model['nullable']
        assert ('Int32' if typ=='INT' else 'String')==table['clrType']==model['clrType']
        assert typ.lower()==db['sqlType']
        if typ!='INT':assert int(length)==table['maxLength'] and int(length)*(2 if typ=='NVARCHAR' else 1)==db['maxLength']
    ledger=json.loads((args.run_dir/'sequential-ledger.json').read_text())
    assert ledger[0]['before'].split()==ledger[0]['after'].split()==['0','0','-1']
    assert ledger[1]['after'].split()==['1176','1176','1175']
    assert ledger[2]['after'].split()==['2352','2352','2351']
    assert ledger[3]['label']=='bulk-failure' and ledger[3]['before']==ledger[3]['after']==ledger[2]['after']
    paths=[args.source,args.normalized,args.ddl,args.run_dir/'reference-snapshot.json',args.run_dir/'university-lookup-snapshot.json']
    report=dict(schema='ipweb.student.studb-student.acceptance.v1',success=True,degreeSource='fixed_legacy_codes_no_lookup_no_simulation',
        sourceRows=147,preparedRowsPerRun=1176,databaseRows=2352,sequenceNowValue=2352,academicYear=year,
        normalizedSourceParity='PASS',full13ColumnSourceJsonDbParity='PASS',schemaProductionDdlParity='PASS',
        numericBucketCount=len(expected_groups),groupedNumericParity='PASS',zeroTargetRows=sum(r['COUNT']==0 for r in database),failedBulkRollback='PASS',
        database=args.database,ledger=ledger,schemaColumns=schema,provenance={str(p):hashlib.sha256(p.read_bytes()).hexdigest() for p in paths},
        groupedTotals=[dict(year=k[0],educationSystemId=k[1],values=v) for k,v in sorted(expected_groups.items())])
    args.output.write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n')
    print(json.dumps({k:v for k,v in report.items() if k not in ('schemaColumns','provenance','groupedTotals','ledger')}))
    return 0 if report['success'] else 2

if __name__=='__main__':raise SystemExit(main())
