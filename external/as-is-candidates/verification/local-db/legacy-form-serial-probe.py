"""Rollback-only FORM serial write proof in the fixed legacy SQL sandbox."""

from contextlib import closing
import importlib
import json
from pathlib import Path
import re
import uuid


core = importlib.import_module("legacy-minimal-core-probe")
ddl = Path(__file__).with_name("legacy-minimal-core-candidate-v2.sql")
write_sql = Path(__file__).with_name("legacy-form-serial-write.sql").read_text()


def update_form(cursor, form, expected, status, comment):
    cursor.execute("""
        DECLARE @formKey nvarchar(12)=%s, @expectedVersion varbinary(8)=%s,
                @status nvarchar(15)=%s, @comment nvarchar(200)=%s,
                @localDate nvarchar(19)=N'2026/11/19 12:00:00',
                @userKey nvarchar(12)=N'WI06', @userSerial int=1;
        """ + write_sql, (form, expected, status, comment))
    return cursor.fetchone()


def run():
    original = core.legacy.verify_extension()["extension_schema_hash"]
    if original != core.EXPECTED_BASE:
        raise RuntimeError("Unexpected local v5 sandbox schema")
    prefix = "S" + uuid.uuid4().hex[:9].upper()
    period, form = prefix + "P", prefix + "F"
    with closing(core.legacy.connect()) as connection:
        connection.autocommit(False)
        cursor = connection.cursor()
        try:
            for batch in re.split(r"(?im)^GO\s*$", ddl.read_text()):
                if batch.strip():
                    cursor.execute(batch)
            core.seed_period(cursor, period)
            core.seed_form(cursor, period, form)
            cursor.execute("""
                SELECT QA_OPENDATA_STAT_SERIAL_KEY,ROW_VERSION
                FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE QA_OPENDATA_STAT_KEY=%s
                """, (form,))
            initial_serial, initial_version = cursor.fetchone()
            first = update_form(cursor, form, initial_version, "Finished", "首次完成")
            if first is None:
                raise RuntimeError("First FORM configuration write did not apply")
            first_serial, first_version = first
            stale = update_form(cursor, form, initial_version, "Processing", "舊版寫入")
            cursor.execute("""
                UPDATE dbo.QA_OPENDATA_STAT_AUDIT_FORM SET COMMENT=N'舊站異動'
                WHERE QA_OPENDATA_STAT_KEY=%s
                """, (form,))
            cursor.execute("""
                SELECT QA_OPENDATA_STAT_SERIAL_KEY,ROW_VERSION
                FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE QA_OPENDATA_STAT_KEY=%s
                """, (form,))
            after_legacy_serial, after_legacy_version = cursor.fetchone()
            stale_after_legacy = update_form(cursor, form, first_version, "Processing", "重新開啟")
            second = update_form(cursor, form, after_legacy_version, "Processing", "重新開啟")
            if second is None:
                raise RuntimeError("Fresh FORM configuration write did not apply")
            second_serial, second_version = second
            noop = update_form(cursor, form, second_version, "Processing", "重新開啟")
            cursor.execute("""
                UPDATE dbo.QA_OPENDATA_STAT_AUDIT_FORM
                SET QA_OPENDATA_STAT_SERIAL_KEY=2147483647
                WHERE QA_OPENDATA_STAT_KEY=%s
                """, (form,))
            cursor.execute("""
                SELECT ROW_VERSION FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM
                WHERE QA_OPENDATA_STAT_KEY=%s
                """, (form,))
            max_version = cursor.fetchone()[0]
            overflow = update_form(cursor, form, max_version, "Finished", "達上限")
            result = {
                "new_api_first_write_increments_serial": first_serial == initial_serial + 1,
                "new_api_second_write_increments_serial": second_serial == first_serial + 1,
                "new_api_write_changes_rowversion": first_version != initial_version and second_version != after_legacy_version,
                "stale_version_rejected": stale is None,
                "old_writer_detected_even_without_serial_increment": after_legacy_serial == first_serial and after_legacy_version != first_version and stale_after_legacy is None,
                "no_op_does_not_increment": noop is None,
                "serial_overflow_rejected": overflow is None,
            }
        finally:
            connection.rollback()
    result["sandbox_restored"] = core.legacy.verify_extension()["extension_schema_hash"] == original
    if not all(result.values()):
        raise RuntimeError("FORM serial write contract did not meet expectations: " + json.dumps(result))
    return {"status": "PASS", **result, "live_database": "NOT_ACCESSED", "http_api_acceptance": "NOT_RUN"}


if __name__ == "__main__":
    print(json.dumps(run()))
