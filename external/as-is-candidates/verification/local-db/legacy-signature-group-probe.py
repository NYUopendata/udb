"""Legacy signature-group schema lifecycle proof, rollback-only synthetic data."""
from contextlib import closing
import importlib
import json
from pathlib import Path
import re
import uuid

core = importlib.import_module('legacy-minimal-core-probe')


def run():
    before = core.legacy.verify_extension()['extension_schema_hash']
    if before != core.EXPECTED_BASE: raise RuntimeError('Unexpected sandbox schema')
    key = 'G' + uuid.uuid4().hex[:9].upper()
    first, second = str(uuid.uuid4()), str(uuid.uuid4())
    with closing(core.legacy.connect()) as connection:
        connection.autocommit(False)
        cursor = connection.cursor()
        try:
            for batch in re.split(r'(?im)^GO\s*$', Path(__file__).with_name('legacy-signature-group-candidate.sql').read_text()):
                if batch.strip(): cursor.execute(batch)
            cursor.execute('''INSERT dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE
                (AUDIT_SIGNATURE_KEY,AUDIT_SIGNATURE_SERIAL_KEY,PERIOD_KEY,UNIVERSITY_KEY,HAVE_FILE,ACTIVE,
                 TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,SECTION,REQUIREMENT_REVISION)
                VALUES(%s,1,%s,%s,'N','Y','2026/11/19 00:00:00','WI06',1,'First',1)''',(key,key,key))
            # Each complete upload is a distinct submission, even under the same requirement.
            for revision, submission in ((2,first),(3,second)):
                cursor.execute('''INSERT dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_LOG
                    (AUDIT_SIGNATURE_KEY,AUDIT_SIGNATURE_SERIAL_KEY,PERIOD_KEY,UNIVERSITY_KEY,HAVE_FILE,ACTIVE,
                     TRX_MODE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,LOCAL_HOST_IP,LOCAL_HOST_NAME,SECTION,
                     SIGNATURE_SUBMISSION_KEY,REQUIREMENT_REVISION,SUMMARY_SHA256,EXPECTED_FILE_COUNT,
                     SUBMITTED_AT_UTC,ACTOR_ISSUER,ACTOR_SUBJECT)
                    VALUES(%s,%s,%s,%s,'Y','Y','Update','2026/11/19 00:00:00','WI06',1,'127.0.0.1','fixture','First',
                           %s,1,HASHBYTES('SHA2_256','summary'),1,SYSUTCDATETIME(),N'fixture-issuer',NEWID())''',
                    (key,revision,key,key,submission))
                cursor.execute('''INSERT dbo.SYS_B_FILE(FILE_KEY,FILE_SERIAL_KEY,DATA_KEY,FILE_ID,FILE_NAME,FILE_PATH,
                    FILE_SIZE,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,SIGNATURE_SUBMISSION_KEY,CONTENT_SHA256)
                    VALUES(%s,1,%s,'fixture.pdf','fixture.pdf',%s,42,'Y','2026/11/19 00:00:00','WI06',1,
                           %s,HASHBYTES('SHA2_256','content'))''',(key+str(revision),key,'fixture/'+submission,submission))
                cursor.execute('''UPDATE dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE SET CURRENT_SUBMISSION_KEY=%s,
                    HAVE_FILE='Y',AUDIT_SIGNATURE_SERIAL_KEY=AUDIT_SIGNATURE_SERIAL_KEY+1 WHERE AUDIT_SIGNATURE_KEY=%s''',(submission,key))
            cursor.execute('''SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_LOG
                WHERE AUDIT_SIGNATURE_KEY=%s AND REQUIREMENT_REVISION=1''',(key,))
            retained = cursor.fetchone()[0] == 2
            cursor.execute('SELECT CONVERT(varchar(36),CURRENT_SUBMISSION_KEY) FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE WHERE AUDIT_SIGNATURE_KEY=%s',(key,))
            latest = cursor.fetchone()[0].lower() == second
            cursor.execute('DELETE dbo.SYS_B_FILE WHERE SIGNATURE_SUBMISSION_KEY=%s',(second,))
            cursor.execute('''UPDATE dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE SET CURRENT_SUBMISSION_KEY=NULL,HAVE_FILE='N',
                AUDIT_SIGNATURE_SERIAL_KEY=AUDIT_SIGNATURE_SERIAL_KEY+1 WHERE AUDIT_SIGNATURE_KEY=%s''',(key,))
            cursor.execute('SELECT HAVE_FILE,CURRENT_SUBMISSION_KEY FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE WHERE AUDIT_SIGNATURE_KEY=%s',(key,))
            incomplete = cursor.fetchone() == ('N',None)
            cursor.execute('SELECT COUNT(*) FROM dbo.SYS_B_FILE WHERE SIGNATURE_SUBMISSION_KEY=%s',(first,))
            history_file = cursor.fetchone()[0] == 1
            result = {'same_requirement_reuploads_retained':retained,'latest_submission_selected':latest,
                      'delete_can_invalidate_current':incomplete,'prior_upload_content_reference_retained':history_file}
        finally: connection.rollback()
    result['sandbox_restored'] = core.legacy.verify_extension()['extension_schema_hash'] == before
    if not all(result.values()): raise RuntimeError(json.dumps(result))
    return {'status':'PASS',**result,'http_acceptance':'NOT_RUN','physical_file_io':'NOT_RUN','live_database':'NOT_ACCESSED'}

if __name__ == '__main__': print(json.dumps(run()))
