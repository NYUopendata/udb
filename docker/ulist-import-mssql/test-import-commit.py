#!/usr/bin/env python3
"""Commit and replay a full normalized package against an isolated SQL container; never accepts a production connection."""
import argparse
from collections import Counter
from decimal import Decimal, ROUND_HALF_UP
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
from import_ledger_schema import load as load_import_ledger

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]


def docker(*args):
    return subprocess.check_output(['docker', *args], text=True).strip()


def run(package, reference_path, campus_path, output, skips, after_import=None):
    if output.exists(): raise ValueError('OutputAlreadyExists')
    core_ddl, trace_ddl = load_import_ledger()
    references = json.loads(reference_path.read_text())
    campus = json.loads(campus_path.read_text())['rows']
    schema = json.loads((HERE/'full-schema-source.json').read_text())
    hashes = {p.name: hashlib.sha256(p.read_bytes()).hexdigest() for p in package.iterdir() if p.is_file()}
    container_name = 'ulist-import-commit-' + secrets.token_hex(4)
    password = 'UlistA9!' + secrets.token_hex(24)
    reader_password = 'UlistR9!' + secrets.token_hex(24)
    image = docker('image', 'inspect', 'mcr.microsoft.com/mssql/server:2022-latest', '--format', '{{.Id}}')
    results = output.with_name(output.stem + '-results')
    if results.exists(): raise ValueError('ResultDirectoryExists')
    with tempfile.TemporaryDirectory(prefix='ulist-import-commit-') as directory:
        private = Path(directory)
        env = private/'container.env'
        env.write_text('ACCEPT_EULA=Y\nMSSQL_SA_PASSWORD=' + password + '\nMSSQL_PID=Developer\nMSSQL_MEMORY_LIMIT_MB=1536\n')
        env.chmod(0o600)
        docker('run', '--detach', '--rm', '--name', container_name, '--label', 'udb-purpose=ulist-import-commit',
               '--publish', '127.0.0.1::1433', '--memory', '3g', '--env-file', str(env), image)
        try:
            info = json.loads(docker('inspect', container_name))[0]
            assert info['Config']['Labels']['udb-purpose'] == 'ulist-import-commit' and not info['Mounts']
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
                    cursor.execute('CREATE DATABASE UlistImportCommit COLLATE Chinese_Taiwan_Stroke_CI_AS')
                    cursor.execute('USE UlistImportCommit')
                    cursor.execute((HERE/'01-legacy-schema.sql').read_text())
                    cursor.execute(core_ddl)
                    cursor.execute(trace_ddl)
                    cursor.execute("INSERT dbo.SYS_SEQ(ID,NOW_VALUE) VALUES('SEQ_RPT',100000000)")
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
                    cursor.execute("SELECT CONVERT(nvarchar(80),DATA_ID),CONVERT(nvarchar(800),DATA_NAME) FROM dbo.SSYS_COMBOBOX_LIST WHERE DATA_TYPE='CITY'")
                    assert Counter(cursor.fetchall())==Counter((r['DATA_ID'],r['DATA_NAME']) for r in references['cities']), 'CityReferenceRoundTripMismatch'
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
                    cursor.execute("CREATE LOGIN import_writer WITH PASSWORD='" + password + "'")
                    cursor.execute('CREATE USER import_writer FOR LOGIN import_writer')
                    cursor.execute('ALTER ROLE db_datareader ADD MEMBER import_writer')
                    cursor.execute('ALTER ROLE db_datawriter ADD MEMBER import_writer')
                    before = {}
                    for table in schema['tables']:
                        cursor.execute('SELECT COUNT_BIG(*) FROM dbo.['+table+']'); before[table]=cursor.fetchone()[0]
            manifest = json.loads((package/'manifest.json').read_text())
            child_env = dict(os.environ, ULIST_COMMIT_CONNECTION=f'Server=127.0.0.1,{port};Database=UlistImportCommit;User ID=import_writer;Password={password};Encrypt=True;TrustServerCertificate=True')
            command = [str(ROOT/'src/ulist-cli/artifacts/publish/ulist'), 'import', '--mode', 'commit', '--input', str(package/'standard.xlsx'),
                '--manifest', str(package/'manifest.json'), '--year', str(manifest['year']), '--semester', str(manifest['semester']),
                '--section', manifest['section'], '--source', 'all', '--connection-env', 'ULIST_COMMIT_CONNECTION', '--result-dir', str(results)]
            if skips: command += ['--skip-campus-schools', skips]
            started = time.monotonic()
            process = subprocess.run(command, env=child_env, capture_output=True, text=True)
            elapsed = time.monotonic()-started
            if process.returncode not in (0,2):
                print(process.stdout); raise AssertionError('CliCommitFailed')
            result = json.loads((results/'import-result.json').read_text())
            assert result['Committed'] is True and result['Mode']=='commit'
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
            reported_issues = Counter(tuple(row[i] or '' for i in (0,7,8,9,10,11,12,13,14,15)) for row in list(workbook['Issues'].values)[1:])
            workbook.close()
            first_stdout = json.loads(process.stdout)
            result_hashes = {p.name:hashlib.sha256(p.read_bytes()).hexdigest() for p in results.iterdir()}
            replay = subprocess.run(command, env=child_env, capture_output=True, text=True)
            assert replay.returncode == process.returncode and json.loads(replay.stdout)['Status']=='AlreadyImported'
            assert result_hashes == {p.name:hashlib.sha256(p.read_bytes()).hexdigest() for p in results.iterdir()}
            with pymssql.connect('127.0.0.1', 'import_reader', reader_password, database='UlistImportCommit', port=port, encryption='require') as readonly:
                with readonly.cursor() as cursor:
                    for table, count in before.items():
                        cursor.execute('SELECT COUNT_BIG(*) FROM dbo.['+table+']'); assert cursor.fetchone()[0]==count+result['CandidateTables'].get(table,0)
                    cursor.execute("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'")
                    assert cursor.fetchone()[0] == 100000000+sum(result['CandidateTables'].values())
                    cursor.execute('SELECT SOURCE_ROW_ID FROM dbo.ULIST_IMPORT_SOURCE_RESULT')
                    ids = [r[0] for r in cursor.fetchall()]
                    assert len(ids)==len(original_ids) and set(ids)==original_ids
                    cursor.execute('SELECT COUNT(*) FROM dbo.ULIST_IMPORT_ISSUE')
                    assert cursor.fetchone()[0]==result['Issues']
                    cursor.execute('SELECT COUNT(*) FROM dbo.ULIST_IMPORT_BATCH')
                    assert cursor.fetchone()[0]==1
                    cursor.execute('SELECT COUNT(*) FROM dbo.ULIST_IMPORT_SELECTION')
                    assert cursor.fetchone()[0]==2
                    cursor.execute('SELECT SOURCE_ROW_ID,PROVIDER,TARGET_TABLE,KEY_COLUMN,TARGET_KEY,TOKEN FROM dbo.ULIST_IMPORT_ROW_MAP')
                    database_map = set(cursor.fetchall())
                    fields = ['SourceRowId','Provider','Table','KeyColumn','TargetKey','Token']
                    rows = [json.loads(line) for line in (results/'row-map.jsonl').read_text().splitlines()]
                    assert database_map == {tuple(row[k] for k in fields) for row in rows}
                    assert len(rows) == len(database_map) == sum(result['CandidateTables'].values())
                    # Verify every stored key exists once, and all candidate ACTIVE flags stay N.
                    for table,count in result['CandidateTables'].items():
                        key_columns = {row['KeyColumn'] for row in rows if row['Table']==table}
                        assert len(key_columns)==1
                        key = next(iter(key_columns))
                        assert table in schema['tables'] and key in {c['name'] for c in schema['tables'][table]['columns']}
                        cursor.execute('SELECT COUNT(*) FROM dbo.['+table+'] t JOIN dbo.ULIST_IMPORT_ROW_MAP m ON m.TARGET_KEY=t.['+key+'] WHERE m.TARGET_TABLE=%s AND t.ACTIVE=%s',(table,'N'))
                        assert cursor.fetchone()[0]==count
                    cursor.execute('SELECT ARCHIVE_SHA256,REPORT_ARCHIVE FROM dbo.ULIST_IMPORT_BATCH')
                    stored_hash,archive=cursor.fetchone()
                    assert hashlib.sha256(archive).hexdigest()==stored_hash==first_stdout['ArchiveSha256']
                    cursor.execute('SELECT SOURCE_ROW_ID,CODE,COLUMN_NAME,MESSAGE,DISPOSITION,LEGACY_TABLE,LEGACY_FORM,LEGACY_KIND,CHECK_ID,REPORT_ELIGIBILITY FROM dbo.ULIST_IMPORT_ISSUE')
                    assert reported_issues==Counter(tuple(value or '' for value in row) for row in cursor.fetchall())
                    cursor.execute('SELECT m.SOURCE_ROW_ID,t.TEACHER_NAME,t.CUSTOMIEZ_TEACHER_ID,t.EXPERTISE,t.IS_AGENT,t.AGENT_NAME FROM dbo.SYS_B_TEACHER t JOIN dbo.ULIST_IMPORT_ROW_MAP m ON m.TARGET_KEY=t.TEACHER_KEY WHERE m.TARGET_TABLE=%s',('SYS_B_TEACHER',))
                    teachers = {row[0]:row[1:] for row in cursor.fetchall()}
                    cursor.execute('SELECT m.SOURCE_ROW_ID,t.REQUIRED_CREDIT,t.REQUIRED_YEAR,t.MAX_REQUIRED_YEAR FROM dbo.SYS_B_DEP_DET t JOIN dbo.ULIST_IMPORT_ROW_MAP m ON m.TARGET_KEY=t.DEP_DET_KEY WHERE m.TARGET_TABLE=%s',('SYS_B_DEP_DET',))
                    programs = {row[0]:row[1:] for row in cursor.fetchall()}
                    cursor.execute('SELECT m.SOURCE_ROW_ID,m.PROVIDER,t.COUNTY_ID FROM dbo.SYS_B_UNIVERSITY_AREA t JOIN dbo.ULIST_IMPORT_ROW_MAP m ON m.TARGET_KEY=t.UNIVERSITY_AREA_KEY WHERE m.TARGET_TABLE=%s',('SYS_B_UNIVERSITY_AREA',))
                    campus_counties={row[0]:row[1:] for row in cursor.fetchall()}
                    city_lookup={}
                    for city in references['cities']:city_lookup.setdefault(city['DATA_NAME'],city['DATA_ID'])
                    normalized = openpyxl.load_workbook(package/'standard.xlsx',read_only=True)
                    checked_teachers=checked_programs=checked_counties=0
                    for sheet in normalized:
                        if sheet.title not in ('行政主管','學院主管','系所主管','行政教師','院聘教師','系聘教師','學制','校區'): continue
                        iterator = sheet.values
                        headers = next(iterator)
                        for values in iterator:
                            row = dict(zip(headers,values)); source_id = row['來源列識別碼']
                            if source_id in teachers:
                                manager = sheet.title.endswith('主管')
                                teacher_name,external,expertise,agency,agent_name = teachers[source_id]
                                assert teacher_name==(row['教師姓名'] or '') and external==(row['校庫人員唯一識別碼'] or '')
                                assert expertise==('-' if manager else row['學術專長'] or '')
                                if agency=='Y': assert agent_name==teacher_name
                                checked_teachers+=1
                            if source_id in programs:
                                assert programs[source_id]==tuple(Decimal(row[key]).quantize(Decimal(1),rounding=ROUND_HALF_UP) for key in ('畢業學分','一般修業年限','最高修業年限'))
                                checked_programs+=1
                            if source_id in campus_counties:
                                provider,county=campus_counties[source_id]
                                expected_county=city_lookup.get(row['縣市別名稱'] or '', '') if provider=='HEDB' else (row['縣市別代碼'] or '')
                                assert county==expected_county, 'CampusCountySourceMismatch'
                                checked_counties+=1
                    normalized.close()
                    assert checked_counties==len(campus_counties)==result['CandidateTables']['SYS_B_UNIVERSITY_AREA']
                    assert checked_teachers==len(teachers)==result['CandidateTables']['SYS_B_TEACHER']
                    assert checked_programs==len(programs)==result['CandidateTables']['SYS_B_DEP_DET']
                    # Existing published campuses remain exactly as initialized.
                    cursor.execute("SELECT UNIVERSITY_KEY,CUSTOMIEZ_UNIVERSITY_ID,IMPORT_TYPE,ACTIVE FROM dbo.SYS_B_UNIVERSITY WHERE ACTIVE='Y'")
                    assert set(cursor.fetchall())=={(key,row['CUSTOMIEZ_UNIVERSITY_ID'],'SECOND','Y') for key,row in schools.items()}
                    try: cursor.execute("UPDATE dbo.SYS_B_UNIVERSITY SET ACTIVE='N' WHERE 1=0")
                    except pymssql.Error: denied=True
                    else: denied=False
                    assert denied
            assert hashes=={p.name:hashlib.sha256(p.read_bytes()).hexdigest() for p in package.iterdir() if p.is_file()}
            derived = after_import(port,password,reader_password,child_env,manifest,results) if after_import else None
            report = dict(derived_acceptance=derived,status='Passed', mode='commit', container_only=True, production_used_for_acceptance=False,
                only_candidate_rows_added=True, replay_does_not_allocate_or_write=True,
                source_row_map_verified=True, issues_all_fields_verified=True, url_checks=url_verification,
                teacher_source_fields_verified=checked_teachers, program_decimals_verified=checked_programs, campus_county_fields_verified=checked_counties, city_reference_round_trip_verified=True, published_schools_preserved=True, read_only_account_write_denial_verified=True, input_hashes_unchanged=True,
                source_ids_independently_conserved=True, source_rows=len(original_ids), elapsed_seconds=round(elapsed,3),
                exit_code=process.returncode, image_id=image, result=result,
                reference_sha256=hashlib.sha256(reference_path.read_bytes()).hexdigest(), campus_sha256=hashlib.sha256(campus_path.read_bytes()).hexdigest(),
                complete_import_commit_tested=True, all_fields_vs_legacy_verified=False)

        finally:
            docker('rm','--force',container_name)
            assert container_name not in docker('ps','--all','--format','{{.Names}}').splitlines(), 'ContainerCleanupFailed'
        report['container_removed_verified']=True
        with output.open('x') as stream: json.dump(report,stream,ensure_ascii=False,indent=2);stream.write('\n')
        output.chmod(0o600)
        print(json.dumps({k:v for k,v in report.items() if k!='result'},ensure_ascii=False))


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
        print(json.dumps(dict(status='CommitAcceptanceFailed',error_type=type(error).__name__)))
        raise SystemExit(1)
