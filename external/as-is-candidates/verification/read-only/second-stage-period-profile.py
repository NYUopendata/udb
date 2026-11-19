"""Fixed SELECT-only Second-stage period aggregate; no person-level rows are exported."""

import argparse
from contextlib import closing
from datetime import datetime, timezone
import json
from pathlib import Path

import capture


PERIOD_PROFILE_SQL = """
SELECT f.PERIOD_KEY AS period_key,
    COUNT_BIG(*) AS form_rows,
    COUNT(DISTINCT f.FORM_KEY) AS distinct_report_forms,
    SUM(CASE WHEN f.CHECK_STATUS='Processing' THEN CONVERT(bigint,1) ELSE CONVERT(bigint,0) END) AS processing_rows,
    SUM(CASE WHEN f.CHECK_STATUS='Finished' THEN CONVERT(bigint,1) ELSE CONVERT(bigint,0) END) AS finished_rows,
    (SELECT COUNT_BIG(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_RESULT r
        JOIN dbo.QA_OPENDATA_STAT_AUDIT_FORM fr ON fr.QA_OPENDATA_STAT_KEY=r.QA_OPENDATA_STAT_KEY
        WHERE fr.ACTIVE='Y' AND fr.SECTION='Second' AND fr.PERIOD_KEY=f.PERIOD_KEY
            AND r.ACTIVE='Y') AS active_result_rows,
    (SELECT COUNT(DISTINCT r.QA_OPENDATA_STAT_KEY) FROM dbo.QA_OPENDATA_STAT_AUDIT_RESULT r
        JOIN dbo.QA_OPENDATA_STAT_AUDIT_FORM fr ON fr.QA_OPENDATA_STAT_KEY=r.QA_OPENDATA_STAT_KEY
        WHERE fr.ACTIVE='Y' AND fr.SECTION='Second' AND fr.PERIOD_KEY=f.PERIOD_KEY
            AND r.ACTIVE='Y') AS forms_with_results,
    (SELECT COUNT(DISTINCT r.TRX_USER_KEY) FROM dbo.QA_OPENDATA_STAT_AUDIT_RESULT r
        JOIN dbo.QA_OPENDATA_STAT_AUDIT_FORM fr ON fr.QA_OPENDATA_STAT_KEY=r.QA_OPENDATA_STAT_KEY
        WHERE fr.ACTIVE='Y' AND fr.SECTION='Second' AND fr.PERIOD_KEY=f.PERIOD_KEY
            AND r.ACTIVE='Y') AS distinct_result_actors
FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM f
WHERE f.ACTIVE='Y' AND f.SECTION='Second'
GROUP BY f.PERIOD_KEY
ORDER BY f.PERIOD_KEY
"""


def main(source: str, output: Path) -> dict:
    if output.exists():
        raise FileExistsError("Existing capture is immutable; choose a new output path.")
    with closing(capture.source_connection(source)) as connection:
        reader = capture.Reader(connection)
        identity = reader.select("identity", "SELECT DB_NAME() AS database_name")
        expected = capture.DATABASE if source == "legacy" else "VerificationLegacyReference"
        if identity["status"] != "PASS" or identity["rows"][0]["database_name"] != expected:
            raise RuntimeError("Connected database identity could not be verified")
        profile = reader.select("second_period_profile", PERIOD_PROFILE_SQL)
    if profile["status"] != "PASS":
        raise RuntimeError("Second-stage period profile query failed")
    result = {
        "schema_version": "verification.second-stage-period-profile.v1",
        "captured_at": datetime.now(timezone.utc).isoformat(),
        "source_kind": "LIVE_READ_ONLY" if source == "legacy" else "LOCAL_MODEL_ONLY",
        "database_identity": expected,
        "status": "CAPTURED",
        "profile": profile,
        "query_audit": reader.audit,
        "writes_executed": 0,
        "personal_rows_exported": 0,
        "limitations": [
            "Rows are grouped by legacy period key across history, not a nominated current period or approved task set.",
            "Legacy result actor counts do not identify workgroup assignments or internal task grain.",
            "No publication schedule, current data version, production mutation or API acceptance is inferred.",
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
        print(json.dumps({"status": result["status"], "periods": len(result["profile"]["rows"]),
                          "writes_executed": 0, "personal_rows_exported": 0}))
    except Exception as error:
        print(json.dumps({"status": "FAIL", "error_type": type(error).__name__,
                          "writes_executed": 0, "personal_rows_exported": 0}))
        raise SystemExit(1)
