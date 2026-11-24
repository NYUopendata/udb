"""Manage only the dedicated local Verification SQL Server sandbox.

No host/connection-string override and no production database operations.
Credentials remain outside the repository; status/results never contain them.
"""
import argparse
from contextlib import closing
from datetime import datetime, timezone
import hashlib
import json
import os
from pathlib import Path
import re
import secrets
import subprocess
import time
import uuid
import xml.etree.ElementTree as ET

import pymssql

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[3]
BASE = HERE.parent
NAME = "udb-verification-migration-sql"
VOLUME = "udb-verification-migration-data"
NETWORK = "udb-verification-migration-net"
PORT = 14339
LABEL = "udb.purpose"
PURPOSE = "verification-migration-local"
IMAGE = "mcr.microsoft.com/mssql/server@sha256:2dca9ee5cd5316952d9b6ef4a0c088ac95b55e3502accdda0fc12ad6ede7b905"
REFERENCE = "VerificationLegacyReference"
CATALOG = "VerificationLegacyCatalog"
TARGET = "VerificationMigration"
# Disposable empty-schema database for migration upgrade/rollback tests only; dropped after a passing run.
EMPTY = "VerificationMigrationEmpty"
EMPTY_MARKER = "verification-migration-empty"
USER = "verification_migration"
PRIVATE = Path.home() / ".local/state/udb/verification-migration"
CREDENTIALS = PRIVATE / "credentials.json"
VIEWS = {"QA_OPENDATA_STAT_AUDIT_FORM_VIEW", "QA_OPENDATA_STAT_FORM_CURRENT_STATUS"}


def docker(*args, env=None, optional=False):
    result = subprocess.run(["docker", *args], env=env, capture_output=True, text=True)
    if result.returncode:
        if optional and ("no such" in result.stderr.lower() or "not found" in result.stderr.lower()):
            return None
        raise RuntimeError("Docker operation failed: " + args[0])
    return result.stdout.strip()


def inspect():
    value = docker("container", "inspect", NAME, optional=True)
    return json.loads(value)[0] if value else None


def guard(info):
    if info["Config"]["Labels"].get(LABEL) != PURPOSE or info["Config"]["Image"] != IMAGE:
        raise RuntimeError("Container identity mismatch; refusing operation")
    mounts = info["Mounts"]
    if not any(m.get("Name") == VOLUME and m["Destination"] == "/var/opt/mssql" for m in mounts):
        raise RuntimeError("Persistent volume mismatch")
    bindings = info["HostConfig"]["PortBindings"].get("1433/tcp", [])
    if len(bindings) != 1 or bindings[0]["HostIp"] != "127.0.0.1" or bindings[0]["HostPort"] != str(PORT):
        raise RuntimeError("Expected loopback-only port binding")
    if NETWORK not in info["NetworkSettings"]["Networks"]:
        raise RuntimeError("Expected dedicated Docker network")
    return info


def credentials(create=False):
    if CREDENTIALS.is_symlink() or PRIVATE.is_symlink():
        raise RuntimeError("Credential path must not be a symlink")
    if not CREDENTIALS.exists():
        if not create:
            raise RuntimeError("Local credentials missing; do not reset an existing volume")
        PRIVATE.mkdir(parents=True, exist_ok=True, mode=0o700)
        os.chmod(PRIVATE, 0o700)
        payload = {"sa_password": "Local!" + secrets.token_hex(24),
                   "username": USER, "password": "Dev!" + secrets.token_hex(24)}
        fd = os.open(CREDENTIALS, os.O_WRONLY | os.O_CREAT | os.O_EXCL, 0o600)
        with os.fdopen(fd, "w") as stream:
            json.dump(payload, stream)
    if CREDENTIALS.stat().st_mode & 0o077 or CREDENTIALS.stat().st_uid != os.getuid():
        raise RuntimeError("Credentials require current-user ownership and mode 0600")
    return json.loads(CREDENTIALS.read_text())


def endpoint():
    info = inspect()
    if not info:
        raise RuntimeError("Local container does not exist; run up")
    guard(info)
    if not info["State"]["Running"]:
        raise RuntimeError("Local container is stopped; run up")
    ports = info["NetworkSettings"]["Ports"]["1433/tcp"]
    if len(ports) != 1 or ports[0]["HostIp"] != "127.0.0.1":
        raise RuntimeError("Unexpected published endpoint")
    return int(ports[0]["HostPort"])


def connect(database, admin=False):
    if database not in {"master", REFERENCE, CATALOG, TARGET, EMPTY}:
        raise RuntimeError("Database outside sandbox allowlist")
    port = endpoint()  # Validate container identity before any DB connection.
    secret = credentials()
    return pymssql.connect(server="127.0.0.1", port=str(port),
                           user="sa" if admin else USER,
                           password=secret["sa_password"] if admin else secret["password"],
                           database=database, login_timeout=3, timeout=30,
                           charset="UTF-8", autocommit=True)


def ready():
    for _ in range(60):
        try:
            with closing(connect("master", admin=True)) as connection:
                connection.cursor().execute("SELECT 1")
            return
        except pymssql.Error:
            time.sleep(1)
    raise RuntimeError("SQL readiness timeout; existing container retained for diagnosis")


def up():
    network = docker("network", "inspect", NETWORK, optional=True)
    if network:
        if json.loads(network)[0].get("Labels", {}).get(LABEL) != PURPOSE:
            raise RuntimeError("Existing network is not owned by this sandbox")
    else:
        docker("network", "create", "--label", LABEL + "=" + PURPOSE, NETWORK)
    info = inspect()
    if info:
        guard(info)
        credentials()
        if not info["State"]["Running"]:
            docker("start", NAME)
    else:
        volume = docker("volume", "inspect", VOLUME, optional=True)
        if volume:
            if json.loads(volume)[0].get("Labels", {}).get(LABEL) != PURPOSE:
                raise RuntimeError("Existing volume is not owned by this sandbox")
            credentials()  # Never invent a new password for a populated volume.
        else:
            credentials(create=True)
            docker("volume", "create", "--label", LABEL + "=" + PURPOSE, VOLUME)
        env = dict(os.environ, MSSQL_SA_PASSWORD=credentials()["sa_password"])
        docker("run", "-d", "--name", NAME, "--label", LABEL + "=" + PURPOSE,
               "--restart", "unless-stopped", "--memory", "3g",
               "-e", "ACCEPT_EULA=Y", "-e", "MSSQL_PID=Developer",
               "-e", "MSSQL_MEMORY_LIMIT_MB=2048", "-e", "MSSQL_SA_PASSWORD",
               "--mount", "type=volume,src=" + VOLUME + ",dst=/var/opt/mssql",
               "--network", NETWORK, "-p", f"127.0.0.1:{PORT}:1433", IMAGE, env=env)
    ready()
    return status()


def status():
    info = inspect()
    if not info:
        return {"container": NAME, "status": "ABSENT"}
    guard(info)
    return {"container": NAME, "container_id": info["Id"],
            "status": info["State"]["Status"], "image_id": info["Image"],
            "host": "127.0.0.1", "port": endpoint() if info["State"]["Running"] else None,
            "volume": VOLUME, "network": NETWORK, "reference_database": REFERENCE, "migration_database": TARGET,
            "catalog_reference_database": CATALOG,
            "username": USER, "credentials_file": str(CREDENTIALS)}


def build_schema():
    inputs = [BASE / "baseline/repo-references.json", BASE / "baseline/shared-write-paths.json",
              BASE / "baseline/dynamic-dependencies.json", ROOT / "IP_Web.DataAccess.IP/IP.edmx"]
    names = set(json.loads(inputs[0].read_text())["objects"])
    for path in inputs[1:3]:
        names.update(json.loads(path.read_text())["additional_objects"])
    ns = "{http://schemas.microsoft.com/ado/2009/11/edm/ssdl}"
    entities = {e.attrib["Name"]: e for e in ET.parse(inputs[3]).iter(ns + "EntityType")}
    tables, batches = {}, []
    for name in sorted(names - VIEWS):
        entity = entities[name]
        columns = [p.attrib for p in entity.findall(ns + "Property")]
        key = [p.attrib["Name"] for p in entity.find(ns + "Key")]
        clauses = []
        for column in columns:
            kind = column["Type"]
            if kind not in {"int", "bigint", "varchar", "nvarchar"}:
                raise RuntimeError("Review newly encountered schema type before generation")
            if "MaxLength" in column:
                kind += "(" + column["MaxLength"] + ")"
            identity = " IDENTITY(1,1)" if column.get("StoreGeneratedPattern") == "Identity" else ""
            nullable = "NOT NULL" if column.get("Nullable") == "false" else "NULL"
            clauses.append(f"[{column['Name']}] {kind}{identity} {nullable}")
        clauses.append("PRIMARY KEY (" + ",".join("[" + k + "]" for k in key) + ")")
        batches.append((name, "CREATE TABLE dbo.[" + name + "] (\n  " + ",\n  ".join(clauses) + "\n);"))
        tables[name] = {"columns": columns, "pk_in_ssdl": key}
    for name in sorted(VIEWS):
        path = ROOT / "Docs/ERD/IP_114_PRODUCTION/views" / (name + ".md")
        inputs.append(path)
        batches.append((name, re.search(r"```sql\s*(.*?)```", path.read_text(), re.S).group(1).strip()))
    manifest = {"source": "repository SSDL and historical ERD views; no live DB data",
                "tables": tables, "views": sorted(VIEWS), "object_count": len(names),
                "inputs": [{"path": str(p.relative_to(ROOT)), "sha256": hashlib.sha256(p.read_bytes()).hexdigest()} for p in inputs],
                "limitations": ["SSDL identity/key assumptions, not verified production constraints.",
                                "No invented FK, unique, check, trigger, job or source data.",
                                "Migration database domain schema remains unapproved and uninitialized."]}
    return batches, manifest


def init():
    ready()
    batches, manifest = build_schema()
    with closing(connect("master", admin=True)) as connection:
        cursor = connection.cursor()
        for name in (REFERENCE, TARGET):
            cursor.execute("SELECT DB_ID(%s)", (name,))
            if cursor.fetchone()[0] is None:
                cursor.execute(f"CREATE DATABASE [{name}] COLLATE Chinese_Taiwan_Stroke_CI_AS")
        cursor.execute("IF SUSER_ID(%s) IS NULL CREATE LOGIN [verification_migration] WITH PASSWORD=%s, CHECK_POLICY=ON",
                       (USER, credentials()["password"]))
    with closing(connect(REFERENCE, admin=True)) as connection:
        connection.autocommit(False)
        cursor = connection.cursor()
        try:
            for name, sql in batches:
                cursor.execute("SELECT OBJECT_ID(%s)", ("dbo." + name,))
                if cursor.fetchone()[0] is None:
                    cursor.execute(sql)
            connection.commit()
        except Exception:
            connection.rollback()
            raise
    for database, role in [(REFERENCE, "db_datareader"), (TARGET, "db_owner")]:
        with closing(connect(database, admin=True)) as connection:
            cursor = connection.cursor()
            cursor.execute("IF USER_ID(%s) IS NULL CREATE USER [verification_migration] FOR LOGIN [verification_migration]", (USER,))
            cursor.execute("SELECT IS_ROLEMEMBER(%s, %s)", (role, USER))
            if cursor.fetchone()[0] != 1:
                cursor.execute(f"ALTER ROLE [{role}] ADD MEMBER [verification_migration]")
            if database == REFERENCE:
                cursor.execute("GRANT VIEW DEFINITION TO [verification_migration]")
    rendered = "-- MODEL SNAPSHOT ONLY. Use manage.py init; never apply to current DB.\n" + "\nGO\n".join(sql for _, sql in batches)
    (HERE / "reference-schema.sql").write_text("\n".join(line.rstrip() for line in rendered.splitlines()) + "\n")
    (HERE / "schema-manifest.json").write_text(json.dumps(manifest, ensure_ascii=False, indent=2) + "\n")
    return {"status": "INITIALIZED", "tables": len(manifest["tables"]), "views": len(VIEWS),
            "migration_domain_schema": "NOT_CREATED", "source_data_imported": False}


def empty_create():
    """Create the disposable empty migration database; refuse to adopt an existing one."""
    ready()
    with closing(connect("master", admin=True)) as connection:
        cursor = connection.cursor()
        cursor.execute("SELECT DB_ID(%s)", (EMPTY,))
        if cursor.fetchone()[0] is not None:
            raise RuntimeError("Empty migration database already exists; inspect or run empty-drop first")
        cursor.execute("SELECT SUSER_ID(%s)", (USER,))
        if cursor.fetchone()[0] is None:
            raise RuntimeError("Development login missing; run init first")
        cursor.execute(f"CREATE DATABASE [{EMPTY}] COLLATE Chinese_Taiwan_Stroke_CI_AS")
    with closing(connect(EMPTY, admin=True)) as connection:
        cursor = connection.cursor()
        cursor.execute("EXEC sys.sp_addextendedproperty @name=N'udb.purpose', @value=%s", (EMPTY_MARKER,))
        cursor.execute("CREATE USER [verification_migration] FOR LOGIN [verification_migration]")
        cursor.execute("ALTER ROLE [db_owner] ADD MEMBER [verification_migration]")
        cursor.execute("SELECT COUNT(*) FROM sys.objects WHERE is_ms_shipped=0")
        if cursor.fetchone()[0] != 0:
            raise RuntimeError("New empty migration database is not empty")
    return {"status": "CREATED", "database": EMPTY, "environment": status()}


def empty_drop():
    """Drop only the marked disposable empty migration database."""
    ready()
    with closing(connect("master", admin=True)) as connection:
        cursor = connection.cursor()
        cursor.execute("SELECT DB_ID(%s)", (EMPTY,))
        if cursor.fetchone()[0] is None:
            return {"status": "ABSENT", "database": EMPTY}
    with closing(connect(EMPTY, admin=True)) as connection:
        cursor = connection.cursor()
        cursor.execute("SELECT CONVERT(nvarchar(128),value) FROM sys.extended_properties WHERE class=0 AND name=N'udb.purpose'")
        row = cursor.fetchone()
        if row is None or row[0] != EMPTY_MARKER:
            raise RuntimeError("Database is not the marked disposable empty migration database; refusing drop")
    with closing(connect("master", admin=True)) as connection:
        cursor = connection.cursor()
        cursor.execute(f"ALTER DATABASE [{EMPTY}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE")
        cursor.execute(f"DROP DATABASE [{EMPTY}]")
        cursor.execute("SELECT DB_ID(%s)", (EMPTY,))
        if cursor.fetchone()[0] is not None:
            raise RuntimeError("Empty migration database still exists after drop")
    return {"status": "DROPPED", "database": EMPTY}


def verify(restart=False):
    _, expected = build_schema()
    checks = []

    def check(name, actual, wanted):
        checks.append({"name": name, "actual": actual, "expected": wanted, "pass": actual == wanted})
        if actual != wanted:
            raise AssertionError(name)

    check("published endpoint uses stable loopback port", endpoint(), PORT)
    with closing(connect(REFERENCE)) as connection:
        cursor = connection.cursor()
        cursor.execute("SELECT name FROM sys.tables WHERE is_ms_shipped=0 ORDER BY name")
        check("reference table names", sorted(r[0] for r in cursor.fetchall()), sorted(expected["tables"]))
        cursor.execute("SELECT name FROM sys.views WHERE is_ms_shipped=0 ORDER BY name")
        check("reference view names", sorted(r[0] for r in cursor.fetchall()), sorted(VIEWS))
        for table, spec in expected["tables"].items():
            cursor.execute("SELECT c.name,t.name,c.max_length,c.is_nullable,c.is_identity FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id WHERE c.object_id=OBJECT_ID(%s) ORDER BY c.column_id", ("dbo." + table,))
            wanted = []
            for col in spec["columns"]:
                length = int(col["MaxLength"]) * (2 if col["Type"] == "nvarchar" else 1) if "MaxLength" in col else {"int": 4, "bigint": 8}[col["Type"]]
                wanted.append((col["Name"], col["Type"], length, col.get("Nullable") != "false", col.get("StoreGeneratedPattern") == "Identity"))
            check(table + " column metadata", cursor.fetchall(), wanted)
            cursor.execute("SELECT c.name FROM sys.indexes i JOIN sys.index_columns k ON i.object_id=k.object_id AND i.index_id=k.index_id JOIN sys.columns c ON c.object_id=k.object_id AND c.column_id=k.column_id WHERE i.is_primary_key=1 AND i.object_id=OBJECT_ID(%s) ORDER BY k.key_ordinal", ("dbo." + table,))
            check(table + " model primary key", [r[0] for r in cursor.fetchall()], spec["pk_in_ssdl"])
        for view in sorted(VIEWS):
            cursor.execute(f"SELECT TOP (0) * FROM dbo.[{view}]")
            check(view + " queryable", cursor.description is not None, True)
        denied = False
        try:
            cursor.execute("UPDATE dbo.SYS_SEQ SET NOW_VALUE=NOW_VALUE WHERE 1=0")
        except pymssql.Error as error:
            denied = error.args[0] == 229
        check("developer cannot write reference database", denied, True)
    probe = "__environment_probe_" + uuid.uuid4().hex
    with closing(connect(TARGET)) as connection:
        cursor = connection.cursor()
        cursor.execute(f"CREATE TABLE dbo.[{probe}] (Id int PRIMARY KEY, Value int NOT NULL)")
        try:
            cursor.execute(f"INSERT dbo.[{probe}] VALUES (1, 10)")
            original_id = inspect()["Id"]
            check("repeated up reuses the same container", up()["container_id"], original_id)
            init()
            cursor.execute(f"SELECT Value FROM dbo.[{probe}] WHERE Id=1")
            check("repeated init preserves existing target data", cursor.fetchone()[0], 10)
            connection.autocommit(False)
            cursor.execute(f"UPDATE dbo.[{probe}] SET Value=20 WHERE Id=1")
            connection.rollback()
            connection.autocommit(True)
            cursor.execute(f"SELECT Value FROM dbo.[{probe}] WHERE Id=1")
            check("target update rollback preserves committed value", cursor.fetchone()[0], 10)
            if restart:
                # Close before stopping; cleanup reconnects to this exact sandbox.
                connection.close()
                docker("stop", "--time", "30", NAME)
                docker("start", NAME)
                ready()
                check("published port persists across stop/start", endpoint(), PORT)
                with closing(connect(TARGET)) as restored:
                    cursor = restored.cursor()
                    cursor.execute(f"SELECT Value FROM dbo.[{probe}] WHERE Id=1")
                    check("committed data persists across stop/start", cursor.fetchone()[0], 10)
        finally:
            with closing(connect(TARGET)) as cleanup:
                cursor = cleanup.cursor()
                cursor.execute(f"DROP TABLE dbo.[{probe}]")
                cursor.execute("SELECT OBJECT_ID(%s)", ("dbo." + probe,))
                check("owned probe removed", cursor.fetchone()[0], None)
    result = {"status": "PASS", "captured_at": datetime.now(timezone.utc).isoformat(),
              "environment": status(), "source": "model schema; probe data fully synthetic",
              "checks": checks, "restart_test": "PASS" if restart else "NOT_RUN",
              "live_database": "NOT_ACCESSED", "formal_API_acceptance": "NOT_RUN",
              "WI-01_acceptance": "PARTIAL"}
    (HERE / "checks.json").write_text(json.dumps(result, ensure_ascii=False, indent=2) + "\n")
    return {"status": "PASS", "check_count": len(checks), "restart_test": result["restart_test"], "environment": status()}


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("action", choices=["up", "init", "status", "stop", "verify", "empty-create", "empty-drop"])
    parser.add_argument("--restart", action="store_true", help="verify only: stop/start dedicated container to test persistence")
    args = parser.parse_args()
    try:
        if args.restart and args.action != "verify":
            parser.error("--restart requires verify")
        if args.action == "stop":
            guard(inspect())
            docker("stop", "--time", "30", NAME)
            output = status()
        elif args.action == "verify":
            output = verify(args.restart)
        else:
            output = {"up": up, "init": init, "status": status,
                      "empty-create": empty_create, "empty-drop": empty_drop}[args.action]()
        print(json.dumps(output, ensure_ascii=False))
    except Exception as error:
        # Driver/Docker exception strings can contain connection details. Keep output bounded.
        failure = {"status": "FAIL", "error_type": type(error).__name__,
                   "message": str(error) if isinstance(error, (AssertionError, RuntimeError)) else "Operation failed; inspect local sandbox configuration without exposing credentials"}
        if args.action == "verify":
            failure.update(captured_at=datetime.now(timezone.utc).isoformat(),
                           formal_API_acceptance="NOT_RUN", WI_01_acceptance="PARTIAL")
            (HERE / "checks.json").write_text(json.dumps(failure, ensure_ascii=False, indent=2) + "\n")
        print(json.dumps(failure))
        raise SystemExit(1)
