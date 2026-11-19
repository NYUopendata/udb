"""Exact FORM comment preservation, using a rollback-only local SQL fixture."""
from contextlib import closing
import importlib
import json
from pathlib import Path
import re
import uuid

serial = importlib.import_module('legacy-form-serial-probe')
serial.write_sql = Path(__file__).with_name('legacy-form-serial-write-v2.sql').read_text()


def exact_comment_scenario():
    prefix = 'E' + uuid.uuid4().hex[:9].upper()
    form = prefix + 'F'
    with closing(serial.core.legacy.connect()) as connection:
        connection.autocommit(False)
        cursor = connection.cursor()
        try:
            for batch in re.split(r'(?im)^GO\s*$', serial.ddl.read_text()):
                if batch.strip():
                    cursor.execute(batch)
            serial.core.seed_period(cursor, prefix + 'P')
            serial.core.seed_form(cursor, prefix + 'P', form)
            cursor.execute('SELECT ROW_VERSION FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE QA_OPENDATA_STAT_KEY=%s', (form,))
            original = cursor.fetchone()[0]
            no_change = serial.update_form(cursor, form, original, 'Processing', None)
            cursor.execute('SELECT ROW_VERSION FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE QA_OPENDATA_STAT_KEY=%s', (form,))
            current = cursor.fetchone()[0]
            first = serial.update_form(cursor, form, current, 'Processing', 'abc')
            changed = serial.update_form(cursor, form, first[1], 'Processing', 'ABC ')
            if changed is None:
                raise RuntimeError('Case/space-only comment update was silently ignored')
            cursor.execute('SELECT COMMENT,QA_OPENDATA_STAT_SERIAL_KEY FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE QA_OPENDATA_STAT_KEY=%s', (form,))
            stored = cursor.fetchone()
            return {'null_noop_preserves_serial': no_change is None and first[0] == 2,
                    'exact_comment_preserved': stored == ('ABC ', 3),
                    'exact_comment_changes_version': changed[1] != first[1]}
        finally:
            connection.rollback()


if __name__ == '__main__':
    result = serial.run()
    exact = exact_comment_scenario()
    restored = serial.core.legacy.verify_extension()['extension_schema_hash'] == serial.core.EXPECTED_BASE
    if not all(exact.values()) or not restored:
        raise RuntimeError('Exact comment preservation failed')
    print(json.dumps({**result, **exact, 'sandbox_restored': restored}))
