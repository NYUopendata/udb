#!/usr/bin/env python3
"""Independent, read-only school fees acceptance oracle."""
from __future__ import annotations

import argparse
from datetime import datetime
import hashlib
import json
import os
from pathlib import Path
import re
import subprocess
import sys

import openpyxl

sys.path.insert(0, str(Path(__file__).resolve().parent))
from acceptance_db.current_university import select_source_universities

BUSINESS = ("YEAR", "DATA_SOURCE", "UNIVERSITY_KEY", "ISCED_ID", "DEPARTMENT_NAME", "SYSTEM_ID",
            "SCHOOL_FEES", "MISCELLANEOUS_FEES", "REMARK")
COLUMNS = ("RPT_SEQ", "CHARGES_STANDARDS_KEY", "CHARGES_STANDARDS_SERIAL_KEY", *BUSINESS,
           "HAVE_DATA", "ACTIVE", "TRX_DATE", "TRX_USER_KEY", "TRX_USER_SERIAL_KEY")
LENGTHS = dict(zip(BUSINESS, (12, 12, 12, 12, 100, 12, 100, 100, 450))) | {
    "CHARGES_STANDARDS_KEY": 12, "HAVE_DATA": 1, "ACTIVE": 1, "TRX_DATE": 19, "TRX_USER_KEY": 12}
UNICODE_COLUMNS = {"CHARGES_STANDARDS_KEY", "HAVE_DATA", "ACTIVE", "TRX_DATE", "TRX_USER_KEY"}


def text(value):
    return "" if value is None else str(value).strip()


def project_rows(headers, rows, source_path, universities, systems, *, source_row_ledger=None, source_start_row=2):
    """Return nine business columns from raw cells and reference snapshots."""
    required = {"學年度", "學校代碼", "學系代碼", "學系名稱", "學費收費基準", "雜費收費基準"}
    if not required <= set(headers) or not {"學制代碼", "學制名稱"} & set(headers):
        raise ValueError("Missing required header")
    university_index = {}
    for ref in universities:
        if ref["ID"] in university_index and university_index[ref["ID"]] != ref["K"]:
            raise ValueError("Ambiguous university reference")
        university_index[ref["ID"]] = ref["K"]
    source = ""
    for token, code in (("高教", "HEDB"), ("技專", "TVEDB"), ("統計處", "STAT")):
        if token in str(source_path):
            source = code
    result, seen = [], {}
    for source_row, raw in enumerate(rows, source_start_row):
        cells = [text(value) for value in raw]
        values = dict(zip(headers, cells))
        system = ""
        for header, value in zip(headers, cells):
            field = {"學制代碼": "SCHOOL_SYSTEM", "學制名稱": "SYSTEM_NAME"}.get(header)
            if field:
                matches = [ref["SYSTEM_DET_KEY"] for ref in systems if text(ref[field]) == value]
                if len(matches) > 1:
                    raise ValueError("Ambiguous system reference; acceptance cannot assert deterministic first row")
                system = matches[0] if matches else ""
        university = university_index.get(values["學校代碼"].rjust(4, "0"), "")
        grain = (values["學年度"], university, values["學系代碼"], values["學系名稱"], system)
        if grain in seen:
            if source_row_ledger is not None:
                ordinal, first_source_row = seen[grain]
                source_row_ledger.append(dict(sourceRow=source_row, disposition="duplicate-first-wins", targetOrdinal=ordinal, firstSourceRow=first_source_row, rawValues=list(raw)))
            continue
        seen[grain] = (len(result) + 1, source_row)
        if source_row_ledger is not None:
            source_row_ledger.append(dict(sourceRow=source_row, disposition="included", targetOrdinal=len(result) + 1, rawValues=list(raw)))
        year = values["學年度"]
        if not re.fullmatch(r"[+-]?[0-9]+", year) or not -(2**31) <= int(year) < 2**31:
            raise ValueError("Invalid Int32 year")
        result.append(dict(zip(BUSINESS, (str(int(year)), source, university, values["學系代碼"],
            values["學系名稱"], system, values["學費收費基準"], values["雜費收費基準"], values.get("備註", "")))))
    return [{field: value.replace("\u00a0", " ") for field, value in row.items()} for row in result]


def project_rows_with_ledger(headers, rows, source_path, universities, systems, source_start_row=2):
    """Account for every raw Excel row, including duplicate values not written."""
    ledger = []
    projected = project_rows(headers, rows, source_path, universities, systems,
                             source_row_ledger=ledger, source_start_row=source_start_row)
    return {"rows": projected, "sourceRowLedger": ledger}


def read_source(source, normalized, manifest):
    """Verify hashes, physical cell types and exact normalized parity."""
    source, normalized, manifest = map(Path, (source, normalized, manifest))
    metadata = json.loads(manifest.read_text())
    if Path(metadata["sourcePath"]).resolve() != source.resolve():
        raise ValueError("source path mismatch")
    for path, key, label in ((source, "sourceSha256", "source"), (normalized, "outputSha256", "normalized")):
        if hashlib.sha256(path.read_bytes()).hexdigest() != metadata[key]:
            raise ValueError(f"{label} hash mismatch")
    books = [openpyxl.load_workbook(path, data_only=False) for path in (source, normalized)]
    try:
        raw_sheet = books[0][metadata["sourceSheet"]] if "sourceSheet" in metadata else books[0].worksheets[0]
        matrices = []
        for sheet in (raw_sheet, books[1].worksheets[0]):
            matrix = []
            for index, cells in enumerate(sheet.iter_rows()):
                values = [text(cell.value) for cell in cells]
                if index and not any(values):
                    kind = "physical" if all(cell.value is None and cell.data_type == "n" for cell in cells) else "text"
                    raise ValueError(f"{kind} blank data row cannot prove normalization type parity")
                if any(cell.data_type == "f" for cell in cells):
                    raise ValueError("formula cell cannot prove cached-value parity")
                matrix.append(values)
            matrices.append(matrix)
        if matrices[0] != matrices[1]:
            raise ValueError("raw/normalized parity mismatch")
        if not matrices[0]:
            raise ValueError("Empty source")
        return {"headers": matrices[0][0], "rows": matrices[0][1:]}
    finally:
        for book in books:
            book.close()


def verify_schema(columns, identity, collation, *, expected_profile):
    """Check all seventeen columns and independent identity metadata."""
    errors = []
    if [column["name"] for column in columns] != list(COLUMNS):
        errors.append("column-order")
    for index, column in enumerate(columns):
        name = column["name"]
        if name not in COLUMNS:
            errors.append(f"column:{name}")
            continue
        expected = {"name": name, "ordinal": COLUMNS.index(name) + 1,
                    "type": "nvarchar" if name in UNICODE_COLUMNS else "varchar" if name in LENGTHS else "int",
                    "max_length": LENGTHS.get(name, 4) * (2 if name in UNICODE_COLUMNS else 1), "nullable": name == "REMARK",
                    "collation": expected_profile["collation"]["name"] if name in LENGTHS else None}
        if any(column.get(key) != value for key, value in expected.items()):
            errors.append(f"column:{name}")
    if identity != expected_profile["identity"]:
        errors.append("identity-metadata")
    if collation != expected_profile["collation"]:
        errors.append("collation")
    return errors


def verify_batch(expected, actual, sequence_before, sequence_after, started, finished, *, expected_identity):
    """Compare business and technical columns against one process window."""
    errors = []
    if len(expected) != len(actual):
        errors.append("row-count")
    if sequence_after - sequence_before != len(expected):
        errors.append("sequence-delta")
    start, end = (datetime.strptime(value, "%Y/%m/%d %H:%M:%S") for value in (started, finished))
    dates, identities = set(), set()
    for index, (wanted, row) in enumerate(zip(expected, actual)):
        # JSON preserves these codepoints; the approved existing CP950 columns do not.
        stored = {field: value.replace("\uf9e4", "理").replace("\uf969", "數") for field, value in wanted.items()}
        full = {**stored, "CHARGES_STANDARDS_KEY": f"{sequence_before + index + 1:012X}",
                "CHARGES_STANDARDS_SERIAL_KEY": 1, "HAVE_DATA": "Y", "ACTIVE": "N",
                "TRX_USER_KEY": "Robot", "TRX_USER_SERIAL_KEY": 1}
        if set(row) != set(COLUMNS):
            errors.append(f"row[{index}].columns")
        for field, value in full.items():
            if row.get(field) != value:
                errors.append(f"row[{index}].{field}")
        identity = row.get("RPT_SEQ")
        seed, increment = expected_identity["seed"], expected_identity["increment"]
        if type(identity) is not int or increment <= 0 or identity < seed or (identity - seed) % increment or identity in identities:
            errors.append(f"row[{index}].RPT_SEQ")
        identities.add(identity)
        stamp = row.get("TRX_DATE", "")
        try:
            parsed = datetime.strptime(stamp, "%Y/%m/%d %H:%M:%S")
            if len(stamp) != 19 or not start <= parsed <= end:
                raise ValueError("outside process window")
        except (ValueError, TypeError):
            errors.append(f"row[{index}].TRX_DATE")
        dates.add(stamp)
    if len(dates) > 1:
        errors.append("batch-clock")
    return errors


def verify_rollback(before, after, sequence_before, sequence_after):
    """Compare all existing rows and sequence without masking identity gaps."""
    return (["rows-changed"] if before != after else []) + (["sequence-changed"] if sequence_before != sequence_after else [])


def verify_process(receipt):
    """Require actual process logs, outcomes and bound snapshot evidence."""
    required = {"kind", "profile", "round", "argv", "exit", "started", "finished",
                "stdout", "stderr", "outcome", "before", "after"}
    if not required <= set(receipt):
        return ["missing-process-evidence"]
    errors, loaded = [], {}
    for name in ("stdout", "stderr", "outcome", "before", "after"):
        try:
            loaded[name] = load_artifact(receipt[name], name, parse=name not in ("stdout", "stderr"))
        except (ValueError, OSError, KeyError, TypeError):
            errors.append(f"{name}-hash")
    if errors:
        return errors
    try:
        if json.loads(loaded["stdout"]) != loaded["outcome"]:
            errors.append("outcome-stdout-mismatch")
    except (ValueError, TypeError):
        errors.append("outcome-stdout-mismatch")
    outcome = loaded["outcome"]
    if not isinstance(outcome, dict):
        return errors + ["outcome-shape"]
    for name in ("before", "after"):
        errors.extend(snapshot_errors(loaded[name], name))
    argv = receipt["argv"]
    if not isinstance(argv, list) or not all(isinstance(part, str) for part in argv) or any(
        re.search(r"(?i)(password\s*=|pwd\s*=|connection.?string|SQLCMDPASSWORD)", part) for part in argv):
        errors.append("unsafe-argv")
    elif "school-fees-charges-standards" not in argv or "import" not in argv:
        errors.append("process-command")
    elif argv.count("--target") != 1 or option(argv, "--target") != ("json" if receipt["kind"] == "json" else "mssql"):
        errors.append("process-target")
    stages = [row.get("stage") for row in outcome.get("stageTraces", []) if isinstance(row, dict)]
    prefix = ["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite"]
    failed = receipt["kind"] == "failure"
    if type(receipt["exit"]) is not int or receipt["exit"] != (2 if failed else 0):
        errors.append("process-exit")
    if failed:
        if outcome.get("success") is not False or stages != prefix:
            errors.append("failure-stage-order")
        constraint = receipt.get("constraint", "")
        if not re.fullmatch(r"CK_ACCEPTANCE_[A-Za-z0-9_]+", constraint) or not any(
            issue.get("code") == "UnexpectedImportError" and re.search(
                r"(?<![A-Za-z0-9_])" + re.escape(constraint) + r"(?![A-Za-z0-9_])", issue.get("message", ""))
            for issue in outcome.get("issues", []) if isinstance(issue, dict)):
            errors.append("failure-constraint")
    elif outcome.get("success") is not True or stages != prefix + ["Commit", "ProjectResult"]:
        errors.append("success-stage-order")
    # Time validation belongs to the receipt, not to claimed PASS metadata.
    if receipt.get("timezone") != "Asia/Taipei":
        errors.append("process-timezone")
    try:
        start, end = [datetime.strptime(receipt[key], "%Y/%m/%d %H:%M:%S") for key in ("started", "finished")]
        if start > end or any(len(receipt[key]) != 19 for key in ("started", "finished")):
            raise ValueError("invalid window")
    except (ValueError, TypeError):
        errors.append("process-time-window")
    return errors


def load_artifact(reference, label, *, parse=True):
    raw = Path(reference["path"]).read_bytes()
    if hashlib.sha256(raw).hexdigest() != reference["sha256"]:
        raise ValueError(f"{label}-hash")
    return json.loads(raw) if parse else raw.decode("utf-8")


def snapshot_errors(snapshot, label):
    if not isinstance(snapshot, dict) or set(snapshot) != {"rows", "sequence"} or type(snapshot["sequence"]) is not int or not isinstance(snapshot["rows"], list):
        return [f"{label}-snapshot-shape"]
    identities = []
    for row in snapshot["rows"]:
        if not isinstance(row, dict) or set(row) != set(COLUMNS):
            return [f"{label}-snapshot-shape"]
        for field, value in row.items():
            expected = str if field in LENGTHS else int
            if value is None and field == "REMARK":
                continue
            if type(value) is not expected:
                return [f"{label}-snapshot-shape"]
        identities.append(row["RPT_SEQ"])
    return [f"{label}-duplicate-identity"] if len(set(identities)) != len(identities) else []


def verify_replay(profiles, receipts, *, expected_profile):
    """Verify complete ordered replay and rollback/retry evidence."""
    errors, rounds, json_profiles = [], {name: [] for name in profiles}, set()
    previous, previous_end, failed_profile, failure_count = None, None, None, 0
    for receipt in receipts:
        process_errors = verify_process(receipt)
        if process_errors:
            errors.extend(process_errors)
            continue
        before = load_artifact(receipt["before"], "before")
        after = load_artifact(receipt["after"], "after")
        start = datetime.strptime(receipt["started"], "%Y/%m/%d %H:%M:%S")
        end = datetime.strptime(receipt["finished"], "%Y/%m/%d %H:%M:%S")
        if previous is not None and previous != before:
            errors.append("snapshot-chain")
        if previous_end is not None and start < previous_end:
            errors.append("process-time-chain")
        previous, previous_end = after, end
        profile, kind = receipt["profile"], receipt["kind"]
        if profile not in profiles:
            errors.append("unknown-profile")
            continue
        if failed_profile is not None and (kind != "retry" or profile != failed_profile):
            errors.append("failure-retry")
        before_index = {row["RPT_SEQ"]: row for row in before["rows"]}
        after_index = {row["RPT_SEQ"]: row for row in after["rows"]}
        if any(after_index.get(key) != value for key, value in before_index.items()):
            errors.append("existing-row-changed")
        if kind == "json":
            json_profiles.add(profile)
            if before != after:
                errors.append("json-database-side-effect")
            if "json_artifact" not in receipt:
                errors.append("json-artifact-missing")
            else:
                try:
                    plan = load_artifact(receipt["json_artifact"], "json-artifact")
                except (ValueError, OSError, KeyError, TypeError):
                    errors.append("json-artifact-hash")
                else:
                    try:
                        if verify_json(profiles[profile], decode_write_plan(plan), receipt["started"], receipt["finished"]):
                            errors.append("json-artifact-parity")
                    except (ValueError, KeyError, TypeError):
                        errors.append("json-artifact-parity")
        elif kind == "failure":
            failure_count += 1
            failed_profile = profile
            errors.extend(verify_rollback(before["rows"], after["rows"], before["sequence"], after["sequence"]))
        elif kind in ("sql", "retry"):
            if kind == "sql":
                rounds[profile].append(receipt["round"])
            elif failed_profile != profile:
                errors.append("failure-retry")
            else:
                failed_profile = None
            inserted = [row for row in after["rows"] if row["RPT_SEQ"] not in before_index]
            inserted.sort(key=lambda row: row["RPT_SEQ"])
            if verify_batch(profiles[profile], inserted, before["sequence"], after["sequence"],
                            receipt["started"], receipt["finished"], expected_identity=expected_profile["identity"]):
                errors.append("source-parity")
        else:
            errors.append("unknown-run-kind")
    if any(numbers != [1, 2] for numbers in rounds.values()) or json_profiles != set(profiles):
        errors.append("profile-rounds")
    if failed_profile is not None or not failure_count:
        errors.append("failure-retry")
    return list(dict.fromkeys(errors))


def verify_json(expected, artifact, started, finished):
    """Compare JSON full projection independently of SQL and source oracle."""
    actual = artifact.get("rows", [])
    errors = []
    if len(actual) != len(expected):
        errors.append("row-count")
    dates = set()
    start, end = [datetime.strptime(value, "%Y/%m/%d %H:%M:%S") for value in (started, finished)]
    for index, (wanted, row) in enumerate(zip(expected, actual)):
        full = {**wanted, "RPT_SEQ": index, "CHARGES_STANDARDS_KEY": "", "CHARGES_STANDARDS_SERIAL_KEY": 1,
                "HAVE_DATA": "Y", "ACTIVE": "N", "TRX_USER_KEY": "Robot", "TRX_USER_SERIAL_KEY": 1}
        if set(row) != set(COLUMNS):
            errors.append(f"row[{index}].columns")
        for field, value in full.items():
            if row.get(field) != value:
                errors.append(f"row[{index}].{field}")
        stamp = row.get("TRX_DATE", "")
        try:
            if len(stamp) != 19 or not start <= datetime.strptime(stamp, "%Y/%m/%d %H:%M:%S") <= end:
                raise ValueError("clock")
        except (ValueError, TypeError):
            errors.append(f"row[{index}].TRX_DATE")
        dates.add(stamp)
    if len(dates) > 1:
        errors.append("batch-clock")
    return errors


def decode_write_plan(artifact):
    """Decode the actual camelCase CLI artifact, never create expected rows."""
    if artifact.get("schema") != "ipweb.school.fees-charges-standards.v1":
        raise ValueError("artifact schema")
    plan, persistence = artifact.get("writePlan", {}), artifact.get("persistence", {})
    rows = plan.get("rows")
    if not isinstance(rows, list) or plan.get("tableName") != TABLE or plan.get("dryRun") is not True:
        raise ValueError("artifact writePlan")
    if persistence.get("provider") != "json" or persistence.get("preparedRowCount") != len(rows) or persistence.get("committedRowCount") != 0 or persistence.get("hasDatabaseSideEffects") is not False:
        raise ValueError("artifact persistence")
    names = {}
    for name in COLUMNS:
        first, *rest = name.lower().split("_")
        names[first + "".join(word.title() for word in rest)] = name
    result = []
    for row in rows:
        if not isinstance(row, dict) or set(row) != set(names):
            raise ValueError("artifact columns")
        result.append({names[key]: value for key, value in row.items()})
    return {"rows": result}


def select_references(snapshot):
    """Select the independent shared source/active/nonold university oracle."""
    return select_source_universities(snapshot["universities"])


def verify_manifest(manifest, live):
    """Bind source, process chain, actual schema and live final state."""
    errors, expected, definitions = [], {}, {}
    try:
        profile = manifest["expectedProfile"]
        errors.extend(verify_schema(live["columns"], live["identity"][0], live["collation"][0], expected_profile=profile))
        if live["primary_key"] != [{"name": "RPT_SEQ", "ordinal": 1}]:
            errors.append("primary-key")
        references = select_references(live)
        for definition in manifest["profiles"]:
            name = definition["id"]
            if name in definitions:
                raise ValueError("duplicate profile")
            definitions[name] = definition
            source = read_source(definition["source"], definition["normalized"], definition["manifest"])
            expected[name] = project_rows(source["headers"], source["rows"], definition["source"], references, live["systems"])
        if not expected or not manifest["receipts"]:
            raise ValueError("empty evidence")
        for receipt in manifest["receipts"]:
            definition = definitions[receipt["profile"]]
            argv = receipt["argv"]
            if not same_path(option(argv, "--file"), definition["normalized"]) or not same_path(option(argv, "--manifest"), definition["manifest"]):
                errors.append("process-source-binding")
            if receipt["kind"] == "json":
                if "json_artifact" in receipt and not same_path(option(argv, "--output"), receipt["json_artifact"]["path"]):
                    errors.append("process-output-binding")
                if "json_artifact" in receipt:
                    raw_plan = load_artifact(receipt["json_artifact"], "json-artifact")
                    if not same_path(raw_plan.get("persistence", {}).get("artifactPath"), receipt["json_artifact"]["path"]):
                        errors.append("artifact-path-binding")
        errors.extend(verify_replay(expected, manifest["receipts"], expected_profile=profile))
        final = load_artifact(manifest["receipts"][-1]["after"], "after")
        if live["sequence"] != [{"ID": "SEQ_RPT", "NOW_VALUE": final["sequence"]}] or live["rows"] != final["rows"]:
            errors.append("live-final-state")
    except (ValueError, KeyError, IndexError, TypeError, OSError):
        errors.append("manifest-evidence-invalid")
    return list(dict.fromkeys(errors))


def option(argv, name):
    if argv.count(name) != 1:
        return None
    index = argv.index(name) + 1
    return argv[index] if index < len(argv) else None


def same_path(left, right):
    return isinstance(left, str) and isinstance(right, str) and Path(left).resolve() == Path(right).resolve()


def read_database(container, host_port, database, environment, runner):
    """Guard the local transport before executing fixed read-only queries."""
    if environment.get("DOCKER_HOST", "unix:///var/run/docker.sock") != "unix:///var/run/docker.sock" or any(
        environment.get(name) for name in ("DOCKER_CONTEXT", "DOCKER_TLS_VERIFY", "DOCKER_CERT_PATH")):
        return {"errors": ["nonlocal-docker"]}
    if not re.fullmatch(r"udb-acceptance-[a-zA-Z0-9_-]+", container) or not re.fullmatch(r"IPWEB_[A-Z0-9_]+", database):
        return {"errors": ["invalid-target"]}
    prefix = ["docker", "--host", "unix:///var/run/docker.sock"]
    try:
        result = runner(prefix + ["inspect", container], env=environment, capture_output=True, text=True, timeout=30)
        if result.returncode:
            return {"errors": ["container-inspect-failed"]}
        inspect = json.loads(result.stdout)[0]
        errors = guard_endpoint(inspect, host_port, database)
        if errors:
            return {"errors": errors}
    except (ValueError, IndexError, KeyError, OSError, subprocess.TimeoutExpired):
        return {"errors": ["container-inspect-failed"]}
    def query(sql):
        argv = prefix + ["exec", "--env", "SQLCMDPASSWORD", container, "/opt/mssql-tools18/bin/sqlcmd",
            "-S", "tcp:127.0.0.1,1433", "-U", "sa", "-d", database, "-C", "-b", "-y", "0", "-w", "65535", "-Q", "SET NOCOUNT ON; SELECT COALESCE((" + sql + "),N'[]') AS json_payload"]
        result = runner(argv, env=environment, capture_output=True, text=True, timeout=60)
        if result.returncode:
            raise ValueError("SQL execution failed")
        return parse_sql_json(result.stdout)
    try:
        endpoint = query("SELECT DB_NAME() AS [database], CONVERT(varchar(128),SERVERPROPERTY('MachineName')) AS machine, CONNECTIONPROPERTY('local_tcp_port') AS port FOR JSON PATH")
        if endpoint != [{"database": database, "machine": inspect["Config"]["Hostname"], "port": 1433}]:
            return {"errors": ["database-endpoint-mismatch"]}
        data = {name: query(sql) for name, sql in READONLY_QUERIES.items()}
        return {"errors": [], "data": data}
    except (ValueError, TypeError, KeyError, OSError, subprocess.TimeoutExpired):
        return {"errors": ["sql-result-invalid"]}


def parse_sql_json(stdout):
    """Parse only a complete JSON stream; never discard unexpected headers."""
    return json.loads(stdout.replace("\r\n", "").replace("\n", ""))


TABLE = "SIRD_SCHOOL_FEES_CHARGES_STANDARDS_STATISTICS"
READONLY_QUERIES = {
    "rows": f"SELECT {','.join(COLUMNS)} FROM dbo.{TABLE} ORDER BY RPT_SEQ FOR JSON PATH, INCLUDE_NULL_VALUES",
    "sequence": "SELECT ID, NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT' FOR JSON PATH",
    "columns": f"SELECT c.name, c.column_id AS ordinal, t.name AS type, c.max_length, c.is_nullable AS nullable, c.collation_name AS collation FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id WHERE c.object_id=OBJECT_ID('dbo.{TABLE}') ORDER BY c.column_id FOR JSON PATH, INCLUDE_NULL_VALUES",
    "identity": f"SELECT CONVERT(int,seed_value) AS seed, CONVERT(int,increment_value) AS increment FROM sys.identity_columns WHERE object_id=OBJECT_ID('dbo.{TABLE}') FOR JSON PATH",
    "collation": "SELECT CONVERT(varchar(128),DATABASEPROPERTYEX(DB_NAME(),'Collation')) AS name, CONVERT(int,COLLATIONPROPERTY(CONVERT(varchar(128),DATABASEPROPERTYEX(DB_NAME(),'Collation')),'CodePage')) AS codepage FOR JSON PATH",
    "universities": "SELECT RIGHT('00'+CAST(UNIVERSITY_ID AS VARCHAR),4) AS ID, UNIVERSITY_ID AS RAW_ID, UNIVERSITY_KEY AS K, UNIVERSITY_NAME AS NAME, ACTIVE, IS_OLD FROM dbo.SYS_B_UNIVERSITY FOR JSON PATH, INCLUDE_NULL_VALUES",
    "university_states": "SELECT STAT_UNIVERSITY_ID AS ID, UNIVERSITY_STATE AS STATE FROM dbo.OPENDATA_B_SBRD_UNIVERSITY_MTL FOR JSON PATH, INCLUDE_NULL_VALUES",
    "systems": "SELECT SYSTEM_DET_KEY,SCHOOL_SYSTEM,SYSTEM_NAME FROM dbo.SYS_SYSTEM_DET FOR JSON PATH, INCLUDE_NULL_VALUES",
    "primary_key": f"SELECT c.name, ic.key_ordinal AS ordinal FROM sys.indexes i JOIN sys.index_columns ic ON i.object_id=ic.object_id AND i.index_id=ic.index_id JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id WHERE i.object_id=OBJECT_ID('dbo.{TABLE}') AND i.is_primary_key=1 ORDER BY ic.key_ordinal FOR JSON PATH",
}


def guard_endpoint(inspect, host_port, database):
    """Validate local-only container target before any SQL execution."""
    errors = []
    if not inspect.get("Name", "").lstrip("/").startswith("udb-acceptance-"):
        errors.append("container-name")
    if not re.fullmatch(r"IPWEB_[A-Z0-9_]+", database):
        errors.append("database-name")
    ports = inspect.get("NetworkSettings", {}).get("Ports", {}).get("1433/tcp", []) or []
    if len(ports) != 1 or ports[0].get("HostIp") != "127.0.0.1":
        errors.append("non-loopback-binding")
    if len(ports) != 1 or ports[0].get("HostPort") != str(host_port):
        errors.append("host-port")
    return errors


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--container", required=True)
    parser.add_argument("--host-port", required=True, type=int)
    parser.add_argument("--database", required=True)
    parser.add_argument("--run-manifest", required=True)
    parser.add_argument("--output", required=True)
    args = parser.parse_args(argv)
    output = Path(args.output)
    if os.path.lexists(output):
        print("output-exists", file=sys.stderr)
        return 2
    if not os.environ.get("SQLCMDPASSWORD"):
        print("missing-sqlcmd-password", file=sys.stderr)
        return 2
    try:
        manifest_path = Path(args.run_manifest)
        raw = manifest_path.read_bytes()
        manifest = json.loads(raw)
        live = read_database(args.container, args.host_port, args.database, dict(os.environ), subprocess.run)
        errors = live["errors"]
        if not errors:
            errors = verify_manifest(manifest, live["data"])
        report = {"status": "FAIL" if errors else "PASS", "errors": errors,
                  "runManifestSha256": hashlib.sha256(raw).hexdigest(),
                  "expectedProfileSha256": hashlib.sha256(json.dumps(manifest.get("expectedProfile"), sort_keys=True).encode()).hexdigest(),
                  "formalSchemaMetadata": "NOT_VERIFIED", "referenceMode": manifest.get("referenceMode", "unspecified"),
                  "database": args.database, "container": args.container, "hostPort": args.host_port}
        output.parent.mkdir(parents=True, exist_ok=True)
        with output.open("x", encoding="utf-8") as stream:
            json.dump(report, stream, ensure_ascii=False, indent=2)
        print(json.dumps(report, ensure_ascii=False))
        return 2 if errors else 0
    except (ValueError, TypeError, KeyError, IndexError, OSError):
        # Never echo SQL/client diagnostics or credentials from untrusted evidence.
        print("acceptance-evidence-invalid", file=sys.stderr)
        return 2


if __name__ == "__main__":
    raise SystemExit(main())
