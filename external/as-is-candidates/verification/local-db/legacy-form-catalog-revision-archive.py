"""Archive-then-downgrade and verified restore for the form-catalog-revision feature (user decision 2026-11-24: option 1).

The added FORM_LOG column are copied by RPT_SEQ to dbo.UDB_ARCHIVE_FORM_LOG_CATALOG and compared
row by row before they are dropped; re-applying restores them in the same transaction and drops the archive only
after an exact match. Legacy FORM_LOG business and audit columns are never modified. Local fixed sandbox only.
"""
import hashlib
import json

ARCHIVE = 'dbo.UDB_ARCHIVE_FORM_LOG_CATALOG'
COLUMNS = ['CATALOG_REVISION']
OWNED = 'CATALOG_REVISION IS NOT NULL'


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
        RPT_SEQ int NOT NULL CONSTRAINT PK_UDB_ARCHIVE_FORM_LOG_CATALOG PRIMARY KEY,
        CATALOG_REVISION nvarchar(max) NULL,
        ARCHIVED_AT_UTC datetime2(7) NOT NULL CONSTRAINT DF_UDB_ARCHIVE_FORM_LOG_CATALOG_AT DEFAULT SYSUTCDATETIME())""")
    cols = ','.join(COLUMNS)
    cursor.execute(f"INSERT {ARCHIVE}(RPT_SEQ,{cols}) SELECT RPT_SEQ,{cols} FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG WHERE {OWNED}")
    source = snapshot(cursor, 'dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG')
    archived = snapshot(cursor, ARCHIVE)
    if source[0] != archived[0]:
        raise RuntimeError('Archive does not match source rows; downgrade aborted')
    for statement in [
        "ALTER TABLE dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG DROP CONSTRAINT CK_QA_FORM_LOG_CATALOG_REVISION",
        "ALTER TABLE dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG DROP COLUMN " + ','.join(COLUMNS),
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
    cursor.execute(f"SELECT COUNT(*) FROM {ARCHIVE} a LEFT JOIN dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG l ON l.RPT_SEQ=a.RPT_SEQ WHERE l.RPT_SEQ IS NULL")
    if cursor.fetchone()[0] != 0:
        raise RuntimeError('Archived FORM_LOG rows are missing; restore aborted')
    cursor.execute(f"UPDATE l SET {','.join(f'l.{c}=a.{c}' for c in COLUMNS)} FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG l JOIN {ARCHIVE} a ON a.RPT_SEQ=l.RPT_SEQ")
    restored = snapshot(cursor, 'dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG')
    if restored[0] != archived[0]:
        raise RuntimeError('Restored rows do not match the archive; restore aborted')
    cursor.execute(f"DROP TABLE {ARCHIVE}")
    return {'restored_rows': archived[2], 'archive_sha256': archived[1]}
