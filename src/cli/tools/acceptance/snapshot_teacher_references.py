#!/usr/bin/env python3
"""Capture teacher acceptance references from formal databases using SELECT only."""
import argparse
import datetime
import hashlib
import json
import os
from pathlib import Path
import re
import sys

from snapshot_student_references import capture, ident, SchemaGateError
from bootstrap_acceptance_db import render_sys_seq_seed

HEIP_REFERENCES = ('SYS_B_UNIVERSITY', 'SYS_RPT_MST', 'SSYS_COMBOBOX_LIST',
                   'SYS_SYSTEM_DET', 'OPENDATA_B_SBRD_UNIVERSITY_MTL')
IP_REFERENCES = ('SYS_B_PERIOD',)
TARGETS = ('STAT_TEACHER_INTEGATION_STATISTICS', 'STAT_TEACHER_STATISTICS')
VIEWS = ('OPENDATA_STAT_REGULAR_TEACHER_STATISTICS_REPORT_VIEW',
         'OPENDATA_STAT_T_UNIVERSITY_REGULAR_TEACHER_STATISTICS_REPORT_VIEW',
         'OPENDATA_T_STAT_UNIVERSITY_REGULAR_TEACHER_PREPARE_BY_DEGREE_REPORT_VIEW')


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--output-dir', required=True, type=Path)
    parser.add_argument('--database', required=True)
    args = parser.parse_args()
    if not re.fullmatch(r'IPWEB_TEACHER_REAL_[A-Za-z0-9_]{1,80}', args.database):
        raise ValueError('Destination must be a new IPWEB_TEACHER_REAL_ database')
    if args.output_dir.exists() or args.output_dir.is_symlink():
        raise ValueError('Output directory already exists')

    import pymssql
    secrets = json.load(sys.stdin)
    raw = secrets['HEIP_Conn_Production']
    parts = {key.strip().lower(): value.strip()
             for token in raw.split(';') if '=' in token
             for key, value in [token.split('=', 1)]}
    captured = {}
    view_definitions = {}
    level_reference = []
    for source_database, references in (
            ('HEIP_114_PRODUCTION', HEIP_REFERENCES),
            ('IP_114_PRODUCTION', IP_REFERENCES)):
        connection = pymssql.connect(
            server=parts['data source'], user=parts['user id'], password=parts['password'],
            database=source_database, login_timeout=8, timeout=45, as_dict=True,
            appname='TeacherAcceptanceReferenceReadOnlySnapshot')
        try:
            cursor = connection.cursor()
            tables = (*references, 'SYS_SEQ', *TARGETS) if source_database.startswith('HEIP') else references
            for table in tables:
                record = capture(cursor, table, table in references)
                record['sourceDatabase'] = source_database
                if table == 'OPENDATA_B_SBRD_UNIVERSITY_MTL':
                    record['localShape'] = 'view_projection_table'
                captured[table] = record
            if source_database.startswith('HEIP'):
                cursor.execute("""
                    SELECT DATA_ID, CONVERT(varbinary(max), DATA_NAME) AS DATA_NAME_BYTES,
                           ACTIVE
                    FROM dbo.SSYS_COMBOBOX_LIST
                    WHERE DATA_TYPE = 'LEVEL'
                    ORDER BY SORTING_CODE, DATA_ID
                """)
                level_reference = [dict(code=row['DATA_ID'],
                                        name=row['DATA_NAME_BYTES'].decode('cp950'),
                                        active=row['ACTIVE']) for row in cursor.fetchall()]
                if len(level_reference) != 9 or sum(
                        row == dict(code='B1', name='副學士', active='Y')
                        for row in level_reference) != 1:
                    raise SchemaGateError('Formal LEVEL reference differs from reviewed teacher baseline')
                if any(row['name'] == '專科' for row in level_reference):
                    raise SchemaGateError('Formal LEVEL reference contains an unreviewed 專科 label')
                for view in VIEWS:
                    cursor.execute('SELECT definition FROM sys.sql_modules WHERE object_id=OBJECT_ID(%s)',
                                   ('dbo.' + view,))
                    row = cursor.fetchone()
                    definition = row['definition'] if row else None
                    if not definition or not re.match(r'^\s*CREATE\s+VIEW\b', definition, re.I):
                        raise SchemaGateError('Missing or unsupported view definition: ' + view)
                    view_definitions[view] = definition
        finally:
            connection.rollback()
            connection.close()

    level_verify_path = (Path(__file__).resolve().parents[2] / 'docs/teacher/report-migration/'
                         'teacher-prepared-degree/verify-level-bootstrap.sql')
    level_verify_sql = level_verify_path.read_text()
    if re.search(r'^\s*GO\s*$', level_verify_sql, re.I | re.M):
        raise ValueError('LEVEL verification must stay inside the bootstrap transaction')
    database = args.database
    sql = ["USE master;", f"IF DB_ID(N'{database}') IS NOT NULL THROW 51000, 'Destination already exists', 1;",
           f"EXEC(N'CREATE DATABASE {ident(database)} COLLATE Chinese_Taiwan_Stroke_CI_AS;');",
           'GO', f'USE {ident(database)};', 'SET XACT_ABORT ON;', 'BEGIN TRANSACTION;']
    for table, record in captured.items():
        sql.append(record['ddl'])
        identity_rows = record['rows'] and any(c['is_identity'] for c in record['columns'])
        if identity_rows:
            sql.append('SET IDENTITY_INSERT dbo.' + ident(table) + ' ON;')
        for row in record['rows']:
            sql.append('INSERT INTO dbo.' + ident(table) + ' (' + ','.join(
                ident(c['name']) for c in record['columns']) + ') VALUES (' + row + ');')
        if identity_rows:
            sql.append('SET IDENTITY_INSERT dbo.' + ident(table) + ' OFF;')
    sql.extend([render_sys_seq_seed(), level_verify_sql.rstrip(), 'COMMIT;'])
    for view, definition in view_definitions.items():
        sql.extend(['GO', definition.rstrip(), 'GO'])
    content = '\n'.join(sql) + '\n'
    os.umask(0o077)
    args.output_dir.mkdir(mode=0o700, parents=True, exist_ok=False)
    (args.output_dir / 'bootstrap.sql').write_text(content)
    manifest = dict(schema='ipweb.teacher.formal-reference-snapshot.v1',
                    capturedAt=datetime.datetime.now(datetime.timezone.utc).isoformat(),
                    destination=database, referenceMode='real', formalReplay='NOT_RUN',
                    sqlSha256=hashlib.sha256(content.encode()).hexdigest(), tables=captured,
                    levelReference=level_reference,
                    levelVerificationSqlSha256=hashlib.sha256(level_verify_sql.encode()).hexdigest(),
                    views={name: dict(sourceDatabase='HEIP_114_PRODUCTION',
                                      definitionSha256=hashlib.sha256(definition.encode()).hexdigest())
                           for name, definition in view_definitions.items()})
    (args.output_dir / 'snapshot.json').write_text(json.dumps(manifest, ensure_ascii=False, indent=2))
    print(json.dumps(dict(success=True, output=str(args.output_dir),
                          references={name: len(captured[name]['rows'])
                                      for name in (*HEIP_REFERENCES, *IP_REFERENCES)},
                          targetTables=list(TARGETS), views=list(VIEWS), formalReplay='NOT_RUN')))


if __name__ == '__main__':
    try:
        main()
    except Exception as error:
        print(json.dumps(dict(success=False, errorType=type(error).__name__,
                              error=str(error) if isinstance(error, SchemaGateError) else
                              'Snapshot failed; no database writes performed. Inspect schema/connection locally.')))
        sys.exit(2)
