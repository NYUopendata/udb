"""One-time pre-feature upgrade probe; refuses an already upgraded database."""
import importlib
import json
import re
import sys
import uuid
from contextlib import closing
from pathlib import Path

sys.path.insert(0, 'external/as-is-candidates/verification/local-db')
base = importlib.import_module('legacy-consolidated')
upgrade = importlib.import_module('legacy-form-create-audit-upgrade')
sql = Path('external/as-is-candidates/verification/local-db/legacy-form-create-audit.sql').read_text()
# Parameters contain only synthetic identifiers. All data operations roll back.
insert = """INSERT dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG
(QA_OPENDATA_STAT_KEY,QA_OPENDATA_STAT_SERIAL_KEY,PERIOD_KEY,SECTION,FORM_KEY,
CHECK_STATUS,ACTIVE,TRX_MODE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,LOCAL_HOST_IP,LOCAL_HOST_NAME,
ACTOR_ISSUER,ACTOR_SUBJECT,REQUEST_ID,CLOSE_REASON,BEFORE_VERSION,AFTER_VERSION,OCCURRED_AT_UTC,
RESOURCE_ID,DISPLAY_ORDER,CREATED_AT_UTC,UPDATED_AT_UTC)
VALUES(%s,1,%s,N'First',%s,N'Processing',N'Y',%s,N'2026/11/19 00:00:00',N'WI06',1,N'',N'',
N'fixture-issuer',%s,%s,NULL,NULL,0x0000000000000001,SYSUTCDATETIME(),%s,7,SYSUTCDATETIME(),SYSUTCDATETIME())"""

def params(mode, request):
    key = uuid.uuid4().hex[:12]
    return (key, key, key, mode, str(uuid.uuid4()), request, key)

before = base.verify()
with closing(base.connect()) as connection:
    cursor = connection.cursor()
    if base.property_value(cursor, base.MARKER+'.form-create-audit') is not None:
        raise RuntimeError('Probe requires pre-feature baseline; use upgrade apply and base verify for replay')

# Effective RED: current close-only constraint cannot represent a creation snapshot.
with closing(base.connect()) as connection:
    connection.autocommit(False)
    try:
        connection.cursor().execute(insert, params('Add', None))
        raise AssertionError('Old constraint unexpectedly accepts create')
    except Exception as error:
        if not error.args or error.args[0] != 547:
            raise
    finally:
        connection.rollback()

# Apply DDL in a transaction, validate the create shape, then emulate deployment failure.
with closing(base.connect()) as connection:
    connection.autocommit(False)
    cursor = connection.cursor()
    try:
        for batch in re.split(r'(?im)^GO\s*$', sql):
            if batch.strip():
                cursor.execute(batch)
        cursor.execute(insert, params('Add', None))
        cursor.execute(";THROW 51041,'planned feature rollback',1")
    except Exception as error:
        if not error.args or error.args[0] != 51041:
            raise
    finally:
        connection.rollback()
assert base.verify()['schema_sha256'] == before['schema_sha256']
first = upgrade.apply()
second = upgrade.apply()
assert first['status'] == 'APPLIED' and second['status'] == 'ALREADY_APPLIED'

# Optional request ID follows the application contract; no fabricated before-version/reason.
with closing(base.connect()) as connection:
    connection.autocommit(False)
    cursor = connection.cursor()
    no_request = params('Add', None)
    with_request = params('Add', str(uuid.uuid4()))
    try:
        cursor.execute(insert, no_request)
        cursor.execute(insert, with_request)
        cursor.execute('SELECT REQUEST_ID,BEFORE_VERSION,CLOSE_REASON,RESOURCE_ID,DISPLAY_ORDER FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG WHERE QA_OPENDATA_STAT_KEY=%s', (no_request[0],))
        assert cursor.fetchone() == (None, None, None, no_request[0], 7)
        cursor.execute('SELECT CONVERT(varchar(36),REQUEST_ID) FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG WHERE QA_OPENDATA_STAT_KEY=%s', (with_request[0],))
        assert cursor.fetchone()[0].lower() == with_request[5]
    finally:
        connection.rollback()

# Create support must not weaken the existing update audit requirement.
with closing(base.connect()) as connection:
    connection.autocommit(False)
    try:
        connection.cursor().execute(insert, params('Update', str(uuid.uuid4())))
        raise AssertionError('Incomplete update audit accepted')
    except Exception as error:
        if not error.args or error.args[0] != 547:
            raise
    finally:
        connection.rollback()

print(json.dumps(dict(before=before, after=base.verify(), apply=first, reapply=second,
    prior_constraint_rejects_create='PASS', failed_upgrade_rollback='PASS',
    create_snapshot_optional_request='PASS', incomplete_update_rejected='PASS',
    fixture_transactions_rolled_back=True), indent=2))
