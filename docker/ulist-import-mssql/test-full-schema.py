#!/usr/bin/env python3
"""Build a fresh loopback-only SQL container and execute schema/write tests."""
import argparse
import copy
import hashlib
import json
import os
from pathlib import Path
import secrets
import subprocess
import tempfile
import time

import pymssql
from schema_metadata import collect, QUERIES
from generate_schema import generate
from import_ledger_schema import load as load_import_ledger, verify_installation_failures

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]


def docker(*args):
    return subprocess.check_output(['docker', *args], text=True).strip()


def logical_tables(snapshot):
    tables = copy.deepcopy(snapshot['tables'])
    for table in tables.values():
        for column in table['columns']:
            # Dropped historical columns leave internal catalog ID gaps. Keep
            # ordered names/types/nullability, not physical IDs, as the contract.
            del column['column_id']
    return tables


def run(output):
    if output.exists():
        raise ValueError('OutputAlreadyExists')
    snapshot = json.loads((HERE/'full-schema-source.json').read_text())
    ddl = (HERE/'01-legacy-schema.sql').read_text()
    assert ddl == generate(snapshot), 'CommittedDDLNotReproducible'
    core_ddl, trace_ddl = load_import_ledger()
    name = 'ulist-schema-acceptance-' + secrets.token_hex(4)
    password = 'UlistA9!' + secrets.token_hex(24)
    image = docker('image', 'inspect', 'mcr.microsoft.com/mssql/server:2022-latest', '--format', '{{.Id}}')
    with tempfile.TemporaryDirectory(prefix='ulist-schema-') as folder:
        private = Path(folder)
        env = private/'container.env'
        env.write_text('ACCEPT_EULA=Y\nMSSQL_SA_PASSWORD=' + password + '\nMSSQL_PID=Developer\nMSSQL_MEMORY_LIMIT_MB=1536\n')
        env.chmod(0o600)
        docker('run', '--detach', '--rm', '--name', name, '--label', 'udb-purpose=ulist-schema-acceptance',
               '--publish', '127.0.0.1::1433', '--memory', '3g', '--env-file', str(env), image)
        try:
            info = json.loads(docker('inspect', name))[0]
            assert info['Config']['Labels']['udb-purpose'] == 'ulist-schema-acceptance'
            assert not info['Mounts'], 'FreshContainerWithoutSharedVolumeRequired'
            mapping = info['NetworkSettings']['Ports']['1433/tcp'][0]
            assert mapping['HostIp'] == '127.0.0.1'
            port = int(mapping['HostPort'])
            connection = None
            for _ in range(60):
                try:
                    connection = pymssql.connect('127.0.0.1', 'sa', password, port=port,
                        encryption='require', login_timeout=2, timeout=30, autocommit=True)
                    break
                except pymssql.Error:
                    time.sleep(1)
            if connection is None:
                raise RuntimeError('ContainerStartTimeout')
            with connection:
                with connection.cursor() as cursor:
                    # Fixed test database name, never accepted from config or user input.
                    cursor.execute('CREATE DATABASE UlistSchemaAcceptance COLLATE Chinese_Taiwan_Stroke_CI_AS')
                    cursor.execute('USE UlistSchemaAcceptance')
                    cursor.execute("EXEC sys.sp_addextendedproperty @name=N'UlistAcceptancePurpose', @value=N'schema-write'")
                    cursor.execute(ddl)
                actual = collect(connection)
                expected_tables, actual_tables = logical_tables(snapshot), logical_tables(actual)
                if actual_tables != expected_tables:
                    differences = {name: {kind: {'expected': expected_tables[name][kind], 'actual': values}
                                          for kind, values in table.items() if values != expected_tables[name][kind]}
                                   for name, table in actual_tables.items() if table != expected_tables[name]}
                    output.with_suffix('.difference.json').write_text(json.dumps(differences, indent=2))
                    raise AssertionError('CatalogRoundTripMismatch')
                assert actual['database']['collation_name'] == snapshot['database']['collation_name']
                core_installation_checks = verify_installation_failures(connection, core_ddl)
                with connection.cursor() as cursor:
                    cursor.execute(core_ddl)
                    cursor.execute((ROOT/'core/operations/database/ulist/verify-import-batch-core.sql').read_text())
                    assert len(cursor.fetchall()) == 22, 'CoreColumnInspectionMismatch'
                    assert cursor.nextset(), 'CoreIndexInspectionMissing'
                    assert len(cursor.fetchall()) == 8, 'CorePrimaryKeyInspectionMismatch'
                    assert cursor.nextset(), 'CoreForeignKeyInspectionMissing'
                    assert len(cursor.fetchall()) == 2, 'CoreForeignKeyInspectionMismatch'
                    cursor.execute(trace_ddl)
                    cursor.execute((HERE/'03-expertise-ledger.sql').read_text())
                    cursor.execute((HERE/'04-material-ledger.sql').read_text())
                    report_metadata = json.loads((ROOT/'core/design/ulist-cli-migration/evidence/error-export-schema-i39.json').read_text())
                    report_metadata['tables'] = {k: v for k, v in report_metadata['tables'].items() if k in ('QCT_EXPERTISE_ERROR', 'SYS_B_USER')}
                    report_ddl = (HERE/'05-error-report-schema.sql').read_text()
                    assert report_ddl.split('\n', 1)[1] == generate(report_metadata).split('\n', 1)[1], 'ErrorReportDDLNotReproducible'
                    cursor.execute(report_ddl)
                with connection.cursor(as_dict=True) as cursor:
                    for table_name, expected in report_metadata['tables'].items():
                        for kind, sql in QUERIES.items():
                            cursor.execute(sql, ('dbo.' + table_name,))
                            assert cursor.fetchall() == expected[kind], 'ErrorReportCatalogRoundTripMismatch:' + table_name + ':' + kind
            config = private/'connection.txt'
            config.write_text(f'Server=127.0.0.1,{port};Database=UlistSchemaAcceptance;User ID=sa;Password={password};Encrypt=True;TrustServerCertificate=True')
            config.chmod(0o600)
            cli_dir = private/'cli'
            publish = subprocess.run(['dotnet', 'publish', 'src/IPWeb.Ulist.Cli/IPWeb.Ulist.Cli.csproj',
                                      '--no-restore', '-c', 'Release', '--output', str(cli_dir)],
                                     cwd=ROOT/'src/ulist-cli', capture_output=True, text=True)
            if publish.returncode:
                print(publish.stdout); print(publish.stderr)
                raise RuntimeError('ContainerCliPublishFailed')
            cli_dll = cli_dir/'ulist.dll'
            process_env = dict(os.environ, ULIST_CONTAINER_CONNECTION_FILE=str(config),
                               ULIST_CONTAINER_CLI_DLL=str(cli_dll))
            project = 'tests/IPWeb.Ulist.IntegrationTests/IPWeb.Ulist.IntegrationTests.csproj'
            result_dir = output.parent/(output.stem + '-trx')
            result_dir.mkdir(mode=0o700, exist_ok=False)
            tests = subprocess.run(['dotnet', 'test', project, '--no-restore', '-c', 'Release',
                                    '--logger', 'trx;LogFileName=container.trx', '--results-directory', str(result_dir)],
                                   cwd=ROOT/'src/ulist-cli', env=process_env, capture_output=True, text=True)
            # SQL test assertions only use synthetic data. Never print connection config.
            print(tests.stdout)
            print(tests.stderr)
            report = dict(status='Passed' if tests.returncode == 0 else 'Failed', schema_round_trip=True,
                          internal_column_id_gaps_excluded=True,
                          target_tables=len(snapshot['target_tables']), reference_tables=len(snapshot['reference_tables']),
                          columns=sum(len(t['columns']) for t in snapshot['tables'].values()),
                          metadata_sha256=hashlib.sha256((HERE/'full-schema-source.json').read_bytes()).hexdigest(),
                          ddl_sha256=hashlib.sha256(ddl.encode()).hexdigest(), image_id=image,
                          database_acceptance_target='isolated_container_only', dotnet_test_exit_code=tests.returncode,
                          cli_publish_exit_code=publish.returncode, cli_sha256=hashlib.sha256(cli_dll.read_bytes()).hexdigest(),
                          synthetic_import_commit_tested=tests.returncode == 0, complete_import_tested=False,
                          ledger_ddl_sha256=hashlib.sha256((HERE/'02-import-ledger.sql').read_bytes()).hexdigest(),
                          expertise_ledger_ddl_sha256=hashlib.sha256((HERE/'03-expertise-ledger.sql').read_bytes()).hexdigest(),
                          material_ledger_ddl_sha256=hashlib.sha256((HERE/'04-material-ledger.sql').read_bytes()).hexdigest(),
                          error_report_schema_round_trip=True, error_report_extra_tables=2, error_report_extra_columns=33,
                          core_ddl_sha256=hashlib.sha256(core_ddl.encode()).hexdigest(),
                          core_installation_checks=core_installation_checks,
                          core_schema_inspection=dict(columns=22, primary_key_columns=8, foreign_keys=2))
            if tests.returncode:
                raise RuntimeError('ContainerIntegrationTestsFailed')
        finally:
            docker('rm', '--force', name)
            assert name not in docker('ps','--all','--format','{{.Names}}').splitlines(), 'ContainerCleanupFailed'
        report['container_removed_verified'] = True
        with output.open('x') as stream:
            json.dump(report, stream, indent=2); stream.write('\n')
        return report


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--output', type=Path, required=True)
    args = parser.parse_args()
    print(json.dumps(run(args.output.resolve())))
