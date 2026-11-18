"""Fixed SELECT-only aggregate profile for the in-scope Second verification rows.

No account identifiers, task keys, free text, connection strings or individual rows are exported.
"""
import argparse
from contextlib import closing
from datetime import datetime, timezone
import json
from pathlib import Path

import capture


QUERIES = {
    "second_form_totals": """
        SELECT COUNT_BIG(*) AS form_rows,
            COUNT(DISTINCT PERIOD_KEY) AS distinct_periods,
            COUNT(DISTINCT FORM_KEY) AS distinct_report_forms,
            SUM(CASE WHEN CHECK_STATUS='Processing' THEN CONVERT(bigint,1) ELSE CONVERT(bigint,0) END) AS processing_rows,
            SUM(CASE WHEN CHECK_STATUS='Finished' THEN CONVERT(bigint,1) ELSE CONVERT(bigint,0) END) AS finished_rows
        FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM
        WHERE ACTIVE='Y' AND SECTION='Second'
    """,
    "second_view_expansion": """
        SELECT COUNT_BIG(*) AS expanded_rows,
            COUNT(DISTINCT QA_OPENDATA_STAT_KEY) AS distinct_form_keys,
            COUNT(DISTINCT USER_KEY) AS distinct_user_keys,
            SUM(CASE WHEN USER_KEY IS NULL THEN CONVERT(bigint,1) ELSE CONVERT(bigint,0) END) AS null_user_rows
        FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_VIEW
        WHERE SECTION='Second'
    """,
    "second_view_duplicate_assignments": """
        SELECT COUNT_BIG(*) AS duplicate_form_user_groups,COALESCE(SUM(n-1),0) AS excess_rows
        FROM (SELECT COUNT_BIG(*) AS n FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_VIEW
            WHERE SECTION='Second' GROUP BY QA_OPENDATA_STAT_KEY,USER_KEY HAVING COUNT_BIG(*)>1) x
    """,
    "second_results": """
        SELECT COUNT_BIG(*) AS active_result_rows,
            COUNT(DISTINCT r.QA_OPENDATA_STAT_KEY) AS forms_with_results,
            COUNT(DISTINCT r.TRX_USER_KEY) AS distinct_result_actors,
            SUM(CASE WHEN r.TRX_USER_KEY IS NULL THEN CONVERT(bigint,1) ELSE CONVERT(bigint,0) END) AS null_actor_rows
        FROM dbo.QA_OPENDATA_STAT_AUDIT_RESULT r
        JOIN dbo.QA_OPENDATA_STAT_AUDIT_FORM f ON f.QA_OPENDATA_STAT_KEY=r.QA_OPENDATA_STAT_KEY
        WHERE f.ACTIVE='Y' AND f.SECTION='Second' AND r.ACTIVE='Y'
    """,
    "second_forms_without_results": """
        SELECT COUNT_BIG(*) AS form_rows_without_active_results
        FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM f
        WHERE f.ACTIVE='Y' AND f.SECTION='Second'
            AND NOT EXISTS(SELECT 1 FROM dbo.QA_OPENDATA_STAT_AUDIT_RESULT r
                WHERE r.QA_OPENDATA_STAT_KEY=f.QA_OPENDATA_STAT_KEY AND r.ACTIVE='Y')
    """,
    "second_forms_with_multiple_result_actors": """
        SELECT COUNT_BIG(*) AS form_groups_with_multiple_actors
        FROM (SELECT r.QA_OPENDATA_STAT_KEY FROM dbo.QA_OPENDATA_STAT_AUDIT_RESULT r
            JOIN dbo.QA_OPENDATA_STAT_AUDIT_FORM f ON f.QA_OPENDATA_STAT_KEY=r.QA_OPENDATA_STAT_KEY
            WHERE f.ACTIVE='Y' AND f.SECTION='Second' AND r.ACTIVE='Y'
            GROUP BY r.QA_OPENDATA_STAT_KEY HAVING COUNT(DISTINCT r.TRX_USER_KEY)>1) x
    """,
}


def main(source: str, output: Path) -> dict:
    if output.exists():
        raise FileExistsError("Existing capture is immutable; choose a new output path.")
    with closing(capture.source_connection(source)) as connection:
        reader = capture.Reader(connection)
        identity = reader.select("identity", "SELECT DB_NAME() AS database_name")
        expected = capture.DATABASE if source == "legacy" else "VerificationLegacyReference"
        if identity["status"] != "PASS" or identity["rows"][0]["database_name"] != expected:
            raise RuntimeError("Connected database identity could not be verified")
        profiles = {name: reader.select(name, sql) for name, sql in QUERIES.items()}
    failures = [item for item in reader.audit if item["status"] != "PASS"]
    result = {
        "schema_version": "verification.second-stage-profile.v1",
        "captured_at": datetime.now(timezone.utc).isoformat(),
        "source_kind": "LIVE_READ_ONLY" if source == "legacy" else "LOCAL_MODEL_ONLY",
        "status": "CAPTURED_WITH_QUERY_GAPS" if failures else "CAPTURED",
        "database_identity": expected,
        "profiles": profiles,
        "query_audit": reader.audit,
        "query_failures": failures,
        "writes_executed": 0,
        "personal_rows_exported": 0,
        "limitations": [
            "Aggregates span historical active Second rows, not one nominated current period.",
            "Separate SELECT statements are not a transactionally consistent snapshot.",
            "Legacy user expansion and result actors do not establish workgroup task authority or task grain.",
            "No publication schedule, version handoff, production mutation or API acceptance is inferred.",
        ],
    }
    output.write_text(json.dumps(result, ensure_ascii=False, indent=2, default=str) + "\n")
    return result


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--source", choices=["legacy", "local-reference"], required=True)
    parser.add_argument("--output", type=Path, required=True)
    args = parser.parse_args()
    try:
        result = main(args.source, args.output)
        print(json.dumps({"status": result["status"], "source_kind": result["source_kind"],
                          "queries": len(result["query_audit"]), "query_failures": len(result["query_failures"]),
                          "writes_executed": 0, "personal_rows_exported": 0}))
    except Exception as error:
        print(json.dumps({"status": "FAIL", "error_type": type(error).__name__,
                          "writes_executed": 0, "personal_rows_exported": 0}))
        raise SystemExit(1)
