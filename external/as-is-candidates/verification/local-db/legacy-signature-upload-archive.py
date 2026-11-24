"""Archive-then-downgrade and verified restore for the signature-upload feature (user decision 2026-11-24: option 1).

Both tables belong only to this feature, so the archive keeps them intact: downgrade revokes product access and
renames them to UDB_ARCHIVE_* after recording a content digest; re-applying renames them back, verifies the digest
and re-grants. No row is copied, rewritten or deleted. Local fixed sandbox only.
"""
import hashlib
from pathlib import Path
import re

TABLES = [('QA_OPENDATA_STAT_AUDIT_SIGNATURE_ATTEMPT', 'UDB_ARCHIVE_SIGNATURE_ATTEMPT'),
          ('QA_OPENDATA_STAT_AUDIT_SIGNATURE_ATTEMPT_LOG', 'UDB_ARCHIVE_SIGNATURE_ATTEMPT_LOG')]
SQL = Path(__file__).with_name('legacy-signature-upload.sql')


def digest(cursor, names):
    parts = []
    for name in names:
        cursor.execute(f"SELECT (SELECT * FROM dbo.[{name}] ORDER BY RPT_SEQ FOR JSON PATH,INCLUDE_NULL_VALUES)")
        parts.append(cursor.fetchone()[0] or '[]')
    return hashlib.sha256('\n'.join(parts).encode('utf-8')).hexdigest()


def permissions():
    return [line.strip().rstrip(';') for line in SQL.read_text().splitlines() if re.match(r'^(GRANT|DENY) ', line.strip())]


def archive_and_downgrade(cursor):
    for _, archive in TABLES:
        cursor.execute("SELECT OBJECT_ID(%s)", ('dbo.' + archive,))
        if cursor.fetchone()[0] is not None:
            raise RuntimeError('An earlier archive is still present; restore or inspect it before downgrading again')
    value = digest(cursor, [t for t, _ in TABLES])
    for table, archive in TABLES:
        cursor.execute(f"REVOKE SELECT,INSERT,UPDATE,DELETE ON dbo.[{table}] FROM [VERIFICATION_API]")
        cursor.execute("EXEC sys.sp_rename %s,%s", ('dbo.' + table, archive))
    if digest(cursor, [a for _, a in TABLES]) != value:
        raise RuntimeError('Archive content changed during downgrade')
    cursor.execute("SELECT COUNT(*) FROM dbo.UDB_ARCHIVE_SIGNATURE_ATTEMPT")
    rows = cursor.fetchone()[0]
    return {'archived_attempts': rows, 'archive_sha256': value}


def restore(cursor, expected):
    value = digest(cursor, [a for _, a in TABLES])
    if value != expected:
        raise RuntimeError('Archive content changed since downgrade; restore aborted')
    for table, archive in TABLES:
        cursor.execute("EXEC sys.sp_rename %s,%s", ('dbo.' + archive, table))
    for statement in permissions():
        cursor.execute(statement)
    if digest(cursor, [t for t, _ in TABLES]) != expected:
        raise RuntimeError('Restored tables do not match the archive; restore aborted')
    cursor.execute("SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_ATTEMPT")
    return {'restored_attempts': cursor.fetchone()[0], 'archive_sha256': value}
