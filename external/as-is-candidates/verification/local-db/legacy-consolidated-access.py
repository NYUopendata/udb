"""Install and inspect the local consolidated API role, without exposing credentials."""
from contextlib import closing
import importlib
import json
from pathlib import Path

migration=importlib.import_module('legacy-consolidated')


def apply():
    migration.verify()
    with closing(migration.connect()) as connection:
        connection.autocommit(False)
        cursor=connection.cursor()
        try:
            cursor.execute("IF IS_ROLEMEMBER('db_owner','verification_migration')=1 THROW 51000,'Unexpected elevated user',1")
            cursor.execute(Path(__file__).with_suffix('.sql').read_text())
            cursor.execute("EXECUTE AS USER='verification_migration'")
            try:
                cursor.execute("""SELECT
                    HAS_PERMS_BY_NAME('dbo.QA_OPENDATA_STAT_AUDIT_FORM','OBJECT','UPDATE'),
                    HAS_PERMS_BY_NAME('dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG','OBJECT','INSERT'),
                    HAS_PERMS_BY_NAME('dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG','OBJECT','UPDATE'),
                    HAS_PERMS_BY_NAME('dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_LOG','OBJECT','DELETE'),
                    HAS_PERMS_BY_NAME('dbo.SYS_B_FILE_LOG','OBJECT','UPDATE','CONTENT_DELETED_AT_UTC','COLUMN'),
                    HAS_PERMS_BY_NAME('dbo.SYS_B_FILE_LOG','OBJECT','UPDATE','CONTENT_SHA256','COLUMN'),
                    HAS_PERMS_BY_NAME(DB_NAME(),'DATABASE','CREATE TABLE')""")
                rights=cursor.fetchone()
                if rights != (1,1,0,0,1,0,0): raise RuntimeError('Unexpected effective API permissions')
                cursor.execute('SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM')
                cursor.fetchone()
            finally: cursor.execute('REVERT')
            connection.commit()
        except Exception:
            connection.rollback()
            raise
    migration.verify()
    return {'status':'PASS','effective_permissions':list(rights),'schema_unchanged':True,
            'direct_dotnet_login':'NOT_RUN','live_database':'NOT_ACCESSED'}

if __name__=='__main__': print(json.dumps(apply()))
