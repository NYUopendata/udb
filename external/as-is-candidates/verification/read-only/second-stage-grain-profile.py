"""Fixed SELECT-only aggregates for Second result school grain and period labels."""

import argparse
from contextlib import closing
from datetime import datetime, timezone
import json
from pathlib import Path

import capture


QUERIES = {
    "period_calendar": """
        SELECT p.PERIOD_KEY AS period_key, COUNT_BIG(*) AS period_rows,
            MIN(p.YEAR) AS earliest_year, MAX(p.YEAR) AS latest_year,
            MIN(p.SEMESTER) AS earliest_semester, MAX(p.SEMESTER) AS latest_semester,
            SUM(CASE WHEN p.ACTIVE='Y' THEN CONVERT(bigint,1) ELSE CONVERT(bigint,0) END) AS active_period_rows
        FROM dbo.SYS_B_PERIOD p
        WHERE EXISTS (SELECT 1 FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM f
            WHERE f.PERIOD_KEY=p.PERIOD_KEY AND f.ACTIVE='Y' AND f.SECTION='Second')
        GROUP BY p.PERIOD_KEY
        ORDER BY p.PERIOD_KEY
    """,
    "second_result_grain": """
        SELECT f.PERIOD_KEY AS period_key,
            COUNT_BIG(*) AS active_result_rows,
            COUNT(DISTINCT r.QA_OPENDATA_STAT_KEY) AS forms_with_results,
            COUNT(DISTINCT NULLIF(LTRIM(RTRIM(r.UNIVERSITY_KEY)),'')) AS distinct_university_keys,
            SUM(CASE WHEN NULLIF(LTRIM(RTRIM(r.UNIVERSITY_KEY)),'') IS NULL
                THEN CONVERT(bigint,1) ELSE CONVERT(bigint,0) END) AS missing_university_rows,
            COUNT(DISTINCT r.TRX_USER_KEY) AS distinct_result_actors
        FROM dbo.QA_OPENDATA_STAT_AUDIT_RESULT r
        JOIN dbo.QA_OPENDATA_STAT_AUDIT_FORM f ON f.QA_OPENDATA_STAT_KEY=r.QA_OPENDATA_STAT_KEY
        WHERE r.ACTIVE='Y' AND f.ACTIVE='Y' AND f.SECTION='Second'
        GROUP BY f.PERIOD_KEY
        ORDER BY f.PERIOD_KEY
    """,
    "duplicate_form_university_groups": """
        SELECT x.period_key, COUNT_BIG(*) AS duplicate_groups, SUM(x.row_count-1) AS excess_rows
        FROM (SELECT f.PERIOD_KEY AS period_key, r.QA_OPENDATA_STAT_KEY,
                r.UNIVERSITY_KEY, COUNT_BIG(*) AS row_count
            FROM dbo.QA_OPENDATA_STAT_AUDIT_RESULT r
            JOIN dbo.QA_OPENDATA_STAT_AUDIT_FORM f ON f.QA_OPENDATA_STAT_KEY=r.QA_OPENDATA_STAT_KEY
            WHERE r.ACTIVE='Y' AND f.ACTIVE='Y' AND f.SECTION='Second'
            GROUP BY f.PERIOD_KEY,r.QA_OPENDATA_STAT_KEY,r.UNIVERSITY_KEY
            HAVING COUNT_BIG(*)>1) x
        GROUP BY x.period_key
        ORDER BY x.period_key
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
    if any(profile["status"] != "PASS" for profile in profiles.values()):
        raise RuntimeError("Second-stage grain profile query failed")
    result = {
        "schema_version": "verification.second-stage-grain-profile.v1",
        "captured_at": datetime.now(timezone.utc).isoformat(),
        "source_kind": "LIVE_READ_ONLY" if source == "legacy" else "LOCAL_MODEL_ONLY",
        "database_identity": expected,
        "status": "CAPTURED",
        "profiles": profiles,
        "query_audit": reader.audit,
        "writes_executed": 0,
        "personal_rows_exported": 0,
        "limitations": [
            "Period labels and legacy result school keys do not nominate the migration period or define internal task grain.",
            "Separate SELECT statements are not one transactionally consistent snapshot.",
            "A result actor or school key does not prove workgroup assignment or publication authority.",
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
        print(json.dumps({"status": result["status"], "queries": len(result["query_audit"]),
                          "writes_executed": 0, "personal_rows_exported": 0}))
    except Exception as error:
        print(json.dumps({"status": "FAIL", "error_type": type(error).__name__,
                          "writes_executed": 0, "personal_rows_exported": 0}))
        raise SystemExit(1)
