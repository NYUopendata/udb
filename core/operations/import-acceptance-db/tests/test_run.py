import hashlib
import importlib.util
import json
from pathlib import Path
import sys
from unittest.mock import patch
from types import SimpleNamespace

import pytest

ENTRY = Path(__file__).resolve().parents[1] / "run.py"
spec = importlib.util.spec_from_file_location("acceptance_db_operation", ENTRY)
op = importlib.util.module_from_spec(spec)
sys.modules[spec.name] = op
spec.loader.exec_module(op)


def snapshot(tmp_path, sql="SELECT 1;", database="IPWEB_TEST"):
    (tmp_path / "bootstrap.sql").write_text(sql)
    manifest = {"schema": "ipweb.student.formal-reference-snapshot.v1",
        "destination": database, "sqlSha256": hashlib.sha256(sql.encode()).hexdigest(),
        "tables": {"SYS_SEQ": {"rows": []}, "EXAMPLE": {"rows": []}}}
    (tmp_path / "snapshot.json").write_text(json.dumps(manifest))
    return manifest


def test_snapshot_hash_and_empty_table_verification(tmp_path):
    snapshot(tmp_path)
    plan = op.load_plan(tmp_path)
    assert plan["database"] == "IPWEB_TEST"
    assert "COUNT_BIG(*) FROM dbo.[EXAMPLE]" in plan["verify"]
    assert "NOW_VALUE = 0" in plan["verify"]


def test_teacher_snapshot_requires_captured_views(tmp_path):
    manifest = snapshot(tmp_path, database="IPWEB_TEACHER_REAL_TEST")
    manifest["schema"] = "ipweb.teacher.formal-reference-snapshot.v1"
    manifest["views"] = {"OPENDATA_T_STAT_UNIVERSITY_REGULAR_TEACHER_PREPARE_BY_DEGREE_REPORT_VIEW": {}}
    (tmp_path / "snapshot.json").write_text(json.dumps(manifest))
    plan = op.load_plan(tmp_path)
    assert "OBJECT_ID(N'dbo.OPENDATA_T_STAT_UNIVERSITY_REGULAR_TEACHER_PREPARE_BY_DEGREE_REPORT_VIEW', N'V')" in plan["verify"]


def test_tampered_sql_rejected(tmp_path):
    snapshot(tmp_path)
    (tmp_path / "bootstrap.sql").write_text("DROP DATABASE other;")
    with pytest.raises(op.OperationError):
        op.load_plan(tmp_path)


def test_snapshot_preserves_lowercase_research_table_names(tmp_path):
    manifest = snapshot(tmp_path)
    name = "sird_spin_out_and_cooperative_info"
    manifest["tables"][name] = {"rows": []}
    (tmp_path / "snapshot.json").write_text(json.dumps(manifest))
    plan = op.load_plan(tmp_path)
    assert f"COUNT_BIG(*) FROM dbo.[{name}]" in plan["verify"]
    assert f"OBJECT_ID(N'dbo.{name}', N'U')" in plan["verify"]


@pytest.mark.parametrize("name", ["x];DROP TABLE SYS_SEQ;--", "dbo.example", "x'y", "x\ny", "1table", "", None])
def test_invalid_table_identifier_rejected(name):
    with pytest.raises(op.OperationError):
        op.table_name(name)


@pytest.mark.parametrize("sql", [":connect remote", ":!! touch /tmp/no", "!! echo unsafe"])
def test_sqlcmd_directives_rejected(tmp_path, sql):
    snapshot(tmp_path, sql)
    with pytest.raises(op.OperationError):
        op.load_plan(tmp_path)


@pytest.mark.parametrize("database", ["master", "IPWEB_TEST];DROP DATABASE x;--"])
def test_database_name_rejected(tmp_path, database):
    snapshot(tmp_path, database=database)
    with pytest.raises(op.OperationError):
        op.load_plan(tmp_path)


def test_bootstrap_never_applies_reset(tmp_path):
    artifacts = {}
    for name in op.BOOTSTRAP_SQL:
        content = "SELECT '$(DB_NAME)';"
        (tmp_path / name).write_text(content)
        artifacts[name] = {"sha256": hashlib.sha256(content.encode()).hexdigest()}
    (tmp_path / "04-reset-target-tables.sql").write_text("DELETE FROM important;")
    (tmp_path / "bootstrap-summary.json").write_text(json.dumps({
        "schema": "ipweb.acceptance-db.bootstrap-render.v1", "success": True,
        "database": "IPWEB_TEST", "baselineTables": ["SYS_SEQ"],
        "targetTables": ["EXAMPLE"], "artifacts": artifacts}))
    plan = op.load_plan(tmp_path)
    assert len(plan["scripts"]) == 5
    assert all("DELETE" not in sql for _, sql in plan["scripts"])
    assert all("$(DB_NAME)" not in sql for _, sql in plan["scripts"])


def test_docker_command_pins_local_daemon_and_hides_errors():
    with patch.object(op.subprocess, "run") as run:
        run.return_value.returncode = 1
        run.return_value.stdout = "secret"
        run.return_value.stderr = "password secret"
        with pytest.raises(op.OperationError, match="Docker command failed"):
            op.docker(["info"])
        assert run.call_args.args[0][:3] == ["docker", "--host", "unix:///var/run/docker.sock"]


def test_existing_container_refused_before_create():
    with patch.object(op, "docker", return_value="udb-acceptance-test\n") as docker:
        with pytest.raises(op.OperationError, match="already exists"):
            op.check_container_name("udb-acceptance-test")
        assert docker.call_count == 1


def test_private_json_refuses_overwrite(tmp_path):
    path = tmp_path / "secret.json"
    op.write_private_json(path, {"secret": "value"})
    assert path.stat().st_mode & 0o777 == 0o600
    with pytest.raises(FileExistsError):
        op.write_private_json(path, {})


def test_wrapper_help_works_after_move():
    repo = ENTRY.parents[3]
    result = op.subprocess.run([sys.executable,
        str(repo / "docker/accounting-import-mssql/scripts/generate-university-seed.py"),
        "--help"], capture_output=True, text=True)
    assert result.returncode == 0, result.stderr


def test_operation_stops_after_sql_failure_and_keeps_local_receipt(tmp_path):
    artifacts = tmp_path / "artifacts"
    artifacts.mkdir()
    snapshot(artifacts)
    args = SimpleNamespace(artifacts=artifacts, name="udb-acceptance-test", port=14336, ready_timeout=10)
    container = "a" * 64
    calls = []

    def fake_docker(argv, **kwargs):
        calls.append(argv)
        if argv[0] == "info":
            return "linux Ubuntu"
        if argv[0] == "image":
            return "sha256:" + "b" * 64
        if argv[0] == "create":
            assert "127.0.0.1:14336:1433" in argv
            assert not any("Password=" in value or "Aa1!" in value for value in argv)
            return container
        return ""

    with patch.object(op, "REPO", tmp_path), patch.object(op, "docker", side_effect=fake_docker), \
         patch.object(op.socket, "socket"), patch.object(op, "wait_ready", return_value="sqlcmd"), \
         patch.object(op, "sqlcmd", side_effect=["", op.OperationError("SQL failed")]) as sql:
        result = op.execute(args)
    assert not result["success"]
    assert result["phase"] == "apply:bootstrap.sql"
    assert sql.call_count == 2  # guard + apply; never run verification
    assert result["containerId"] == container
    assert not any(c[0] in ("rm", "stop") for c in calls)
    output = tmp_path / "src/cli/.local" / args.name
    assert json.loads((output / "result.json").read_text()) == result
    assert "Password=" not in json.dumps(result)
    assert output.stat().st_mode & 0o777 == 0o700


def test_existing_output_refused_without_docker_calls(tmp_path):
    artifacts = tmp_path / "artifacts"
    artifacts.mkdir()
    snapshot(artifacts)
    args = SimpleNamespace(artifacts=artifacts, name="udb-acceptance-test", port=14336, ready_timeout=10)
    output = tmp_path / "src/cli/.local" / args.name
    output.mkdir(parents=True)
    (output / "keep.txt").write_text("keep")
    with patch.object(op, "REPO", tmp_path), patch.object(op, "docker") as docker:
        result = op.execute(args)
    assert not result["success"]
    docker.assert_not_called()
    assert (output / "keep.txt").read_text() == "keep"
