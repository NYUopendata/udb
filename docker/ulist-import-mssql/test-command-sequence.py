#!/usr/bin/env python3
"""Run four real CLI commands through verified DOCX content in ONE fresh loopback container.

Visual page/font acceptance remains separate and is not claimed by OOXML checks.
"""
import argparse
import hashlib
import importlib.util
import json
from pathlib import Path
import subprocess
import traceback
import pymssql

HERE=Path(__file__).resolve().parent
ROOT=HERE.parents[1]


def module(name):
    spec=importlib.util.spec_from_file_location(name.replace('-','_'),HERE/(name+'.py'))
    value=importlib.util.module_from_spec(spec);spec.loader.exec_module(value);return value


def hash_file(path):return hashlib.sha256(path.read_bytes()).hexdigest()


def initialize_shared_references(port,password,book_path,material_path):
    tables=json.loads(book_path.read_text())['tables']
    known={(r['COMBOBOX_KEY'],r['COMBOBOX_SERIAL_KEY']):r for r in tables['SSYS_COMBOBOX_LIST']}
    for row in json.loads(material_path.read_text())['rows']:
        key=(row['COMBOBOX_KEY'],row['COMBOBOX_SERIAL_KEY'])
        if key in known:
            assert all(known[key][column]==value for column,value in row.items()),'SharedReferenceConflict'
        else:
            combined=dict(row,SORTING_CODE=1);known[key]=combined;tables['SSYS_COMBOBOX_LIST'].append(combined)
    # Only container fixture setup. Shared dictionaries are seeded once, before any dependent command.
    with pymssql.connect('127.0.0.1','sa',password,database='UlistImportCommit',port=port,encryption='require',autocommit=True) as c:
        with c.cursor() as q:
            for table,rows in tables.items():
                assert table in ('SSYS_COMBOBOX_LIST','ORAGAN_RELATION','SYS_QUERY_EDU_SYSTEM')
                for row in rows:
                    values=dict(row,TRX_DATE='2026/11/03 00:00:00',TRX_USER_KEY='fixture',TRX_USER_SERIAL_KEY=1)
                    q.execute('INSERT dbo.['+table+'] ('+','.join('['+k+']' for k in values)+') VALUES ('+','.join('%s' for _ in values)+')',tuple(values.values()))
    return {k:len(v) for k,v in tables.items()}


def freeze_import(port,secret,batch):
    schema=json.loads((HERE/'full-schema-source.json').read_text())['tables'];result={}
    def rows_hash(cursor):
        digest=hashlib.sha256();count=0
        while rows:=cursor.fetchmany(1000):
            for row in rows:
                values=[('bytes-sha256:'+hashlib.sha256(v).hexdigest()) if isinstance(v,bytes) else v for v in row]
                digest.update(json.dumps(values,ensure_ascii=False,default=str,separators=(',',':')).encode());digest.update(b'\n');count+=1
        return dict(count=count,sha256=digest.hexdigest())
    with pymssql.connect('127.0.0.1','import_reader',secret,database='UlistImportCommit',port=port,encryption='require',timeout=180) as c:
        with c.cursor() as q:
            q.execute('SELECT DISTINCT TARGET_TABLE,KEY_COLUMN FROM dbo.ULIST_IMPORT_ROW_MAP WHERE BATCH_ID=%s',(batch,))
            tables=q.fetchall()
            for table,key in tables:
                assert table in schema
                columns=schema[table]['columns'];assert key in {col['name'] for col in columns}
                def column(col):
                    name='t.['+col['name']+']'
                    return 'CONVERT(nvarchar(max),'+name+')' if col['type_name'] in ('char','varchar') else name
                q.execute('SELECT '+','.join(column(col) for col in columns)+' FROM dbo.['+table+'] t JOIN dbo.ULIST_IMPORT_ROW_MAP m ON m.TARGET_KEY=t.['+key+'] WHERE m.BATCH_ID=%s AND m.TARGET_TABLE=%s ORDER BY m.TARGET_KEY',(batch,table))
                result[table]=rows_hash(q)
            for table,order in [('ULIST_IMPORT_BATCH','BATCH_ID'),('ULIST_IMPORT_SELECTION','PROVIDER'),('ULIST_IMPORT_SOURCE_RESULT','SOURCE_ROW_ID'),('ULIST_IMPORT_ISSUE','ISSUE_NUMBER'),('ULIST_IMPORT_ROW_MAP','TARGET_TABLE,TARGET_KEY')]:
                q.execute('SELECT * FROM dbo.'+table+' WHERE BATCH_ID=%s ORDER BY '+order,(batch,));result[table]=rows_hash(q)
    return result


def sequence(args):
    parent=module('test-import-commit');expertise=module('test-expertise-diff');material=module('test-teacher-material')
    book=module('test-book-query');projection=module('test-import-projection')
    def after_import(port,password,reader_password,environment,manifest,results):
        initial=freeze_import(port,reader_password,manifest['batch_id'])
        field_result=projection.verify(port,reader_password,results,args.oracle)
        common=initialize_shared_references(port,password,args.book_references,args.material_references)
        arguments=(port,password,reader_password,environment,manifest,results)
        compared=expertise.derived_acceptance(args.baseline,args.output)(*arguments)
        assert freeze_import(port,reader_password,manifest['batch_id'])==initial,'ExpertiseChangedImportState'
        projected=material.derived_acceptance(args.material_references,args.output,seed_references=False)(*arguments)
        assert freeze_import(port,reader_password,manifest['batch_id'])==initial,'MaterialChangedImportState'
        assembled=book.derived_acceptance(args.book_references,args.output,seed_references=False)(*arguments)
        assert freeze_import(port,reader_password,manifest['batch_id'])==initial,'BookChangedImportState'
        cli=str(ROOT/'src/ulist-cli/artifacts/publish/ulist')
        expertise_folder=args.output.with_name(args.output.stem+'-expertise')/'committed'
        material_folder=args.output.with_name(args.output.stem+'-material')/'committed'
        def hashes(folder):return {p.name:hash_file(p) for p in folder.iterdir() if p.is_file()}
        before_files=[hashes(p) for p in (results,expertise_folder,material_folder)]
        baseline=json.loads(args.baseline.read_text())
        scope=['--year',str(manifest['year']),'--semester',str(manifest['semester']),'--section',manifest['section'],'--source','all']
        connection=['--connection-env','ULIST_COMMIT_CONNECTION']
        imported=[cli,'import','--mode','commit','--input',str(args.package/'standard.xlsx'),'--manifest',str(args.package/'manifest.json'),*scope,*connection,'--result-dir',str(results)]
        if args.skip_campus_schools:imported+=['--skip-campus-schools',args.skip_campus_schools]
        expertise_scope=['--year',str(manifest['year']),'--section',manifest['section'],'--source','all']
        compared_command=[cli,'expertise-diff','--mode','commit',*expertise_scope,'--batch',manifest['batch_id'],*connection,
            '--baseline-year',str(baseline['year']),'--baseline-section',baseline['section'],'--result-dir',str(expertise_folder)]
        material_command=[cli,'create-material-view','--mode','commit',*scope,'--batch',manifest['batch_id'],*connection,'--result-dir',str(material_folder)]
        def end_state():
            with pymssql.connect('127.0.0.1','import_reader',reader_password,database='UlistImportCommit',port=port,encryption='require') as c:
                with c.cursor() as q:
                    q.execute("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'");state={'sequence':q.fetchone()[0]}
                    for table in ('QC_TEACHER_EXPERTISE','SYS_RPT_TEACHER_QUERY','ULIST_EXPERTISE_OPERATION','ULIST_MATERIAL_OPERATION'):
                        q.execute('SELECT COUNT(*) FROM dbo.'+table);state[table]=q.fetchone()[0]
                    return state
        before=end_state();replayed=[]
        print(json.dumps(dict(stage='CrossCommandReplayStarted')),flush=True)
        for command,status in [(imported,'AlreadyImported'),(compared_command,'AlreadyCompared'),(material_command,'AlreadyMaterialized')]:
            process=subprocess.run(command,env=environment,capture_output=True,text=True)
            assert process.returncode in (0,2),'CrossCommandReplayFailed'
            result=json.loads(process.stdout);assert result['Status']==status and result['Committed'] is True
            replayed.append(dict(command=command[1],exit_code=process.returncode,status=status))
        assert end_state()==before,'CrossCommandReplayWroteData'
        assert [hashes(p) for p in (results,expertise_folder,material_folder)]==before_files,'CrossCommandReplayChangedReports'
        assert freeze_import(port,reader_password,manifest['batch_id'])==initial,'CrossCommandReplayChangedImport'
        expected_sequence=100000000+sum(json.loads((results/'import-result.json').read_text())['CandidateTables'].values())+compared['qc_rows']+projected['query_rows']
        assert before['sequence']==expected_sequence
        return dict(status='VerifiedThroughDocxContent',same_container=True,four_cli_commands_executed=True,full_four_command_acceptance=False,document_rendered=False,
                    source_batch=manifest['batch_id'],scope={key:manifest[key] for key in ('year','semester','section')},
                    import_fields=field_result,expertise=compared,material=projected,book_model=assembled,shared_reference_counts=common,
                    import_rows_and_ledgers_unchanged_after_each_stage=True,import_state_hashes=initial,cross_command_replays=replayed,
                    cross_command_replay_reports_unchanged=True,final_database_state=before,full_docx_pending=False,docx_content_verified=True,visual_acceptance_pending=True)
    parent.run(args.package,args.references,args.campuses,args.output,args.skip_campus_schools,after_import)


if __name__=='__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    for name in ('package','references','campuses','oracle','baseline','material-references','book-references','output'):
        parser.add_argument('--'+name,type=lambda value:Path(value).resolve(),required=True)
    parser.add_argument('--skip-campus-schools',default='');args=parser.parse_args()
    try:sequence(args)
    except Exception as error:
        print(json.dumps(dict(status='SequenceAcceptanceFailed',error_type=type(error).__name__,failed_at=[dict(file=Path(f.filename).name,line=f.lineno) for f in traceback.extract_tb(error.__traceback__)])))
        raise SystemExit(1)
