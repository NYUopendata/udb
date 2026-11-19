"""Remove only this abandoned, empty local stage draft after exact schema and ownership checks."""
import importlib
import hashlib
import json
from pathlib import Path
import sys

sys.path.insert(0, 'external/as-is-candidates/verification/local-db')
base = importlib.import_module('legacy-consolidated')
expected = '7c03833fab4117dc1c54bb7134dab944e229601e4b286ac2536b637bb73d70a4'
source = Path('external/as-is-candidates/verification/local-db/legacy-stage-audit.sql')
with base.connect() as connection:
    connection.autocommit(False)
    cursor = connection.cursor()
    try:
        cursor.execute("SET XACT_ABORT ON; DECLARE @r int; EXEC @r=sys.sp_getapplock @Resource='udb-consolidated-migration',@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=10000; SELECT @r")
        if cursor.fetchone()[0] < 0: raise RuntimeError('Migration lock unavailable')
        before = base.verify_cursor(cursor, base.inputs()[3])
        if base.property_value(cursor, base.MARKER+'.stage-audit') != hashlib.sha256(source.read_bytes()).hexdigest():
            raise RuntimeError('Draft ownership/input mismatch')
        cursor.execute('SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_STAGE_LOG WITH(TABLOCKX,HOLDLOCK)')
        logs = cursor.fetchone()[0]
        cursor.execute('SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_STAGE_WINDOW WITH(TABLOCKX,HOLDLOCK) WHERE CREATED_AT_UTC IS NOT NULL')
        values = cursor.fetchone()[0]
        if logs != 0 or values != 0: raise RuntimeError('Draft contains data; do not remove')
        cursor.execute('DROP TABLE dbo.QA_OPENDATA_STAT_AUDIT_STAGE_LOG')
        cursor.execute('ALTER TABLE dbo.QA_OPENDATA_STAT_AUDIT_STAGE_WINDOW DROP COLUMN CREATED_AT_UTC')
        cursor.execute('EXEC sys.sp_dropextendedproperty @name=%s',(base.MARKER+'.stage-audit',))
        after = base.fingerprint(cursor)
        if after != expected: raise RuntimeError('Previous schema not restored exactly')
        cursor.execute('EXEC sys.sp_updateextendedproperty @name=%s,@value=%s',(base.MARKER+'.schema',after))
        base.verify_cursor(cursor,base.inputs()[3])
        connection.commit()
    except Exception:
        connection.rollback()
        raise
print(json.dumps({'status':'RESTORED','database':base.TARGET,'before_sha256':before,'after_sha256':after,'draft_log_rows':logs,'populated_new_column_rows':values,'production_database_accessed':False}))
