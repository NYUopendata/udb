"""Archive-then-downgrade the signature-submission feature in the fixed consolidated local database."""
from contextlib import closing
import importlib
import json

base = importlib.import_module('legacy-consolidated')
archive = importlib.import_module('legacy-signature-submission-archive')


def downgrade():
    _, _, _, base_digest = base.inputs()
    with closing(base.connect()) as connection:
        connection.autocommit(False)
        cursor = connection.cursor()
        try:
            cursor.execute("SET XACT_ABORT ON; DECLARE @r int; EXEC @r=sys.sp_getapplock @Resource='udb-consolidated-migration',@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=10000; SELECT @r")
            if cursor.fetchone()[0] < 0: raise RuntimeError('Migration lock unavailable')
            marker = base.MARKER + '.signature-submission'
            if base.property_value(cursor, marker) is None:
                connection.commit()
                return {'status': 'NOT_APPLIED', 'feature': 'signature-submission-1'}
            # Features built on this one must be downgraded first.
            if base.property_value(cursor, base.MARKER + '.signature-deletion') is not None:
                raise RuntimeError('signature-deletion depends on signature-submission; downgrade it first')
            # The inverse below matches exactly the reviewed feature script; any other applied version stops here.
            sql = base.Path(base.__file__).with_name('legacy-signature-submission.sql')
            if base.property_value(cursor, marker) != base.hashlib.sha256(sql.read_bytes()).hexdigest():
                raise RuntimeError('Applied feature version differs from the reviewed script; refusing downgrade')
            # Verify the recorded schema before changing it; drift stops the downgrade.
            actual = base.fingerprint(cursor)
            if base.property_value(cursor, base.MARKER + '.schema') != actual:
                raise RuntimeError('Schema drift; refusing downgrade')
            result = archive.archive_and_downgrade(cursor)
            cursor.execute('EXEC sys.sp_dropextendedproperty @name=%s', (marker,))
            cursor.execute('EXEC sys.sp_addextendedproperty @name=%s,@value=%s', (marker + '.archive', result['archive_sha256']))
            cursor.execute('EXEC sys.sp_updateextendedproperty @name=%s,@value=%s', (base.MARKER + '.schema', base.fingerprint(cursor)))
            base.verify_cursor(cursor, base_digest)
            connection.commit()
        except Exception:
            connection.rollback()
            raise
    return {'status': 'DOWNGRADED', 'feature': 'signature-submission-1', **result, 'live_database': 'NOT_ACCESSED'}


if __name__ == '__main__': print(json.dumps(downgrade()))
