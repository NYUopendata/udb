"""Existing RESULT_LOG reuse proof; fixed container, transaction rollback only."""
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
    key = 'L' + uuid.uuid4().hex[:10].upper()
    with closing(core.legacy.connect()) as connection:
        connection.autocommit(False)
        cursor = connection.cursor()
        try:
            for batch in re.split(r'(?im)^GO\s*$', Path(__file__).with_name('legacy-result-log-candidate.sql').read_text()):
                if batch.strip():
                    cursor.execute(batch)
            cursor.execute('''INSERT dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG
                (AUDIT_RESULT_KEY,AUDIT_RESULT_SERIAL_KEY,QA_OPENDATA_STAT_KEY,ERROR_ID,
                 COMMENT,ACTIVE,TRX_MODE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,LOCAL_HOST_IP,LOCAL_HOST_NAME,UNIVERSITY_KEY)
                VALUES(%s,1,%s,N'已檢核',N'舊備註','Y','Create','2026/11/19 00:00:00','WI06',1,'127.0.0.1','fixture',%s)''', (key,key,key))
            cursor.execute('''INSERT dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG
                (AUDIT_RESULT_KEY,AUDIT_RESULT_SERIAL_KEY,QA_OPENDATA_STAT_KEY,ERROR_ID,
                 COMMENT,ACTIVE,TRX_MODE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,LOCAL_HOST_IP,LOCAL_HOST_NAME,UNIVERSITY_KEY,
                 RESPONSE_REVISION,APPLICABILITY_GENERATION,DATA_REVISION,EVENT_TYPE,ACTOR_ISSUER,ACTOR_SUBJECT,RECORDED_AT_UTC)
                SELECT AUDIT_RESULT_KEY,2,QA_OPENDATA_STAT_KEY,ERROR_ID,COMMENT,ACTIVE,'Update',TRX_DATE,
                    TRX_USER_KEY,TRX_USER_SERIAL_KEY,LOCAL_HOST_IP,LOCAL_HOST_NAME,UNIVERSITY_KEY,
                    1,1,N'data-1','RESPONDED',N'fixture-issuer',NEWID(),SYSUTCDATETIME()
                FROM dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG WHERE AUDIT_RESULT_KEY=%s''', (key,))
            cursor.execute('''INSERT dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG
                (AUDIT_RESULT_KEY,AUDIT_RESULT_SERIAL_KEY,QA_OPENDATA_STAT_KEY,ERROR_ID,
                 COMMENT,ACTIVE,TRX_MODE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,LOCAL_HOST_IP,LOCAL_HOST_NAME,UNIVERSITY_KEY,
                 RESPONSE_REVISION,APPLICABILITY_GENERATION,DATA_REVISION,EVENT_TYPE,ACTOR_ISSUER,ACTOR_SUBJECT,RECORDED_AT_UTC)
                SELECT AUDIT_RESULT_KEY,3,QA_OPENDATA_STAT_KEY,ERROR_ID,COMMENT,'N','Update',TRX_DATE,
                    TRX_USER_KEY,TRX_USER_SERIAL_KEY,LOCAL_HOST_IP,LOCAL_HOST_NAME,UNIVERSITY_KEY,
                    2,1,DATA_REVISION,'WITHDRAWN',ACTOR_ISSUER,ACTOR_SUBJECT,SYSUTCDATETIME()
                FROM dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG WHERE AUDIT_RESULT_KEY=%s AND RESPONSE_REVISION=1''', (key,))
            cursor.execute('''SELECT EVENT_TYPE,COMMENT FROM dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG
                WHERE AUDIT_RESULT_KEY=%s ORDER BY AUDIT_RESULT_SERIAL_KEY''', (key,))
            rows = cursor.fetchall()
            rejected = core.expect_sql_rejection(cursor, '''UPDATE dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG
                SET RESPONSE_REVISION=1 WHERE AUDIT_RESULT_KEY=%s AND RESPONSE_REVISION=2''', (key,))
            result = {'old_insert_still_compatible': rows[0] == (None,'舊備註'),
                      'response_and_withdrawal_preserved': rows[1:] == [('RESPONDED','舊備註'),('WITHDRAWN','舊備註')],
                      'duplicate_response_revision_rejected': rejected in (2601,2627)}
        finally:
            connection.rollback()
    result['sandbox_restored'] = core.legacy.verify_extension()['extension_schema_hash'] == before
    if not all(result.values()):
        raise RuntimeError(json.dumps(result))
    return {'status':'PASS', **result, 'http_acceptance':'NOT_RUN','live_database':'NOT_ACCESSED'}


if __name__ == '__main__':
    print(json.dumps(run()))
