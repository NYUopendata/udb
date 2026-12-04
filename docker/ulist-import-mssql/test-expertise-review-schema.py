"""Verify the AI schema only in a new loopback SQL container; no production input accepted."""
import argparse, hashlib, json, os, secrets, subprocess, tempfile, time
from pathlib import Path
import pymssql

HERE=Path(__file__).resolve().parent
ROOT=HERE.parents[1]
DDL=HERE/'06-expertise-review.sql'
DB='UlistExpertiseReviewAcceptance'
AI=['QC_EXPERTISE_AI_RUN','QC_EXPERTISE_AI_RESULT','QC_EXPERTISE_AI_ATTEMPT']
LEGACY=['QC_TEACHER_EXPERTISE','QC_TEACHER_EXPERTISE_LOG','QCT_EXPERTISE_ERROR','QCT_EXPERTISE_ERROR_LOG']

def docker(*args): return subprocess.check_output(['docker',*args],text=True).strip()
def scalar(c,sql,args=()):
    with c.cursor() as q: q.execute(sql,args); return q.fetchone()[0]
def execute(c,sql,args=()):
    with c.cursor() as q: q.execute(sql,args)
def rejected(c,sql,args=(),expected_code=None):
    try: execute(c,sql,args)
    except pymssql.Error as error:
        if expected_code is not None: assert error.args[0]==expected_code, f"UnexpectedSqlError:{error.args[0]}"
        return
    raise AssertionError('ExpectedSqlRejection')

def legacy(c):
    meta=json.loads((ROOT/'core/design/ulist-expertise-ai/evidence/w01-baseline.json').read_text())['schema']['columns']
    for table in LEGACY:
        columns=[x for x in meta if x['TABLE_NAME']==table]
        parts=[]
        for x in columns:
            kind=x['DATA_TYPE']; length=x['CHARACTER_MAXIMUM_LENGTH']
            if length is not None: kind+=f'({"max" if length==-1 else length})'
            if x['COLLATION_NAME']: kind+=' COLLATE '+x['COLLATION_NAME']
            parts.append('['+x['COLUMN_NAME']+'] '+kind+(' NULL' if x['IS_NULLABLE']=='YES' else ' NOT NULL'))
        parts.append(f'CONSTRAINT PK_{table} PRIMARY KEY (RPT_SEQ)')
        execute(c,f'CREATE TABLE dbo.{table} ('+','.join(parts)+')')
        names=[x['COLUMN_NAME'] for x in columns]
        for seq in (1,2):
            values=[seq if x['DATA_TYPE']=='int' else ('N' if x['COLUMN_NAME']=='CHECK_STATUS' else 'Y' if x['COLUMN_NAME']=='ACTIVE' else str(seq)) for x in columns]
            execute(c,f'INSERT dbo.{table} ('+','.join('['+x+']' for x in names)+') VALUES ('+','.join(['%s']*len(values))+')',tuple(values))
    execute(c,(ROOT/'core/operations/database/ulist/001-create-import-batch-core.sql').read_text())
    execute(c,"INSERT dbo.ULIST_IMPORT_BATCH VALUES(N'batch-1',115,1,'first',REPLICATE('a',64),REPLICATE('b',64),N'{}',0x01,REPLICATE('c',64),SYSDATETIMEOFFSET())")
    return meta

def check(c,ddl):
    checks=[]
    # Independent checks fail on the no-op RED implementation.
    execute(c,ddl)
    assert scalar(c,"SELECT COUNT(*) FROM sys.tables WHERE name LIKE 'QC_EXPERTISE_AI_%'")==3,'MissingThreeAiTables'
    checks.append('three_tables_created')
    execute(c,ddl)
    checks.append('same_version_reentry')
    assert scalar(c,"SELECT COUNT(*) FROM dbo.QC_TEACHER_EXPERTISE WHERE IMPORT_BATCH_ID IS NULL AND SOURCE_ROW_ID IS NULL AND CHECK_STATUS='N'")==2
    assert scalar(c,"SELECT COUNT(*) FROM dbo.QCT_EXPERTISE_ERROR WHERE QC_RPT_SEQ IS NULL AND AI_RESULT_ID IS NULL")==2
    checks.append('legacy_rows_untouched')
    # Known new provenance blocks deleting its batch; historical NULL remains legal.
    execute(c,"UPDATE dbo.QC_TEACHER_EXPERTISE SET IMPORT_BATCH_ID=N'batch-1' WHERE RPT_SEQ=1")
    rejected(c,"DELETE dbo.ULIST_IMPORT_BATCH WHERE BATCH_ID=N'batch-1'")
    checks.append('batch_delete_blocked')
    execute(c,"INSERT dbo.QC_EXPERTISE_AI_RUN(RUN_ID,RUN_KEY,SCOPE_JSON,INPUT_HASH,RULES_HASH,RULES_SNAPSHOT,SETTINGS_JSON,STATUS,CREATED_BY,SCHEMA_VERSION) VALUES('00000000-0000-0000-0000-000000000001',REPLICATE('d',64),N'{}',REPLICATE('e',64),REPLICATE('f',64),N'{}',N'{}','Prepared',N'test',1)")
    rejected(c,"INSERT dbo.QC_EXPERTISE_AI_RUN(RUN_ID,RUN_KEY,SCOPE_JSON,INPUT_HASH,RULES_HASH,RULES_SNAPSHOT,SETTINGS_JSON,STATUS,CREATED_BY,SCHEMA_VERSION) SELECT NEWID(),RUN_KEY,SCOPE_JSON,INPUT_HASH,RULES_HASH,RULES_SNAPSHOT,SETTINGS_JSON,STATUS,CREATED_BY,SCHEMA_VERSION FROM dbo.QC_EXPERTISE_AI_RUN")
    checks.append('run_key_unique')
    insert_result="INSERT dbo.QC_EXPERTISE_AI_RESULT(RUN_ID,QC_RPT_SEQ,INPUT_HASH,PREVIOUS_TEXT,CURRENT_TEXT,DECISION_STATUS,REMARK_STATUS,LOCAL_CHECK_JSON,MODEL_RESULT_JSON,FINAL_CODES_JSON,OPTION_REMARKS_JSON,NEEDS_REVIEW,UPDATED_AT) VALUES('00000000-0000-0000-0000-000000000001',%s,REPLICATE('a',64),N'舊專長',%s,'pending','pending',N'{}',NULL,N'[]',N'[]',1,SYSDATETIMEOFFSET())"
    execute(c,insert_result,(1,'😀'*300)); rejected(c,insert_result,(1,'duplicate'))
    assert scalar(c,'SELECT DATALENGTH(CURRENT_TEXT) FROM dbo.QC_EXPERTISE_AI_RESULT')==1200
    checks.append('run_case_unique_and_full_unicode_snapshot')
    result_id=scalar(c,'SELECT RESULT_ID FROM dbo.QC_EXPERTISE_AI_RESULT')
    rejected(c,"UPDATE dbo.QC_EXPERTISE_AI_RESULT SET FINAL_CODES_JSON=N'not json'")
    rejected(c,'UPDATE dbo.QC_EXPERTISE_AI_RESULT SET QC_RPT_SEQ=999')
    checks.append('json_and_case_fk')
    execute(c,'UPDATE dbo.QCT_EXPERTISE_ERROR SET QC_RPT_SEQ=1,AI_RESULT_ID=%s WHERE RPT_SEQ=1',(result_id,))
    rejected(c,'UPDATE dbo.QCT_EXPERTISE_ERROR SET QC_RPT_SEQ=2,AI_RESULT_ID=%s WHERE RPT_SEQ=2',(result_id,))
    rejected(c,'UPDATE dbo.QCT_EXPERTISE_ERROR SET QC_RPT_SEQ=NULL,AI_RESULT_ID=%s WHERE RPT_SEQ=2',(result_id,))
    execute(c,'UPDATE dbo.QCT_EXPERTISE_ERROR SET QC_RPT_SEQ=1,AI_RESULT_ID=NULL WHERE RPT_SEQ=2')
    assert scalar(c,'SELECT COUNT(*) FROM dbo.QCT_EXPERTISE_ERROR WHERE QC_RPT_SEQ=1')==2
    checks.append('nullable_source_same_case_and_multi_result')
    attempt="INSERT dbo.QC_EXPERTISE_AI_ATTEMPT(RESULT_ID,STAGE,OPTION_CODE,ATTEMPT_NO,REQUEST_HASH,STATUS,STARTED_AT) VALUES(%s,'Decision',N'',%s,REPLICATE('b',64),'Started',SYSDATETIMEOFFSET())"
    execute(c,attempt,(result_id,1)); rejected(c,attempt,(result_id,1)); execute(c,attempt,(result_id,2))
    rejected(c,attempt,(result_id,0))
    assert scalar(c,'SELECT COUNT(*) FROM dbo.QC_EXPERTISE_AI_ATTEMPT WHERE USAGE_JSON IS NULL AND ESTIMATED_COST IS NULL')==2
    checks.append('attempt_unique_positive_and_unknown_cost_null')
    rejected(c,'DELETE dbo.QC_TEACHER_EXPERTISE WHERE RPT_SEQ=1')
    rejected(c,'DELETE dbo.QC_EXPERTISE_AI_RESULT')
    rejected(c,'DELETE dbo.QC_EXPERTISE_AI_RUN')
    assert scalar(c,"SELECT COUNT(*) FROM sys.foreign_keys WHERE parent_object_id IN (OBJECT_ID('dbo.QCT_EXPERTISE_ERROR'),OBJECT_ID('dbo.QC_TEACHER_EXPERTISE'),OBJECT_ID('dbo.QC_EXPERTISE_AI_RESULT'),OBJECT_ID('dbo.QC_EXPERTISE_AI_ATTEMPT')) AND (delete_referential_action<>0 OR update_referential_action<>0 OR is_disabled=1 OR is_not_trusted=1)")==0
    checks.append('no_cascade_or_untrusted_fk')
    # rowversion changes on update, historical payload remains.
    before=scalar(c,'SELECT ROW_VERSION FROM dbo.QC_EXPERTISE_AI_RESULT')
    execute(c,"UPDATE dbo.QC_EXPERTISE_AI_RESULT SET REMARK_STATUS='pending'")
    assert before!=scalar(c,'SELECT ROW_VERSION FROM dbo.QC_EXPERTISE_AI_RESULT')
    checks.append('rowversion_concurrency_surface')
    # Existing constraints disabled or columns changed must fail reentry, not silently repair.
    execute(c,'ALTER TABLE dbo.QCT_EXPERTISE_ERROR NOCHECK CONSTRAINT FK_QCT_AI_CASE')
    rejected(c,ddl)
    execute(c,'ALTER TABLE dbo.QCT_EXPERTISE_ERROR WITH CHECK CHECK CONSTRAINT FK_QCT_AI_CASE')
    execute(c,'ALTER TABLE dbo.QC_TEACHER_EXPERTISE_LOG ALTER COLUMN SOURCE_ROW_ID nvarchar(64) NULL')
    rejected(c,ddl)
    execute(c,'ALTER TABLE dbo.QC_TEACHER_EXPERTISE_LOG ALTER COLUMN SOURCE_ROW_ID varchar(64) NULL')
    execute(c,ddl)
    checks.append('schema_drift_and_disabled_fk_rejected')
    assert scalar(c,"SELECT COUNT(*) FROM sys.tables WHERE name IN ('ULIST_EXPERTISE_OPERATION','ULIST_EXPERTISE_ROW_MAP')")==0
    checks.append('no_deferred_tables')
    return checks

def run(output, store_tests=False, case_tests=False):
    if output.exists(): raise ValueError('OutputAlreadyExists')
    name='ulist-ai-schema-'+secrets.token_hex(4); password='UlistA9!'+secrets.token_hex(24)
    image=docker('image','inspect','mcr.microsoft.com/mssql/server:2022-latest','--format','{{.Id}}')
    report={'suite':'expertise-review-database' if store_tests or case_tests else 'expertise-review-schema','image':image,'status':'failed','checks':[],'ddl_sha256':hashlib.sha256(DDL.read_bytes()).hexdigest()}
    try:
        with tempfile.TemporaryDirectory(prefix='ulist-ai-schema-') as private:
            env=Path(private)/'container.env'; env.write_text('ACCEPT_EULA=Y\nMSSQL_SA_PASSWORD='+password+'\nMSSQL_PID=Developer\nMSSQL_MEMORY_LIMIT_MB=1536\n'); env.chmod(0o600)
            docker('run','--detach','--rm','--name',name,'--label','udb-purpose=ulist-ai-schema','--publish','127.0.0.1::1433','--memory','3g','--env-file',str(env),image)
            info=json.loads(docker('inspect',name))[0]; assert not info['Mounts']; assert info['Config']['Labels']['udb-purpose']=='ulist-ai-schema'
            mapping=info['NetworkSettings']['Ports']['1433/tcp'][0]; assert mapping['HostIp']=='127.0.0.1'; port=int(mapping['HostPort'])
            conn=None
            for _ in range(60):
                try:
                    conn=pymssql.connect('127.0.0.1','sa',password,port=port,encryption='require',login_timeout=2,timeout=30,autocommit=True); break
                except pymssql.Error: time.sleep(1)
            if conn is None: raise RuntimeError('ContainerStartTimeout')
            with conn:
                execute(conn,f'CREATE DATABASE {DB} COLLATE Chinese_Taiwan_Stroke_CI_AS'); execute(conn,f'USE {DB}')
                assert scalar(conn,'SELECT DB_NAME()')==DB
                legacy(conn)
                ddl=DDL.read_text()
                if '-- FAULT INJECTION POINT' in ddl:
                    rejected(conn,ddl.replace('-- FAULT INJECTION POINT',"THROW 51089, 'SyntheticInstallFailure', 1;"),expected_code=51089)
                    assert scalar(conn,"SELECT COUNT(*) FROM sys.tables WHERE name LIKE 'QC_EXPERTISE_AI_%'")==0
                    assert scalar(conn,'SELECT @@TRANCOUNT')==0
                    report['checks'].append('mid_install_failure_rolls_back')
                    execute(conn,'CREATE VIEW dbo.QC_EXPERTISE_AI_RESULT AS SELECT 1 AS Marker')
                    rejected(conn,ddl)
                    assert scalar(conn,'SELECT Marker FROM dbo.QC_EXPERTISE_AI_RESULT')==1
                    assert scalar(conn,"SELECT COUNT(*) FROM sys.tables WHERE name LIKE 'QC_EXPERTISE_AI_%'")==0
                    execute(conn,'DROP VIEW dbo.QC_EXPERTISE_AI_RESULT')
                    report['checks'].append('conflicting_object_preserved')
                report['checks']+=check(conn,ddl)
                if store_tests or case_tests:
                    if case_tests:
                        from generate_schema import generate
                        metadata=json.loads((HERE/'full-schema-source.json').read_text())
                        names=['SYS_B_TEACHER','SYS_B_TEACHER_WRONG','SYS_B_PERIOD','SYS_B_UNIVERSITY']
                        metadata['tables']={key:value for key,value in metadata['tables'].items() if key in names}
                        execute(conn,generate(metadata))
                        report['case_source_schema_sha256']=hashlib.sha256(json.dumps(metadata,sort_keys=True).encode()).hexdigest()
                    execute(conn,"EXEC sys.sp_addextendedproperty @name=N'UlistAcceptancePurpose', @value=N'ai-run-write'")
                    connection_file=Path(private)/'connection.txt'
                    connection_file.write_text(f'Server=127.0.0.1,{port};Database={DB};User ID=sa;Password={password};Encrypt=True;TrustServerCertificate=True;Pooling=False')
                    connection_file.chmod(0o600)
                    results=output.parent/(output.stem+'-tests')
                    env=dict(os.environ,ULIST_AI_CONNECTION_FILE=str(connection_file))
                    command=['dotnet','test',str(ROOT/'src/ulist-cli/tests/IPWeb.Ulist.ReviewDatabaseTests'),'--no-restore',
                        '--filter',('FullyQualifiedName~ReviewDatabaseTests' if store_tests and case_tests else 'FullyQualifiedName~ReviewCaseDatabaseTests' if case_tests else 'FullyQualifiedName~ReviewRunDatabaseTests'),'--logger','trx;LogFileName=run-store.trx','--results-directory',str(results)]
                    completed=subprocess.run(command,env=env,cwd=ROOT)
                    report['store_test_exit_code']=completed.returncode
                    report['store_test_results']=str(results/'run-store.trx')
                    if completed.returncode: raise AssertionError('RunStoreTestsFailed')
                report['status']='passed'
    except Exception as e:
        report['failure_type']=type(e).__name__
        # SQL errors can contain data; synthetic fixture only, but avoid raw connector errors.
        if isinstance(e,AssertionError): report['assertion']=str(e)
        raise
    finally:
        subprocess.run(['docker','rm','--force',name],capture_output=True)
        report['container_removed']=not subprocess.run(['docker','inspect',name],capture_output=True).returncode==0
        output.parent.mkdir(parents=True,exist_ok=True); output.write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n')
        print(json.dumps(report,ensure_ascii=False))

if __name__=='__main__':
    parser=argparse.ArgumentParser(); parser.add_argument('--output',type=Path,required=True); parser.add_argument('--store-tests',action='store_true'); parser.add_argument('--case-tests',action='store_true'); args=parser.parse_args(); run(args.output,args.store_tests,args.case_tests)
