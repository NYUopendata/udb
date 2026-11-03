#!/usr/bin/env python3
"""Create a fresh, loopback-only import acceptance DB from reviewed SQL artifacts."""
from __future__ import annotations

import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import secrets
import socket
import subprocess
import time

REPO = Path(__file__).resolve().parents[3]
IMAGE = "mcr.microsoft.com/mssql/server:2022-latest"
DOCKER = ["docker", "--host", "unix:///var/run/docker.sock"]
BOOTSTRAP_SQL = (
    "00-create-database.sql", "01-shared-reference-schema.sql",
    "02-slice-target-schema.sql", "03-reference-seed.sql", "90-verify-bootstrap.sql",
)


class OperationError(ValueError):
    """Safe public diagnostic; do not wrap raw Docker/SQL output in this error."""


def docker(args, *, env=None, input=None, timeout=30):
    try:
        result = subprocess.run(DOCKER + args, env=env, input=input,
                                capture_output=True, text=True, timeout=timeout)
    except (OSError, subprocess.TimeoutExpired) as error:
        raise OperationError("Docker unavailable or command timed out") from error
    if result.returncode:
        raise OperationError("Docker command failed; inspect the isolated container locally")
    return result.stdout.strip()


def write_private_json(path, payload):
    fd = os.open(path, os.O_WRONLY | os.O_CREAT | os.O_EXCL, 0o600)
    with os.fdopen(fd, "w") as stream:
        json.dump(payload, stream, ensure_ascii=False, indent=2)
        stream.write("\n")


def checked_sql(directory, name, expected_hash):
    path = directory / name
    if path.is_symlink() or not path.is_file():
        raise OperationError("Missing SQL file or symlink input rejected")
    raw = path.read_bytes()
    if hashlib.sha256(raw).hexdigest() != expected_hash:
        raise OperationError("SQL SHA-256 mismatch")
    sql = raw.decode("utf-8-sig")
    # Prevent sqlcmd from reconnecting to another host or executing host commands.
    if re.search(r"^\s*(?:[:!])", sql, re.MULTILINE):
        raise OperationError("SQLCMD directives are forbidden")
    return sql


def table_name(value):
    if not isinstance(value, str) or not re.fullmatch(r"[A-Za-z][A-Za-z0-9_]*", value):
        raise OperationError("Invalid table name in manifest")
    return value


def load_plan(directory):
    snapshot_path = directory / "snapshot.json"
    bootstrap_path = directory / "bootstrap-summary.json"
    if snapshot_path.exists() == bootstrap_path.exists():
        raise OperationError("Exactly one snapshot.json or bootstrap-summary.json is required")
    manifest = json.loads((snapshot_path if snapshot_path.exists() else bootstrap_path).read_text())
    snapshot = snapshot_path.exists()
    snapshot_schemas = {"ipweb.student.formal-reference-snapshot.v1",
                        "ipweb.teacher.formal-reference-snapshot.v1"}
    expected_schema = (snapshot_schemas if snapshot else
                       {"ipweb.acceptance-db.bootstrap-render.v1"})
    if manifest.get("schema") not in expected_schema or (not snapshot and manifest.get("success") is not True):
        raise OperationError("Unsupported or unsuccessful artifact manifest")
    database = manifest.get("destination" if snapshot else "database")
    if not isinstance(database, str) or not re.fullmatch(r"IPWEB_[A-Za-z0-9_]{1,100}", database):
        raise OperationError("Database must be an IPWEB_ identifier")
    scripts, hashes, checks = [], {}, []
    if snapshot:
        hashes["bootstrap.sql"] = manifest["sqlSha256"]
        tables = manifest["tables"]
        if not tables or "SYS_SEQ" not in tables:
            raise OperationError("Snapshot requires tables and SYS_SEQ")
        for name, record in tables.items():
            table_name(name)
            count = 1 if name == "SYS_SEQ" else len(record["rows"])
            checks.append(f"IF (SELECT COUNT_BIG(*) FROM dbo.[{name}]) <> {count} THROW 51001, 'Row count mismatch: {name}', 1;")
        for name in manifest.get("views", {}):
            table_name(name)
            checks.append(f"IF OBJECT_ID(N'dbo.{name}', N'V') IS NULL THROW 51005, 'View missing: {name}', 1;")
    else:
        for name in BOOTSTRAP_SQL:
            hashes[name] = manifest["artifacts"][name]["sha256"]
        tables = [*manifest["baselineTables"], *manifest["targetTables"]]
        if not tables or "SYS_SEQ" not in tables or not manifest["targetTables"]:
            raise OperationError("Bootstrap requires baseline and target tables")
        for name in manifest["targetTables"]:
            table_name(name)
            checks.append(f"IF EXISTS (SELECT 1 FROM dbo.[{name}]) THROW 51002, 'Target is not empty', 1;")
    for name in tables:
        table_name(name)
        checks.insert(0, f"IF OBJECT_ID(N'dbo.{name}', N'U') IS NULL THROW 51003, 'Table missing: {name}', 1;")
    checks.append("IF NOT EXISTS (SELECT 1 FROM dbo.SYS_SEQ WHERE ID = 'SEQ_RPT' AND NOW_VALUE = 0) THROW 51004, 'Sequence not initialized', 1;")
    for name, digest in hashes.items():
        sql = checked_sql(directory, name, digest).replace("$(DB_NAME)", database)
        scripts.append((name, sql))
    return dict(database=database, mode="formal-snapshot" if snapshot else "simulated-bootstrap",
                scripts=scripts, hashes=hashes, verify="SET NOCOUNT ON;\n" + "\n".join(checks),
                tableCount=len(tables), manifestSha256=hashlib.sha256(
                    (snapshot_path if snapshot else bootstrap_path).read_bytes()).hexdigest())


def check_container_name(name):
    names = docker(["ps", "-a", "--format", "{{.Names}}"])
    if name in names.splitlines():
        raise OperationError("Container already exists; use a new name")


def sqlcmd(container, executable, password, sql, database="master", timeout=180):
    env = dict(os.environ, SQLCMDPASSWORD=password)
    return docker(["exec", "-i", "-e", "SQLCMDPASSWORD", container, executable,
                   "-S", "localhost", "-U", "sa", "-C", "-b", "-r", "1",
                   "-l", "5", "-t", str(timeout), "-d", database],
                  env=env, input=sql + "\nGO\n", timeout=timeout + 10)


def wait_ready(container, password, seconds):
    executable = docker(["exec", container, "sh", "-c",
        "for p in /opt/mssql-tools18/bin/sqlcmd /opt/mssql-tools/bin/sqlcmd; do "
        "if [ -x \"$p\" ]; then printf '%s' \"$p\"; exit 0; fi; done; exit 1"])
    if executable not in ("/opt/mssql-tools18/bin/sqlcmd", "/opt/mssql-tools/bin/sqlcmd"):
        raise OperationError("Supported sqlcmd not found in image")
    deadline = time.monotonic() + seconds
    while time.monotonic() < deadline:
        try:
            sqlcmd(container, executable, password, "SELECT 1;", timeout=5)
            return executable
        except OperationError:
            if docker(["inspect", "--format", "{{.State.Running}}", container]) != "true":
                raise OperationError("SQL Server container exited during startup")
            time.sleep(2)
    raise OperationError("SQL Server readiness timeout")


def execute(args):
    result = dict(schema="ipweb.import-acceptance-db.operation.v1", success=False,
                  phase="preflight", containerName=args.name, containerId=None,
                  formalReplay="NOT_RUN")
    output = None
    try:
        if not re.fullmatch(r"udb-acceptance-[a-z0-9][a-z0-9-]{0,60}", args.name):
            raise OperationError("Name must start with udb-acceptance- and contain lowercase letters, digits or hyphens")
        if not 1024 <= args.port <= 65535 or not 10 <= args.ready_timeout <= 600:
            raise OperationError("Invalid port or readiness timeout")
        plan = load_plan(args.artifacts.expanduser().resolve())
        result.update(database=plan["database"], referenceMode=plan["mode"],
                      sqlHashes=plan["hashes"], manifestSha256=plan["manifestSha256"],
                      expectedTableCount=plan["tableCount"], port=args.port)
        destination = REPO / "src/cli/.local" / args.name
        if destination.exists() or destination.is_symlink():
            raise OperationError("Output directory already exists; use a new name")
        if docker(["info", "--format", "{{.OSType}} {{.OperatingSystem}}"]).split()[0] != "linux":
            raise OperationError("Linux Docker daemon required")
        check_container_name(args.name)
        image = docker(["image", "inspect", "--format", "{{.Id}}", IMAGE])
        if not re.fullmatch(r"sha256:[a-f0-9]{64}", image):
            raise OperationError("Local SQL Server image not found")
        result["imageId"] = image
        with socket.socket() as probe:
            probe.bind(("127.0.0.1", args.port))
        destination.mkdir(mode=0o700, parents=True, exist_ok=False)
        output = destination
        result["outputDirectory"] = str(output)
        password = "Aa1!" + secrets.token_hex(24)
        connection = (f"Server=127.0.0.1,{args.port};Database={plan['database']};User Id=sa;"
                      f"Password={password};Encrypt=True;TrustServerCertificate=True")
        write_private_json(output / "appsettings.local.json", {
            "EnvironmentName": "Test", "ConnectionStrings": {
                "HEIP_Conn_Debug": connection, "HEIP_Conn_Test": connection}})
        result["phase"] = "create-container"
        env = dict(os.environ, MSSQL_SA_PASSWORD=password)
        container = docker(["create", "--name", args.name,
            "--label", "udb.operation=import-acceptance-db", "--memory", "3g",
            "--publish", f"127.0.0.1:{args.port}:1433", "--env", "ACCEPT_EULA=Y",
            "--env", "MSSQL_PID=Developer", "--env", "MSSQL_MEMORY_LIMIT_MB=2048",
            "--env", "MSSQL_SA_PASSWORD", image], env=env)
        if not re.fullmatch(r"[a-f0-9]{64}", container):
            raise OperationError("Docker did not return a valid container ID")
        result["containerId"] = container
        docker(["start", container])
        result["phase"] = "wait-ready"
        executable = wait_ready(container, password, args.ready_timeout)
        result["phase"] = "database-guard"
        sqlcmd(container, executable, password,
               f"IF DB_ID(N'{plan['database']}') IS NOT NULL THROW 51000, 'Database already exists', 1;")
        for name, sql in plan["scripts"]:
            result["phase"] = "apply:" + name
            database = "master" if name in ("bootstrap.sql", "00-create-database.sql") else plan["database"]
            sqlcmd(container, executable, password, sql, database)
        result["phase"] = "verify"
        sqlcmd(container, executable, password, plan["verify"], plan["database"])
        result.update(success=True, phase="complete", verification="PASS")
    except (OperationError, OSError, ValueError, KeyError, TypeError, AttributeError, IndexError) as error:
        result["error"] = str(error) if isinstance(error, OperationError) else "Invalid artifact or local filesystem/port error; inspect inputs locally"
    if output:
        write_private_json(output / "result.json", result)
    return result


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--artifacts", required=True, type=Path)
    parser.add_argument("--name", required=True)
    parser.add_argument("--port", required=True, type=int)
    parser.add_argument("--ready-timeout", type=int, default=180)
    result = execute(parser.parse_args(argv))
    print(json.dumps(result, ensure_ascii=False, indent=2))
    return 0 if result["success"] else 2


if __name__ == "__main__":
    raise SystemExit(main())
