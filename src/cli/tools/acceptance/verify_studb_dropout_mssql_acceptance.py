#!/usr/bin/env python3
"""Independent real-source oracle; SQLCMDPASSWORD supplies credentials.

Lookup keys are read from actual reference snapshots. Simulation is explicit,
and incomplete real degree coverage cannot be signed off as PASS.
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

NUMERIC=['totalDropOutByYear','originalSchool','otherSchool','notStudying','originalSameDegree','originalDifferentDegree','otherSameDegree','otherDifferentDegree']
COLUMNS=dict(RPT_SEQ='rptSeq',YEAR='year',DATA_SOURCE='dataSource',UNIVERSITY_KEY='universityKey',EDU_SYSTEM_ID='educationSystemId',
    TOTAL_DROP_UP_BY_YEAR=NUMERIC[0],STUDY_IN_ORIGINAL_SCHOOL_ON_FIRST_SEMISTER_OF_NEXT_YEAR=NUMERIC[1],
    STUDY_IN_OTHER_SCHOOL_ON_FIRST_SEMISTER_OF_NEXT_YEAR=NUMERIC[2],NOT_STUDY_ON_FIRST_SEMISTER_OF_NEXT_YEAR=NUMERIC[3],
    STUDY_IN_ORIGINAL_SAME_SYSTEM=NUMERIC[4],STUDY_IN_ORIGINAL_DIFF_SYSTEM=NUMERIC[5],
    STUDY_IN_OTHER_SAME_SYSTEM=NUMERIC[6],STUDY_IN_OTHER_DIFF_SYSTEM=NUMERIC[7],ACTIVE='active',TRX_DATE=None,
    TRX_USER_KEY='transactionUserKey',TRX_USER_SERIAL_KEY='transactionUserSerialKey')


def legacy_int(raw):
    text='' if raw is None else str(raw).strip()
    if not re.fullmatch(r'[+-]?[0-9]+',text):raise ValueError('Invalid signed integer')
    number=int(text)
    if not -(2**31)<=number<=2**31-1:raise ValueError('Int32 overflow')
    return number


def project(row,year,index,universities,degrees):
    return dict(rptSeq=index,year=year,dataSource='STUDB',universityKey=universities[row[2].strip().zfill(4)],
        educationSystemId=degrees.get(row[4].strip(),''),**dict(zip(NUMERIC,[legacy_int(x) for x in row[5:13]])),
        active='N',transactionUserKey='Robot',transactionUserSerialKey=1)


def reference_status(mode,names,degrees):
    missing=sorted(name for name in names if not degrees.get(name))
    return dict(referenceCoverageComplete=not missing,missingEducationSystemNames=missing,
        realReferenceAcceptance='NOT_RUN' if mode=='simulated' else 'INCOMPLETE' if missing else 'PASS')


def degree_lookup(records):
    result = {}
    for record in records:
        name, code = record['N'], record['K'].strip()
        if name in result and result[name] != code:
            raise ValueError('Ambiguous education system reference')
        result[name] = code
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


def require_source_decision(decision, source_sha, literal_header):
    if (decision.get('sourceSha256') != source_sha or decision.get('sheet') != '退學(全)'
        or decision.get('sourceConflict', {}).get('state') != 'APPROVED_BY_USER_HEADER_TYPO'
        or decision.get('sourceConflict', {}).get('literalTotalHeader') != literal_header
        or decision.get('alternateLegacy', {}).get('state') != 'SUPERSEDED_BY_CANONICAL_DROPOUT'):
        raise ValueError('Source typo/entry decision or source identity is not approved')


def main():
    parser=argparse.ArgumentParser()
    for name in ['source','normalized','run-dir','ddl','output','source-decision']:parser.add_argument('--'+name,required=True,type=Path)
    for name in ['server','database']:parser.add_argument('--'+name,required=True)
    parser.add_argument('--reference-mode',choices=['simulated','real'],required=True)
    parser.add_argument('--reference-fixture',type=Path)
    args=parser.parse_args()
    if args.reference_mode=='simulated' and not args.reference_fixture:parser.error('simulated mode requires explicit fixture')
    original=rows(args.source,'退學(全)',2);normalized=rows(args.normalized,'退學(全)',1)
    assert original==normalized and len(original)==633 and all(len(r)==13 for r in original)
    assert rows(args.normalized,'退學(全)',0)[0] == ['設立別','學校類別','學校代碼','學校名稱','學位','該學年度至學期底總退學人數','次學年度第1學期原校在學','次學年度第1學期他校在學','次學年度第1學期未在學者','原校在學同學位','原校在學不同學位','他校在學同學位','他校在學不同學位']
    header=rows(args.source,'退學(全)',0)[0][5]
    require_source_decision(json.loads(args.source_decision.read_text()), hashlib.sha256(args.source.read_bytes()).hexdigest(), header)
    year=int(re.fullmatch(r'(\d+)學年度至學期底總(?:休|退)學人數',header)[1]);assert year==113
    degrees_raw=sql_json(args,'SELECT HEIP_EDU_SYSTEM_NAME AS N,HEIP_EDU_SYSTEM AS K FROM SYS_HEIP_EDU_SYSTEM FOR JSON PATH')
    university_raw=snapshot_current_universities(args,sql_json)
    assert len({r['ID'] for r in university_raw})==len(university_raw),'Ambiguous university reference'
    degrees=degree_lookup(degrees_raw);universities={r['ID']:r['K'] for r in university_raw}
    if args.reference_mode=='simulated':
        fixture=json.loads(args.reference_fixture.read_text());assert fixture['mode']=='simulated'
        assert degrees=={r['heip_edu_system_name']:r['heip_edu_system'] for r in fixture['rows']}
    snapshot=dict(referenceMode=args.reference_mode,educationSystems=degrees_raw,universities=university_raw)
    (args.run_dir/'reference-snapshot.json').write_text(json.dumps(snapshot,ensure_ascii=False,indent=2)+'\n')
    coverage=reference_status(args.reference_mode,{r[4].strip() for r in original},degrees)
    expected=[project(row,year,i,universities,degrees) for i,row in enumerate(original)]
    for row in expected:
        assert row['totalDropOutByYear']==row['originalSchool']+row['otherSchool']+row['notStudying']
        assert row['originalSchool']==row['originalSameDegree']+row['originalDifferentDegree']
        assert row['otherSchool']==row['otherSameDegree']+row['otherDifferentDegree']
    artifact=json.loads((args.run_dir/'write-plan.json').read_text())
    assert artifact['schema']=='ipweb.student.studb-dropout-status.persistence-artifact.v1'
    assert artifact['writePlan']['rows']==expected
    assert artifact['persistence']['hasDatabaseSideEffects'] is False
    for label in ['full-json','full-mssql','second-mssql']:
        outcome=json.loads((args.run_dir/(label+'-outcome.json')).read_text())
        assert outcome['success'] and outcome['sourceRowCount']==outcome['preparedRowCount']==633
        assert [t['stage'] for t in outcome['stageTraces']]==['ReadSource','Validate','ApplyBusinessRules','ShapeTarget','PrepareWrite','Commit','ProjectResult']
    failed=json.loads((args.run_dir/'bulk-failure-outcome.json').read_text())
    assert not failed['success'] and failed['sourceRowCount']==633
    assert any(i['code']=='UnexpectedImportError' for i in failed['issues'])
    exported=sql(args,'SELECT (SELECT r.* FOR JSON PATH,WITHOUT_ARRAY_WRAPPER,INCLUDE_NULL_VALUES) FROM STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_DROP_UP_STUDENT r ORDER BY RPT_SEQ')
    (args.run_dir/'db-ordered.jsonl').write_text(exported+'\n')
    database=[json.loads(line) for line in exported.splitlines() if line.strip()];assert len(database)==1266
    expected_groups=defaultdict(lambda:[0]*9);actual_groups=defaultdict(lambda:[0]*9)
    for index,actual in enumerate(database):
        planned=expected[index%633];assert list(actual)==list(COLUMNS)
        for column,field in COLUMNS.items():
            wanted=index if column=='RPT_SEQ' else planned.get(field)
            if column=='TRX_DATE':assert re.fullmatch(r'\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}',actual[column])
            else:assert actual[column]==wanted,(index,column,actual[column],wanted)
        bucket=(planned['year'],planned['educationSystemId'])
        expected_groups[bucket]=[x+y for x,y in zip(expected_groups[bucket],[1]+[planned[f] for f in NUMERIC])]
        actual_groups[bucket]=[x+y for x,y in zip(actual_groups[bucket],[1]+[actual[next(c for c,f in COLUMNS.items() if f==field)] for field in NUMERIC])]
    assert expected_groups==actual_groups
    sequence=int(sql(args,"SELECT NOW_VALUE FROM SYS_SEQ WHERE ID='SEQ_RPT'"));assert sequence==1266
    schema=sql_json(args,"SELECT c.name,t.name AS sqlType,c.max_length AS maxLength,c.precision,c.scale,c.is_nullable AS nullable FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id WHERE c.object_id=OBJECT_ID('dbo.STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_DROP_UP_STUDENT') ORDER BY c.column_id FOR JSON PATH")
    ddl_columns=re.findall(r'^\s*\[([A-Z_]+)\]\s+(INT|NVARCHAR|VARCHAR)(?:\((\d+)\))?(\s+NOT NULL)?',args.ddl.read_text(),re.M)
    probe=json.loads((args.run_dir/'datatable-model-schema.json').read_text())
    assert len(ddl_columns)==len(schema)==len(probe['columns'])==len(probe['model'])==17
    for (name,typ,length,required),db,table,model in zip(ddl_columns,schema,probe['columns'],probe['model']):
        assert name==db['name']==table['name']==model['name']
        assert (not bool(required))==bool(db['nullable'])==table['nullable']==model['nullable']
        assert ('Int32' if typ=='INT' else 'String')==table['clrType']==model['clrType']
        assert typ.lower()==db['sqlType']
        if typ!='INT':assert int(length)==table['maxLength'] and int(length)*(2 if typ=='NVARCHAR' else 1)==db['maxLength']
    ledger=json.loads((args.run_dir/'sequential-ledger.json').read_text())
    assert ledger[0]['before'].split()==ledger[0]['after'].split()==['0','0','-1']
    assert ledger[1]['after'].split()==['633','633','632']
    assert ledger[2]['after'].split()==['1266','1266','1265']
    assert ledger[3]['label']=='bulk-failure' and ledger[3]['before']==ledger[3]['after']==ledger[2]['after']
    paths=[args.source,args.normalized,args.ddl,args.source_decision,args.run_dir/'reference-snapshot.json',args.run_dir/'university-lookup-snapshot.json']
    if args.reference_fixture:paths.append(args.reference_fixture)
    report=dict(schema='ipweb.student.studb-dropout.acceptance.v1',success=coverage['referenceCoverageComplete'],referenceMode=args.reference_mode,**coverage,
        sourceRows=633,preparedRowsPerRun=633,databaseRows=1266,sequenceNowValue=1266,originalAcademicYear=year,sourceHeaderTypoDecisionParity='PASS',
        normalizedSourceParity='PASS',full17ColumnSourceJsonDbParity='PASS',schemaProductionDdlParity='PASS',
        numericBucketCount=len(expected_groups),groupedNumericParity='PASS',sourceSubtotalChecks=1899,failedBulkRollback='PASS',
        database=args.database,ledger=ledger,schemaColumns=schema,provenance={str(p):hashlib.sha256(p.read_bytes()).hexdigest() for p in paths},
        groupedTotals=[dict(year=k[0],educationSystemId=k[1],values=v) for k,v in sorted(expected_groups.items())])
    args.output.write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n')
    print(json.dumps({k:v for k,v in report.items() if k not in ('schemaColumns','provenance','groupedTotals','ledger')}))
    return 0 if report['success'] else 2

if __name__=='__main__':raise SystemExit(main())
