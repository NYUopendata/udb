"""Add the signature upload attempt journal feature atomically to the fixed consolidated local database.

After an archive-then-downgrade, re-applying restores the archived tables instead of creating empty ones.
"""
from contextlib import closing
import hashlib
import importlib
import json
from pathlib import Path
import re

base=importlib.import_module('legacy-consolidated')
archive=importlib.import_module('legacy-signature-upload-archive')


def apply():
    sql=Path(__file__).with_name('legacy-signature-upload.sql')
    digest=hashlib.sha256(sql.read_bytes()).hexdigest()
    _,_,_,base_digest=base.inputs()
    with closing(base.connect()) as connection:
        connection.autocommit(False)
        cursor=connection.cursor()
        try:
            cursor.execute("SET XACT_ABORT ON; DECLARE @r int; EXEC @r=sys.sp_getapplock @Resource='udb-consolidated-migration',@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=10000; SELECT @r")
            if cursor.fetchone()[0]<0: raise RuntimeError('Migration lock unavailable')
            base.verify_cursor(cursor,base_digest)
            if base.property_value(cursor,base.MARKER+'.result-response') is None:
                raise RuntimeError('Result response feature is required first')
            marker=base.MARKER+'.signature-upload'
            if base.property_value(cursor,marker) is not None:
                connection.commit()
                return {'status':'ALREADY_APPLIED','feature':'signature-upload-1'}
            expected=base.property_value(cursor,marker+'.archive')
            if expected is None:
                for batch in re.split(r'(?im)^GO\s*$',sql.read_text()):
                    if batch.strip(): cursor.execute(batch)
                restored={'restored_attempts':0}
            else:
                restored=archive.restore(cursor,expected)
                cursor.execute('EXEC sys.sp_dropextendedproperty @name=%s',(marker+'.archive',))
            cursor.execute('EXEC sys.sp_addextendedproperty @name=%s,@value=%s',(marker,digest))
            cursor.execute('EXEC sys.sp_updateextendedproperty @name=%s,@value=%s',
                           (base.MARKER+'.schema',base.fingerprint(cursor)))
            base.verify_cursor(cursor,base_digest)
            connection.commit()
        except Exception:
            connection.rollback()
            raise
    return {'status':'APPLIED','feature':'signature-upload-1',**restored,'live_database':'NOT_ACCESSED'}

if __name__=='__main__': print(json.dumps(apply()))
