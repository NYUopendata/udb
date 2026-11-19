"""Metadata deletion lifecycle only; external content deletion is not simulated as acceptance."""
from contextlib import closing
import importlib
import json
from pathlib import Path
import re
import uuid

core = importlib.import_module('legacy-minimal-core-probe')


def run():
    before = core.legacy.verify_extension()['extension_schema_hash']
    if before != core.EXPECTED_BASE:
        raise RuntimeError('Unexpected sandbox schema')
    key = 'D' + uuid.uuid4().hex[:10].upper()
    with closing(core.legacy.connect()) as connection:
        connection.autocommit(False)
        cursor = connection.cursor()
        try:
            for batch in re.split(r'(?im)^GO\s*$', Path(__file__).with_name('legacy-file-tombstone-candidate.sql').read_text()):
                if batch.strip(): cursor.execute(batch)
            cursor.execute('''INSERT dbo.SYS_B_FILE_LOG(FILE_KEY,FILE_SERIAL_KEY,DATA_KEY,FILE_ID,FILE_NAME,
                FILE_PATH,FILE_SIZE,ACTIVE,TRX_MODE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,LOCAL_HOST_IP,LOCAL_HOST_NAME)
                VALUES(%s,1,%s,'fixture.pdf','fixture.pdf','fixture/path',42,'Y','Create',
                '2026/11/19 00:00:00','WI06',1,'127.0.0.1','fixture')''',(key,key))
            cursor.execute('''INSERT dbo.SYS_B_FILE(FILE_KEY,FILE_SERIAL_KEY,DATA_KEY,FILE_ID,FILE_NAME,FILE_PATH,
                FILE_SIZE,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
                SELECT FILE_KEY,FILE_SERIAL_KEY,DATA_KEY,FILE_ID,FILE_NAME,FILE_PATH,FILE_SIZE,ACTIVE,
                    TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY FROM dbo.SYS_B_FILE_LOG WHERE FILE_KEY=%s''',(key,))
            cursor.execute('''INSERT dbo.SYS_B_FILE_LOG(FILE_KEY,FILE_SERIAL_KEY,DATA_KEY,FILE_ID,FILE_NAME,
                FILE_PATH,FILE_SIZE,ACTIVE,TRX_MODE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,LOCAL_HOST_IP,LOCAL_HOST_NAME,
                SIGNATURE_SUBMISSION_KEY,CONTENT_SHA256,CONTENT_STORAGE_KEY,DELETE_REQUESTED_AT_UTC,
                DELETE_ACTOR_ISSUER,DELETE_ACTOR_SUBJECT)
                SELECT FILE_KEY,2,DATA_KEY,FILE_ID,FILE_NAME,'',FILE_SIZE,'N','Delete',TRX_DATE,
                    TRX_USER_KEY,TRX_USER_SERIAL_KEY,LOCAL_HOST_IP,LOCAL_HOST_NAME,
                    NEWID(),HASHBYTES('SHA2_256','fixture-content'),FILE_PATH,SYSUTCDATETIME(),N'fixture-issuer',NEWID()
                FROM dbo.SYS_B_FILE_LOG WHERE FILE_KEY=%s''',(key,))
            cursor.execute('DELETE dbo.SYS_B_FILE WHERE FILE_KEY=%s',(key,))
            cursor.execute('''SELECT COUNT(*) FROM dbo.SYS_B_FILE_LOG WHERE FILE_KEY=%s
                AND CONTENT_DELETED_AT_UTC IS NULL AND CONTENT_STORAGE_KEY='fixture/path'
                AND CONTENT_SHA256=HASHBYTES('SHA2_256','fixture-content')''',(key,))
            pending = cursor.fetchone()[0] == 1
            cursor.execute('''UPDATE dbo.SYS_B_FILE_LOG SET CONTENT_DELETED_AT_UTC=SYSUTCDATETIME(),CONTENT_STORAGE_KEY=NULL
                WHERE FILE_KEY=%s AND SIGNATURE_SUBMISSION_KEY IS NOT NULL''',(key,))
            cursor.execute('''SELECT COUNT(*) FROM dbo.SYS_B_FILE_LOG WHERE FILE_KEY=%s
                AND CONTENT_DELETED_AT_UTC IS NOT NULL AND CONTENT_STORAGE_KEY IS NULL
                AND CONTENT_SHA256=HASHBYTES('SHA2_256','fixture-content')''',(key,))
            completed = cursor.fetchone()[0] == 1
            cursor.execute('SELECT COUNT(*) FROM dbo.SYS_B_FILE_LOG WHERE FILE_KEY=%s AND SIGNATURE_SUBMISSION_KEY IS NULL',(key,))
            old = cursor.fetchone()[0] == 1
            result = {'old_insert_compatible':old,'pending_cleanup_survives_file_row_delete':pending,
                      'completed_cleanup_keeps_digest_and_removes_locator':completed}
        finally: connection.rollback()
    result['sandbox_restored'] = core.legacy.verify_extension()['extension_schema_hash'] == before
    if not all(result.values()): raise RuntimeError(json.dumps(result))
    return {'status':'PASS',**result,'physical_content_delete':'NOT_RUN','http_acceptance':'NOT_RUN','live_database':'NOT_ACCESSED'}

if __name__ == '__main__': print(json.dumps(run()))
