#!/usr/bin/env python3
"""SELECT-only formal lookup/schema capture; emit fresh-container SQL, never apply it."""
import argparse
import datetime
import decimal
import hashlib
import json
import math
import os
from pathlib import Path
import re
import sys

import yaml

REFERENCES = ('SYS_B_UNIVERSITY', 'SYS_B_PERIOD', 'SYS_RPT_MST',
              'SSYS_COMBOBOX_LIST', 'SYS_SYSTEM_DET', 'SYS_HEIP_EDU_SYSTEM',
              'OPENDATA_B_SBRD_UNIVERSITY_MTL')


class SchemaGateError(ValueError):
    """Safe diagnostic consisting only of schema object names."""


def ident(value):
    return '[' + value.replace(']', ']]') + ']'


def destination(value):
    if not re.fullmatch(r'IPWEB_STUDENT_REAL_[A-Za-z0-9_]{1,80}', value):
        raise ValueError('Destination must be a new IPWEB_STUDENT_REAL_ database')
    return value


def literal(value):
    if value is None:
        return 'NULL'
    if isinstance(value, bool):
        return str(int(value))
    if isinstance(value, (int, float, decimal.Decimal)):
        if not math.isfinite(value):
            raise ValueError('Nonfinite SQL value')
        return str(value)
    if isinstance(value, bytes):
        return '0x' + value.hex()
    if isinstance(value, (datetime.datetime, datetime.date, datetime.time)):
        value = value.isoformat()
    if isinstance(value, str):
        return "N'" + value.replace("'", "''") + "'"
    raise ValueError('Unsupported SQL value')


def sql_type(column):
    name = column['type']
    if name in ('varchar', 'nvarchar', 'char', 'nchar', 'binary', 'varbinary'):
        size = column['length']
        if size != -1 and name.startswith('n'):
            size //= 2
        return name + '(' + ('max' if size == -1 else str(size)) + ')'
    if name in ('decimal', 'numeric'):
        return f"{name}({column['precision']},{column['scale']})"
    if name in ('datetime2', 'time', 'datetimeoffset'):
        return f"{name}({column['scale']})"
    if name in ('int', 'bigint', 'smallint', 'tinyint', 'bit', 'datetime',
                'smalldatetime', 'date', 'money', 'smallmoney', 'real', 'uniqueidentifier'):
        return name
    if name == 'float':
        return f"float({column['precision']})"
    raise ValueError('Unsupported SQL type: ' + name)


def target_tables(directory):
    names = set()
    def walk(node):
        if isinstance(node, dict):
            if node.get('object_role') == 'target_report_raw_table':
                names.add(node['object_name'])
            for child in node.values():
                walk(child)
        elif isinstance(node, list):
            for child in node:
                walk(child)
    for path in directory.glob('student-*.contract.yaml'):
        walk(yaml.safe_load(path.read_text()))
    if not names or any(not re.fullmatch('[A-Z][A-Z0-9_]+', x) for x in names):
        raise ValueError('Invalid student target inventory')
    return sorted(names)


def query(cursor, sql, args=()):
    cursor.execute(sql, args)
    return cursor.fetchall()


def capture(cursor, table, with_rows):
    full = 'dbo.' + table
    columns = query(cursor, """
      SELECT c.name, t.name AS type, c.max_length AS length, c.precision,
             c.scale, c.is_nullable AS nullable, c.collation_name AS collation,
             d.definition AS default_sql, c.is_identity, c.is_computed,
             CAST(ic.seed_value AS bigint) AS identity_seed,
             CAST(ic.increment_value AS bigint) AS identity_increment
      FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id
      LEFT JOIN sys.default_constraints d ON c.default_object_id=d.object_id
      LEFT JOIN sys.identity_columns ic ON ic.object_id=c.object_id AND ic.column_id=c.column_id
      WHERE c.object_id=OBJECT_ID(%s) ORDER BY c.column_id
    """, (full,))
    if not columns or any(c['is_computed'] for c in columns):
        raise SchemaGateError('Missing object or unsupported generated columns: ' + table)
    unsupported = query(cursor, """
      SELECT
       (SELECT COUNT(*) FROM sys.foreign_keys WHERE parent_object_id=OBJECT_ID(%s))+
       (SELECT COUNT(*) FROM sys.check_constraints WHERE parent_object_id=OBJECT_ID(%s)) AS n
    """, (full,) * 2)[0]['n']
    triggers = query(cursor, 'SELECT name FROM sys.triggers WHERE parent_id=OBJECT_ID(%s)', (full,))
    if triggers and not with_rows:
        unsupported += len(triggers)
    if unsupported:
        raise SchemaGateError('Unsupported constraints require schema review: ' + table)
    keys = query(cursor, """
      SELECT c.name, i.type_desc, ic.is_descending_key AS descending_key
      FROM sys.indexes i JOIN sys.index_columns ic
        ON i.object_id=ic.object_id AND i.index_id=ic.index_id
      JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id
      WHERE i.object_id=OBJECT_ID(%s) AND i.is_primary_key=1
      ORDER BY ic.key_ordinal
    """, (full,))
    lines = []
    for c in columns:
        line = ident(c['name']) + ' ' + sql_type(c)
        if c['is_identity']:
            line += f" IDENTITY({c['identity_seed']},{c['identity_increment']})"
        if c['collation']:
            if not re.fullmatch(r'[A-Za-z0-9_]+', c['collation']):
                raise SchemaGateError('Unsupported collation token: ' + table)
            line += ' COLLATE ' + c['collation']
        line += ' NULL' if c['nullable'] else ' NOT NULL'
        if c['default_sql']:
            line += ' DEFAULT ' + c['default_sql']
        lines.append(line)
    if keys:
        lines.append('PRIMARY KEY ' + keys[0]['type_desc'] + ' (' + ','.join(
            ident(k['name']) + (' DESC' if k['descending_key'] else ' ASC') for k in keys) + ')')
    ddl = 'CREATE TABLE dbo.' + ident(table) + ' (\n  ' + ',\n  '.join(lines) + '\n);'
    unique_indexes = query(cursor, '''
      SELECT i.name AS index_name, i.type_desc, i.filter_definition, c.name,
             ic.is_descending_key AS descending_key
      FROM sys.indexes i JOIN sys.index_columns ic
        ON i.object_id=ic.object_id AND i.index_id=ic.index_id
      JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id
      WHERE i.object_id=OBJECT_ID(%s) AND i.is_primary_key=0 AND i.is_unique=1
        AND ic.key_ordinal>0 ORDER BY i.index_id, ic.key_ordinal
    ''', (full,))
    grouped = {}
    for index in unique_indexes:
        grouped.setdefault(index['index_name'], []).append(index)
    for name, parts in grouped.items():
        first = parts[0]
        ddl += '\nCREATE UNIQUE ' + first['type_desc'] + ' INDEX ' + ident(name)
        ddl += ' ON dbo.' + ident(table) + ' (' + ','.join(ident(p['name']) +
            (' DESC' if p['descending_key'] else ' ASC') for p in parts) + ')'
        if first['filter_definition']:
            ddl += ' WHERE ' + first['filter_definition']
        ddl += ';'
    rows = []
    if with_rows:
        # SQL Server varchar uses each column's codepage. Capture bytes, not the
        # driver's negotiated text decoding, to preserve Big5 and trailing spaces.
        projections = [('CONVERT(varbinary(max),' + ident(c['name']) + ') AS ' + ident(c['name']))
                       if c['type'] in ('varchar', 'char') else ident(c['name']) for c in columns]
        data = query(cursor, 'SELECT ' + ','.join(projections)
                     + ' FROM dbo.' + ident(table))
        rows = sorted([','.join(literal(row[c['name']]) for c in columns) for row in data])
    return dict(columns=columns, primaryKey=keys, uniqueIndexes=unique_indexes,
                omittedReferenceTriggers=triggers, ddl=ddl, rows=rows)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--output-dir', required=True, type=Path)
    parser.add_argument('--database', required=True, type=destination)
    args = parser.parse_args()
    import pymssql
    # stdin is the sole secret input; never print connection strings or DB exceptions.
    secrets = json.load(sys.stdin)
    raw = secrets['HEIP_Conn_Production']
    parts = {k.strip().lower(): v.strip() for token in raw.split(';') if '=' in token
             for k, v in [token.split('=', 1)]}
    root = Path(__file__).resolve().parents[2]
    targets = target_tables(root / 'docs/contracts')
    captured = {}
    for database in ('HEIP_114_PRODUCTION', 'IP_114_PRODUCTION'):
        connection = pymssql.connect(server=parts['data source'], user=parts['user id'],
            password=parts['password'], database=database, login_timeout=8, timeout=30,
            as_dict=True, appname='StudentAcceptanceReadOnlySnapshot')
        try:
            cursor = connection.cursor()
            for table in (*REFERENCES, 'SYS_SEQ', *targets):
                source = 'IP_114_PRODUCTION' if table == 'SYS_B_PERIOD' else 'HEIP_114_PRODUCTION'
                if source != database:
                    continue
                record = capture(cursor, table, table in REFERENCES)
                record['sourceDatabase'] = database
                if table == 'OPENDATA_B_SBRD_UNIVERSITY_MTL':
                    record['localShape'] = 'view_projection_table'
                captured[table] = record
        finally:
            connection.rollback()
            connection.close()
    db = args.database
    sql = ["USE master;", f"IF DB_ID(N'{db}') IS NOT NULL THROW 51000, 'Destination already exists', 1;",
           f"EXEC(N'CREATE DATABASE {ident(db)} COLLATE Chinese_Taiwan_Stroke_CI_AS;');", 'GO',
           f'USE {ident(db)};', 'SET XACT_ABORT ON;', 'BEGIN TRANSACTION;']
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
    from bootstrap_acceptance_db import render_sys_seq_seed
    sql.extend([render_sys_seq_seed(), 'COMMIT;'])
    content = '\n'.join(sql) + '\n'
    # Refuse overwrite; outputs can contain audit identifiers and stay local.
    os.umask(0o077)
    args.output_dir.mkdir(parents=True, exist_ok=False)
    (args.output_dir / 'bootstrap.sql').write_text(content)
    manifest = dict(schema='ipweb.student.formal-reference-snapshot.v1',
        capturedAt=datetime.datetime.now(datetime.timezone.utc).isoformat(),
        destination=db, referenceMode='real', formalReplay='NOT_RUN',
        sqlSha256=hashlib.sha256(content.encode()).hexdigest(), tables=captured)
    (args.output_dir / 'snapshot.json').write_text(json.dumps(manifest, ensure_ascii=False, indent=2))
    print(json.dumps(dict(success=True, output=str(args.output_dir), targetTables=len(targets),
        references={t: len(captured[t]['rows']) for t in REFERENCES}, formalReplay='NOT_RUN')))


if __name__ == '__main__':
    try:
        main()
    except Exception as error:
        print(json.dumps(dict(success=False, errorType=type(error).__name__,
            error=str(error) if isinstance(error, SchemaGateError) else
            'Snapshot failed; no database writes performed. Inspect schema/connection locally.')))
        sys.exit(2)
