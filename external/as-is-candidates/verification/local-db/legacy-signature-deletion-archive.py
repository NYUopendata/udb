"""Archive-then-downgrade and verified restore for the signature-deletion feature (user decision 2026-11-24: option 1).

The four added SYS_B_FILE_LOG columns are copied by RPT_SEQ to dbo.UDB_ARCHIVE_FILE_LOG_DELETION and compared
row by row before they are dropped; re-applying restores them in the same transaction and drops the archive only
after an exact match. Legacy SYS_B_FILE_LOG business and v1 tombstone columns are never modified. Local fixed sandbox only.
"""
import hashlib
import json

ARCHIVE = 'dbo.UDB_ARCHIVE_FILE_LOG_DELETION'
COLUMNS = ['DELETION_KEY', 'DELETE_REQUEST_ID', 'DELETE_REQUEST_KEY_SHA256', 'DELETE_REQUIREMENT_REVISION']
OWNED = 'DELETION_KEY IS NOT NULL OR DELETE_REQUEST_ID IS NOT NULL OR DELETE_REQUEST_KEY_SHA256 IS NOT NULL OR DELETE_REQUIREMENT_REVISION IS NOT NULL'


def snapshot(cursor, source):
    where = '' if source == ARCHIVE else ' WHERE ' + OWNED
    cursor.execute(f"SELECT (SELECT RPT_SEQ,{','.join(COLUMNS)} FROM {source}{where} ORDER BY RPT_SEQ FOR JSON PATH,INCLUDE_NULL_VALUES)")
    value = cursor.fetchone()[0] or '[]'
    return value, hashlib.sha256(value.encode('utf-8')).hexdigest(), len(json.loads(value))


def archive_and_downgrade(cursor):
    cursor.execute("SELECT OBJECT_ID(%s)", (ARCHIVE,))
    if cursor.fetchone()[0] is not None:
        raise RuntimeError('An earlier archive is still present; restore or inspect it before downgrading again')
    cursor.execute(f"""CREATE TABLE {ARCHIVE} (
        RPT_SEQ int NOT NULL CONSTRAINT PK_UDB_ARCHIVE_FILE_LOG_DELETION PRIMARY KEY,
        DELETION_KEY uniqueidentifier NULL, DELETE_REQUEST_ID uniqueidentifier NULL,
        DELETE_REQUEST_KEY_SHA256 binary(32) NULL, DELETE_REQUIREMENT_REVISION bigint NULL,
        ARCHIVED_AT_UTC datetime2(7) NOT NULL CONSTRAINT DF_UDB_ARCHIVE_FILE_LOG_DELETION_AT DEFAULT SYSUTCDATETIME())""")
    cols = ','.join(COLUMNS)
    cursor.execute(f"INSERT {ARCHIVE}(RPT_SEQ,{cols}) SELECT RPT_SEQ,{cols} FROM dbo.SYS_B_FILE_LOG WHERE {OWNED}")
    source = snapshot(cursor, 'dbo.SYS_B_FILE_LOG')
    archived = snapshot(cursor, ARCHIVE)
    if source[0] != archived[0]:
        raise RuntimeError('Archive does not match source rows; downgrade aborted')
    for statement in [
        "DROP INDEX IX_SYS_B_FILE_LOG_DELETION_PENDING ON dbo.SYS_B_FILE_LOG",
        "DROP INDEX UK_SYS_B_FILE_LOG_DELETE_REQUEST ON dbo.SYS_B_FILE_LOG",
        "DROP INDEX UK_SYS_B_FILE_LOG_DELETION ON dbo.SYS_B_FILE_LOG",
        "ALTER TABLE dbo.SYS_B_FILE_LOG DROP CONSTRAINT CK_SYS_B_FILE_LOG_DELETION",
        "ALTER TABLE dbo.SYS_B_FILE_LOG DROP COLUMN " + ','.join(COLUMNS),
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
    cursor.execute(f"SELECT COUNT(*) FROM {ARCHIVE} a LEFT JOIN dbo.SYS_B_FILE_LOG l ON l.RPT_SEQ=a.RPT_SEQ WHERE l.RPT_SEQ IS NULL")
    if cursor.fetchone()[0] != 0:
        raise RuntimeError('Archived file log rows are missing; restore aborted')
    cursor.execute(f"UPDATE l SET {','.join(f'l.{c}=a.{c}' for c in COLUMNS)} FROM dbo.SYS_B_FILE_LOG l JOIN {ARCHIVE} a ON a.RPT_SEQ=l.RPT_SEQ")
    restored = snapshot(cursor, 'dbo.SYS_B_FILE_LOG')
    if restored[0] != archived[0]:
        raise RuntimeError('Restored rows do not match the archive; restore aborted')
    cursor.execute(f"DROP TABLE {ARCHIVE}")
    return {'restored_rows': archived[2], 'archive_sha256': archived[1]}
