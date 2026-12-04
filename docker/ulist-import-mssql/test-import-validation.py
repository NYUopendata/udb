#!/usr/bin/env python3
"""Validate a full normalized package against an isolated SQL container; never accepts a production connection."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import secrets
import subprocess
import tempfile
import time
import openpyxl
import pymssql
from verify_import_urls import verify_url_checks

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]


def docker(*args):
    return subprocess.check_output(['docker', *args], text=True).strip()


def run(package, reference_path, campus_path, output, skips):
    if output.exists(): raise ValueError('OutputAlreadyExists')
    references = json.loads(reference_path.read_text())
    campus = json.loads(campus_path.read_text())['rows']
    schema = json.loads((HERE/'full-schema-source.json').read_text())
    hashes = {p.name: hashlib.sha256(p.read_bytes()).hexdigest() for p in package.iterdir() if p.is_file()}
    name = 'ulist-import-validation-' + secrets.token_hex(4)
    password = 'UlistA9!' + secrets.token_hex(24)
    reader_password = 'UlistR9!' + secrets.token_hex(24)
    image = docker('image', 'inspect', 'mcr.microsoft.com/mssql/server:2022-latest', '--format', '{{.Id}}')
    results = output.with_name(output.stem + '-results')
    if results.exists(): raise ValueError('ResultDirectoryExists')
    with tempfile.TemporaryDirectory(prefix='ulist-import-validation-') as directory:
        private = Path(directory)
        env = private/'container.env'
        env.write_text('ACCEPT_EULA=Y\nMSSQL_SA_PASSWORD=' + password + '\nMSSQL_PID=Developer\n')
        env.chmod(0o600)
        docker('run', '--detach', '--rm', '--name', name, '--label', 'udb-purpose=ulist-import-validation',
               '--publish', '127.0.0.1::1433', '--env-file', str(env), image)
        try:
            info = json.loads(docker('inspect', name))[0]
            assert info['Config']['Labels']['udb-purpose'] == 'ulist-import-validation' and not info['Mounts']
            binding = info['NetworkSettings']['Ports']['1433/tcp'][0]
            assert binding['HostIp'] == '127.0.0.1'
            port = int(binding['HostPort'])
            connection = None
            for _ in range(60):
                try:
                    connection = pymssql.connect('127.0.0.1', 'sa', password, port=port,
                        encryption='require', autocommit=True, login_timeout=2, timeout=60)
                    break
                except pymssql.Error: time.sleep(1)
            if connection is None: raise RuntimeError('ContainerStartTimeout')
            with connection:
                with connection.cursor() as cursor:
                    cursor.execute('CREATE DATABASE UlistImportValidation COLLATE Chinese_Taiwan_Stroke_CI_AS')
                    cursor.execute('USE UlistImportValidation')
                    cursor.execute((HERE/'01-legacy-schema.sql').read_text())
                    def insert(table, supplied):
                        # Only fixture initialization: unspecified required fields are synthetic,
                        # while period/dictionary/campus comparison fields are copied exactly.
                        values = {}
                        for column in schema['tables'][table]['columns']:
                            if column['is_identity']: continue
                            key = column['name']
                            if key in supplied: values[key] = supplied[key]
                            elif not column['is_nullable'] and column['default_definition'] is None:
                                values[key] = 1 if column['type_name'] in ('int','bigint','numeric','decimal') else 'x'
                        sql = 'INSERT dbo.[' + table + '] (' + ','.join('['+k+']' for k in values) + ') VALUES (' + ','.join('%s' for _ in values) + ')'
                        cursor.execute(sql, tuple(values.values()))
                    for period in references['periods']: insert('SYS_B_PERIOD', period)
                    for row in references['systems']: insert('SYS_SYSTEM_DET', row)
                    for i, row in enumerate(references['cities']):
                        insert('SSYS_COMBOBOX_LIST', dict(row, COMBOBOX_KEY=f'{i+1:012X}', DATA_TYPE='CITY'))
                    schools = {r['UNIVERSITY_KEY']:r for r in campus}
                    for key, row in schools.items():
                        insert('SYS_B_UNIVERSITY', dict(UNIVERSITY_KEY=key, RPT_MST_KEY=row['PERIOD_KEY'],
                            CUSTOMIEZ_UNIVERSITY_ID=row['CUSTOMIEZ_UNIVERSITY_ID'], UNIVERSITY_ID=row['CUSTOMIEZ_UNIVERSITY_ID'],
                            UNIVERSITY_TYPE='Tech' if row['PROVIDER']=='TVEDB' else 'Reg', IMPORT_TYPE='SECOND', ACTIVE='Y'))
                    for row in campus:
                        if row['UNIVERSITY_AREA_KEY'] is None: continue
                        insert('SYS_B_UNIVERSITY_AREA', dict(UNIVERSITY_AREA_KEY=row['UNIVERSITY_AREA_KEY'], UNIVERSITY_KEY=row['UNIVERSITY_KEY'],
                            AREA_NAME=row['AREA_NAME'], ADDRESS=row['ADDRESS'], COL_OF_LEETER=row['COL_OF_LEETER']))
                    cursor.execute("CREATE LOGIN import_reader WITH PASSWORD='" + reader_password + "'")
                    cursor.execute('CREATE USER import_reader FOR LOGIN import_reader')
                    cursor.execute('ALTER ROLE db_datareader ADD MEMBER import_reader')
                    cursor.execute('DENY INSERT, UPDATE, DELETE, EXECUTE ON SCHEMA::dbo TO import_reader')
                    before = {}
                    for table in schema['tables']:
                        cursor.execute('SELECT COUNT_BIG(*) FROM dbo.['+table+']'); before[table]=cursor.fetchone()[0]
            manifest = json.loads((package/'manifest.json').read_text())
            child_env = dict(os.environ, ULIST_VALIDATION_CONNECTION=f'Server=127.0.0.1,{port};Database=UlistImportValidation;User ID=import_reader;Password={reader_password};Encrypt=True;TrustServerCertificate=True')
            command = [str(ROOT/'src/ulist-cli/artifacts/publish/ulist'), 'import', '--mode', 'validate', '--input', str(package/'standard.xlsx'),
                '--manifest', str(package/'manifest.json'), '--year', str(manifest['year']), '--semester', str(manifest['semester']),
                '--section', manifest['section'], '--source', 'all', '--connection-env', 'ULIST_VALIDATION_CONNECTION', '--result-dir', str(results)]
            if skips: command += ['--skip-campus-schools', skips]
            started = time.monotonic()
            process = subprocess.run(command, env=child_env, capture_output=True, text=True)
            elapsed = time.monotonic()-started
            if process.returncode not in (0,2):
                print(process.stdout); raise AssertionError('CliValidationFailed')
            result = json.loads((results/'import-result.json').read_text())
            assert result['Committed'] is False and result['Mode']=='validate'
            original_ids = set()
            with (package/'provenance.jsonl').open() as stream:
                for line in stream: original_ids.add(json.loads(line)['source_row_id'])
            workbook = openpyxl.load_workbook(results/'import-result.xlsx', read_only=True)
            assert workbook.sheetnames == ['Summary','Accepted','Excluded','Rejected','Issues','UrlChecks']
            url_verification = verify_url_checks(package, workbook, result)
            reported = []
            for sheet in ('Accepted','Excluded','Rejected'):
                reported.extend(row[0] for row in list(workbook[sheet].values)[1:])
            assert len(reported)==len(set(reported))==len(original_ids) and set(reported)==original_ids
            assert sum(1 for _ in workbook['Issues'].values)-1==result['Issues']
            workbook.close()
            with pymssql.connect('127.0.0.1', 'import_reader', reader_password, database='UlistImportValidation', port=port, encryption='require') as readonly:
                with readonly.cursor() as cursor:
                    for table, count in before.items():
                        cursor.execute('SELECT COUNT_BIG(*) FROM dbo.['+table+']'); assert cursor.fetchone()[0]==count
                    try: cursor.execute("UPDATE dbo.SYS_B_UNIVERSITY SET ACTIVE='N' WHERE 1=0")
                    except pymssql.Error: denied=True
                    else: denied=False
                    assert denied
            assert hashes=={p.name:hashlib.sha256(p.read_bytes()).hexdigest() for p in package.iterdir() if p.is_file()}
            report = dict(status='Passed', mode='validate', container_only=True, production_used_for_acceptance=False,
                database_unchanged=True, read_only_account_write_denial_verified=True, input_hashes_unchanged=True,
                source_ids_independently_conserved=True, source_rows=len(original_ids), elapsed_seconds=round(elapsed,3), url_checks=url_verification,
                exit_code=process.returncode, image_id=image, result=result,
                reference_sha256=hashlib.sha256(reference_path.read_bytes()).hexdigest(), campus_sha256=hashlib.sha256(campus_path.read_bytes()).hexdigest(),
                complete_import_commit_tested=False)
            with output.open('x') as stream: json.dump(report,stream,ensure_ascii=False,indent=2);stream.write('\n')
            output.chmod(0o600)
            print(json.dumps({k:v for k,v in report.items() if k!='result'},ensure_ascii=False))
        finally: docker('rm','--force',name)


if __name__=='__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--package',type=Path,required=True)
    parser.add_argument('--references',type=Path,required=True)
    parser.add_argument('--campuses',type=Path,required=True)
    parser.add_argument('--output',type=Path,required=True)
    parser.add_argument('--skip-campus-schools',default='')
    args=parser.parse_args()
    try: run(args.package.resolve(),args.references.resolve(),args.campuses.resolve(),args.output.resolve(),args.skip_campus_schools)
    except Exception as error:
        print(json.dumps(dict(status='ValidationAcceptanceFailed',error_type=type(error).__name__)))
        raise SystemExit(1)
