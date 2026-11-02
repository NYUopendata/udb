#!/usr/bin/env python3
"""Full book query, BookModel and real creat-book DOCX acceptance in a fresh container. No visual-rendering claim."""
import argparse
from collections import Counter
import hashlib
import importlib.util
import json
from pathlib import Path
import re
import subprocess
import time
import traceback
import pymssql
from book_reference_snapshot import QUERIES
from verify_book_documents import verify_documents

HERE=Path(__file__).resolve().parent
ROOT=HERE.parents[1]
spec=importlib.util.spec_from_file_location('import_acceptance',HERE/'test-import-commit.py')
import_acceptance=importlib.util.module_from_spec(spec);spec.loader.exec_module(import_acceptance)

def original_sql(name):
    source=(ROOT/'ImportExcel/Ulist/ExportDoc.cs').read_text(encoding='utf-8-sig')
    start=source.index('public DataTable '+name) if 'public DataTable '+name in source else source.index('public string '+name)
    end=source.find('\n        public ',start+1)
    return re.search(r'@"(.*?)"',source[start:end if end>=0 else len(source)],re.S).group(1)

def parameters(sql,manifest,school='',college=''):
    # Escape LIKE percent characters before adding DB-API placeholders.
    sql=sql.replace('%','%%');values=[]
    mapping={"'{UNIID}'":school,"'{0}'":school,"'{COLKEY}'":college,"'SECOND'":manifest['section'].upper(),"'{BATCH}'":manifest['batch_id'],
             'P.YEAR=114':manifest['year'],'P.SEMESTER={SEMESTER}':manifest['semester']}
    def replace(match):
        token=match.group(0);values.append(mapping[token])
        return token.split('=')[0]+'=%s' if token.startswith('P.') else '%s'
    return re.sub('|'.join(re.escape(k) for k in mapping),replace,sql),tuple(values)

def text_rows(rows):return [{key:'' if value is None else str(value) for key,value in row.items()} for row in rows]
def multiset(rows):return Counter(tuple(sorted(row.items())) for row in rows)

def table_expected(rows,headers,columns,alignments,fax_break):
    result=[]
    for row in rows:
        cells=[]
        for header,column,alignment in zip(headers,columns,alignments):
            value=row[column]
            if column in ('PHONE','EXTENSION','FAX'):
                if not value or 'NULL' in value or value=='-' or '無' in value:value='無'
                else:
                    parts=value.split('-')
                    if len(parts[0])==1:parts[0]='0'+parts[0]
                    value='-'.join(p for p in parts if p)
                if column=='FAX' and fax_break and '轉' in value:
                    parts=value.split('轉');value=parts[0]+'\n轉'+parts[1]
            if '職稱' in header:
                for title in ('教務長','學務長','總務長','研發長','主任秘書'):
                    if title in value:value=title
            cells.append(dict(Text=value,Alignment=alignment))
        result.append(cells)
    return dict(Headers=headers,Rows=result)

def derived_acceptance(reference_path,output,*,seed_references=True):
    references=json.loads(reference_path.read_text())['tables']
    schema=json.loads((HERE/'full-schema-source.json').read_text())
    def run(port,password,reader_password,child_env,manifest,import_results):
        assert isinstance(port,int) and 'Server=127.0.0.1,' in child_env['ULIST_COMMIT_CONNECTION']
        folder=output.with_name(output.stem+'-book');folder.mkdir(mode=0o700)
        def connect(user='import_reader',secret=reader_password):
            return pymssql.connect('127.0.0.1',user,secret,database='UlistImportCommit',port=port,encryption='require',autocommit=True,timeout=180)
        with connect('sa',password) as c:
            with c.cursor(as_dict=True) as q:
                q.execute("EXEC sys.sp_addextendedproperty @name=N'UlistAcceptancePurpose',@value=N'book-query'")
                for table,rows in references.items():
                    if seed_references:
                        for row in rows:
                            values=dict(row,TRX_DATE='2026/11/03 00:00:00',TRX_USER_KEY='fixture',TRX_USER_SERIAL_KEY=1)
                            q.execute('INSERT dbo.['+table+'] ('+','.join('['+k+']' for k in values)+') VALUES ('+','.join('%s' for _ in values)+')',tuple(values.values()))
                    q.execute(QUERIES[table]);assert multiset(q.fetchall())==multiset(rows),'BookReferenceRoundTripMismatch'
        before={}
        with connect() as c:
            with c.cursor() as q:
                for table in schema['tables']:
                    q.execute('SELECT COUNT(*) FROM dbo.['+table+']');before[table]=q.fetchone()[0]
                q.execute("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'");before_sequence=q.fetchone()[0]
        request=dict(Scope=dict(Year=manifest['year'],Semester=manifest['semester'],Section=manifest['section'],BatchId=manifest['batch_id']),Source='all')
        request_file=folder/'request.json';request_file.write_text(json.dumps(request));request_file.chmod(0o600)
        env=dict(child_env,ULIST_BOOK_REPLAY_CONNECTION=f'Server=127.0.0.1,{port};Database=UlistImportCommit;User ID=import_reader;Password={reader_password};Encrypt=True;TrustServerCertificate=True')
        env.pop('ULIST_COMMIT_CONNECTION',None)  # The book child only receives its read-only connection.
        started=time.monotonic();print(json.dumps(dict(stage='BookQueryStarted')),flush=True)
        process=subprocess.run(['dotnet',str(ROOT/'src/ulist-cli/tests/IPWeb.Ulist.BookReplay/bin/Release/net10.0/IPWeb.Ulist.BookReplay.dll'),str(request_file),str(folder/'model')],env=env,capture_output=True,text=True)
        if process.returncode:print(process.stdout);raise AssertionError('BookQueryFailed')
        elapsed=round(time.monotonic()-started,3);snapshot=json.loads((folder/'model/snapshot.json').read_text());model=json.loads((folder/'model/book-model.json').read_text())
        actual={name:[row['Values'] for row in rows] for name,rows in snapshot['Tables'].items()}
        expected={name:[] for name in actual};by_school={}
        print(json.dumps(dict(stage='OriginalBookSqlStarted',schools=len(actual['Universities']),query_seconds=elapsed)),flush=True)
        with connect() as c:
            with c.cursor(as_dict=True) as q:
                view=re.split(r'\bAS\s',schema['book_view_definition'],maxsplit=1,flags=re.I)[1].strip()
                view=view.replace('WHERE ',"WHERE EXISTS(SELECT 1 FROM dbo.ULIST_IMPORT_ROW_MAP BM WHERE BM.TARGET_TABLE='SYS_B_UNIVERSITY' AND BM.TARGET_KEY=U.UNIVERSITY_KEY AND BM.BATCH_ID='{BATCH}') AND P.SEMESTER={SEMESTER} AND ")
                view+=' ORDER BY UNIVERSITY_TYPE_SEQ,BUILD_TYPE_SEQ,ROWID'
                q.execute(*parameters(view,manifest));expected['Universities']=text_rows(q.fetchall())
                for university in expected['Universities']:
                    key=university['UNIVERSITY_KEY']
                    if key in by_school:continue
                    tables={};by_school[key]=tables
                    for table,method in (('History','GetUniversityDetail'),('Campuses','GetUniversityArea'),('Administrators','GetAdminManager'),('Colleges','GetCollege'),('OtherUnits','GetUnitAdminManager')):
                        q.execute(*parameters(original_sql(method),manifest,key));rows=text_rows(q.fetchall());tables[table]=rows
                        expected[table].extend(dict(row,UNIVERSITY_KEY=key) for row in rows)
                    tables['AcademicManagers']={}
                    for college in tables['Colleges']:
                        ck=college['COLLEGE_KEY'];q.execute(*parameters(original_sql('GetCollegeAdminManager'),manifest,key,ck));rows=text_rows(q.fetchall())
                        tables['AcademicManagers'][ck]=rows;expected['AcademicManagers'].extend(dict(row,UNIVERSITY_KEY=key,COLLEGE_KEY=ck) for row in rows)
        for name,value in (('expected.json',expected),('expected-by-school.json',by_school)):
            path=folder/name;path.write_text(json.dumps(value,ensure_ascii=False));path.chmod(0o600)
        # ExportDoc calls academic queries only for colleges returned by GetCollege.
        # The product prefetches them once, and BookAssembly performs that same selection.
        selected_keys={r['UNIVERSITY_KEY'] for r in expected['Universities']}
        selected_colleges={(r['UNIVERSITY_KEY'],r['COLLEGE_KEY']) for r in expected['Colleges']}
        for table in actual:
            selected=actual[table] if table=='Universities' else [r for r in actual[table] if r['UNIVERSITY_KEY'] in selected_keys]
            if table=='AcademicManagers':selected=[r for r in selected if (r['UNIVERSITY_KEY'],r['COLLEGE_KEY']) in selected_colleges]
            if multiset(selected)!=multiset(expected[table]):
                print(json.dumps(dict(stage='OriginalBookSqlMismatch',table=table,actual_rows=len(selected),expected_rows=len(expected[table]),missing=sum((multiset(expected[table])-multiset(selected)).values()),extra=sum((multiset(selected)-multiset(expected[table])).values()))),flush=True)
            assert multiset(selected)==multiset(expected[table]),'OriginalBookSqlValuesMismatch:'+table
        assert actual['Universities']==expected['Universities'],'BookSchoolOrderingMismatch'
        for key,tables in by_school.items():
            assert [r['COLLEGE_KEY'] for r in actual['Colleges'] if r['UNIVERSITY_KEY']==key]==[r['COLLEGE_KEY'] for r in tables['Colleges']],'CollegeOrderingMismatch'
            admins=[{k:v for k,v in r.items() if k!='UNIVERSITY_KEY'} for r in actual['Administrators'] if r['UNIVERSITY_KEY']==key]
            assert admins==tables['Administrators'],'AdminOrderingMismatch'
        schools=[s for file in model['Files'] for s in file['Schools']]
        assert len(schools)==len(expected['Universities'])
        for school,university in zip(schools,expected['Universities']):
            key=university['UNIVERSITY_KEY'];tables=by_school[key]
            assert school['RowId']==int(university['ROWID']) and school['Key']==key
            for field,column in (('Name','UNIVERSITY_NAME'),('Website','WEB_ADDRESS'),('Comment','COMMENT')):assert school[field]==university[column]
            assert school['HistoryDates']=='、'.join(row['DATE'] for row in tables['History'])
            campuses=[]
            for row in tables['Campuses']:
                ext='#'+row['EXTENSION'] if row['EXTENSION'] and '無' not in row['EXTENSION'] else ''
                campuses.append(dict(Name=row['AREA_NAME'],Address='('+row['ADDRESS_NUMBER']+')'+row['ADDRESS'],Phone='('+row['AREA_PHONE_NUMBER']+')'+row['PHONE']+ext,
                    Fax='無' if '無' in row['AREA_FAX_NUMBER'] or '無' in row['FAX'] else '('+row['AREA_FAX_NUMBER']+')'+row['FAX']))
            assert multiset(school['Campuses'])==multiset(campuses)
            assert school['Administrators']==table_expected(tables['Administrators'],['職稱','姓名','電話號碼','分機','傳真號碼','E-Mail'],['ORGAN','TEACHER_NAME','PHONE','EXTENSION','FAX','EMAIL'],['Left','Center','Center','Center','Center','Left'],False)
            assert len(school['Colleges'])==len(tables['Colleges'])
            for college,raw in zip(school['Colleges'],tables['Colleges']):
                assert college['Key']==raw['COLLEGE_KEY'] and college['Name']==raw['COLLEGE_NAME']
                expected_table=table_expected(tables['AcademicManagers'][college['Key']],['院系所名稱','學制','職稱','姓名','電話號碼','分機','傳真號碼','E-Mail'],['DEPARTMENT_NAME','DEP_DET_NAME','JOB_TITLE','TEACHER_NAME','PHONE','EXTENSION','FAX','EMAIL'],['Left','Left','Center','Center','Center','Center','Center','Left'],True)
                assert college['Managers']['Headers']==expected_table['Headers']
                assert Counter(json.dumps(r,ensure_ascii=False,sort_keys=True) for r in college['Managers']['Rows'])==Counter(json.dumps(r,ensure_ascii=False,sort_keys=True) for r in expected_table['Rows'])
            other=table_expected(tables['OtherUnits'],['單位名稱','職稱','姓名','電話號碼','分機','傳真號碼','E-Mail'],['ORGAN','JOB_TITLE','TEACHER_NAME','PHONE','EXTENSION','FAX','EMAIL'],['Left','Center','Center','Center','Center','Center','Left'],True)
            assert school['OtherUnits']['Headers']==other['Headers']
            assert Counter(json.dumps(r,sort_keys=True) for r in school['OtherUnits']['Rows'])==Counter(json.dumps(r,sort_keys=True) for r in other['Rows'])
        for file in model['Files']:
            assert 1<=len(file['Schools'])<=10 and file['FileName']==str(file['Schools'][0]['RowId'])+'-'+str(file['Schools'][-1]['RowId'])+'.docx'
        assert {r['SourceRowId'] for r in model['Results']}=={r['Values']['SOURCE_ROW_ID'] for r in snapshot['SourceSchools']}
        print(json.dumps(dict(stage='ActualBookCliStarted')),flush=True)
        destination=folder/'docx'
        cli=ROOT/'src/ulist-cli/artifacts/publish/ulist'
        command=[str(cli),'creat-book','--year',str(manifest['year']),'--semester',str(manifest['semester']),
                 '--section',manifest['section'],'--source','all','--batch',manifest['batch_id'],
                 '--connection-env','ULIST_BOOK_REPLAY_CONNECTION','--snapshot',snapshot['ContentHash'],'--output-dir',str(destination)]
        fault_result=None
        if len(model['Files'])>=2:
            library=folder/'book-write-fault.so';marker=folder/'book-write-fault.txt'
            compile_fault=subprocess.run(['cc','-Wall','-Wextra','-Werror','-shared','-fPIC','-o',str(library),str(HERE/'book_write_fault.c'),'-ldl'],capture_output=True,text=True)
            assert compile_fault.returncode==0,'BookFilesystemFaultBuildFailed'
            library.chmod(0o600)
            faulty=dict(env,LD_PRELOAD=str(library),ULIST_BOOK_FAULT_ROOT=str(folder),ULIST_BOOK_FAULT_FILE=model['Files'][1]['FileName'],
                        ULIST_BOOK_FIRST_FILE=model['Files'][0]['FileName'],ULIST_BOOK_FAULT_MARKER=str(marker))
            failed=subprocess.run(command,env=faulty,capture_output=True,text=True,timeout=240)
            assert password not in failed.stdout+failed.stderr and reader_password not in failed.stdout+failed.stderr,'BookCredentialOutput'
            failure_status=json.loads(failed.stdout)
            diagnostic=dict(stage='BookFaultAttempt',cli_exit=failed.returncode,
                            result={k:failure_status[k] for k in ('Status','Committed','SqlErrorNumber') if k in failure_status},
                            marker_exists=marker.exists(),stderr_present=bool(failed.stderr))
            diagnostic_file=folder/'book-fault-attempt.json'
            diagnostic_file.write_text(json.dumps(diagnostic)+'\n');diagnostic_file.chmod(0o600)
            print(json.dumps(diagnostic),flush=True)
            if failure_status.get('Status')=='BookSnapshotChanged':
                repeated=folder/'snapshot-diagnostic'
                replay=subprocess.run(['dotnet',str(ROOT/'src/ulist-cli/tests/IPWeb.Ulist.BookReplay/bin/Release/net10.0/IPWeb.Ulist.BookReplay.dll'),str(request_file),str(repeated)],env=env,capture_output=True,text=True,timeout=240)
                assert replay.returncode==0,'BookSnapshotDiagnosticFailed'
                again=json.loads((repeated/'snapshot.json').read_text())
                tables={name:dict(ordered_equal=rows==again['Tables'][name],multiset_equal=multiset(r['Values'] for r in rows)==multiset(r['Values'] for r in again['Tables'][name])) for name,rows in snapshot['Tables'].items()}
                summary=dict(stage='BookSnapshotDiagnostic',content_hash_equal=snapshot['ContentHash']==again['ContentHash'],tables=tables)
                print(json.dumps(summary),flush=True)
                check=repeated/'comparison.json';check.write_text(json.dumps(summary)+'\n');check.chmod(0o600)
            assert marker.exists() and marker.read_text()=='first_docx_present\n','BookSecondFileFaultNotReached'
            assert failed.returncode==4 and json.loads(failed.stdout)==dict(Status='BookFailed',Committed=False),'BookSecondFileFaultOutcomeMismatch'
            assert not failed.stderr and not destination.exists() and not list(folder.glob('.ulist-book-*')),'BookPartialOutputRemained'
            fault_result=dict(second_file_write_failed=True,first_complete_docx_existed=True,cli_exit=4,
                              status='BookFailed',temporary_and_final_output_absent=True,
                              injection_library_sha256=hashlib.sha256(library.read_bytes()).hexdigest())
            print(json.dumps(dict(stage='BookSecondFileFailureVerified')),flush=True)
        process=subprocess.run(command,env=env,capture_output=True,text=True,timeout=240)
        assert password not in process.stdout+process.stderr and reader_password not in process.stdout+process.stderr,'BookCredentialOutput'
        assert process.returncode in (0,2) and not process.stderr,'ActualBookCliFailed'
        cli_result=json.loads(process.stdout)
        assert cli_result['Status'] in ('Created','CreatedWithIssues') and cli_result['Committed'] is False
        assert cli_result['Schools']==len(schools) and cli_result['Files']==len(model['Files'])
        cli_model=json.loads((destination/'book-model.json').read_text())
        assert cli_model==model['Files'],'ActualBookCliModelMismatch'
        assert json.loads((destination/'snapshot.json').read_text())==snapshot,'ActualBookCliSnapshotMismatch'
        book_manifest=json.loads((destination/'manifest.json').read_text())
        assert book_manifest['SchemaVersion']=='ulist.book-result.v2' and book_manifest['FontRenderingVerified'] is False
        assert book_manifest['Committed'] is False and book_manifest['Renderer']=='DocumentFormat.OpenXml'
        for item in book_manifest['Files']:
            assert hashlib.sha256((destination/item['Name']).read_bytes()).hexdigest()==item['Sha256'],'BookManifestHashMismatch'
        document_verification=verify_documents(model,destination)
        fixed_hashes={p.name:hashlib.sha256(p.read_bytes()).hexdigest() for p in destination.iterdir()}
        occupied=subprocess.run(command,env=env,capture_output=True,text=True,timeout=60)
        assert occupied.returncode==3 and json.loads(occupied.stdout)['Status']=='BookOutputExists'
        assert {p.name:hashlib.sha256(p.read_bytes()).hexdigest() for p in destination.iterdir()}==fixed_hashes,'BookExistingOutputChanged'
        verification_file=folder/'docx-verification.json'
        verification_file.write_text(json.dumps(document_verification,ensure_ascii=False,indent=2)+'\n');verification_file.chmod(0o600)
        with connect() as c:
            with c.cursor() as q:
                for table,count in before.items():q.execute('SELECT COUNT(*) FROM dbo.['+table+']');assert q.fetchone()[0]==count,'ReadOnlyBookTableChanged'
                q.execute("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'");assert q.fetchone()[0]==before_sequence
        result=dict(status='Passed',database_acceptance='isolated_container_only',source_schools=len(snapshot['SourceSchools']),school_instances=len(schools),files_planned=len(model['Files']),
            selected_table_rows={k:len(v) for k,v in expected.items()},original_sql_all_values_and_multiplicity_equal=True,book_model_all_display_values_verified=True,
            school_college_admin_order_verified=True,source_school_dispositions_conserved=True,read_only_verified=True,reference_round_trip_verified=True,
            references_sha256=hashlib.sha256(reference_path.read_bytes()).hexdigest(),query_seconds=elapsed,document_rendered=False,docx_created=True,actual_book_cli_verified=True,full_book_command_acceptance=False,
            book_cli_exit=process.returncode,docx_contents=document_verification,existing_output_rejected_unchanged=True,
            second_file_fault_and_retry=fault_result,
            visual_acceptance_pending=True,cli_sha256=hashlib.sha256((cli.parent/'ulist.dll').read_bytes()).hexdigest(),
            snapshot_sha256=hashlib.sha256((folder/'model/snapshot.json').read_bytes()).hexdigest(),model_sha256=hashlib.sha256((folder/'model/book-model.json').read_bytes()).hexdigest())
        report=folder/'verification.json';report.write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n');report.chmod(0o600)
        print(json.dumps(result));return result
    return run

if __name__=='__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    for name in ('package','references','campuses','book-references','output'):parser.add_argument('--'+name,type=Path,required=True)
    parser.add_argument('--skip-campus-schools',default='');args=parser.parse_args()
    try:
        import_acceptance.run(args.package.resolve(),args.references.resolve(),args.campuses.resolve(),args.output.resolve(),args.skip_campus_schools,
                              derived_acceptance(args.book_references.resolve(),args.output.resolve()))
    except Exception as error:
        print(json.dumps(dict(status='BookAcceptanceFailed',error_type=type(error).__name__,failed_at=[dict(file=Path(f.filename).name,line=f.lineno) for f in traceback.extract_tb(error.__traceback__)],sql_error_code=error.args[0] if error.args and isinstance(error.args[0],int) else None)))
        raise SystemExit(1)
