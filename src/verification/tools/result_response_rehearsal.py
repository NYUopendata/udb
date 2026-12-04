"""Downgrade/upgrade rehearsal on data written by the real legacy check writer (WI-06 restart/rollback evidence).

Runs inside the guarded consolidated runner after the tests and before fixture cleanup, so the data comes from
the product repository (respond, withdraw, replay, concurrency, HTTP). Local fixed sandbox only.
"""
import importlib
import json

LEGACY_RESULT_LOG = ("RPT_SEQ,AUDIT_RESULT_KEY,AUDIT_RESULT_SERIAL_KEY,QA_OPENDATA_STAT_KEY,ERROR_ID,COMMENT,ACTIVE,"
                     "TRX_MODE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,LOCAL_HOST_IP,LOCAL_HOST_NAME,UNIVERSITY_KEY")


SIGNATURE_LOG_LEGACY = ("RPT_SEQ,AUDIT_SIGNATURE_KEY,AUDIT_SIGNATURE_SERIAL_KEY,PERIOD_KEY,UNIVERSITY_KEY,HAVE_FILE,COMMENT,ACTIVE,"
                        "TRX_MODE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,LOCAL_HOST_IP,LOCAL_HOST_NAME,SECTION,"
                        "SIGNATURE_SUBMISSION_KEY,REQUIREMENT_REVISION,SUMMARY_SHA256,EXPECTED_FILE_COUNT,SUBMITTED_AT_UTC,"
                        "ACTOR_ISSUER,ACTOR_SUBJECT")


# The signature-deletion feature only adds four SYS_B_FILE_LOG columns; legacy and v1 tombstone columns stay.
FILE_LOG_LEGACY = ("RPT_SEQ,FILE_KEY,FILE_SERIAL_KEY,DATA_KEY,FILE_ID,FILE_NAME,FILE_PATH,FILE_SIZE,ACTIVE,TRX_MODE,TRX_DATE,"
                   "TRX_USER_KEY,TRX_USER_SERIAL_KEY,LOCAL_HOST_IP,LOCAL_HOST_NAME,SIGNATURE_SUBMISSION_KEY,CONTENT_SHA256,"
                   "CONTENT_STORAGE_KEY,DELETE_REQUESTED_AT_UTC,CONTENT_DELETED_AT_UTC,DELETE_ACTOR_ISSUER,DELETE_ACTOR_SUBJECT")


def _form_log_legacy(cursor):
    cursor.execute("SELECT STRING_AGG(QUOTENAME(name),',') WITHIN GROUP (ORDER BY column_id) FROM sys.columns "
                   "WHERE object_id=OBJECT_ID('dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG') AND name<>'CATALOG_REVISION'")
    return cursor.fetchone()[0]


def _json(cursor, sql, params):
    cursor.execute("SELECT (" + sql + " FOR JSON PATH,INCLUDE_NULL_VALUES)", params)
    return cursor.fetchone()[0] or "[]"


def _scope(cases):
    forms = [c["form"] for c in cases.values()]
    marks = ",".join(["%s"] * len(forms))
    return forms, marks


def snapshot(cursor, cases, legacy_only=False, attempts=True):
    forms, marks = _scope(cases)
    periods = [c["period"] for c in cases.values()]
    log_columns = LEGACY_RESULT_LOG if legacy_only else "*"
    extra = {} if not attempts else {
        "attempt": _json(cursor, f"SELECT * FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_ATTEMPT WHERE PERIOD_KEY IN ({marks}) ORDER BY RPT_SEQ", periods),
        "attempt_log": _json(cursor, f"SELECT l.* FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_ATTEMPT_LOG l JOIN dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_ATTEMPT a ON a.ATTEMPT_KEY=l.ATTEMPT_KEY WHERE a.PERIOD_KEY IN ({marks}) ORDER BY l.RPT_SEQ", periods),
    }
    # The signature-submission feature only adds two SIGNATURE_LOG columns; legacy comparisons exclude them.
    signature_log = SIGNATURE_LOG_LEGACY if legacy_only else "*"
    extra["signature_log"] = _json(cursor, f"SELECT {signature_log} FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_LOG WHERE PERIOD_KEY IN ({marks}) ORDER BY RPT_SEQ", periods)
    extra["files"] = _json(cursor, f"SELECT * FROM dbo.SYS_B_FILE WHERE DATA_KEY IN ({marks}) ORDER BY RPT_SEQ", forms)
    file_log = FILE_LOG_LEGACY if legacy_only else "*"
    extra["file_log"] = _json(cursor, f"SELECT {file_log} FROM dbo.SYS_B_FILE_LOG WHERE DATA_KEY IN ({marks}) ORDER BY RPT_SEQ", forms)
    # The form-catalog-revision feature only adds CATALOG_REVISION; legacy comparisons exclude it. Whole table:
    # creation rows come from the configuration fixtures, not the school-check cases.
    form_log = _form_log_legacy(cursor) if legacy_only else "*"
    extra["form_log"] = _json(cursor, f"SELECT {form_log} FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG ORDER BY RPT_SEQ", ())
    return {**extra,
        "result": _json(cursor, f"SELECT * FROM dbo.QA_OPENDATA_STAT_AUDIT_RESULT WHERE QA_OPENDATA_STAT_KEY IN ({marks}) ORDER BY RPT_SEQ", forms),
        "result_log": _json(cursor, f"SELECT {log_columns} FROM dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG WHERE QA_OPENDATA_STAT_KEY IN ({marks}) ORDER BY RPT_SEQ", forms),
        "form_university": _json(cursor, f"SELECT * FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_UNIVERSITY WHERE QA_OPENDATA_STAT_KEY IN ({marks}) ORDER BY RPT_SEQ", forms),
        "signature": _json(cursor, f"SELECT RPT_SEQ,AUDIT_SIGNATURE_KEY,AUDIT_SIGNATURE_SERIAL_KEY,PERIOD_KEY,UNIVERSITY_KEY,HAVE_FILE,REQUIREMENT_REVISION FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE WHERE AUDIT_SIGNATURE_KEY IN ({marks}) ORDER BY RPT_SEQ", forms),
    }


def rehearse(database, cases):
    downgrade = importlib.import_module("legacy-result-response-downgrade")
    upgrade = importlib.import_module("legacy-result-response-upgrade")
    upload_down = importlib.import_module("legacy-signature-upload-downgrade")
    submission_down = importlib.import_module("legacy-signature-submission-downgrade")
    submission_up = importlib.import_module("legacy-signature-submission-upgrade")
    deletion_down = importlib.import_module("legacy-signature-deletion-downgrade")
    deletion_up = importlib.import_module("legacy-signature-deletion-upgrade")
    catalog_down = importlib.import_module("legacy-form-catalog-revision-downgrade")
    catalog_up = importlib.import_module("legacy-form-catalog-revision-upgrade")
    upload_up = importlib.import_module("legacy-signature-upload-upgrade")
    forms, marks = _scope(cases)
    with database.connect() as c:
        cur = c.cursor()
        before = snapshot(cur, cases)
        legacy_before = snapshot(cur, cases, legacy_only=True)
        cur.execute(f"SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG WHERE QA_OPENDATA_STAT_KEY IN ({marks}) AND (REQUEST_ID IS NOT NULL OR AFTER_VERSION IS NOT NULL OR EVENT_TYPE='WITHDRAWN')", forms)
        owned = cur.fetchone()[0]
        cur.execute(f"SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG WHERE QA_OPENDATA_STAT_KEY IN ({marks}) AND EVENT_TYPE='WITHDRAWN'", forms)
        withdrawn = cur.fetchone()[0]
        cur.execute("SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_ATTEMPT")
        attempts = cur.fetchone()[0]
        cur.execute("SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG WHERE CATALOG_REVISION IS NOT NULL")
        catalog_rows = cur.fetchone()[0]
    if owned == 0 or withdrawn == 0 or attempts == 0 or catalog_rows == 0:
        raise RuntimeError("Rehearsal needs API-written responses, withdrawals, upload attempts and catalog revisions")
    # Dependent features first: deletion -> submission -> upload -> result-response; catalog revision is independent.
    catalog_downgrade = catalog_down.downgrade()
    deletion_downgrade = deletion_down.downgrade()
    submission_downgrade = submission_down.downgrade()
    upload_downgrade = upload_down.downgrade()
    down = downgrade.downgrade()
    with database.connect() as c:
        cur = c.cursor()
        legacy_after_down = snapshot(cur, cases, legacy_only=True, attempts=False)
        cur.execute("SELECT OBJECT_ID('dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_ATTEMPT'),OBJECT_ID('dbo.UDB_ARCHIVE_SIGNATURE_ATTEMPT')")
        live_attempt, archived_attempt = cur.fetchone()
        cur.execute("SELECT COUNT(*) FROM sys.columns WHERE object_id=OBJECT_ID('dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG') AND name IN ('REQUEST_ID','BEFORE_VERSION','AFTER_VERSION','REQUIREMENT_REVISION')")
        feature_columns = cur.fetchone()[0]
        cur.execute("SELECT COL_LENGTH('dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG','CATALOG_REVISION')")
        catalog_column = cur.fetchone()[0]
        cur.execute("SELECT INDEXPROPERTY(OBJECT_ID('dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG'),'UK_QA_OPENDATA_STAT_AUDIT_RESULT_LOG_RESPONSE','IsUnique')")
        base_key = cur.fetchone()[0]
        cur.execute(f"SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG WHERE QA_OPENDATA_STAT_KEY IN ({marks}) AND EVENT_TYPE='WITHDRAWN'", forms)
        withdrawn_after_down = cur.fetchone()[0]
        cur.execute("SELECT COUNT(*) FROM dbo.UDB_ARCHIVE_RESULT_LOG_RESPONSE")
        archived = cur.fetchone()[0]
    legacy_before = {k: v for k, v in legacy_before.items() if not k.startswith("attempt")}
    checks = {
        "attempt_tables_archived_not_live": live_attempt is None and archived_attempt is not None,
        "legacy_columns_unchanged_by_downgrade": legacy_after_down == legacy_before,
        "feature_columns_removed": feature_columns == 0 and catalog_column is None,
        "pre_feature_unique_key_restored": base_key == 1,
        "withdrawal_events_moved_to_archive": withdrawn_after_down == 0 and archived >= owned,
    }
    up = upgrade.apply()
    upload_upgrade = upload_up.apply()
    submission_upgrade = submission_up.apply()
    deletion_upgrade = deletion_up.apply()
    catalog_upgrade = catalog_up.apply()
    with database.connect() as c:
        after = snapshot(c.cursor(), cases)
        cur = c.cursor()
        cur.execute("SELECT OBJECT_ID('dbo.UDB_ARCHIVE_RESULT_LOG_RESPONSE'),OBJECT_ID('dbo.UDB_ARCHIVE_FORM_LOG_CATALOG')")
        archive_left, catalog_archive_left = cur.fetchone()
    checks["all_rows_identical_after_restore"] = after == before
    checks["archive_removed_after_verified_restore"] = archive_left is None and catalog_archive_left is None
    result = {"status": "PASS" if all(checks.values()) else "FAIL", "owned_rows": owned, "withdrawn_rows": withdrawn,
              "attempts": attempts, "catalog_rows": catalog_rows, "downgrade": [catalog_downgrade, deletion_downgrade, submission_downgrade, upload_downgrade, down], "upgrade": [up, upload_upgrade, submission_upgrade, deletion_upgrade, catalog_upgrade], "checks": checks}
    if result["status"] != "PASS":
        raise RuntimeError("Downgrade rehearsal failed: " + json.dumps(checks))
    return result
