"""Combined additive DDL with pre-existing synthetic data and savepoint rollback.

No commit path exists. This proves transaction rollback, not post-commit downgrade.
"""
from contextlib import closing
import hashlib
import importlib
import json
from pathlib import Path
import re
import uuid
import pymssql

core = importlib.import_module('legacy-minimal-core-probe')
here = Path(__file__).parent


def plan():
    definition = json.loads((here/'legacy-consolidated-plan.json').read_text())
    if definition['scope'] != 'LOCAL_ROLLBACK_ONLY': raise RuntimeError('Wrong scope')
    scripts = []
    for item in definition['scripts']:
        path = here/item['file']
        if path.parent != here or hashlib.sha256(path.read_bytes()).hexdigest() != item['sha256']:
            raise RuntimeError('Candidate script path/hash mismatch')
        scripts.append(path.read_text())
    return definition, scripts


def snapshot(cursor, key):
    cursor.execute('''SELECT QA_OPENDATA_STAT_KEY,QA_OPENDATA_STAT_SERIAL_KEY,COMMENT,CHECK_STATUS
        FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE QA_OPENDATA_STAT_KEY=%s''',(key,))
    form = cursor.fetchall()
    cursor.execute('''SELECT AUDIT_SIGNATURE_KEY,SECTION,HAVE_FILE FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE
        WHERE AUDIT_SIGNATURE_KEY=%s''',(key,))
    signature = cursor.fetchall()
    cursor.execute('SELECT FILE_KEY,FILE_PATH,FILE_SIZE FROM dbo.SYS_B_FILE WHERE FILE_KEY=%s',(key,))
    return [form,signature,cursor.fetchall()]


def scenario(scripts, fail_midway):
    key = 'C'+uuid.uuid4().hex[:10].upper()
    with closing(core.legacy.connect()) as connection:
        connection.autocommit(False)
        cursor = connection.cursor()
        try:
            core.seed_period(cursor,key)
            core.seed_form(cursor,key,key)
            cursor.execute('''INSERT dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE
                (AUDIT_SIGNATURE_KEY,AUDIT_SIGNATURE_SERIAL_KEY,PERIOD_KEY,UNIVERSITY_KEY,HAVE_FILE,
                 ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,SECTION)
                VALUES(%s,1,%s,%s,'Y','Y','2026/11/19 00:00:00','WI06',1,NULL)''',(key,key,key))
            cursor.execute('''INSERT dbo.SYS_B_FILE(FILE_KEY,FILE_SERIAL_KEY,DATA_KEY,FILE_ID,FILE_NAME,
                FILE_PATH,FILE_SIZE,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
                VALUES(%s,1,%s,'fixture','fixture.pdf',%s,42,'Y','2026/11/19 00:00:00','WI06',1)''',
                (key,key,'fixture/'+('a'*180)))
            baseline = snapshot(cursor,key)
            cursor.execute('SAVE TRANSACTION CandidateStart')
            injected = False
            try:
                for index, script in enumerate(scripts):
                    for batch in re.split(r'(?im)^GO\s*$',script):
                        if batch.strip(): cursor.execute(batch)
                    if fail_midway and index == 1:
                        cursor.execute("RAISERROR('WI06 injected migration failure',16,1)")
            except pymssql.Error as error:
                if not fail_midway or error.args[0] != 50000: raise
                injected = True
            unchanged = snapshot(cursor,key) == baseline
            if not fail_midway:
                cursor.execute('''SELECT REQUIREMENT_REVISION,CURRENT_SUBMISSION_KEY FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE
                    WHERE AUDIT_SIGNATURE_KEY=%s''',(key,))
                unclassified = cursor.fetchone() == (None,None)
            else: unclassified = injected
            cursor.execute('ROLLBACK TRANSACTION CandidateStart')
            cursor.execute("SELECT COL_LENGTH('dbo.QA_OPENDATA_STAT_AUDIT_FORM','ROW_VERSION'),OBJECT_ID('dbo.QA_OPENDATA_STAT_AUDIT_FORM_UNIVERSITY'),COL_LENGTH('dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG','RESPONSE_REVISION'),COL_LENGTH('dbo.SYS_B_FILE_LOG','CONTENT_SHA256'),COL_LENGTH('dbo.SYS_B_FILE','SIGNATURE_SUBMISSION_KEY')")
            removed = cursor.fetchone() == (None,None,None,None,None)
            return unchanged and unclassified and removed and snapshot(cursor,key)==baseline
        finally: connection.rollback()


def run():
    definition,scripts = plan()
    before = core.legacy.verify_extension()['extension_schema_hash']
    if before != definition['base_schema_sha256']: raise RuntimeError('Wrong base schema')
    normal = scenario(scripts,False)
    failure = scenario(scripts,True)
    restored = core.legacy.verify_extension()['extension_schema_hash'] == before
    if not all((normal,failure,restored)): raise RuntimeError('Combined migration proof failed')
    return {'status':'PASS','combined_ddl_preserves_old_data_and_null_stage':normal,
            'midway_failure_restores_schema_and_old_rows':failure,'sandbox_restored':restored,
            'durable_migration':'NOT_RUN','post_commit_downgrade':'NOT_RUN','http_acceptance':'NOT_RUN','live_database':'NOT_ACCESSED'}

if __name__ == '__main__': print(json.dumps(run()))
