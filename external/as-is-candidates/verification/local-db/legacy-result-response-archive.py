"""Archive-then-downgrade and verified restore for the result-response feature (user decision 2026-11-24: option 1).

Downgrade never loses a write: every enhancement value the pre-feature schema cannot hold is copied to
dbo.UDB_ARCHIVE_RESULT_LOG_RESPONSE and compared row by row before any enhancement object is removed.
Re-applying the feature restores the archive inside the same transaction and drops it only after an exact match.
Local fixed sandbox only; legacy RESULT_LOG business columns are never modified.
"""
import hashlib
import json

ARCHIVE = 'dbo.UDB_ARCHIVE_RESULT_LOG_RESPONSE'
EVENT_COLUMNS = ['RESPONSE_REVISION', 'APPLICABILITY_GENERATION', 'DATA_REVISION', 'EVENT_TYPE',
                 'ACTOR_ISSUER', 'ACTOR_SUBJECT', 'RECORDED_AT_UTC']
FEATURE_COLUMNS = ['REQUEST_ID', 'BEFORE_VERSION', 'AFTER_VERSION', 'REQUIREMENT_REVISION']
COLUMNS = EVENT_COLUMNS + FEATURE_COLUMNS
# Rows carrying values that exist only because of this feature.
OWNED = ("REQUEST_ID IS NOT NULL OR BEFORE_VERSION IS NOT NULL OR AFTER_VERSION IS NOT NULL "
         "OR REQUIREMENT_REVISION IS NOT NULL OR EVENT_TYPE='WITHDRAWN'")


def snapshot(cursor, source):
    select = ','.join(['RPT_SEQ'] + COLUMNS)
    where = '' if source == ARCHIVE else ' WHERE ' + OWNED
    cursor.execute(f"SELECT (SELECT {select} FROM {source}{where} ORDER BY RPT_SEQ FOR JSON PATH,INCLUDE_NULL_VALUES)")
    value = cursor.fetchone()[0] or '[]'
    return value, hashlib.sha256(value.encode('utf-8')).hexdigest(), len(json.loads(value))


def archive_and_downgrade(cursor):
    cursor.execute("SELECT OBJECT_ID(%s)", (ARCHIVE,))
    if cursor.fetchone()[0] is not None:
        raise RuntimeError('An earlier archive is still present; restore or inspect it before downgrading again')
    cursor.execute(f"""CREATE TABLE {ARCHIVE} (
        RPT_SEQ int NOT NULL CONSTRAINT PK_UDB_ARCHIVE_RESULT_LOG_RESPONSE PRIMARY KEY,
        RESPONSE_REVISION bigint NULL, APPLICABILITY_GENERATION bigint NULL, DATA_REVISION nvarchar(128) NULL,
        EVENT_TYPE varchar(12) NULL, ACTOR_ISSUER nvarchar(512) NULL, ACTOR_SUBJECT uniqueidentifier NULL,
        RECORDED_AT_UTC datetime2(7) NULL, REQUEST_ID uniqueidentifier NULL, BEFORE_VERSION binary(8) NULL,
        AFTER_VERSION binary(8) NULL, REQUIREMENT_REVISION bigint NULL,
        ARCHIVED_AT_UTC datetime2(7) NOT NULL CONSTRAINT DF_UDB_ARCHIVE_RESULT_LOG_RESPONSE_AT DEFAULT SYSUTCDATETIME())""")
    cols = ','.join(COLUMNS)
    cursor.execute(f"INSERT {ARCHIVE}(RPT_SEQ,{cols}) SELECT RPT_SEQ,{cols} FROM dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG WHERE {OWNED}")
    source = snapshot(cursor, 'dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG')
    archived = snapshot(cursor, ARCHIVE)
    if source[0] != archived[0]:
        raise RuntimeError('Archive does not match source rows; downgrade aborted')
    for statement in [
        "DROP INDEX IX_QA_RESULT_LOG_RECEIPT ON dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG",
        "ALTER TABLE dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG DROP CONSTRAINT CK_QA_RESULT_LOG_MUTATION",
        # The pre-feature key holds one event per revision; withdrawals are archived above, then cleared.
        "UPDATE dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG SET " + ','.join(c + '=NULL' for c in COLUMNS) + " WHERE EVENT_TYPE='WITHDRAWN'",
        "DROP INDEX UK_QA_OPENDATA_STAT_AUDIT_RESULT_LOG_EVENT ON dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG",
        "CREATE UNIQUE INDEX UK_QA_OPENDATA_STAT_AUDIT_RESULT_LOG_RESPONSE ON dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG"
        "(QA_OPENDATA_STAT_KEY,UNIVERSITY_KEY,APPLICABILITY_GENERATION,RESPONSE_REVISION) WHERE RESPONSE_REVISION IS NOT NULL",
        "ALTER TABLE dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG DROP COLUMN " + ','.join(FEATURE_COLUMNS),
    ]:
        cursor.execute(statement)
    return {'archived_rows': archived[2], 'archive_sha256': archived[1]}


def restore(cursor, expected_sha):
    cursor.execute("SELECT OBJECT_ID(%s)", (ARCHIVE,))
    if cursor.fetchone()[0] is None:
        if expected_sha is not None:
            raise RuntimeError('Archive marker present but archive table is missing')
        return {'restored_rows': 0}
    archived = snapshot(cursor, ARCHIVE)
    if archived[1] != expected_sha:
        raise RuntimeError('Archive content changed since downgrade; restore aborted')
    cursor.execute(f"SELECT COUNT(*) FROM {ARCHIVE} a LEFT JOIN dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG l ON l.RPT_SEQ=a.RPT_SEQ WHERE l.RPT_SEQ IS NULL")
    if cursor.fetchone()[0] != 0:
        raise RuntimeError('Archived history rows are missing from RESULT_LOG; restore aborted')
    assignments = ','.join(f'l.{c}=a.{c}' for c in COLUMNS)
    cursor.execute(f"UPDATE l SET {assignments} FROM dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG l JOIN {ARCHIVE} a ON a.RPT_SEQ=l.RPT_SEQ")
    restored = snapshot(cursor, 'dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG')
    if restored[0] != archived[0]:
        raise RuntimeError('Restored rows do not match the archive; restore aborted')
    cursor.execute(f"DROP TABLE {ARCHIVE}")
    return {'restored_rows': archived[2], 'archive_sha256': archived[1]}
