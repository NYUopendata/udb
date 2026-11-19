"""Rollback-only verification of the FORM candidate without an extra API revision column."""

from contextlib import closing
import importlib
import json
from pathlib import Path
import re
import uuid


core = importlib.import_module("legacy-minimal-core-probe")
core.SQL = Path(__file__).with_name("legacy-minimal-core-candidate-v2.sql")


def rowversion_scenario():
    prefix = "V" + uuid.uuid4().hex[:9].upper()
    period, form = prefix + "P", prefix + "F"
    with closing(core.legacy.connect()) as connection:
        connection.autocommit(False)
        cursor = connection.cursor()
        try:
            for batch in re.split(r"(?im)^GO\s*$", core.SQL.read_text()):
                if batch.strip():
                    cursor.execute(batch)
            core.seed_period(cursor, period)
            core.seed_form(cursor, period, form)
            cursor.execute("""
                SELECT ROW_VERSION,QA_OPENDATA_STAT_SERIAL_KEY
                FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE QA_OPENDATA_STAT_KEY=%s
                """, (form,))
            before = cursor.fetchone()
            cursor.execute("""
                UPDATE dbo.QA_OPENDATA_STAT_AUDIT_FORM SET CHECK_STATUS=N'Finished'
                WHERE QA_OPENDATA_STAT_KEY=%s
                """, (form,))
            cursor.execute("""
                SELECT ROW_VERSION,QA_OPENDATA_STAT_SERIAL_KEY
                FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE QA_OPENDATA_STAT_KEY=%s
                """, (form,))
            after = cursor.fetchone()
            cursor.execute("""
                SELECT COUNT(*) FROM sys.columns
                WHERE object_id=OBJECT_ID('dbo.QA_OPENDATA_STAT_AUDIT_FORM')
                  AND name='API_CONFIG_REVISION'
                """)
            return {"rowversion_changes_on_legacy_style_update": before[0] != after[0],
                    "legacy_serial_did_not_change": before[1] == after[1] == 1,
                    "redundant_api_revision_absent": cursor.fetchone()[0] == 0}
        finally:
            connection.rollback()


def main():
    original = core.legacy.verify_extension()["extension_schema_hash"]
    if original != core.EXPECTED_BASE:
        raise RuntimeError("Unexpected local v5 sandbox schema")
    result = {**core.duplicate_gate(), **core.clean_scenario(), **rowversion_scenario()}
    result["sandbox_restored"] = core.legacy.verify_extension()["extension_schema_hash"] == original
    if not all(value for key, value in result.items() if key != "progress_query_median_ms_isolated"):
        raise RuntimeError("V2 candidate did not meet expectations")
    print(json.dumps({"status": "PASS", **result, "live_database": "NOT_ACCESSED",
                      "http_api_acceptance": "NOT_RUN"}))


if __name__ == "__main__":
    main()
