#!/usr/bin/env python3
"""Full import and teacher materialization acceptance in a fresh container with original query SQL as oracle."""
import argparse
from collections import Counter
import hashlib
import importlib.util
import json
from pathlib import Path
import subprocess
import time
import traceback
import openpyxl
import pymssql

HERE=Path(__file__).resolve().parent
ROOT=HERE.parents[1]
spec=importlib.util.spec_from_file_location('import_acceptance',HERE/'test-import-commit.py')
import_acceptance=importlib.util.module_from_spec(spec)
spec.loader.exec_module(import_acceptance)


def derived_acceptance(reference_path,output,*,seed_references=True):
    references=json.loads(reference_path.read_text())['rows']
    schema=json.loads((HERE/'full-schema-source.json').read_text())['tables']['SYS_RPT_TEACHER_QUERY']['columns']
    generated={'TEACHER_QUERY_KEY','TEACHER_QUERY_SERIAL_KEY','CHECK_STATUS','ACTIVE','TRX_DATE','TRX_USER_KEY','TRX_USER_SERIAL_KEY'}
    business=[c['name'] for c in schema if c['name'] not in generated]
    def run(port,password,reader_password,child_env,manifest,import_results):
        assert isinstance(port,int) and 'Server=127.0.0.1,' in child_env['ULIST_COMMIT_CONNECTION']
        root=output.with_name(output.stem+'-material');root.mkdir(mode=0o700)
        def connect(user='import_reader',secret=reader_password):
            return pymssql.connect('127.0.0.1',user,secret,database='UlistImportCommit',port=port,encryption='require',autocommit=True,timeout=120)
        with connect('sa',password) as c:
            with c.cursor(as_dict=True) as q:
                q.execute((HERE/'04-material-ledger.sql').read_text())
                if seed_references:
                    for row in references:
                        q.execute('''INSERT dbo.SSYS_COMBOBOX_LIST(COMBOBOX_KEY,COMBOBOX_SERIAL_KEY,DATA_TYPE,DATA_ID,DATA_NAME,ACTIVE,SORTING_CODE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
                            VALUES(%s,%s,%s,%s,%s,%s,1,'2026/11/03 00:00:00','fixture',1)''',tuple(row[k] for k in ('COMBOBOX_KEY','COMBOBOX_SERIAL_KEY','DATA_TYPE','DATA_ID','DATA_NAME','ACTIVE')))
                q.execute("SELECT COMBOBOX_KEY,COMBOBOX_SERIAL_KEY,DATA_TYPE,DATA_ID,CONVERT(nvarchar(800),DATA_NAME) AS DATA_NAME,ACTIVE FROM dbo.SSYS_COMBOBOX_LIST WHERE DATA_TYPE IN ('BUILD_TYPE','UNIVERSITY_TYPE','RANK')")
                actual_references=q.fetchall()
                if Counter(tuple(sorted(r.items())) for r in actual_references)!=Counter(tuple(sorted(r.items())) for r in references):
                    diagnostic=root/'reference-round-trip.json';diagnostic.write_text(json.dumps(actual_references,ensure_ascii=False));diagnostic.chmod(0o600)
                    raise AssertionError('MaterialReferenceRoundTripMismatch')
                q.execute((HERE/'expected/teacher-material.sql').read_text(),(manifest['batch_id'],manifest['year'],manifest['section']))
                expected_rows=[{k.lower():v for k,v in row.items()} for row in q.fetchall()]
                def normalized(row):return tuple(row.get(k.lower()) if k=='YEAR' else str(row.get(k.lower()) or '') for k in business)
                def fits(row):
                    for col in schema:
                        name=col['name'];value=row.get(name.lower())
                        if name in generated or value is None or col['max_length']==-1:continue
                        if col['type_name']=='nvarchar' and len(str(value).encode('utf-16-le'))>col['max_length']:return False
                        if col['type_name']=='varchar':
                            try:
                                if len(str(value).encode('cp950'))>col['max_length']:return False
                            except UnicodeEncodeError:return False
                    return True
                expected=Counter(normalized(row) for row in expected_rows if fits(row))
                rejected=sum(not fits(row) for row in expected_rows)
                q.execute("SELECT DISTINCT SOURCE_ROW_ID FROM dbo.ULIST_IMPORT_ROW_MAP WHERE BATCH_ID=%s AND TARGET_TABLE IN ('SYS_B_TEACHER','SYS_B_TEACHER_WRONG')",(manifest['batch_id'],))
                expected_sources={row['SOURCE_ROW_ID'] for row in q.fetchall()}
                q.execute("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'");before_sequence=q.fetchone()['NOW_VALUE']
                q.execute("""INSERT dbo.SYS_RPT_TEACHER_QUERY(TEACHER_QUERY_KEY,TEACHER_QUERY_SERIAL_KEY,YEAR,IMPORT_TYPE,CHECK_STATUS,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,TEACHER_NAME)
                  VALUES('manual-i9',1,113,'SECOND','Y','Y','2026/11/03 00:00:00','human',1,N'人工保留')""")
        print(json.dumps(dict(stage='IndependentLegacyOracleReady',selected=sum(expected.values()),storage_rejected=rejected)),flush=True)
        base=[str(ROOT/'src/ulist-cli/artifacts/publish/ulist'),'create-material-view','--year',str(manifest['year']),'--semester',str(manifest['semester']),
              '--section',manifest['section'],'--source','all','--batch',manifest['batch_id'],'--connection-env','ULIST_MATERIAL_CONNECTION']
        reader=dict(child_env,ULIST_MATERIAL_CONNECTION=f'Server=127.0.0.1,{port};Database=UlistImportCommit;User ID=import_reader;Password={reader_password};Encrypt=True;TrustServerCertificate=True')
        writer=dict(child_env,ULIST_MATERIAL_CONNECTION=child_env['ULIST_COMMIT_CONNECTION'])
        started=time.monotonic()
        print(json.dumps(dict(stage='MaterialPreviewStarted')),flush=True)
        process=subprocess.run(base+['--mode','preview','--result-dir',str(root/'preview')],env=reader,capture_output=True,text=True)
        if process.returncode not in (0,2):print(process.stdout);raise AssertionError('MaterialPreviewFailed')
        preview=json.loads(process.stdout);assert preview['Committed'] is False and preview['QueryRows']==sum(expected.values())
        summary=json.loads((root/'preview/run-result.json').read_text());snapshot=json.loads((root/'preview/snapshot.json').read_text())
        assert summary['Dispositions'].get('Rejected',0)==rejected
        assert {r['SourceRowId'] for r in snapshot['Rows']}==expected_sources
        with connect() as c:
            with c.cursor() as q:
                q.execute('SELECT COUNT(*) FROM dbo.SYS_RPT_TEACHER_QUERY');assert q.fetchone()[0]==1
                q.execute("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'");assert q.fetchone()[0]==before_sequence
        destination=root/'committed';destination.write_text('occupied')
        commit=base+['--mode','commit','--snapshot',preview['ContentHash'],'--result-dir',str(destination)]
        print(json.dumps(dict(stage='MaterialCommitStarted')),flush=True)
        process=subprocess.run(commit,env=writer,capture_output=True,text=True)
        if process.returncode!=5:print(process.stdout);raise AssertionError('ExpectedCommittedReportPending')
        pending=json.loads(process.stdout);assert pending['Committed'] is True and pending['OperationId']==preview['OperationId']
        destination.unlink()
        recovery=subprocess.run(commit+['--operation',pending['OperationId']],env=writer,capture_output=True,text=True)
        assert recovery.returncode in (0,2) and json.loads(recovery.stdout)['Status']=='AlreadyMaterialized'
        hashes={p.name:hashlib.sha256(p.read_bytes()).hexdigest() for p in destination.iterdir()}
        replay=subprocess.run(commit,env=writer,capture_output=True,text=True)
        assert replay.returncode==recovery.returncode and json.loads(replay.stdout)['Status']=='AlreadyMaterialized'
        assert hashes=={p.name:hashlib.sha256(p.read_bytes()).hexdigest() for p in destination.iterdir()}
        with connect() as c:
            with c.cursor() as q:
                q.execute('SELECT '+','.join(('CONVERT(nvarchar(max),q.['+k+'])' if k=='isced_id' else 'q.['+k+']') for k in business)+" FROM dbo.SYS_RPT_TEACHER_QUERY q WHERE TEACHER_QUERY_KEY<>'manual-i9'")
                assert Counter(q.fetchall())==expected,'LegacyAllBusinessColumnsMismatch'
                q.execute("SELECT COUNT(*) FROM dbo.SYS_RPT_TEACHER_QUERY WHERE TEACHER_QUERY_KEY='manual-i9' AND YEAR=113 AND IMPORT_TYPE='SECOND' AND ACTIVE='Y' AND CHECK_STATUS='Y' AND TEACHER_NAME=N'人工保留'");assert q.fetchone()[0]==1
                q.execute("SELECT COUNT(*) FROM dbo.ULIST_MATERIAL_SELECTION s JOIN dbo.ULIST_MATERIAL_ROW_MAP m ON m.OPERATION_ID=s.OPERATION_ID AND m.PROVIDER=s.PROVIDER JOIN dbo.SYS_RPT_TEACHER_QUERY q ON q.TEACHER_QUERY_KEY=m.TEACHER_QUERY_KEY WHERE q.CHECK_STATUS='N' AND q.ACTIVE='N' AND q.TEACHER_QUERY_SERIAL_KEY=1 AND q.TRX_USER_KEY='Robot' AND q.TRX_USER_SERIAL_KEY=1 AND TRY_CONVERT(datetime2,q.TRX_DATE) IS NOT NULL")
                assert q.fetchone()[0]==sum(expected.values())
                q.execute("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'");assert q.fetchone()[0]==before_sequence+sum(expected.values())
                q.execute('SELECT COUNT(*) FROM dbo.ULIST_MATERIAL_OPERATION');assert q.fetchone()[0]==1
                q.execute("SELECT PROJECTION_ID,TEACHER_QUERY_KEY FROM dbo.ULIST_MATERIAL_ROW_MAP")
                actual_mapping=dict(q.fetchall())
                stored_mapping=[json.loads(line) for line in (destination/'material-row-map.jsonl').read_text().splitlines()]
                assert actual_mapping=={row['Token']:row['TargetKey'] for row in stored_mapping}
        book=openpyxl.load_workbook(destination/'teacher-material.xlsx',read_only=True)
        assert book.sheetnames==['Summary','Selected','Excluded','Rejected','Issues']
        ids=[row[0] for sheet in ('Selected','Excluded','Rejected') for row in list(book[sheet].values)[1:]]
        assert len(ids)==len(set(ids))==summary['Projections']
        sort_columns=['UNIVERSITY_ID','UKIND','UTYPE','DEPARTMENT_ID','DEPARTMENT_NAME','REGULAR','TRANSFER','RANKNO','TEACHER_NAME']
        def sorting(row):return tuple(str(row.get(k.lower()) or '') for k in sort_columns)
        expected_order=[sorting(row) for row in expected_rows if fits(row)]
        values=iter(book['Selected'].values);header=next(values)
        actual_order=[sorting({k.lower():v for k,v in zip(header,row) if k}) for row in values]
        assert actual_order==expected_order,'LegacyBusinessOrderingMismatch'
        book.close()
        result=dict(status='Passed',database_acceptance='isolated_container_only',source_rows=summary['SourceRows'],projections=summary['Projections'],query_rows=sum(expected.values()),
                    storage_rejected=rejected,dispositions=summary['Dispositions'],business_columns_compared=business,
                    references_sha256=hashlib.sha256(reference_path.read_bytes()).hexdigest(),content_hash=preview['ContentHash'],operation_id=preview['OperationId'],
                    reference_round_trip_verified=True,original_query_sql_multiset_equal=True,legacy_business_order_verified=True,original_winforms_executed=False,source_ids_independently_conserved=True,
                    preview_read_only_verified=True,committed_report_pending_recovered=True,replay_no_additional_write=True,manual_other_section_preserved=True,
                    elapsed_seconds=round(time.monotonic()-started,3),output_sha256=hashes)
        path=root/'verification.json';path.write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n');path.chmod(0o600)
        print(json.dumps(result,ensure_ascii=False));return result
    return run

if __name__=='__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    for name in ('package','references','campuses','material-references','output'):parser.add_argument('--'+name,type=Path,required=True)
    parser.add_argument('--skip-campus-schools',default='')
    args=parser.parse_args()
    try:
        import_acceptance.run(args.package.resolve(),args.references.resolve(),args.campuses.resolve(),args.output.resolve(),args.skip_campus_schools,
                              derived_acceptance(args.material_references.resolve(),args.output.resolve()))
    except Exception as error:
        print(json.dumps(dict(status='MaterialAcceptanceFailed',error_type=type(error).__name__,failed_at=[dict(file=Path(f.filename).name,line=f.lineno) for f in traceback.extract_tb(error.__traceback__)],sql_error_code=error.args[0] if error.args and isinstance(error.args[0],int) else None)))
        raise SystemExit(1)
