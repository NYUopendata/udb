"""Independent source and evidence rules for the school-fees acceptance oracle."""
import hashlib
import importlib.util
import json
from pathlib import Path
import sys

import openpyxl
import pytest

PATH = Path(__file__).resolve().parents[2] / "tools/acceptance/verify_school_fees_mssql_acceptance.py"
SPEC = importlib.util.spec_from_file_location("school_fees_acceptance", PATH)
oracle = importlib.util.module_from_spec(SPEC)
sys.modules[SPEC.name] = oracle
SPEC.loader.exec_module(oracle)

HEADERS = ["學年度", "學校代碼", "學系代碼", "學系名稱", "學制代碼", "學費收費基準", "雜費收費基準", "備註"]
ROW = ["114", "1R03", "001", "藝術", "RB1", "20075~26340", "NULL", ""]
UNIVERSITIES = [{"ID": "1R03", "K": "UNI-1R03"}]
SYSTEMS = [{"SYSTEM_DET_KEY": "S1", "SCHOOL_SYSTEM": "RB1", "SYSTEM_NAME": "學士"},
           {"SYSTEM_DET_KEY": "S2", "SCHOOL_SYSTEM": "RB2", "SYSTEM_NAME": "碩士"}]
EXPECTED = dict(YEAR="114", DATA_SOURCE="HEDB", UNIVERSITY_KEY="UNI-1R03", ISCED_ID="001",
                DEPARTMENT_NAME="藝術", SYSTEM_ID="S1", SCHOOL_FEES="20075~26340",
                MISCELLANEOUS_FEES="NULL", REMARK="")
PROFILE = {"identity": {"seed": 101, "increment": 3},
           "collation": {"name": "Chinese_Taiwan_Stroke_CI_AS", "codepage": 950}}


def project(rows=None, headers=None, path="/高教/unknown.xlsx", universities=None):
    return oracle.project_rows(headers or HEADERS, rows or [ROW], path,
                               UNIVERSITIES if universities is None else universities, SYSTEMS)


def test_source_parent_token_and_fee_text_are_preserved():
    assert project() == [EXPECTED]


@pytest.mark.parametrize("index,column", [(3, "DEPARTMENT_NAME"), (5, "SCHOOL_FEES"), (7, "REMARK")])
def test_target_nbsp_is_space_without_other_character_changes(index, column):
    raw = ROW.copy()
    raw[index] = "甲\u00a0乙？?"
    assert project(rows=[raw])[0][column] == "甲 乙？?"
    assert raw[index] == "甲\u00a0乙？?"


def test_nbsp_mapping_does_not_change_raw_grain_deduplication():
    first, second = ROW.copy(), ROW.copy()
    first[3], second[3] = "甲\u00a0乙", "甲 乙"
    rows = project(rows=[first, second])
    assert len(rows) == 2
    assert [row["DEPARTMENT_NAME"] for row in rows] == ["甲 乙", "甲 乙"]


def test_source_classification_last_match_wins():
    assert project(path="/高教/技專/統計處/unknown.xlsx") == [{**EXPECTED, "DATA_SOURCE": "STAT"}]


def test_missing_university_remains_empty():
    assert project(universities=[]) == [{**EXPECTED, "UNIVERSITY_KEY": ""}]


def test_duplicate_resolved_grain_first_wins():
    changed = [*ROW[:5], "999", *ROW[6:]]
    assert project([ROW, changed]) == [EXPECTED]


def test_raw_year_grain_precedes_int_conversion():
    assert project([ROW, ["0114", *ROW[1:]]]) == [EXPECTED, EXPECTED]


def test_header_order_last_system_assignment_wins():
    assert project([ROW + ["碩士"]], HEADERS + ["學制名稱"]) == [{**EXPECTED, "SYSTEM_ID": "S2"}]


def test_invalid_year_is_not_silently_skipped():
    with pytest.raises(ValueError, match="year"):
        project([["invalid", *ROW[1:]]])


def test_int32_overflow_is_rejected():
    with pytest.raises(ValueError, match="year"):
        project([["2147483648", *ROW[1:]]])


def test_missing_required_header_is_rejected():
    with pytest.raises(ValueError, match="header"):
        project([ROW[1:]], HEADERS[1:])


def source_files(tmp_path):
    source = tmp_path / "source.xlsx"
    normalized = tmp_path / "normalized.xlsx"
    for path in (source, normalized):
        book = openpyxl.Workbook()
        sheet = book.active
        sheet.append(HEADERS)
        sheet.append(ROW)
        book.save(path)
    manifest = tmp_path / "manifest.json"
    payload = {"sourcePath": str(source), "sourceSha256": hashlib.sha256(source.read_bytes()).hexdigest(),
               "outputSha256": hashlib.sha256(normalized.read_bytes()).hexdigest()}
    manifest.write_text(json.dumps(payload))
    return source, normalized, manifest


def test_source_reader_returns_independent_raw_cells(tmp_path):
    assert oracle.read_source(*source_files(tmp_path)) == {"headers": HEADERS, "rows": [ROW]}


def test_raw_hash_tamper_rejected_even_when_normalized_unchanged(tmp_path):
    source, normalized, manifest = source_files(tmp_path)
    source.write_bytes(source.read_bytes() + b"tamper")
    with pytest.raises(ValueError, match="source.*hash"):
        oracle.read_source(source, normalized, manifest)


def test_normalized_hash_tamper_is_rejected(tmp_path):
    source, normalized, manifest = source_files(tmp_path)
    normalized.write_bytes(normalized.read_bytes() + b"tamper")
    with pytest.raises(ValueError, match="normalized.*hash"):
        oracle.read_source(source, normalized, manifest)


def test_normalized_value_drift_rejected_despite_matching_hash(tmp_path):
    source, normalized, manifest = source_files(tmp_path)
    book = openpyxl.load_workbook(normalized)
    book.active["F2"] = "20075"
    book.save(normalized)
    payload = json.loads(manifest.read_text())
    payload["outputSha256"] = hashlib.sha256(normalized.read_bytes()).hexdigest()
    manifest.write_text(json.dumps(payload))
    with pytest.raises(ValueError, match="parity"):
        oracle.read_source(source, normalized, manifest)


@pytest.mark.parametrize("blank", [None, "", " "])
def test_blank_data_rows_fail_closed_before_normalization_claim(tmp_path, blank):
    source, normalized, manifest = source_files(tmp_path)
    book = openpyxl.load_workbook(source)
    book.active.append([blank] * len(HEADERS))
    book.active.append(ROW)
    book.save(source)
    payload = json.loads(manifest.read_text())
    payload["sourceSha256"] = hashlib.sha256(source.read_bytes()).hexdigest()
    manifest.write_text(json.dumps(payload))
    with pytest.raises(ValueError, match="blank"):
        oracle.read_source(source, normalized, manifest)


def schema_columns():
    text_lengths = {"CHARGES_STANDARDS_KEY": 12, "YEAR": 12, "DATA_SOURCE": 12,
                    "UNIVERSITY_KEY": 12, "ISCED_ID": 12, "DEPARTMENT_NAME": 100,
                    "SYSTEM_ID": 12, "SCHOOL_FEES": 100, "MISCELLANEOUS_FEES": 100,
                    "REMARK": 450, "HAVE_DATA": 1, "ACTIVE": 1, "TRX_DATE": 19, "TRX_USER_KEY": 12}
    names = ["RPT_SEQ", "CHARGES_STANDARDS_KEY", "CHARGES_STANDARDS_SERIAL_KEY", "YEAR", "DATA_SOURCE",
             "UNIVERSITY_KEY", "ISCED_ID", "DEPARTMENT_NAME", "SYSTEM_ID", "SCHOOL_FEES", "MISCELLANEOUS_FEES",
             "REMARK", "HAVE_DATA", "ACTIVE", "TRX_DATE", "TRX_USER_KEY", "TRX_USER_SERIAL_KEY"]
    unicode_names = {"CHARGES_STANDARDS_KEY", "HAVE_DATA", "ACTIVE", "TRX_DATE", "TRX_USER_KEY"}
    return [{"name": name, "ordinal": index + 1,
             "type": "nvarchar" if name in unicode_names else "varchar" if name in text_lengths else "int",
             "max_length": text_lengths.get(name, 4) * (2 if name in unicode_names else 1),
             "nullable": name == "REMARK",
             "collation": PROFILE["collation"]["name"] if name in text_lengths else None} for index, name in enumerate(names)]


def test_schema_accepts_full_ordered_projection_and_independent_identity():
    assert oracle.verify_schema(schema_columns(), {"seed": 101, "increment": 3},
                                PROFILE["collation"], expected_profile=PROFILE) == []


def test_schema_rejects_column_order_drift():
    columns = schema_columns()
    columns[0], columns[1] = columns[1], columns[0]
    assert "column-order" in oracle.verify_schema(columns, {"seed": 101, "increment": 3},
                                                 PROFILE["collation"], expected_profile=PROFILE)


def actual_row():
    return {**EXPECTED, "RPT_SEQ": 104, "CHARGES_STANDARDS_KEY": "000000000001",
            "CHARGES_STANDARDS_SERIAL_KEY": 1, "HAVE_DATA": "Y", "ACTIVE": "N",
            "TRX_DATE": "2026/01/01 12:00:01", "TRX_USER_KEY": "Robot", "TRX_USER_SERIAL_KEY": 1}


def test_batch_identity_is_independent_from_business_sequence():
    assert oracle.verify_batch([EXPECTED], [actual_row()], 0, 1,
                               "2026/01/01 12:00:00", "2026/01/01 12:00:02", expected_identity=PROFILE["identity"]) == []


@pytest.mark.parametrize("source,stored", [("\uf9e4", "理"), ("\uf969", "數")])
def test_sql_accepts_only_verified_compatibility_storage_projection(source, stored):
    expected = {**EXPECTED, "DEPARTMENT_NAME": source}
    actual = {**actual_row(), "DEPARTMENT_NAME": stored}
    args = (0, 1, "2026/01/01 12:00:00", "2026/01/01 12:00:02")
    assert oracle.verify_batch([expected], [actual], *args, expected_identity=PROFILE["identity"]) == []
    actual["DEPARTMENT_NAME"] = "?"
    assert "row[0].DEPARTMENT_NAME" in oracle.verify_batch([expected], [actual], *args, expected_identity=PROFILE["identity"])
    assert expected["DEPARTMENT_NAME"] == source


def test_batch_rejects_text_fee_corruption():
    actual = {**actual_row(), "SCHOOL_FEES": "20075"}
    assert "row[0].SCHOOL_FEES" in oracle.verify_batch([EXPECTED], [actual], 0, 1,
                                                       "2026/01/01 12:00:00", "2026/01/01 12:00:02", expected_identity=PROFILE["identity"])


def test_batch_rejects_timestamp_outside_process_window():
    assert "row[0].TRX_DATE" in oracle.verify_batch([EXPECTED], [actual_row()], 0, 1,
                                                   "2026/01/01 13:00:00", "2026/01/01 13:00:02", expected_identity=PROFILE["identity"])


def test_rollback_preserves_all_existing_values():
    before = [actual_row()]
    assert oracle.verify_rollback(before, before, 1, 1) == []


def test_rollback_detects_existing_row_pollution():
    assert "rows-changed" in oracle.verify_rollback([actual_row()], [{**actual_row(), "ACTIVE": "Y"}], 1, 1)


def test_rollback_detects_sequence_leak():
    assert "sequence-changed" in oracle.verify_rollback([], [], 1, 2)


def test_self_asserted_pass_without_process_evidence_is_rejected():
    assert "missing-process-evidence" in oracle.verify_process({"status": "PASS"})


def test_endpoint_rejects_public_port_binding():
    inspect = {"Name": "/udb-acceptance-school", "Config": {"Hostname": "school"},
               "NetworkSettings": {"Ports": {"1433/tcp": [{"HostIp": "0.0.0.0", "HostPort": "14345"}]}}}
    assert "non-loopback-binding" in oracle.guard_endpoint(inspect, 14345, "IPWEB_SCHOOL_ACCEPTANCE")


def artifact(tmp_path, name, value):
    path = tmp_path / name
    path.write_text(value if isinstance(value, str) else json.dumps(value))
    return {"path": str(path), "sha256": hashlib.sha256(path.read_bytes()).hexdigest()}


def process_receipt(tmp_path, kind="sql"):
    failed = kind == "failure"
    stages = ["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite"]
    if not failed:
        stages.extend(["Commit", "ProjectResult"])
    outcome = {"success": not failed, "stageTraces": [{"stage": stage} for stage in stages],
               "issues": [{"code": "UnexpectedImportError", "message": "CHECK constraint CK_ACCEPTANCE_probe conflict"}] if failed else []}
    before = {"rows": [], "sequence": 0}
    after = before if failed else {"rows": [actual_row()], "sequence": 1}
    return {"kind": kind, "profile": "hedb", "round": 1, "timezone": "Asia/Taipei",
            "argv": ["dotnet", "ipweb-import.dll", "school-fees-charges-standards", "import", "--target", "mssql"],
            "exit": 2 if failed else 0, "started": "2026/01/01 12:00:00", "finished": "2026/01/01 12:00:02",
            "constraint": "CK_ACCEPTANCE_probe" if failed else None,
            **{name: artifact(tmp_path, f"{name}.json", value) for name, value in {
                "stdout": json.dumps(outcome), "stderr": "", "outcome": outcome, "before": before, "after": after}.items()}}


def rewrite_artifact(receipt, name, mutate):
    path = Path(receipt[name]["path"])
    value = json.loads(path.read_text())
    mutate(value)
    path.write_text(json.dumps(value))
    receipt[name]["sha256"] = hashlib.sha256(path.read_bytes()).hexdigest()


def rewrite_outcome(receipt, mutate):
    rewrite_artifact(receipt, "outcome", mutate)
    text = Path(receipt["outcome"]["path"]).read_text()
    Path(receipt["stdout"]["path"]).write_text(text)
    receipt["stdout"]["sha256"] = hashlib.sha256(text.encode()).hexdigest()


def test_process_valid_receipt(tmp_path):
    assert oracle.verify_process(process_receipt(tmp_path)) == []


def test_process_stdout_hash_tamper(tmp_path):
    receipt = process_receipt(tmp_path)
    Path(receipt["stdout"]["path"]).write_text("{}")
    assert "stdout-hash" in oracle.verify_process(receipt)


def test_process_outcome_not_equal_stdout(tmp_path):
    receipt = process_receipt(tmp_path)
    rewrite_artifact(receipt, "outcome", lambda value: value.update(success=False))
    assert "outcome-stdout-mismatch" in oracle.verify_process(receipt)


def test_process_missing_snapshot(tmp_path):
    receipt = process_receipt(tmp_path)
    del receipt["before"]
    assert "missing-process-evidence" in oracle.verify_process(receipt)


def test_process_snapshot_hash_tamper(tmp_path):
    receipt = process_receipt(tmp_path)
    Path(receipt["after"]["path"]).write_text("{}")
    assert "after-hash" in oracle.verify_process(receipt)


def test_failure_requires_prepare(tmp_path):
    receipt = process_receipt(tmp_path, "failure")
    rewrite_outcome(receipt, lambda value: value["stageTraces"].pop())
    assert "failure-stage-order" in oracle.verify_process(receipt)


def test_failure_requires_exact_constraint(tmp_path):
    receipt = process_receipt(tmp_path, "failure")
    receipt["constraint"] = "CK_ACCEPTANCE_other"
    assert "failure-constraint" in oracle.verify_process(receipt)


def test_failure_rejects_commit_success(tmp_path):
    receipt = process_receipt(tmp_path, "failure")
    rewrite_outcome(receipt, lambda value: value["stageTraces"].append({"stage": "Commit"}))
    assert "failure-stage-order" in oracle.verify_process(receipt)


def test_failure_requires_exit_two(tmp_path):
    receipt = process_receipt(tmp_path, "failure")
    receipt["exit"] = 124
    assert "process-exit" in oracle.verify_process(receipt)


def test_success_requires_exit_zero(tmp_path):
    receipt = process_receipt(tmp_path)
    receipt["exit"] = 2
    assert "process-exit" in oracle.verify_process(receipt)


def test_process_rejects_duplicate_snapshot_identity(tmp_path):
    receipt = process_receipt(tmp_path)
    rewrite_artifact(receipt, "after", lambda value: value["rows"].append(actual_row()))
    assert "after-duplicate-identity" in oracle.verify_process(receipt)


def test_process_rejects_missing_snapshot_sequence(tmp_path):
    receipt = process_receipt(tmp_path)
    rewrite_artifact(receipt, "before", lambda value: value.pop("sequence"))
    assert "before-snapshot-shape" in oracle.verify_process(receipt)


def test_process_rejects_ambiguous_timezone(tmp_path):
    receipt = process_receipt(tmp_path)
    del receipt["timezone"]
    assert "process-timezone" in oracle.verify_process(receipt)


def test_process_rejects_secret_in_argv(tmp_path):
    receipt = process_receipt(tmp_path)
    receipt["argv"].append("Password=not-a-real-secret")
    assert "unsafe-argv" in oracle.verify_process(receipt)


def test_transport_rejects_remote_socket_before_subprocess():
    calls = []
    result = oracle.read_database("udb-acceptance-school", 14345, "IPWEB_SCHOOL_ACCEPTANCE",
                                  {"DOCKER_HOST": "tcp://remote:2375"}, lambda *args, **kw: calls.append(args))
    assert result["errors"] == ["nonlocal-docker"]
    assert calls == []


def test_transport_inspect_guard_before_sql():
    from subprocess import CompletedProcess
    calls = []
    def runner(argv, **kwargs):
        calls.append(argv)
        return CompletedProcess(argv, 0, json.dumps([{"Name": "/production", "NetworkSettings": {"Ports": {}}}]), "")
    result = oracle.read_database("udb-acceptance-school", 14345, "IPWEB_SCHOOL_ACCEPTANCE", {}, runner)
    assert "container-name" in result["errors"]
    assert len(calls) == 1 and "inspect" in calls[0]


def test_schema_identity_and_collation_come_from_explicit_profile():
    profile = {"identity": {"seed": 7001, "increment": 7},
               "collation": {"name": "Chinese_Taiwan_Stroke_CS_AS", "codepage": 950}}
    columns = schema_columns()
    for column in columns:
        if column["collation"] is not None:
            column["collation"] = profile["collation"]["name"]
    assert oracle.verify_schema(columns, profile["identity"], profile["collation"],
                                expected_profile=profile) == []


def test_batch_identity_uses_explicit_profile_independent_of_sequence():
    row = {**actual_row(), "RPT_SEQ": 7008}
    assert oracle.verify_batch([EXPECTED], [row], 0, 1, "2026/01/01 12:00:00", "2026/01/01 12:00:02",
                               expected_identity={"seed": 7001, "increment": 7}) == []


def replay_receipts(tmp_path):
    receipts, rows, sequence = [], [], 0
    for number, (kind, profile, round_number) in enumerate([
        ("json", "hedb", 0), ("json", "tvedb", 0),
        ("sql", "hedb", 1), ("sql", "tvedb", 1), ("sql", "hedb", 2), ("sql", "tvedb", 2),
        ("failure", "hedb", 3), ("retry", "hedb", 3)]):
        folder = tmp_path / str(number)
        folder.mkdir()
        receipt = process_receipt(folder, kind)
        receipt.update(profile=profile, round=round_number)
        receipt.update(started=f"2026/01/01 12:{number:02}:00", finished=f"2026/01/01 12:{number:02}:02")
        before = {"rows": list(rows), "sequence": sequence}
        if kind in ("sql", "retry"):
            sequence += 1
            rows.append({**actual_row(), "RPT_SEQ": 101 + 3 * sequence,
                         "CHARGES_STANDARDS_KEY": f"{sequence:012X}",
                         "TRX_DATE": f"2026/01/01 12:{number:02}:01",
                         "DATA_SOURCE": "HEDB" if profile == "hedb" else "TVEDB"})
        after = {"rows": list(rows), "sequence": sequence}
        for label, value in (("before", before), ("after", after)):
            receipt[label] = artifact(folder, f"{label}.json", value)
        if kind == "json":
            receipt["argv"][-1] = "json"
            json_row = {**actual_row(), "RPT_SEQ": 0, "CHARGES_STANDARDS_KEY": "",
                        "DATA_SOURCE": "HEDB" if profile == "hedb" else "TVEDB",
                        "TRX_DATE": f"2026/01/01 12:{number:02}:01"}
            value = cli_artifact([json_row])
            value["persistence"]["artifactPath"] = str(folder / "plan.json")
            receipt["json_artifact"] = artifact(folder, "plan.json", value)
        receipts.append(receipt)
    return receipts


def profiles():
    return {"hedb": [EXPECTED], "tvedb": [{**EXPECTED, "DATA_SOURCE": "TVEDB"}]}


def test_replay_requires_each_profile_two_rounds(tmp_path):
    assert oracle.verify_replay(profiles(), replay_receipts(tmp_path), expected_profile=PROFILE) == []


def test_replay_missing_round_is_rejected(tmp_path):
    receipts = replay_receipts(tmp_path)
    receipts.pop(5)
    assert "profile-rounds" in oracle.verify_replay(profiles(), receipts, expected_profile=PROFILE)


def test_replay_broken_snapshot_chain_is_rejected(tmp_path):
    receipts = replay_receipts(tmp_path)
    rewrite_artifact(receipts[3], "before", lambda value: value.update(sequence=999))
    assert "snapshot-chain" in oracle.verify_replay(profiles(), receipts, expected_profile=PROFILE)


def test_replay_existing_row_change_is_rejected(tmp_path):
    receipts = replay_receipts(tmp_path)
    rewrite_artifact(receipts[3], "after", lambda value: value["rows"][0].update(ACTIVE="Y"))
    assert "existing-row-changed" in oracle.verify_replay(profiles(), receipts, expected_profile=PROFILE)


def test_replay_failure_without_retry_is_rejected(tmp_path):
    receipts = replay_receipts(tmp_path)
    receipts.pop()
    assert "failure-retry" in oracle.verify_replay(profiles(), receipts, expected_profile=PROFILE)


def test_replay_database_values_compared_to_raw_expected(tmp_path):
    receipts = replay_receipts(tmp_path)
    rewrite_artifact(receipts[2], "after", lambda value: value["rows"][0].update(SCHOOL_FEES="wrong"))
    assert "source-parity" in oracle.verify_replay(profiles(), receipts, expected_profile=PROFILE)


def test_json_projection_requires_all_seventeen_columns():
    artifact = {"rows": [actual_row()]}
    del artifact["rows"][0]["TRX_USER_KEY"]
    assert "row[0].columns" in oracle.verify_json([EXPECTED], artifact, "2026/01/01 12:00:00", "2026/01/01 12:00:02")


def test_json_projection_uses_plan_placeholders_not_db_identity():
    artifact = {"rows": [{**actual_row(), "RPT_SEQ": 0, "CHARGES_STANDARDS_KEY": ""}]}
    assert oracle.verify_json([EXPECTED], artifact, "2026/01/01 12:00:00", "2026/01/01 12:00:02") == []


def local_transport_runner(calls, endpoint_database="IPWEB_SCHOOL_ACCEPTANCE"):
    from subprocess import CompletedProcess
    def runner(argv, **kwargs):
        calls.append((argv, kwargs))
        if "inspect" in argv:
            value = [{"Name": "/udb-acceptance-school", "Config": {"Hostname": "school"},
                      "NetworkSettings": {"Ports": {"1433/tcp": [{"HostIp": "127.0.0.1", "HostPort": "14345"}]}}}]
        elif len(calls) == 2:
            value = [{"database": endpoint_database, "machine": "school", "port": 1433}]
        else:
            value = []
        return CompletedProcess(argv, 0, json.dumps(value), "")
    return runner


def test_transport_endpoint_mismatch_stops_before_snapshot():
    calls = []
    result = oracle.read_database("udb-acceptance-school", 14345, "IPWEB_SCHOOL_ACCEPTANCE", {},
                                  local_transport_runner(calls, "OtherDatabase"))
    assert result["errors"] == ["database-endpoint-mismatch"]
    assert len(calls) == 2


def test_transport_password_never_in_argv_or_report():
    calls = []
    result = oracle.read_database("udb-acceptance-school", 14345, "IPWEB_SCHOOL_ACCEPTANCE",
                                  {"SQLCMDPASSWORD": "fake-sensitive-value"}, local_transport_runner(calls))
    assert result["errors"] == []
    assert "fake-sensitive-value" not in json.dumps(result)
    assert all("fake-sensitive-value" not in json.dumps(argv) for argv, _ in calls)
    assert all(kwargs["env"]["SQLCMDPASSWORD"] == "fake-sensitive-value" for _, kwargs in calls)


def test_transport_uses_only_fixed_readonly_queries():
    calls = []
    result = oracle.read_database("udb-acceptance-school", 14345, "IPWEB_SCHOOL_ACCEPTANCE", {}, local_transport_runner(calls))
    assert result["errors"] == []
    assert len(calls) > 2
    for argv, _ in calls[1:]:
        query = argv[argv.index("-Q") + 1]
        assert query.removeprefix("SET NOCOUNT ON; ").strip().upper().startswith("SELECT")
        assert not any(token in query.upper() for token in ("INSERT ", "UPDATE ", "DELETE ", "DROP ", "ALTER "))


def test_transport_parse_failure_is_not_valid_snapshot():
    from subprocess import CompletedProcess
    calls = []
    valid = local_transport_runner(calls)
    def runner(argv, **kwargs):
        if len(calls) >= 1:
            return CompletedProcess(argv, 0, "not JSON", "")
        return valid(argv, **kwargs)
    result = oracle.read_database("udb-acceptance-school", 14345, "IPWEB_SCHOOL_ACCEPTANCE", {}, runner)
    assert result["errors"] == ["sql-result-invalid"]


def test_success_requires_actual_seven_stage_trace(tmp_path):
    receipt = process_receipt(tmp_path)
    rewrite_outcome(receipt, lambda value: value["stageTraces"].pop())
    assert "success-stage-order" in oracle.verify_process(receipt)


def test_replay_json_output_artifact_required(tmp_path):
    receipts = replay_receipts(tmp_path)
    del receipts[0]["json_artifact"]
    assert "json-artifact-missing" in oracle.verify_replay(profiles(), receipts, expected_profile=PROFILE)


def test_replay_json_output_hash_required(tmp_path):
    receipts = replay_receipts(tmp_path)
    Path(receipts[0]["json_artifact"]["path"]).write_text("{}")
    assert "json-artifact-hash" in oracle.verify_replay(profiles(), receipts, expected_profile=PROFILE)


def test_replay_json_full_projection_required(tmp_path):
    receipts = replay_receipts(tmp_path)
    rewrite_artifact(receipts[0], "json_artifact", lambda value: value["writePlan"]["rows"][0].pop("active"))
    assert "json-artifact-parity" in oracle.verify_replay(profiles(), receipts, expected_profile=PROFILE)


def test_replay_json_must_not_change_database(tmp_path):
    receipts = replay_receipts(tmp_path)
    rewrite_artifact(receipts[0], "after", lambda value: value.update(sequence=1))
    assert "json-database-side-effect" in oracle.verify_replay(profiles(), receipts, expected_profile=PROFILE)


def test_replay_time_windows_must_not_overlap(tmp_path):
    receipts = replay_receipts(tmp_path)
    receipts[1]["started"] = receipts[0]["started"]
    assert "process-time-chain" in oracle.verify_replay(profiles(), receipts, expected_profile=PROFILE)


def test_replay_time_windows_must_not_reverse(tmp_path):
    receipts = replay_receipts(tmp_path)
    receipts[1].update(started="2026/01/01 11:00:00", finished="2026/01/01 11:00:02")
    assert "process-time-chain" in oracle.verify_replay(profiles(), receipts, expected_profile=PROFILE)


def test_process_end_must_not_precede_start(tmp_path):
    receipt = process_receipt(tmp_path)
    receipt["finished"] = "2026/01/01 11:59:59"
    assert "process-time-window" in oracle.verify_process(receipt)


def test_json_projection_ordinals_are_zero_based_for_every_row():
    rows = [{**actual_row(), "RPT_SEQ": index, "CHARGES_STANDARDS_KEY": ""} for index in range(2)]
    assert oracle.verify_json([EXPECTED, EXPECTED], {"rows": rows},
                              "2026/01/01 12:00:00", "2026/01/01 12:00:02") == []


def cli_artifact(rows):
    def camel(name):
        first, *rest = name.lower().split("_")
        return first + "".join(word.title() for word in rest)
    return {"schema": "ipweb.school.fees-charges-standards.v1",
            "persistence": {"provider": "json", "preparedRowCount": len(rows), "committedRowCount": 0,
                            "hasDatabaseSideEffects": False, "artifactPath": "/example/output.json"},
            "writePlan": {"tableName": "SIRD_SCHOOL_FEES_CHARGES_STANDARDS_STATISTICS", "dryRun": True,
                          "rows": [{camel(key): value for key, value in row.items()} for row in rows]}}


def test_actual_camelcase_artifact_decodes_all_columns():
    rows = [{**actual_row(), "RPT_SEQ": index, "CHARGES_STANDARDS_KEY": ""} for index in range(2)]
    assert oracle.decode_write_plan(cli_artifact(rows)) == {"rows": rows}


def test_actual_artifact_rejects_false_database_side_effect_claim():
    value = cli_artifact([actual_row()])
    value["persistence"]["hasDatabaseSideEffects"] = True
    with pytest.raises(ValueError, match="persistence"):
        oracle.decode_write_plan(value)


def test_actual_artifact_rejects_missing_technical_column():
    value = cli_artifact([actual_row()])
    del value["writePlan"]["rows"][0]["trxUserKey"]
    with pytest.raises(ValueError, match="columns"):
        oracle.decode_write_plan(value)


def test_reference_snapshot_filters_active_nonold_without_presentation_state():
    snapshot = {"universities": [
        {"ID": "0001", "RAW_ID": "1", "K": "valid", "NAME": "A", "ACTIVE": "Y", "IS_OLD": None},
        {"ID": "0002", "RAW_ID": "2", "K": "old", "NAME": "B", "ACTIVE": "Y", "IS_OLD": "Y"},
        {"ID": "0003", "RAW_ID": "3", "K": "inactive", "NAME": "C", "ACTIVE": "N", "IS_OLD": "N"},
        {"ID": "0004", "RAW_ID": "4", "K": "past", "NAME": "D", "ACTIVE": "Y", "IS_OLD": "N"}],
        "university_states": [{"ID": value, "STATE": "CURRENT" if value != "4" else "OLD"} for value in ("1", "2", "3", "4")]}
    assert oracle.select_references(snapshot) == [{"ID": "0001", "K": "valid"}, {"ID": "0004", "K": "past"}]


def test_reference_snapshot_ambiguity_fails_closed():
    snapshot = {"universities": [
        {"ID": "0001", "RAW_ID": "1", "K": key, "NAME": "A", "ACTIVE": "Y", "IS_OLD": "N"} for key in ("a", "b")],
        "university_states": [{"ID": "1", "STATE": "CURRENT"}]}
    with pytest.raises(ValueError, match="Ambiguous"):
        oracle.select_references(snapshot)


def test_fixed_sequence_query_executes_against_repository_column_schema():
    # This checks name binding, not MSSQL dialect/runtime validity; the live gate remains mandatory.
    import re
    import sqlite3
    ddl = (PATH.parents[4] / "Docs/ERD/HEIP_114_PRODUCTION/tables/SYS_SEQ.md").read_text()
    columns = re.findall(r"^\s+\[([A-Z_]+)\]\s+(?:VARCHAR|BIGINT|INT)\b", ddl, flags=re.MULTILINE)
    assert columns
    connection = sqlite3.connect(":memory:")
    try:
        connection.execute("CREATE TABLE SYS_SEQ (" + ",".join('"' + name + '"' for name in columns) + ")")
        query = oracle.READONLY_QUERIES["sequence"].replace("dbo.", "").removesuffix(" FOR JSON PATH")
        assert connection.execute(query).fetchall() == []
    finally:
        connection.close()


def test_reference_same_key_different_name_is_ambiguous():
    snapshot = {"universities": [
        {"ID": "0001", "RAW_ID": "1", "K": "same", "NAME": name, "ACTIVE": "Y", "IS_OLD": "N"} for name in ("A", "B")],
        "university_states": [{"ID": "1", "STATE": "CURRENT"}]}
    with pytest.raises(ValueError, match="Ambiguous"):
        oracle.select_references(snapshot)


def test_process_target_must_match_receipt_kind(tmp_path):
    receipt = process_receipt(tmp_path)
    receipt["argv"][-1] = "json"
    assert "process-target" in oracle.verify_process(receipt)


def test_schema_rejects_column_collation_drift():
    columns = schema_columns()
    for column in columns:
        column["collation"] = PROFILE["collation"]["name"] if column["type"] in ("varchar", "nvarchar") else None
    columns[3]["collation"] = "SQL_Latin1_General_CP1_CI_AS"
    assert "column:YEAR" in oracle.verify_schema(columns, PROFILE["identity"], PROFILE["collation"], expected_profile=PROFILE)


def integrated_manifest(tmp_path):
    receipts = replay_receipts(tmp_path)
    source, normalized, source_manifest = source_files(tmp_path)
    definitions = [{"id": name, "source": str(source), "normalized": str(normalized), "manifest": str(source_manifest)}
                   for name in ("hedb", "tvedb")]
    # Source identity drives DATA_SOURCE, not a profile label: this generic source has no token.
    for receipt in receipts:
        receipt["argv"].extend(["--file", str(normalized), "--manifest", str(source_manifest)])
        for label in ("before", "after"):
            rewrite_artifact(receipt, label, lambda value: [row.update(DATA_SOURCE="") for row in value["rows"]])
        if receipt["kind"] == "json":
            reference = receipt["json_artifact"]
            value = json.loads(Path(reference["path"]).read_text())
            for row in value["writePlan"]["rows"]:
                row["dataSource"] = ""
            receipt["json_artifact"] = artifact(Path(reference["path"]).parent, "plan.json", value)
            receipt["argv"].extend(["--output", reference["path"]])
    columns = schema_columns()
    for column in columns:
        column["collation"] = PROFILE["collation"]["name"] if column["type"] in ("varchar", "nvarchar") else None
    final = json.loads(Path(receipts[-1]["after"]["path"]).read_text())
    live = {"rows": final["rows"], "sequence": [{"ID": "SEQ_RPT", "NOW_VALUE": final["sequence"]}],
            "columns": columns, "identity": [PROFILE["identity"]], "collation": [PROFILE["collation"]],
            "primary_key": [{"name": "RPT_SEQ", "ordinal": 1}],
            "universities": [{"ID": "1R03", "RAW_ID": "1R03", "K": "UNI-1R03", "NAME": "A", "ACTIVE": "Y", "IS_OLD": "N"}],
            "university_states": [{"ID": "1R03", "STATE": "CURRENT"}], "systems": SYSTEMS}
    return {"profiles": definitions, "receipts": receipts, "expectedProfile": PROFILE}, live


def test_manifest_binds_raw_source_process_and_live_final_state(tmp_path):
    assert oracle.verify_manifest(*integrated_manifest(tmp_path)) == []


def test_manifest_rejects_wrong_source_path_in_process_argv(tmp_path):
    manifest, live = integrated_manifest(tmp_path)
    argv = manifest["receipts"][2]["argv"]
    argv[argv.index("--file") + 1] = "/different.xlsx"
    assert "process-source-binding" in oracle.verify_manifest(manifest, live)


def test_manifest_rejects_live_state_not_matching_last_snapshot(tmp_path):
    manifest, live = integrated_manifest(tmp_path)
    live["sequence"][0]["NOW_VALUE"] += 1
    assert "live-final-state" in oracle.verify_manifest(manifest, live)


def test_manifest_rejects_missing_primary_key(tmp_path):
    manifest, live = integrated_manifest(tmp_path)
    live["primary_key"] = []
    assert "primary-key" in oracle.verify_manifest(manifest, live)


def test_manifest_rejects_wrong_json_output_path_in_process_argv(tmp_path):
    manifest, live = integrated_manifest(tmp_path)
    argv = manifest["receipts"][0]["argv"]
    argv[argv.index("--output") + 1] = "/different.json"
    assert "process-output-binding" in oracle.verify_manifest(manifest, live)


def test_manifest_rejects_wrong_embedded_artifact_path(tmp_path):
    manifest, live = integrated_manifest(tmp_path)
    rewrite_artifact(manifest["receipts"][0], "json_artifact", lambda value: value["persistence"].update(artifactPath="/different.json"))
    assert "artifact-path-binding" in oracle.verify_manifest(manifest, live)


def cli_arguments(tmp_path):
    return ["--container", "udb-acceptance-school", "--host-port", "14345", "--database", "IPWEB_SCHOOL_ACCEPTANCE",
            "--run-manifest", str(tmp_path / "run.json"), "--output", str(tmp_path / "report.json")]


def invoke_main(arguments):
    try:
        return oracle.main(arguments)
    except SystemExit as ex:
        return ex.code


def test_main_missing_secret_fails_before_database(tmp_path, monkeypatch, capsys):
    monkeypatch.delenv("SQLCMDPASSWORD", raising=False)
    calls = []
    monkeypatch.setattr(oracle, "read_database", lambda *args: calls.append(args))
    assert invoke_main(cli_arguments(tmp_path)) == 2
    assert "missing-sqlcmd-password" in capsys.readouterr().err
    assert calls == []


def test_main_existing_output_is_preserved(tmp_path, monkeypatch, capsys):
    monkeypatch.setenv("SQLCMDPASSWORD", "fake")
    (tmp_path / "report.json").write_text("keep")
    assert invoke_main(cli_arguments(tmp_path)) == 2
    assert "output-exists" in capsys.readouterr().err
    assert (tmp_path / "report.json").read_text() == "keep"


def test_main_valid_manifest_produces_new_report(tmp_path, monkeypatch):
    manifest, live = integrated_manifest(tmp_path)
    (tmp_path / "run.json").write_text(json.dumps(manifest))
    monkeypatch.setenv("SQLCMDPASSWORD", "fake")
    monkeypatch.setattr(oracle, "read_database", lambda *args: {"errors": [], "data": live})
    assert invoke_main(cli_arguments(tmp_path)) == 0
    assert json.loads((tmp_path / "report.json").read_text())["status"] == "PASS"


def test_schema_rejects_unicode_column_downgraded_to_varchar():
    columns = schema_columns()
    columns[1].update(type="varchar", max_length=12)
    assert "column:CHARGES_STANDARDS_KEY" in oracle.verify_schema(columns, PROFILE["identity"], PROFILE["collation"], expected_profile=PROFILE)


def test_schema_rejects_unicode_character_count_as_byte_length():
    columns = schema_columns()
    columns[14]["max_length"] = 19
    assert "column:TRX_DATE" in oracle.verify_schema(columns, PROFILE["identity"], PROFILE["collation"], expected_profile=PROFILE)


def test_transport_sqlcmd_options_are_not_mutually_exclusive():
    from subprocess import CompletedProcess
    calls = []
    valid = local_transport_runner(calls)
    def runner(argv, **kwargs):
        if "-h" in argv and "-y" in argv and argv[argv.index("-y") + 1] == "0":
            return CompletedProcess(argv, 1, "", "The -h and the -y 0 options are mutually exclusive.")
        return valid(argv, **kwargs)
    assert oracle.read_database("udb-acceptance-school", 14345, "IPWEB_SCHOOL_ACCEPTANCE", {}, runner)["errors"] == []


def test_transport_disables_rowcount_without_truncating_json():
    calls = []
    oracle.read_database("udb-acceptance-school", 14345, "IPWEB_SCHOOL_ACCEPTANCE", {}, local_transport_runner(calls))
    assert all(argv[argv.index("-Q") + 1].startswith("SET NOCOUNT ON; ") for argv, _ in calls[1:])
    assert all(argv[argv.index("-y") + 1] == "0" and "-h" not in argv for argv, _ in calls[1:])


def test_sql_json_stream_reassembles_chunks_without_value_trimming():
    assert oracle.parse_sql_json('[{"value":"a  b"},\n{"value":"中文字"}]\n') == [{"value": "a  b"}, {"value": "中文字"}]


def test_sql_json_stream_rejects_headers_or_rowcounts():
    with pytest.raises(ValueError):
        oracle.parse_sql_json('JSON_F52E2B61\n------------\n[]\n(1 rows affected)\n')


def test_expected_target_schema_matches_repository_ddl():
    import re
    ddl = (PATH.parents[4] / "Docs/ERD/HEIP_114_PRODUCTION/tables/SIRD_SCHOOL_FEES_CHARGES_STANDARDS_STATISTICS.md").read_text()
    declarations = re.findall(r"^\s+\[([A-Z_]+)\]\s+(INT|NVARCHAR|VARCHAR)(?:\((\d+)\))?( NOT NULL)?[,]", ddl, re.MULTILINE)
    columns = [{"name": name, "ordinal": index + 1, "type": sql_type.lower(),
                "max_length": 4 if sql_type == "INT" else int(length) * (2 if sql_type == "NVARCHAR" else 1),
                "nullable": not bool(not_null), "collation": None if sql_type == "INT" else PROFILE["collation"]["name"]}
               for index, (name, sql_type, length, not_null) in enumerate(declarations)]
    assert len(columns) == 17  # Stable report schema, not task/migration progress count.
    assert oracle.verify_schema(columns, PROFILE["identity"], PROFILE["collation"], expected_profile=PROFILE) == []


def test_sql_json_chunk_inside_string_preserves_boundary_spaces():
    assert oracle.parse_sql_json('[{"value":"a \n b"}]') == [{"value": "a  b"}]


def test_sql_json_chunk_inside_chinese_string_preserves_characters():
    assert oracle.parse_sql_json('[{"value":"中\n文\u2028字"}]') == [{"value": "中文\u2028字"}]


def test_transport_frames_empty_arrays_in_sql_not_parser_default():
    from subprocess import CompletedProcess
    calls = []
    valid = local_transport_runner(calls)
    def runner(argv, **kwargs):
        if "-Q" in argv and not argv[argv.index("-Q") + 1].startswith("SET NOCOUNT ON; SELECT COALESCE((SELECT "):
            return CompletedProcess(argv, 0, "", "")
        return valid(argv, **kwargs)
    assert oracle.read_database("udb-acceptance-school", 14345, "IPWEB_SCHOOL_ACCEPTANCE", {}, runner)["errors"] == []


def test_sql_json_empty_stdout_is_rejected():
    with pytest.raises(ValueError):
        oracle.parse_sql_json("")


def test_original_row_ledger_accounts_for_first_wins_duplicates():
    second = ROW.copy()
    second[5] = "different discarded value"
    result = oracle.project_rows_with_ledger(HEADERS, [ROW, second], "/高教/source.xlsx", UNIVERSITIES, SYSTEMS)
    assert result["sourceRowLedger"] == [
        {"sourceRow": 2, "disposition": "included", "targetOrdinal": 1, "rawValues": ROW},
        {"sourceRow": 3, "disposition": "duplicate-first-wins", "targetOrdinal": 1, "firstSourceRow": 2, "rawValues": second},
    ]
    assert result["rows"] == [EXPECTED]


@pytest.mark.parametrize("mutation", ["drop", "duplicate", "swap-preserving-sum"])
def test_original_oracle_detects_loss_even_with_rehashed_normalized(tmp_path, mutation):
    source, normalized, manifest = source_files(tmp_path)
    for path in (source, normalized):
        book = openpyxl.load_workbook(path)
        book.active["F2"] = "10"
        other = ROW.copy()
        other[2], other[5] = "002", "20"
        book.active.append(other)
        book.save(path)
        book.close()
    book = openpyxl.load_workbook(normalized)
    if mutation == "drop":
        book.active.delete_rows(3)
    elif mutation == "duplicate":
        book.active.append([cell.value for cell in book.active[2]])
    else:
        book.active["F2"], book.active["F3"] = "20", "10"
    book.save(normalized)
    book.close()
    payload = json.loads(manifest.read_text())
    payload.update(sourceSha256=hashlib.sha256(source.read_bytes()).hexdigest(), outputSha256=hashlib.sha256(normalized.read_bytes()).hexdigest())
    manifest.write_text(json.dumps(payload))
    with pytest.raises(ValueError, match="parity"):
        oracle.read_source(source, normalized, manifest)
