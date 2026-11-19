"""Pre-feature synthetic query-plan probe; all data and tentative DDL roll back."""
import importlib
import json
import re
import sys
import uuid
from contextlib import closing
from pathlib import Path
import xml.etree.ElementTree as ET

sys.path.insert(0, 'external/as-is-candidates/verification/local-db')
base = importlib.import_module('legacy-consolidated')
upgrade = importlib.import_module('legacy-form-create-receipt-index-upgrade')
output = Path(__file__).parent
sql = Path('external/as-is-candidates/verification/local-db/legacy-form-create-receipt-index.sql').read_text()
source = Path('src/verification/src/IP.Verification.Infrastructure/LegacyFormCreationReceiptReader.cs').read_text()
query = source.split('new SqlCommand("""', 1)[1].split('""", connection', 1)[0]
period = uuid.uuid4().hex[:12]
subject = str(uuid.uuid4())
request = str(uuid.uuid4())


def plan(cursor, filename):
    cursor.execute('SET STATISTICS XML ON')
    cursor.execute("EXEC sys.sp_executesql %s,N'@period nvarchar(12),@request uniqueidentifier,@subject uniqueidentifier,@issuer nvarchar(512),@retention bigint',@period=%s,@request=%s,@subject=%s,@issuer=N'fixture-issuer',@retention=300000", (query, period, request, subject))
    rows = cursor.fetchall()
    assert len(rows) == 1
    assert cursor.nextset()
    xml = cursor.fetchone()[0]
    if isinstance(xml, bytes):
        xml = xml.decode()
    while cursor.nextset():
        pass
    cursor.execute('SET STATISTICS XML OFF')
    (output / filename).write_text(xml)
    root = ET.fromstring(xml)
    ns = {'s': 'http://schemas.microsoft.com/sqlserver/2004/07/showplan'}
    return [{'physical': node.attrib['PhysicalOp'],
             'objects': [obj.attrib for obj in node.findall('./s:IndexScan/s:Object', ns)],
             'runtime': [counter.attrib for counter in node.findall('./s:RunTimeInformation/s:RunTimeCountersPerThread', ns)]}
            for node in root.findall('.//s:RelOp', ns)]


before = base.verify()
with closing(base.connect()) as connection:
    connection.autocommit(False)
    cursor = connection.cursor()
    assert base.property_value(cursor, base.MARKER+'.form-create-receipt-index') is None, 'Already upgraded; do not rerun bootstrap probe'
    try:
        cursor.execute("""
            INSERT dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG
            (QA_OPENDATA_STAT_KEY,QA_OPENDATA_STAT_SERIAL_KEY,PERIOD_KEY,SECTION,FORM_KEY,CHECK_STATUS,
             ACTIVE,TRX_MODE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,LOCAL_HOST_IP,LOCAL_HOST_NAME,
             ACTOR_ISSUER,ACTOR_SUBJECT,REQUEST_ID,AFTER_VERSION,OCCURRED_AT_UTC,
             RESOURCE_ID,DISPLAY_ORDER,CREATED_AT_UTC,UPDATED_AT_UTC)
            SELECT TOP(1000) LEFT(CONVERT(varchar(36),NEWID()),8)+RIGHT(CONVERT(varchar(36),NEWID()),4),
                1,%s,N'First',N'fixture',N'Processing',N'Y',N'Add',N'2026/11/19 00:00:00',N'WI06',1,N'',N'',
                N'fixture-issuer',%s,NEWID(),0x0000000000000001,SYSUTCDATETIME(),
                LOWER(REPLACE(CONVERT(varchar(36),NEWID()),'-','')),7,SYSUTCDATETIME(),SYSUTCDATETIME()
            FROM sys.all_objects a CROSS JOIN sys.all_objects b
            """, (period, subject))
        # Synthetic rows only; establish one known request before capturing plans.
        cursor.execute('UPDATE TOP(1) dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG SET REQUEST_ID=%s WHERE PERIOD_KEY=%s', (request, period))
        old_plan = plan(cursor, 'before.sqlplan')
        cursor.execute(sql)
        new_plan = plan(cursor, 'after.sqlplan')
        assert any(node['physical']=='Index Seek' and any(obj.get('Index')=='[IX_QA_FORM_LOG_CREATE_RECEIPT]' for obj in node['objects']) for node in new_plan)
        cursor.execute(";THROW 51046,'planned index rollback',1")
    except Exception as error:
        if not error.args or error.args[0] != 51046:
            raise
    finally:
        connection.rollback()
assert base.verify()['schema_sha256'] == before['schema_sha256']
first = upgrade.apply()
second = upgrade.apply()
with closing(base.connect()) as connection:
    cursor = connection.cursor()
    cursor.execute('SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG WHERE PERIOD_KEY=%s', (period,))
    assert cursor.fetchone()[0] == 0
print(json.dumps(dict(before=before, after=base.verify(), apply=first, reapply=second,
    before_operators=old_plan, after_operators=new_plan, ddl_failure_rollback='PASS',
    synthetic_data_rollback='PASS', rows_for_plan=1000,
    limitation='Synthetic local query plan; not production latency, scale or cross-operation acceptance'), indent=2))
