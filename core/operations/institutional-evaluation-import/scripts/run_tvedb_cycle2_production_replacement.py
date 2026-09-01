#!/usr/bin/env python3
"""Preflight or commit the governed TVEDB cycle-2 production replacement.

The script never prints or records a connection string.  Commit mode requires an
approved gate request, repeats all critical checks inside one explicit SQL
transaction, and rolls back on every mismatch before COMMIT.
"""

from __future__ import annotations

import argparse
import hashlib
import json
import os
import re
import tempfile
import unicodedata
from datetime import date, datetime
from decimal import Decimal
from pathlib import Path
from typing import Any, Iterable

import pymssql
from openpyxl import load_workbook


EXPECTED_SOURCE_SHA256 = "f3ecdedc35f0942b667d2ade6b02b607e7b75a8bf43908e23e31ec226dc755ae"
EXPECTED_PROCEDURE_SHA256 = "133fabd918f6b81f5c3d545cc5546d473166fecf42157f97e566090a6243a2f3"
EXPECTED_VIEW_DEFINITION_SHA256 = "e523949bd88a74f375ba9a7b3cf792b2affbd94c90a60ba99920bbff5a6435d0"
EXPECTED_PREVIEW_RECEIPT_SHA256 = "ccc120cffc5898357939aa10988135c2c0c95e9827e16a418db6f56ffb7ef093"
EXPECTED_DATABASE = "HEIP_114_PRODUCTION"
EXPECTED_SERVER_TOKEN = "db-100"
VIEW_NAME = "dbo.OPENDATA_MOE_INSTITUTIONAL_EVALUATION_TVEDB_CYCLE2_REPORT_VIEW"
PROCEDURE_NAME = "dbo.usp_SirdInstitutionalEvaluationReplaceActiveBatch"
EXPECTED_BEFORE = {
    "main_total_rows": 1848,
    "cycle_active_rows": 365,
    "cycle_inactive_rows": 100,
    "candidate_active_n": 100,
    "candidate_active_y": 0,
    "old_target_rows": 100,
    "old_target_active_y": 100,
    "old_target_active_n": 0,
    "log_rows": 20,
    "patch_log_rows": 0,
    "max_rpt_seq": 3986,
    "replacement_procedure_exists": False,
}


class PostCommitVerificationError(RuntimeError):
    """The database commit was acknowledged, but its follow-up verification failed."""

    def __init__(self, receipt: dict[str, Any], cause: Exception):
        super().__init__(
            "formal replacement committed, but post-commit verification did not complete"
        )
        self.receipt = receipt
        self.cause = cause


def sha256_bytes(value: bytes) -> str:
    return hashlib.sha256(value).hexdigest()


def file_sha256(path: Path) -> str:
    return sha256_bytes(path.read_bytes())


def normalize_value(value: Any) -> Any:
    if isinstance(value, bytes):
        return value.hex()
    if isinstance(value, (datetime, date)):
        return value.isoformat()
    if isinstance(value, Decimal):
        return str(value)
    return value


def normalized_rows(rows: Iterable[dict[str, Any]]) -> list[dict[str, Any]]:
    return [
        {key: normalize_value(value) for key, value in sorted(row.items())}
        for row in rows
    ]


def semantic_sha256(rows: Iterable[dict[str, Any]]) -> str:
    payload = json.dumps(
        normalized_rows(rows), ensure_ascii=False, sort_keys=True, separators=(",", ":")
    ).encode("utf-8")
    return sha256_bytes(payload)


def atomic_write_json(path: Path, payload: dict[str, Any]) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    serialized = json.dumps(payload, ensure_ascii=False, indent=2, sort_keys=True) + "\n"
    with tempfile.NamedTemporaryFile(
        mode="w", encoding="utf-8", dir=path.parent, delete=False
    ) as stream:
        stream.write(serialized)
        temporary = Path(stream.name)
    os.replace(temporary, path)


def now_iso() -> str:
    return datetime.now().astimezone().isoformat(timespec="seconds")


def committed_reference_hashes(receipt: dict[str, Any]) -> dict[str, str]:
    if receipt.get("transaction_outcome") != "commit":
        raise RuntimeError("the formal commit receipt is not a committed operation")

    verification_status = receipt.get("post_commit_verification_status")
    use_new_connection = verification_status == "verified" or (
        verification_status is None and receipt.get("success") is True
    )
    source = receipt.get("after_commit_new_connection") if use_new_connection else None
    if not isinstance(source, dict):
        source = receipt.get("inside_transaction")
    if not isinstance(source, dict):
        raise RuntimeError("the committed receipt does not contain reference hashes")

    keys = ("target_rows_sha256", "patch_logs_sha256", "view_sha256")
    if any(not isinstance(source.get(key), str) or not source[key] for key in keys):
        raise RuntimeError("the committed receipt contains incomplete reference hashes")
    return {key: source[key] for key in keys}


def mark_post_commit_verification_failed(
    receipt: dict[str, Any], error: Exception
) -> dict[str, Any]:
    committed_reference_hashes(receipt)
    failed = dict(receipt)
    failed.update(
        {
            "post_commit_verification_status": "failed",
            "post_commit_verification_failed_at": now_iso(),
            "post_commit_verification_error": {
                "type": type(error).__name__,
                "message": str(error),
            },
            "requires_new_connection_state_audit": True,
            "persistent_production_side_effects": True,
            "success": False,
        }
    )
    return failed


def persist_commit_acknowledgement(
    receipt_path: Path, pending_receipt: dict[str, Any]
) -> dict[str, Any]:
    committed_reference_hashes(pending_receipt)
    if pending_receipt.get("post_commit_verification_status") != "pending":
        raise RuntimeError("commit acknowledgement receipt must be pending verification")
    acknowledged = dict(pending_receipt)
    acknowledged["committed_at"] = now_iso()
    atomic_write_json(receipt_path, acknowledged)
    return acknowledged


def parse_connection_string(value: str) -> dict[str, Any]:
    parts: dict[str, str] = {}
    for segment in value.split(";"):
        if not segment.strip():
            continue
        if "=" not in segment:
            raise ValueError("production connection string contains an invalid segment")
        key, item = segment.split("=", 1)
        parts[key.strip().lower().replace(" ", "")] = item.strip()

    server = parts.get("datasource") or parts.get("server")
    database = parts.get("initialcatalog") or parts.get("database")
    user = parts.get("userid") or parts.get("uid")
    password = parts.get("password") or parts.get("pwd")
    if not all((server, database, user, password)):
        raise ValueError("production connection settings are incomplete")

    port: int | None = None
    if "," in server:
        server, port_text = server.rsplit(",", 1)
        port = int(port_text)

    result: dict[str, Any] = {
        "server": server,
        "database": database,
        "user": user,
        "password": password,
        "charset": "UTF-8",
        "login_timeout": 15,
        "timeout": 120,
    }
    if port is not None:
        result["port"] = port
    return result


def load_connection(config_path: Path, environment_path: Path) -> dict[str, Any]:
    environment = json.loads(environment_path.read_text(encoding="utf-8"))
    local = json.loads(config_path.read_text(encoding="utf-8"))
    name = environment["AppSettings"]["opendata"]
    value = local["ConnectionStrings"][name]
    return parse_connection_string(value)


def connect(settings: dict[str, Any]) -> pymssql.Connection:
    connection = pymssql.connect(**settings)
    connection.autocommit(True)
    return connection


def fetch_one(cursor: pymssql.Cursor, sql: str, params: tuple[Any, ...] = ()) -> dict[str, Any]:
    cursor.execute(sql, params)
    row = cursor.fetchone()
    if row is None:
        raise RuntimeError("expected one database row but received none")
    return dict(row)


def fetch_all(cursor: pymssql.Cursor, sql: str, params: tuple[Any, ...] = ()) -> list[dict[str, Any]]:
    cursor.execute(sql, params)
    return [dict(row) for row in cursor.fetchall()]


def database_identity(cursor: pymssql.Cursor) -> dict[str, Any]:
    row = fetch_one(
        cursor,
        """
        SELECT
            CONVERT(nvarchar(128), SERVERPROPERTY('ServerName')) AS server,
            DB_NAME() AS database_name,
            CONVERT(nvarchar(128), SERVERPROPERTY('ProductVersion')) AS product_version,
            CONVERT(nvarchar(128), DATABASEPROPERTYEX(DB_NAME(), 'Collation')) AS collation,
            CONVERT(int, COLLATIONPROPERTY(
                CONVERT(nvarchar(128), DATABASEPROPERTYEX(DB_NAME(), 'Collation')),
                'CodePage')) AS collation_code_page,
            @@TRANCOUNT AS transaction_count;
        """,
    )
    identity = {
        "server": row["server"],
        "database": row["database_name"],
        "product_version": row["product_version"],
        "collation": row["collation"],
        "collation_code_page": row["collation_code_page"],
        "transaction_count": row["transaction_count"],
    }
    if EXPECTED_SERVER_TOKEN not in str(identity["server"]).lower():
        raise RuntimeError(f"unexpected production server identity: {identity['server']}")
    if identity["database"] != EXPECTED_DATABASE:
        raise RuntimeError(f"unexpected production database identity: {identity['database']}")
    if identity["collation_code_page"] != 950:
        raise RuntimeError("unexpected production database collation code page")
    if identity["transaction_count"] != 0:
        raise RuntimeError("a new production connection already has an open transaction")
    return identity


def state(cursor: pymssql.Cursor, patch_id: str) -> dict[str, Any]:
    row = fetch_one(
        cursor,
        """
        WITH NewTarget AS
        (
            SELECT ie.rpt_seq, ie.university_key, ie.category
            FROM dbo.sird_institutional_evaluation AS ie
            WHERE ie.rpt_seq BETWEEN 3887 AND 3986
              AND ie.cycle_seq = 2 AND ie.cycle_start = 113 AND ie.cycle_end = 117
              AND ie.data_source = 'TVEDB'
        ),
        OldTarget AS
        (
            SELECT old.rpt_seq
            FROM NewTarget AS new
            INNER JOIN dbo.sird_institutional_evaluation AS old
                ON old.cycle_seq = 2 AND old.cycle_start = 113 AND old.cycle_end = 117
               AND old.data_source = 'TVEDB'
               AND old.university_key = new.university_key
               AND old.category = new.category
               AND old.rpt_seq <> new.rpt_seq
        )
        SELECT
            (SELECT COUNT(*) FROM dbo.sird_institutional_evaluation) AS main_total_rows,
            (SELECT COUNT(*) FROM dbo.sird_institutional_evaluation
             WHERE cycle_seq=2 AND cycle_start=113 AND cycle_end=117 AND data_source='TVEDB' AND active='Y') AS cycle_active_rows,
            (SELECT COUNT(*) FROM dbo.sird_institutional_evaluation
             WHERE cycle_seq=2 AND cycle_start=113 AND cycle_end=117 AND data_source='TVEDB' AND active='N') AS cycle_inactive_rows,
            (SELECT COUNT(*) FROM dbo.sird_institutional_evaluation
             WHERE rpt_seq BETWEEN 3887 AND 3986 AND active='N') AS candidate_active_n,
            (SELECT COUNT(*) FROM dbo.sird_institutional_evaluation
             WHERE rpt_seq BETWEEN 3887 AND 3986 AND active='Y') AS candidate_active_y,
            (SELECT COUNT(*) FROM OldTarget) AS old_target_rows,
            (SELECT COUNT(*) FROM dbo.sird_institutional_evaluation AS ie
             INNER JOIN OldTarget AS target ON target.rpt_seq=ie.rpt_seq WHERE ie.active='Y') AS old_target_active_y,
            (SELECT COUNT(*) FROM dbo.sird_institutional_evaluation AS ie
             INNER JOIN OldTarget AS target ON target.rpt_seq=ie.rpt_seq WHERE ie.active='N') AS old_target_active_n,
            (SELECT COUNT(*) FROM dbo.sird_institutional_evaluation_log) AS log_rows,
            (SELECT COUNT(*) FROM dbo.sird_institutional_evaluation_log WHERE patch_id=%s) AS patch_log_rows,
            (SELECT MAX(rpt_seq) FROM dbo.sird_institutional_evaluation) AS max_rpt_seq,
            (SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT') AS seq_rpt_now_value,
            CONVERT(bit, CASE WHEN OBJECT_ID(%s, 'P') IS NULL THEN 0 ELSE 1 END) AS replacement_procedure_exists;
        """,
        (patch_id, PROCEDURE_NAME),
    )
    return {key: normalize_value(value) for key, value in row.items()}


def pairing(cursor: pymssql.Cursor) -> dict[str, Any]:
    return fetch_one(
        cursor,
        """
        WITH NewTarget AS
        (
            SELECT ie.rpt_seq, ie.university_key, ie.category, ie.value, ie.active
            FROM dbo.sird_institutional_evaluation AS ie
            WHERE ie.rpt_seq BETWEEN 3887 AND 3986
              AND ie.cycle_seq=2 AND ie.cycle_start=113 AND ie.cycle_end=117
              AND ie.data_source='TVEDB'
        ),
        Pairs AS
        (
            SELECT new.rpt_seq AS new_rpt_seq, old.rpt_seq AS old_rpt_seq,
                   new.active AS new_active, old.active AS old_active,
                   new.value AS new_value, old.value AS old_value
            FROM NewTarget AS new
            INNER JOIN dbo.sird_institutional_evaluation AS old
                ON old.cycle_seq=2 AND old.cycle_start=113 AND old.cycle_end=117
               AND old.data_source='TVEDB'
               AND old.university_key=new.university_key
               AND old.category=new.category
               AND old.rpt_seq<>new.rpt_seq
               AND old.active='Y'
        )
        SELECT
            (SELECT COUNT(*) FROM NewTarget) AS distinct_new_rows,
            COUNT(*) AS join_rows,
            SUM(CASE WHEN new_active='N' THEN 1 ELSE 0 END) AS new_active_n,
            SUM(CASE WHEN old_active='Y' THEN 1 ELSE 0 END) AS old_active_y,
            SUM(CASE WHEN new_value<>old_value THEN 1 ELSE 0 END) AS changed_values
        FROM Pairs;
        """,
    )


def target_rows(cursor: pymssql.Cursor) -> list[dict[str, Any]]:
    return fetch_all(
        cursor,
        """
        WITH NewTarget AS
        (
            SELECT ie.*
            FROM dbo.sird_institutional_evaluation AS ie
            WHERE ie.rpt_seq BETWEEN 3887 AND 3986
              AND ie.cycle_seq=2 AND ie.cycle_start=113 AND ie.cycle_end=117
              AND ie.data_source='TVEDB'
        ),
        OldTarget AS
        (
            SELECT DISTINCT old.*
            FROM NewTarget AS new
            INNER JOIN dbo.sird_institutional_evaluation AS old
                ON old.cycle_seq=2 AND old.cycle_start=113 AND old.cycle_end=117
               AND old.data_source='TVEDB'
               AND old.university_key=new.university_key
               AND old.category=new.category
               AND old.rpt_seq<>new.rpt_seq
        )
        SELECT 'new' AS target_role,
               ie.rpt_seq, ie.institutional_evaluation_key, ie.version,
               ie.cycle_start, ie.cycle_end, ie.cycle_seq, ie.data_source,
               ie.university_key, ie.category, ie.value, ie.have_data, ie.active,
               ie.trx_date, ie.trx_user_key, ie.trx_user_serial_key,
               CONVERT(nvarchar(100), ie.name) AS name
        FROM NewTarget AS ie
        UNION ALL
        SELECT 'old' AS target_role,
               ie.rpt_seq, ie.institutional_evaluation_key, ie.version,
               ie.cycle_start, ie.cycle_end, ie.cycle_seq, ie.data_source,
               ie.university_key, ie.category, ie.value, ie.have_data, ie.active,
               ie.trx_date, ie.trx_user_key, ie.trx_user_serial_key,
               CONVERT(nvarchar(100), ie.name) AS name
        FROM OldTarget AS ie
        ORDER BY target_role, rpt_seq;
        """,
    )


def all_logs(cursor: pymssql.Cursor) -> list[dict[str, Any]]:
    return fetch_all(
        cursor,
        """
        SELECT rpt_seq, institutional_evaluation_key, version, cycle_start, cycle_end,
               cycle_seq, data_source, university_key, category, value, have_data,
               active, trx_date, trx_user_key, trx_user_serial_key,
               CONVERT(nvarchar(100), name) AS name,
               institutional_evaluation_log_key, trx_mode, patch_id, log_trx_date
        FROM dbo.sird_institutional_evaluation_log
        ORDER BY institutional_evaluation_log_key;
        """,
    )


def patch_logs(cursor: pymssql.Cursor, patch_id: str) -> list[dict[str, Any]]:
    return fetch_all(
        cursor,
        """
        SELECT rpt_seq, institutional_evaluation_key, version, cycle_start, cycle_end,
               cycle_seq, data_source, university_key, category, value, have_data,
               active, trx_date, trx_user_key, trx_user_serial_key,
               CONVERT(nvarchar(100), name) AS name,
               institutional_evaluation_log_key, trx_mode, patch_id, log_trx_date
        FROM dbo.sird_institutional_evaluation_log
        WHERE patch_id=%s
        ORDER BY rpt_seq;
        """,
        (patch_id,),
    )


def view_rows(cursor: pymssql.Cursor) -> list[dict[str, Any]]:
    return fetch_all(
        cursor,
        f"""
        SELECT YEAR, UNIVERSITY_ID, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID,
               BUILD_TYPE_NAME, UNIVERSITY_TYPE_NAME,
               CONVERT(nvarchar(100), UNIVERSITY_NAME) AS UNIVERSITY_NAME,
               CYCLE_START, CYCLE_END, CYCLE_SEQ,
               GOVERNANCE_STRATEGY, TEACHING_QUALITY, LEARNING_QUALITY,
               SELF_IMPROVEMENT, REMARK, ACTIVE, SORTING_CODE, UNIVERSITY_KEY
        FROM {VIEW_NAME}
        ORDER BY UNIVERSITY_ID, UNIVERSITY_KEY;
        """,
    )


def view_definition(cursor: pymssql.Cursor) -> dict[str, Any]:
    row = fetch_one(
        cursor,
        "SELECT OBJECT_DEFINITION(OBJECT_ID(%s)) AS definition;",
        (VIEW_NAME,),
    )
    definition = row["definition"]
    if not definition:
        raise RuntimeError("production View definition is missing")
    return {
        "sha256": sha256_bytes(definition.encode("utf-8")),
        "contains_active_y_filter": bool(
            re.search(r"\bIE\.active\s*=\s*'Y'", definition, flags=re.IGNORECASE)
        ),
    }


def load_source(path: Path) -> list[dict[str, Any]]:
    workbook = load_workbook(path, read_only=True, data_only=True)
    try:
        sheet = workbook["校務評鑑"]
        values = sheet.iter_rows(values_only=True)
        headers = [str(value).strip() for value in next(values)]
        expected_headers = ["週期", "起", "迄", "學校代碼", "學校名稱", "項目", "值"]
        if headers != expected_headers:
            raise RuntimeError(f"unexpected source headers: {headers}")
        rows = []
        for row in values:
            if all(value is None for value in row):
                continue
            item = dict(zip(headers, row, strict=True))
            item["學校代碼"] = str(item["學校代碼"]).strip().zfill(4)
            item["學校名稱"] = unicodedata.normalize("NFKC", str(item["學校名稱"]).strip())
            item["項目"] = str(item["項目"]).strip()
            item["值"] = str(item["值"]).strip()
            rows.append(item)
        return rows
    finally:
        workbook.close()


def candidate_rows(cursor: pymssql.Cursor) -> list[dict[str, Any]]:
    return fetch_all(
        cursor,
        """
        SELECT ie.rpt_seq, ie.cycle_seq, ie.cycle_start, ie.cycle_end,
               u.UNIVERSITY_ID AS university_id,
               CONVERT(nvarchar(100), ie.name) AS name,
               ie.category, ie.value, ie.data_source, ie.active,
               ie.university_key
        FROM dbo.sird_institutional_evaluation AS ie
        INNER JOIN dbo.SYS_B_UNIVERSITY AS u ON u.UNIVERSITY_KEY=ie.university_key
        WHERE ie.rpt_seq BETWEEN 3887 AND 3986
        ORDER BY ie.rpt_seq;
        """,
    )


def compare_source(source: list[dict[str, Any]], candidates: list[dict[str, Any]]) -> dict[str, Any]:
    mismatches: list[dict[str, Any]] = []
    if len(source) != len(candidates):
        mismatches.append({"field": "row_count", "source": len(source), "database": len(candidates)})
    for index, (expected, actual) in enumerate(zip(source, candidates), start=1):
        comparisons = {
            "cycle_seq": (int(expected["週期"]), actual["cycle_seq"]),
            "cycle_start": (int(expected["起"]), actual["cycle_start"]),
            "cycle_end": (int(expected["迄"]), actual["cycle_end"]),
            "university_id": (expected["學校代碼"], str(actual["university_id"]).zfill(4)),
            "name": (expected["學校名稱"], unicodedata.normalize("NFKC", actual["name"])),
            "category": (expected["項目"], actual["category"]),
            "value": (expected["值"], actual["value"]),
            "data_source": ("TVEDB", actual["data_source"]),
        }
        for field, (left, right) in comparisons.items():
            if left != right:
                mismatches.append({"row": index, "field": field})
    return {
        "source_rows": len(source),
        "database_rows": len(candidates),
        "ordered_values_exact": not mismatches,
        "mismatch_count": len(mismatches),
        "mismatches": mismatches[:20],
        "candidate_semantic_sha256": semantic_sha256(candidates),
    }


def expected_target_view(candidates: list[dict[str, Any]]) -> dict[str, dict[str, Any]]:
    column_by_category = {
        "校務治理與發展策略": "GOVERNANCE_STRATEGY",
        "教師教學品質之確保與支援": "TEACHING_QUALITY",
        "學生學習品質之確保與成效提升": "LEARNING_QUALITY",
        "自我改善與精進": "SELF_IMPROVEMENT",
        "備註": "REMARK",
    }
    result: dict[str, dict[str, Any]] = {}
    for row in candidates:
        university_id = str(row["university_id"]).zfill(4)
        expected = result.setdefault(university_id, {})
        expected[column_by_category[row["category"]]] = row["value"]
    return result


def validate_view_transition(
    before: list[dict[str, Any]],
    after: list[dict[str, Any]],
    candidates: list[dict[str, Any]],
) -> dict[str, Any]:
    before_by_id = {str(row["UNIVERSITY_ID"]).zfill(4): row for row in before}
    after_by_id = {str(row["UNIVERSITY_ID"]).zfill(4): row for row in after}
    expected = expected_target_view(candidates)
    target_ids = set(expected)
    if len(before_by_id) != 73 or len(after_by_id) != 73:
        raise RuntimeError("production View must contain exactly 73 unique universities")
    if set(before_by_id) != set(after_by_id):
        raise RuntimeError("production View university set changed during replacement")
    if len(target_ids) != 20:
        raise RuntimeError("candidate batch must map to exactly 20 View universities")

    target_changed = 0
    target_matching = 0
    for university_id in target_ids:
        before_row = before_by_id[university_id]
        after_row = after_by_id[university_id]
        if semantic_sha256([before_row]) != semantic_sha256([after_row]):
            target_changed += 1
        if all(after_row[column] == value for column, value in expected[university_id].items()):
            target_matching += 1

    non_target_ids = set(before_by_id) - target_ids
    non_target_unchanged = sum(
        semantic_sha256([before_by_id[item]]) == semantic_sha256([after_by_id[item]])
        for item in non_target_ids
    )
    result = {
        "rows": len(after),
        "target_schools": len(target_ids),
        "target_schools_changed": target_changed,
        "target_schools_matching_candidates": target_matching,
        "non_target_schools": len(non_target_ids),
        "non_target_schools_unchanged": non_target_unchanged,
        "active_y_rows": sum(row["ACTIVE"] == "Y" for row in after),
        "semantic_sha256": semantic_sha256(after),
    }
    required = {
        "rows": 73,
        "target_schools": 20,
        "target_schools_changed": 20,
        "target_schools_matching_candidates": 20,
        "non_target_schools": 53,
        "non_target_schools_unchanged": 53,
        "active_y_rows": 73,
    }
    if any(result[key] != value for key, value in required.items()):
        raise RuntimeError(f"unexpected View transition: {result}")
    return result


def validate_current_view(
    rows: list[dict[str, Any]], candidates: list[dict[str, Any]]
) -> dict[str, Any]:
    by_id = {str(row["UNIVERSITY_ID"]).zfill(4): row for row in rows}
    expected = expected_target_view(candidates)
    target_matching = sum(
        university_id in by_id
        and all(by_id[university_id][column] == value for column, value in values.items())
        for university_id, values in expected.items()
    )
    result = {
        "rows": len(rows),
        "unique_universities": len(by_id),
        "active_y_rows": sum(row["ACTIVE"] == "Y" for row in rows),
        "target_schools": len(expected),
        "target_schools_matching_candidates": target_matching,
        "semantic_sha256": semantic_sha256(rows),
    }
    required = {
        "rows": 73,
        "unique_universities": 73,
        "active_y_rows": 73,
        "target_schools": 20,
        "target_schools_matching_candidates": 20,
    }
    if any(result[key] != value for key, value in required.items()):
        raise RuntimeError(f"unexpected current View state: {result}")
    return result


def validate_audit_preimages(
    before_targets: list[dict[str, Any]], logs: list[dict[str, Any]], patch_id: str
) -> dict[str, Any]:
    before_by_seq = {row["rpt_seq"]: row for row in before_targets}
    log_by_seq = {row["rpt_seq"]: row for row in logs}
    snapshot_fields = [
        "rpt_seq", "institutional_evaluation_key", "version", "cycle_start",
        "cycle_end", "cycle_seq", "data_source", "university_key", "category",
        "value", "have_data", "active", "trx_date", "trx_user_key",
        "trx_user_serial_key", "name",
    ]
    mismatches = []
    for rpt_seq, before in before_by_seq.items():
        logged = log_by_seq.get(rpt_seq)
        if logged is None:
            mismatches.append({"rpt_seq": rpt_seq, "field": "missing_log"})
            continue
        for field in snapshot_fields:
            if normalize_value(before[field]) != normalize_value(logged[field]):
                mismatches.append({"rpt_seq": rpt_seq, "field": field})
    invalid_metadata = sum(
        row["patch_id"] != patch_id or row["trx_mode"] != "Update" for row in logs
    )
    result = {
        "rows": len(logs),
        "distinct_rpt_seq": len(log_by_seq),
        "exact_preimages": len(before_by_seq) - len({item["rpt_seq"] for item in mismatches}),
        "mismatch_count": len(mismatches),
        "invalid_metadata_rows": invalid_metadata,
        "semantic_sha256": semantic_sha256(logs),
    }
    if result["rows"] != 200 or result["distinct_rpt_seq"] != 200:
        raise RuntimeError(f"unexpected audit row cardinality: {result}")
    if mismatches or invalid_metadata:
        raise RuntimeError(f"audit preimage mismatch: {result}")
    return result


def validate_target_updates(
    before: list[dict[str, Any]], after: list[dict[str, Any]]
) -> dict[str, Any]:
    before_by_seq = {row["rpt_seq"]: row for row in before}
    after_by_seq = {row["rpt_seq"]: row for row in after}
    mismatches = []
    changed_new = 0
    changed_old = 0
    immutable_fields = [
        "target_role", "rpt_seq", "institutional_evaluation_key", "cycle_start",
        "cycle_end", "cycle_seq", "data_source", "university_key", "category",
        "value", "have_data", "name",
    ]
    for rpt_seq, before_row in before_by_seq.items():
        after_row = after_by_seq.get(rpt_seq)
        if after_row is None:
            mismatches.append({"rpt_seq": rpt_seq, "field": "missing_target"})
            continue
        role = before_row["target_role"]
        expected_before = "N" if role == "new" else "Y"
        expected_after = "Y" if role == "new" else "N"
        if before_row["active"] != expected_before or after_row["active"] != expected_after:
            mismatches.append({"rpt_seq": rpt_seq, "field": "active"})
        elif role == "new":
            changed_new += 1
        else:
            changed_old += 1
        if after_row["version"] != before_row["version"] + 1:
            mismatches.append({"rpt_seq": rpt_seq, "field": "version"})
        if after_row["trx_user_serial_key"] != before_row["trx_user_serial_key"] + 1:
            mismatches.append({"rpt_seq": rpt_seq, "field": "trx_user_serial_key"})
        if after_row["trx_user_key"] != "Robot":
            mismatches.append({"rpt_seq": rpt_seq, "field": "trx_user_key"})
        for field in immutable_fields:
            if normalize_value(after_row[field]) != normalize_value(before_row[field]):
                mismatches.append({"rpt_seq": rpt_seq, "field": field})
    result = {
        "rows": len(after),
        "new_rows_n_to_y": changed_new,
        "old_rows_y_to_n": changed_old,
        "version_incremented_rows": sum(
            after_by_seq[key]["version"] == row["version"] + 1
            for key, row in before_by_seq.items()
        ),
        "serial_key_incremented_rows": sum(
            after_by_seq[key]["trx_user_serial_key"] == row["trx_user_serial_key"] + 1
            for key, row in before_by_seq.items()
        ),
        "mismatch_count": len(mismatches),
        "semantic_sha256": semantic_sha256(after),
    }
    if result["rows"] != 200 or changed_new != 100 or changed_old != 100 or mismatches:
        raise RuntimeError(f"unexpected target update result: {result}")
    return result


def procedure_body(path: Path) -> str:
    text = path.read_text(encoding="utf-8")
    marker = "CREATE OR ALTER PROCEDURE"
    if marker not in text:
        raise RuntimeError("governed procedure asset has no CREATE OR ALTER statement")
    body = text[text.index(marker):]
    if body.rstrip().upper().endswith("GO"):
        body = body.rsplit("\nGO", 1)[0]
    return body


def canonical_procedure_definition(value: str) -> str:
    return re.sub(
        r"\ACREATE\s+(?:OR\s+ALTER\s+)?PROCEDURE",
        "CREATE PROCEDURE",
        value,
        count=1,
        flags=re.IGNORECASE,
    )


def deployed_procedure(cursor: pymssql.Cursor, expected_body: str) -> dict[str, Any]:
    row = fetch_one(
        cursor,
        "SELECT OBJECT_DEFINITION(OBJECT_ID(%s)) AS definition;",
        (PROCEDURE_NAME,),
    )
    definition = row["definition"]
    if not definition:
        raise RuntimeError("replacement procedure was not created")
    expected_canonical = canonical_procedure_definition(expected_body)
    actual_canonical = canonical_procedure_definition(definition)
    result = {
        "database_definition_sha256": sha256_bytes(definition.encode("utf-8")),
        "asset_executable_body_sha256": sha256_bytes(expected_body.encode("utf-8")),
        "canonical_definition_sha256": sha256_bytes(actual_canonical.encode("utf-8")),
        "expected_canonical_sha256": sha256_bytes(expected_canonical.encode("utf-8")),
        "canonical_matches_asset": actual_canonical == expected_canonical,
    }
    if not result["canonical_matches_asset"]:
        raise RuntimeError("deployed procedure definition differs from governed asset")
    return result


def execute_procedure(cursor: pymssql.Cursor, patch_id: str) -> dict[str, Any]:
    cursor.execute(
        f"""
        EXEC {PROCEDURE_NAME}
            @cnt=%s, @new_rpt_seq=%s, @cyc_seq=%s,
            @cycle_start=%s, @cycle_end=%s, @data_source=%s,
            @patch_id=%s, @trx_user_key=%s;
        """,
        (100, 3887, 2, 113, 117, "TVEDB", patch_id, "Robot"),
    )
    resultsets: list[list[dict[str, Any]]] = []
    while True:
        if cursor.description:
            resultsets.append([dict(row) for row in cursor.fetchall()])
        if not cursor.nextset():
            break
    if len(resultsets) != 5:
        raise RuntimeError(f"replacement procedure returned {len(resultsets)} result sets instead of 5")
    summaries = [rows[0] for rows in resultsets[:4]]
    details = resultsets[4]
    expected = [
        {"check_stage": "new-precheck", "expected_rows": 100, "actual_rows": 100,
         "min_rpt_seq": 3887, "max_rpt_seq": 3986, "active_n_rows": 100},
        {"check_stage": "old-precheck", "expected_rows": 100, "actual_rows": 100,
         "active_y_rows": 100, "changed_value_rows": 100},
        {"check_stage": "audit", "expected_rows": 200, "audit_rows": 200,
         "distinct_audit_rpt_seq": 200, "patch_id": patch_id},
        {"check_stage": "postcheck", "expected_changed_rows": 200, "changed_rows": 200,
         "deactivated_old_rows": 100, "activated_new_rows": 100,
         "version_incremented_rows": 200, "serial_key_incremented_rows": 200},
    ]
    for actual, required in zip(summaries, expected, strict=True):
        for key, value in required.items():
            if actual.get(key) != value:
                raise RuntimeError(f"unexpected procedure result {actual}")
    if len(details) != 100:
        raise RuntimeError("replacement procedure detail result must contain 100 rows")
    return {
        "summaries": normalized_rows(summaries),
        "detail_rows": len(details),
        "detail_semantic_sha256": semantic_sha256(details),
    }


def required_before_matches(current: dict[str, Any]) -> bool:
    return all(current.get(key) == value for key, value in EXPECTED_BEFORE.items())


def preflight(
    connection: pymssql.Connection,
    source_path: Path,
    procedure_path: Path,
    approval_path: Path,
    preview_receipt_path: Path,
    patch_id: str,
) -> tuple[dict[str, Any], list[dict[str, Any]], list[dict[str, Any]], list[dict[str, Any]]]:
    with connection.cursor(as_dict=True) as cursor:
        identity = database_identity(cursor)
        current_state = state(cursor, patch_id)
        current_pairing = pairing(cursor)
        candidates = candidate_rows(cursor)
        source = load_source(source_path)
        source_comparison = compare_source(source, candidates)
        targets = target_rows(cursor)
        logs = all_logs(cursor)
        current_view = view_rows(cursor)
        current_view_definition = view_definition(cursor)

    source_hash = file_sha256(source_path)
    procedure_hash = file_sha256(procedure_path)
    preview_hash = file_sha256(preview_receipt_path)
    approval = json.loads(approval_path.read_text(encoding="utf-8"))
    approval_valid = (
        approval.get("decision_status") == "approved-for-execution"
        and approval.get("authorization_phrase") == "正式切換"
        and approval.get("target", {}).get("patch_id") == patch_id
    )
    pairing_expected = {
        "distinct_new_rows": 100,
        "join_rows": 100,
        "new_active_n": 100,
        "old_active_y": 100,
        "changed_values": 100,
    }
    result = {
        "schema_version": "udb.institutional-evaluation.production-replacement-commit-preflight.v1",
        "evidence_id": "IE-20260831-1150626-TVEDB-CYCLE2-01",
        "observed_at": now_iso(),
        "mode": "select-only",
        "database_identity": identity,
        "source": {"path": source_path.as_posix(), "sha256": source_hash},
        "procedure_asset": {"path": procedure_path.as_posix(), "sha256": procedure_hash},
        "approval": {
            "path": approval_path.as_posix(),
            "sha256": file_sha256(approval_path),
            "valid_for_patch_id": approval_valid,
        },
        "successful_production_preview": {
            "path": preview_receipt_path.as_posix(),
            "sha256": preview_hash,
            "hash_matches_governed_baseline": preview_hash == EXPECTED_PREVIEW_RECEIPT_SHA256,
        },
        "state": current_state,
        "state_matches_required_before": required_before_matches(current_state),
        "target_pairing": current_pairing,
        "target_pairing_matches_required": all(
            current_pairing.get(key) == value for key, value in pairing_expected.items()
        ),
        "source_comparison": source_comparison,
        "target_rows": {"rows": len(targets), "semantic_sha256": semantic_sha256(targets)},
        "logs": {"rows": len(logs), "semantic_sha256": semantic_sha256(logs)},
        "view": {
            "rows": len(current_view),
            "active_y_rows": sum(row["ACTIVE"] == "Y" for row in current_view),
            "semantic_sha256": semantic_sha256(current_view),
            **current_view_definition,
        },
        "shared_sequence_role": "informational-only; replacement allocates no key",
        "connection_secret_recorded": False,
        "production_database_side_effects": False,
    }
    result["success"] = all(
        [
            source_hash == EXPECTED_SOURCE_SHA256,
            procedure_hash == EXPECTED_PROCEDURE_SHA256,
            preview_hash == EXPECTED_PREVIEW_RECEIPT_SHA256,
            approval_valid,
            result["state_matches_required_before"],
            result["target_pairing_matches_required"],
            source_comparison["ordered_values_exact"],
            len(targets) == 200,
            len(logs) == 20,
            len(current_view) == 73,
            result["view"]["active_y_rows"] == 73,
            current_view_definition["sha256"] == EXPECTED_VIEW_DEFINITION_SHA256,
            current_view_definition["contains_active_y_filter"],
        ]
    )
    if not result["success"]:
        raise RuntimeError("production replacement preflight did not meet every gate")
    return result, candidates, targets, current_view


def build_pending_commit_receipt(
    args: argparse.Namespace,
    preflight_result: dict[str, Any],
    before_state: dict[str, Any],
    before_targets: list[dict[str, Any]],
    before_logs: list[dict[str, Any]],
    before_view: list[dict[str, Any]],
    inside: dict[str, Any],
) -> dict[str, Any]:
    return {
        "schema_version": "udb.institutional-evaluation.production-replacement-commit.v2",
        "evidence_id": "IE-20260831-1150626-TVEDB-CYCLE2-01",
        "executed_at": now_iso(),
        "environment": "Production",
        "authorization": {
            "phrase": "正式切換",
            "request": args.approval.as_posix(),
            "request_sha256": file_sha256(args.approval),
        },
        "parameters": {
            "count": 100,
            "new_rpt_seq": 3887,
            "cycle_sequence": 2,
            "cycle_start": 113,
            "cycle_end": 117,
            "data_source": "TVEDB",
            "patch_id": args.patch_id,
            "trx_user_key": "Robot",
        },
        "preflight": {
            "receipt": args.preflight_receipt.as_posix(),
            "sha256": file_sha256(args.preflight_receipt),
            "success": preflight_result["success"],
        },
        "procedure_asset": {
            "path": args.procedure.as_posix(),
            "sha256": file_sha256(args.procedure),
        },
        "before": {
            "state": before_state,
            "target_rows": {
                "rows": len(before_targets),
                "semantic_sha256": semantic_sha256(before_targets),
            },
            "logs": {
                "rows": len(before_logs),
                "semantic_sha256": semantic_sha256(before_logs),
            },
            "view": {
                "rows": len(before_view),
                "semantic_sha256": semantic_sha256(before_view),
            },
        },
        "inside_transaction": inside,
        "transaction_outcome": "commit",
        "post_commit_verification_status": "pending",
        "requires_new_connection_state_audit": True,
        "persistent_production_side_effects": True,
        "connection_secret_recorded": False,
        "success": False,
    }


def post_commit_verification_error(
    receipt_path: Path, pending_receipt: dict[str, Any], error: Exception
) -> PostCommitVerificationError:
    failed = mark_post_commit_verification_failed(pending_receipt, error)
    try:
        atomic_write_json(receipt_path, failed)
    except Exception as write_error:
        failed["receipt_persistence_error"] = {
            "type": type(write_error).__name__,
            "message": str(write_error),
        }
    return PostCommitVerificationError(failed, error)


def commit_replacement(args: argparse.Namespace, settings: dict[str, Any]) -> dict[str, Any]:
    preflight_connection = connect(settings)
    try:
        preflight_result, _, _, _ = preflight(
            preflight_connection,
            args.source,
            args.procedure,
            args.approval,
            args.preview_receipt,
            args.patch_id,
        )
    finally:
        preflight_connection.close()
    atomic_write_json(args.preflight_receipt, preflight_result)

    procedure_sql = procedure_body(args.procedure)
    connection = connect(settings)
    committed = False
    before_state: dict[str, Any] | None = None
    before_targets: list[dict[str, Any]] = []
    before_logs: list[dict[str, Any]] = []
    before_view: list[dict[str, Any]] = []
    inside: dict[str, Any] = {}
    pending_receipt: dict[str, Any] | None = None
    try:
        with connection.cursor(as_dict=True) as cursor:
            database_identity(cursor)
            cursor.execute("SET XACT_ABORT ON; BEGIN TRANSACTION;")
            transaction = fetch_one(cursor, "SELECT @@TRANCOUNT AS transaction_count;")
            if transaction["transaction_count"] != 1:
                raise RuntimeError("formal replacement must have exactly one explicit transaction")

            before_state = state(cursor, args.patch_id)
            if not required_before_matches(before_state):
                raise RuntimeError(f"production state drifted after preflight: {before_state}")
            current_pairing = pairing(cursor)
            if any(current_pairing.get(key) != 100 for key in current_pairing):
                raise RuntimeError(f"target pairing drifted after preflight: {current_pairing}")
            candidates = candidate_rows(cursor)
            inside_source_comparison = compare_source(load_source(args.source), candidates)
            if not inside_source_comparison["ordered_values_exact"]:
                raise RuntimeError("candidate values drifted from the approved source after preflight")
            before_targets = target_rows(cursor)
            before_logs = all_logs(cursor)
            before_view = view_rows(cursor)
            before_view_definition = view_definition(cursor)
            if before_view_definition["sha256"] != EXPECTED_VIEW_DEFINITION_SHA256:
                raise RuntimeError("production View definition drifted after preflight")

            cursor.execute(procedure_sql)
            procedure_result = deployed_procedure(cursor, procedure_sql)
            procedure_outputs = execute_procedure(cursor, args.patch_id)

            after_state = state(cursor, args.patch_id)
            after_targets = target_rows(cursor)
            after_patch_logs = patch_logs(cursor, args.patch_id)
            after_view = view_rows(cursor)
            target_validation = validate_target_updates(before_targets, after_targets)
            audit_validation = validate_audit_preimages(before_targets, after_patch_logs, args.patch_id)
            view_validation = validate_view_transition(before_view, after_view, candidates)
            transaction_before_commit = fetch_one(
                cursor, "SELECT @@TRANCOUNT AS transaction_count;"
            )["transaction_count"]
            expected_after_state = {
                "main_total_rows": 1848,
                "cycle_active_rows": 365,
                "cycle_inactive_rows": 100,
                "candidate_active_n": 0,
                "candidate_active_y": 100,
                "old_target_rows": 100,
                "old_target_active_y": 0,
                "old_target_active_n": 100,
                "log_rows": 220,
                "patch_log_rows": 200,
                "max_rpt_seq": 3986,
                "replacement_procedure_exists": True,
            }
            if any(after_state.get(key) != value for key, value in expected_after_state.items()):
                raise RuntimeError(f"unexpected state before commit: {after_state}")
            if transaction_before_commit != 1:
                raise RuntimeError("transaction count changed before commit")
            inside = {
                "state": after_state,
                "source_comparison": inside_source_comparison,
                "procedure": procedure_result,
                "procedure_resultsets": procedure_outputs,
                "target_validation": target_validation,
                "audit_validation": audit_validation,
                "view_validation": view_validation,
                "target_rows_sha256": semantic_sha256(after_targets),
                "patch_logs_sha256": semantic_sha256(after_patch_logs),
                "view_sha256": semantic_sha256(after_view),
                "transaction_count_before_commit": transaction_before_commit,
            }
            if before_state is None:
                raise RuntimeError("before state was not captured before formal commit")
            pending_receipt = build_pending_commit_receipt(
                args,
                preflight_result,
                before_state,
                before_targets,
                before_logs,
                before_view,
                inside,
            )
            cursor.execute("COMMIT TRANSACTION;")
            committed = True
            pending_receipt = persist_commit_acknowledgement(
                args.commit_receipt, pending_receipt
            )
            after_commit_transaction_count = fetch_one(
                cursor, "SELECT @@TRANCOUNT AS transaction_count;"
            )["transaction_count"]
            if after_commit_transaction_count != 0:
                raise RuntimeError("transaction count is not zero after commit")
            inside["transaction_count_after_commit"] = after_commit_transaction_count
    except Exception as error:
        if not committed:
            try:
                with connection.cursor(as_dict=True) as rollback_cursor:
                    rollback_cursor.execute(
                        "IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION; SELECT @@TRANCOUNT AS transaction_count;"
                    )
                    rollback_cursor.fetchone()
            except Exception:
                pass
            raise
        if pending_receipt is None:
            raise RuntimeError(
                "formal replacement committed without an in-memory commit receipt"
            ) from error
        raise post_commit_verification_error(
            args.commit_receipt, pending_receipt, error
        ) from error
    finally:
        try:
            connection.close()
        except Exception as close_error:
            if committed and pending_receipt is not None:
                raise post_commit_verification_error(
                    args.commit_receipt, pending_receipt, close_error
                ) from close_error
            raise

    if pending_receipt is None:
        raise RuntimeError("formal replacement did not create a pending commit receipt")

    verification_connection = None
    try:
        try:
            verification_connection = connect(settings)
            with verification_connection.cursor(as_dict=True) as cursor:
                identity = database_identity(cursor)
                after_state = state(cursor, args.patch_id)
                after_targets = target_rows(cursor)
                after_patch_logs = patch_logs(cursor, args.patch_id)
                after_view = view_rows(cursor)
                after_procedure = deployed_procedure(cursor, procedure_sql)
                new_connection_view_validation = validate_view_transition(
                    before_view, after_view, candidate_rows(cursor)
                )
        finally:
            if verification_connection is not None:
                verification_connection.close()
    except Exception as error:
        raise post_commit_verification_error(
            args.commit_receipt, pending_receipt, error
        ) from error

    new_connection = {
        "database_identity": identity,
        "state": after_state,
        "target_rows_sha256": semantic_sha256(after_targets),
        "patch_logs_sha256": semantic_sha256(after_patch_logs),
        "view_sha256": semantic_sha256(after_view),
        "procedure": after_procedure,
        "view_validation": new_connection_view_validation,
        "matches_inside_transaction": {
            "target_rows": semantic_sha256(after_targets) == inside["target_rows_sha256"],
            "patch_logs": semantic_sha256(after_patch_logs) == inside["patch_logs_sha256"],
            "view": semantic_sha256(after_view) == inside["view_sha256"],
            "procedure": after_procedure["canonical_matches_asset"],
        },
    }
    expected_after = {
        "main_total_rows": 1848,
        "cycle_active_rows": 365,
        "cycle_inactive_rows": 100,
        "candidate_active_n": 0,
        "candidate_active_y": 100,
        "old_target_rows": 100,
        "old_target_active_y": 0,
        "old_target_active_n": 100,
        "log_rows": 220,
        "patch_log_rows": 200,
        "max_rpt_seq": 3986,
        "replacement_procedure_exists": True,
    }
    success = (
        committed
        and all(after_state.get(key) == value for key, value in expected_after.items())
        and all(new_connection["matches_inside_transaction"].values())
        and identity["transaction_count"] == 0
    )
    result = dict(pending_receipt)
    result.update(
        {
            "after_commit_new_connection": new_connection,
            "post_commit_verification_status": "verified" if success else "failed",
            "post_commit_verification_completed_at": now_iso(),
            "requires_new_connection_state_audit": not success,
            "success": success,
        }
    )
    return result


def verify_committed(args: argparse.Namespace, settings: dict[str, Any]) -> dict[str, Any]:
    committed = json.loads(args.commit_receipt.read_text(encoding="utf-8"))
    committed_hashes = committed_reference_hashes(committed)

    procedure_sql = procedure_body(args.procedure)
    connection = connect(settings)
    try:
        with connection.cursor(as_dict=True) as cursor:
            identity = database_identity(cursor)
            current_state = state(cursor, args.patch_id)
            candidates = candidate_rows(cursor)
            source_comparison = compare_source(load_source(args.source), candidates)
            targets = target_rows(cursor)
            logs = patch_logs(cursor, args.patch_id)
            current_view_rows = view_rows(cursor)
            current_view = validate_current_view(current_view_rows, candidates)
            procedure = deployed_procedure(cursor, procedure_sql)
            current_view_definition = view_definition(cursor)
    finally:
        connection.close()

    expected_state = {
        "main_total_rows": 1848,
        "cycle_active_rows": 365,
        "cycle_inactive_rows": 100,
        "candidate_active_n": 0,
        "candidate_active_y": 100,
        "old_target_rows": 100,
        "old_target_active_y": 0,
        "old_target_active_n": 100,
        "log_rows": 220,
        "patch_log_rows": 200,
        "max_rpt_seq": 3986,
        "replacement_procedure_exists": True,
    }
    current_hashes = {
        "target_rows": semantic_sha256(targets),
        "patch_logs": semantic_sha256(logs),
        "view": semantic_sha256(current_view_rows),
    }
    matches_commit_receipt = {
        "target_rows": current_hashes["target_rows"] == committed_hashes["target_rows_sha256"],
        "patch_logs": current_hashes["patch_logs"] == committed_hashes["patch_logs_sha256"],
        "view": current_hashes["view"] == committed_hashes["view_sha256"],
        "procedure": procedure["canonical_matches_asset"],
    }
    success = all(
        [
            all(current_state.get(key) == value for key, value in expected_state.items()),
            source_comparison["ordered_values_exact"],
            len(targets) == 200,
            len(logs) == 200,
            len({row["rpt_seq"] for row in logs}) == 200,
            current_view_definition["sha256"] == EXPECTED_VIEW_DEFINITION_SHA256,
            current_view_definition["contains_active_y_filter"],
            all(matches_commit_receipt.values()),
            identity["transaction_count"] == 0,
        ]
    )
    return {
        "schema_version": "udb.institutional-evaluation.production-replacement-post-commit-verification.v1",
        "evidence_id": "IE-20260831-1150626-TVEDB-CYCLE2-01",
        "verified_at": now_iso(),
        "environment": "Production",
        "database_identity": identity,
        "commit_receipt": {
            "path": args.commit_receipt.as_posix(),
            "sha256": file_sha256(args.commit_receipt),
        },
        "state": current_state,
        "source_comparison": source_comparison,
        "target_rows": {"rows": len(targets), "semantic_sha256": current_hashes["target_rows"]},
        "patch_logs": {
            "rows": len(logs),
            "distinct_rpt_seq": len({row["rpt_seq"] for row in logs}),
            "semantic_sha256": current_hashes["patch_logs"],
        },
        "view": {**current_view, **current_view_definition},
        "procedure": procedure,
        "matches_commit_receipt": matches_commit_receipt,
        "connection_secret_recorded": False,
        "database_mutation_caused": False,
        "success": success,
    }


def build_parser() -> argparse.ArgumentParser:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--mode", choices=("preflight", "commit", "verify"), required=True)
    parser.add_argument(
        "--config",
        type=Path,
        default=Path("src/cli/src/IPWeb.AccountingImport.Cli/appsettings.production.local.json"),
    )
    parser.add_argument(
        "--environment-config",
        type=Path,
        default=Path("src/cli/src/IPWeb.AccountingImport.Cli/appsettings.production.json"),
    )
    parser.add_argument(
        "--source",
        type=Path,
        default=Path("external/import/校務評鑑/115.08.28提供/技專-校務評鑑二週期結果(台評會提供)-1150626_ImportExcel.xlsx"),
    )
    parser.add_argument(
        "--procedure",
        type=Path,
        default=Path("core/operations/database/institutional-evaluation/20260831_sird_institutional_evaluation_replace_active_batch.sql"),
    )
    parser.add_argument(
        "--approval",
        type=Path,
        default=Path("core/evidence/institutional-evaluation/IE-20260831-1150626-TVEDB-CYCLE2-01/g3-g4-replacement-commit-request.json"),
    )
    parser.add_argument(
        "--preview-receipt",
        type=Path,
        default=Path("core/evidence/institutional-evaluation/IE-20260831-1150626-TVEDB-CYCLE2-01/production-replacement-rollback-preview.json"),
    )
    parser.add_argument(
        "--preflight-receipt",
        type=Path,
        default=Path("core/evidence/institutional-evaluation/IE-20260831-1150626-TVEDB-CYCLE2-01/production-replacement-commit-preflight.json"),
    )
    parser.add_argument(
        "--commit-receipt",
        type=Path,
        default=Path("core/evidence/institutional-evaluation/IE-20260831-1150626-TVEDB-CYCLE2-01/production-replacement-commit.json"),
    )
    parser.add_argument(
        "--verification-receipt",
        type=Path,
        default=Path("core/evidence/institutional-evaluation/IE-20260831-1150626-TVEDB-CYCLE2-01/production-replacement-post-commit-verification.json"),
    )
    parser.add_argument("--patch-id", default="IE-20260831-1150626-C2-REPLACE-001")
    return parser


def main() -> int:
    args = build_parser().parse_args()
    for path in (
        args.config,
        args.environment_config,
        args.source,
        args.procedure,
        args.approval,
        args.preview_receipt,
    ):
        if not path.is_file():
            raise SystemExit(f"required file does not exist: {path}")

    settings = load_connection(args.config, args.environment_config)
    if args.mode == "preflight":
        connection = connect(settings)
        try:
            result, _, _, _ = preflight(
                connection,
                args.source,
                args.procedure,
                args.approval,
                args.preview_receipt,
                args.patch_id,
            )
        finally:
            connection.close()
        atomic_write_json(args.preflight_receipt, result)
        print(json.dumps({"success": result["success"], "mode": "preflight", "receipt": args.preflight_receipt.as_posix()}))
        return 0

    if args.mode == "verify":
        if not args.commit_receipt.is_file():
            raise SystemExit(f"commit receipt does not exist: {args.commit_receipt}")
        result = verify_committed(args, settings)
        atomic_write_json(args.verification_receipt, result)
        print(json.dumps({"success": result["success"], "mode": "verify", "receipt": args.verification_receipt.as_posix()}))
        return 0 if result["success"] else 2

    try:
        result = commit_replacement(args, settings)
    except PostCommitVerificationError as error:
        atomic_write_json(args.commit_receipt, error.receipt)
        raise
    except Exception as error:
        failure = {
            "schema_version": "udb.institutional-evaluation.production-replacement-commit-failure.v1",
            "evidence_id": "IE-20260831-1150626-TVEDB-CYCLE2-01",
            "failed_at": now_iso(),
            "environment": "Production",
            "patch_id": args.patch_id,
            "error_type": type(error).__name__,
            "error": str(error),
            "transaction_outcome": "not_confirmed",
            "post_commit_verification_status": "not_started",
            "persistent_production_side_effects": "unknown",
            "connection_secret_recorded": False,
            "requires_new_connection_state_audit": True,
            "success": False,
        }
        atomic_write_json(args.commit_receipt, failure)
        raise
    atomic_write_json(args.commit_receipt, result)
    print(json.dumps({"success": result["success"], "mode": "commit", "receipt": args.commit_receipt.as_posix()}))
    return 0 if result["success"] else 2


if __name__ == "__main__":
    raise SystemExit(main())
