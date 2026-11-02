#!/usr/bin/env python3
"""Full import plus expertise report/commit/recovery in a fresh loopback container, with an independent SQL oracle."""
import argparse
from collections import Counter
import hashlib
import importlib.util
import json
from pathlib import Path
import subprocess
import time
import openpyxl
import pymssql
from expertise_baseline_snapshot import collect as collect_baseline

HERE=Path(__file__).resolve().parent
ROOT=HERE.parents[1]
spec=importlib.util.spec_from_file_location('import_acceptance',HERE/'test-import-commit.py')
import_acceptance=importlib.util.module_from_spec(spec)
spec.loader.exec_module(import_acceptance)


def derived_acceptance(baseline_path,output):
    baseline=json.loads(baseline_path.read_text())
    schema=json.loads((HERE/'full-schema-source.json').read_text())
    def run(port,password,reader_password,child_env,manifest,import_results):
        assert isinstance(port,int) and 'Server=127.0.0.1,' in child_env['ULIST_COMMIT_CONNECTION']
        root=output.with_name(output.stem+'-expertise')
        root.mkdir(mode=0o700)
        print(json.dumps(dict(stage='BaselineSeedStarted')),flush=True)
        with pymssql.connect('127.0.0.1','sa',password,database='UlistImportCommit',port=port,encryption='require',autocommit=True,timeout=120) as connection:
            with connection.cursor() as cursor:
                cursor.execute((HERE/'03-expertise-ledger.sql').read_text())
                for table,rows in baseline['tables'].items():
                    assert table in schema['tables']
                    if not rows:continue
                    values=[]
                    for row_number,row in enumerate(rows,1):
                        supplied={}
                        for column in schema['tables'][table]['columns']:
                            if column['is_identity']:continue
                            key=column['name']
                            if key in row:supplied[key]=row[key]
                            elif key.endswith('_SERIAL_KEY'):supplied[key]=row_number
                            elif not column['is_nullable'] and column['default_definition'] is None:
                                supplied[key]=1 if column['type_name'] in ('int','bigint','numeric','decimal') else 'x'
                        if not values:columns=list(supplied)
                        assert list(supplied)==columns
                        values.append(tuple(supplied.values()))
                    prefix='INSERT dbo.['+table+'] ('+','.join('['+c+']' for c in columns)+') VALUES '
                    chunk=max(1,min(1000,2000//len(columns)))
                    for start in range(0,len(values),chunk):
                        part=values[start:start+chunk]
                        cursor.execute(prefix+','.join('('+','.join('%s' for _ in columns)+')' for _ in part),tuple(v for row in part for v in row))
                print(json.dumps(dict(stage='BaselineSeedComplete')),flush=True)
                actual_baseline=collect_baseline(connection,baseline['year'],baseline['semester'],baseline['section'])
                for table,expected_rows in baseline['tables'].items():
                    columns=sorted(expected_rows[0]) if expected_rows else []
                    assert Counter(tuple(r[c] for c in columns) for r in expected_rows)==Counter(tuple(r[c] for c in columns) for r in actual_baseline['tables'][table]), 'BaselineFieldRoundTripMismatch'
                cursor.execute("""INSERT dbo.QC_TEACHER_EXPERTISE(QC_TEACHER_KEY,QC_TEACHER_SERIAL_KEY,PERIOD_KEY,UNIVERSITY_KEY,UNIT_NAME,TEACHER_KEY,HIS_EXPERTISE,CHECK_STATUS,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,DATA_SOURCE)
                  SELECT TOP(1) 'manual-i8',1,'manual','manual',N'人工',TARGET_KEY,N'人工保留','Y','N','2026/11/03 00:00:00','human',1,'SYS_B_TEACHER'
                  FROM dbo.ULIST_IMPORT_ROW_MAP WHERE TARGET_TABLE='SYS_B_TEACHER'""")
                cursor.execute("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'");before_sequence=cursor.fetchone()[0]
                print(json.dumps(dict(stage='BaselineFieldsVerified')),flush=True)
                cursor.execute((HERE/'expected/expertise-diff.sql').read_text(),tuple([manifest['batch_id']]*3+[baseline['year'],baseline['semester'],baseline['section']]))
                all_expected=cursor.fetchall()
                def fits(row):return len(row[2].encode('utf-16-le'))<=200 and len(row[3].encode('utf-16-le'))<=500
                expected=Counter(row for row in all_expected if fits(row))
                expected_rejected=sum(not fits(row) for row in all_expected)
        print(json.dumps(dict(stage='IndependentOracleReady',selected=sum(expected.values()),rejected=expected_rejected)),flush=True)
        base=[str(ROOT/'src/ulist-cli/artifacts/publish/ulist'),'expertise-diff','--year',str(manifest['year']),'--semester',str(manifest['semester']),
              '--section',manifest['section'],'--source','all','--batch',manifest['batch_id'],'--baseline-year',str(baseline['year']),
              '--baseline-semester',str(baseline['semester']),'--baseline-section',baseline['section'],'--connection-env','ULIST_EXPERTISE_CONNECTION']
        readonly=dict(child_env,ULIST_EXPERTISE_CONNECTION=f'Server=127.0.0.1,{port};Database=UlistImportCommit;User ID=import_reader;Password={reader_password};Encrypt=True;TrustServerCertificate=True')
        writer=dict(child_env,ULIST_EXPERTISE_CONNECTION=child_env['ULIST_COMMIT_CONNECTION'])
        started=time.monotonic()
        print(json.dumps(dict(stage='CliReportStarted')),flush=True)
        process=subprocess.run(base+['--mode','report','--result-dir',str(root/'report')],env=readonly,capture_output=True,text=True)
        if process.returncode not in (0,2):
            print(process.stdout);raise AssertionError('ExpertiseReportFailed')
        reported=json.loads(process.stdout)
        assert reported['Committed'] is False and reported['QcRows']==sum(expected.values())
        summary=json.loads((root/'report/run-result.json').read_text())
        assert summary['Dispositions'].get('Rejected',0)==expected_rejected
        with pymssql.connect('127.0.0.1','import_reader',reader_password,database='UlistImportCommit',port=port,encryption='require') as c:
            with c.cursor() as q:
                q.execute('SELECT COUNT(*) FROM dbo.QC_TEACHER_EXPERTISE');assert q.fetchone()[0]==1
                q.execute("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'");assert q.fetchone()[0]==before_sequence
        destination=root/'committed'
        destination.write_text('occupied')
        commit=base+['--mode','commit','--baseline-snapshot',reported['BaselineHash'],'--result-dir',str(destination)]
        print(json.dumps(dict(stage='CliCommitStarted')),flush=True)
        process=subprocess.run(commit,env=writer,capture_output=True,text=True)
        if process.returncode!=5:
            print(process.stdout);raise AssertionError('ExpectedCommittedReportPending')
        pending=json.loads(process.stdout)
        assert pending['Committed'] is True and pending['OperationId']==reported['OperationId']
        destination.unlink()
        recovery=commit+['--operation',pending['OperationId']]
        process=subprocess.run(recovery,env=writer,capture_output=True,text=True)
        if process.returncode not in (0,2):
            print(process.stdout);raise AssertionError('ExpertiseRecoveryFailed')
        recovered=json.loads(process.stdout)
        assert recovered['Committed'] is True and recovered['Status']=='AlreadyCompared'
        hashes={p.name:hashlib.sha256(p.read_bytes()).hexdigest() for p in destination.iterdir()}
        replay=subprocess.run(commit,env=writer,capture_output=True,text=True)
        assert replay.returncode==process.returncode and json.loads(replay.stdout)['Status']=='AlreadyCompared'
        assert hashes=={p.name:hashlib.sha256(p.read_bytes()).hexdigest() for p in destination.iterdir()}
        with pymssql.connect('127.0.0.1','import_reader',reader_password,database='UlistImportCommit',port=port,encryption='require',timeout=120) as c:
            with c.cursor() as q:
                q.execute("SELECT TEACHER_KEY,UNIVERSITY_KEY,UNIT_NAME,HIS_EXPERTISE,DATA_SOURCE FROM dbo.QC_TEACHER_EXPERTISE WHERE QC_TEACHER_KEY<>'manual-i8'")
                actual=Counter(q.fetchall());assert actual==expected
                q.execute("SELECT COUNT(*) FROM dbo.QC_TEACHER_EXPERTISE WHERE QC_TEACHER_KEY='manual-i8' AND CHECK_STATUS='Y' AND ACTIVE='N' AND HIS_EXPERTISE=N'人工保留'")
                assert q.fetchone()[0]==1
                q.execute("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'");assert q.fetchone()[0]==before_sequence+sum(expected.values())
                q.execute('SELECT COUNT(*) FROM dbo.ULIST_EXPERTISE_OPERATION');assert q.fetchone()[0]==1
                q.execute("SELECT COUNT(*) FROM dbo.ULIST_EXPERTISE_ROW_MAP m JOIN dbo.QC_TEACHER_EXPERTISE q ON q.QC_TEACHER_KEY=m.QC_TEACHER_KEY WHERE q.CHECK_STATUS='N' AND q.ACTIVE='Y'")
                assert q.fetchone()[0]==sum(expected.values())
                q.execute('SELECT COUNT(*) FROM dbo.SYS_RPT_TEACHER_QUERY');assert q.fetchone()[0]==0
        book=openpyxl.load_workbook(destination/'expertise-diff.xlsx',read_only=True)
        assert book.sheetnames==['Summary','Selected','Excluded','Rejected','Issues']
        ids=[row[0] for sheet in ('Selected','Excluded','Rejected') for row in list(book[sheet].values)[1:]]
        assert len(ids)==len(set(ids))==summary['ComparisonPairs'];book.close()
        result=dict(status='Passed',database_acceptance='isolated_container_only',source_rows=summary['SourceRows'],current_projections=summary['CurrentProjections'],
                    historical_rows=summary['HistoricalRows'],comparison_pairs=summary['ComparisonPairs'],qc_rows=sum(expected.values()),storage_rejected_pairs=expected_rejected,
                    dispositions=summary['Dispositions'],baseline_sha256=hashlib.sha256(baseline_path.read_bytes()).hexdigest(),current_hash=reported['CurrentHash'],baseline_hash=reported['BaselineHash'],
                    operation_id=reported['OperationId'],baseline_source_fields_round_trip_verified=True,independent_sql_multiset_equal=True,manual_qc_preserved=True,report_read_only_verified=True,
                    committed_report_pending_recovered=True,replay_no_additional_write=True,teacher_query_not_required=True,elapsed_seconds=round(time.monotonic()-started,3),
                    original_legacy_application_executed=False,output_sha256=hashes)
        path=root/'verification.json';path.write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n');path.chmod(0o600)
        print(json.dumps(result,ensure_ascii=False));return result
    return run


if __name__=='__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    for name in ('package','references','campuses','baseline','output'):parser.add_argument('--'+name,type=Path,required=True)
    parser.add_argument('--skip-campus-schools',default='')
    args=parser.parse_args()
    try:
        import_acceptance.run(args.package.resolve(),args.references.resolve(),args.campuses.resolve(),args.output.resolve(),args.skip_campus_schools,
                              derived_acceptance(args.baseline.resolve(),args.output.resolve()))
    except Exception as error:
        print(json.dumps(dict(status='ExpertiseAcceptanceFailed',error_type=type(error).__name__,sql_error_code=error.args[0] if error.args and isinstance(error.args[0],int) else None)))
        raise SystemExit(1)
