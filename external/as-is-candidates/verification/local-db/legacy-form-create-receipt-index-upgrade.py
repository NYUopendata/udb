"""Add the FORM creation receipt index atomically to the fixed consolidated local database."""
from contextlib import closing
import hashlib
import importlib
import json
from pathlib import Path
import re

base=importlib.import_module('legacy-consolidated')


def apply():
    sql=Path(__file__).with_name('legacy-form-create-receipt-index.sql')
    digest=hashlib.sha256(sql.read_bytes()).hexdigest()
    _,_,_,base_digest=base.inputs()
    with closing(base.connect()) as connection:
        connection.autocommit(False)
        cursor=connection.cursor()
        try:
            cursor.execute("SET XACT_ABORT ON; DECLARE @r int; EXEC @r=sys.sp_getapplock @Resource='udb-consolidated-migration',@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=10000; SELECT @r")
            if cursor.fetchone()[0]<0: raise RuntimeError('Migration lock unavailable')
            base.verify_cursor(cursor,base_digest)
            if base.property_value(cursor,base.MARKER+'.form-create-audit') is None:
                raise RuntimeError('FORM creation audit feature is required first')
            marker=base.MARKER+'.form-create-receipt-index'
            if base.property_value(cursor,marker) is not None:
                connection.commit()
                return {'status':'ALREADY_APPLIED','feature':'form-create-receipt-index-1'}
            for batch in re.split(r'(?im)^GO\s*$',sql.read_text()):
                if batch.strip(): cursor.execute(batch)
            cursor.execute('EXEC sys.sp_addextendedproperty @name=%s,@value=%s',(marker,digest))
            cursor.execute('EXEC sys.sp_updateextendedproperty @name=%s,@value=%s',
                           (base.MARKER+'.schema',base.fingerprint(cursor)))
            base.verify_cursor(cursor,base_digest)
            connection.commit()
        except Exception:
            connection.rollback()
            raise
    return {'status':'APPLIED','feature':'form-create-receipt-index-1','live_database':'NOT_ACCESSED'}

if __name__=='__main__': print(json.dumps(apply()))
