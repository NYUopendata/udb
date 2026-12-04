#!/usr/bin/env python3
"""Offline, fail-closed DDL generation for the inspected Ulist catalog shape."""
import argparse
from collections import defaultdict
import json
from pathlib import Path
import re


def identifier(value):
    return '[' + value.replace(']', ']]') + ']'


def sql_type(column):
    name = column['type_name']
    if column['is_user_defined']:
        raise ValueError('UserDefinedTypeRequiresReview')
    if name in ('nvarchar', 'nchar', 'varchar', 'char', 'varbinary', 'binary'):
        length = column['max_length']
        size = 'max' if length == -1 else str(length // (2 if name.startswith('n') else 1))
        return f'{name}({size})'
    if name in ('numeric', 'decimal'):
        return f"{name}({column['precision']},{column['scale']})"
    if name in ('datetime2', 'datetimeoffset', 'time'):
        return f"{name}({column['scale']})"
    if name in ('bigint', 'int', 'smallint', 'tinyint', 'bit', 'datetime', 'smalldatetime', 'date', 'uniqueidentifier', 'real', 'money', 'smallmoney'):
        return name
    if name == 'float':
        return f"float({column['precision']})"
    raise ValueError('UnsupportedSqlType:' + name)


def generate(snapshot):
    statements = ['-- Container-only schema; generated from full-schema-source.json.',
                  '-- Does not reproduce physical filegroups, statistics, compression or server settings.']
    for name, table in snapshot['tables'].items():
        if any(table[kind] for kind in ('checks', 'foreign_keys', 'triggers')):
            raise ValueError('AdditionalDatabaseBehaviorRequiresReview:' + name)
        columns = []
        for c in table['columns']:
            if c['is_computed']:
                raise ValueError('ComputedColumnRequiresReview')
            line = identifier(c['name']) + ' ' + sql_type(c)
            if c['collation_name']:
                if not re.fullmatch(r'[A-Za-z0-9_]+', c['collation_name']):
                    raise ValueError('InvalidCollationName')
                line += ' COLLATE ' + c['collation_name']
            if c['is_identity']:
                line += f" IDENTITY({c['identity_seed']},{c['identity_increment']})"
                if c['identity_not_for_replication']:
                    line += ' NOT FOR REPLICATION'
            line += ' NULL' if c['is_nullable'] else ' NOT NULL'
            if c['default_definition'] is not None:
                line += ' CONSTRAINT ' + identifier(c['default_name']) + ' DEFAULT ' + c['default_definition']
            columns.append('    ' + line)
        indexes = defaultdict(list)
        for index in table['indexes']:
            indexes[index['name']].append(index)
        table_name = '[dbo].' + identifier(name)
        trailing = []
        for index_name, parts in indexes.items():
            index = parts[0]
            if index['type_desc'] not in ('CLUSTERED', 'NONCLUSTERED'):
                raise ValueError('UnsupportedIndexType')
            keys = ', '.join(identifier(p['column_name']) + (' DESC' if p['is_descending_key'] else ' ASC')
                             for p in sorted(parts, key=lambda p: p['key_ordinal']) if p['key_ordinal'])
            included = ', '.join(identifier(p['column_name']) for p in parts if p['is_included_column'])
            options = ' WITH (IGNORE_DUP_KEY = ' + ('ON' if index['ignore_dup_key'] else 'OFF') + ')'
            if index['is_primary_key'] or index['is_unique_constraint']:
                if included or index['has_filter'] or index['is_disabled']:
                    raise ValueError('ConstraintIndexRequiresReview')
                kind = 'PRIMARY KEY' if index['is_primary_key'] else 'UNIQUE'
                columns.append(f"    CONSTRAINT {identifier(index_name)} {kind} {index['type_desc']} ({keys}){options}")
            else:
                sql = f"CREATE {'UNIQUE ' if index['is_unique'] else ''}{index['type_desc']} INDEX {identifier(index_name)} ON {table_name} ({keys})"
                if included:
                    sql += ' INCLUDE (' + included + ')'
                if index['has_filter']:
                    sql += ' WHERE ' + index['filter_definition']
                trailing.append(sql + options + ';')
                if index['is_disabled']:
                    trailing.append(f'ALTER INDEX {identifier(index_name)} ON {table_name} DISABLE;')
        statements.append('CREATE TABLE ' + table_name + ' (\n' + ',\n'.join(columns) + '\n);')
        statements.extend(trailing)
    return '\n\n'.join(statements) + '\n'


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--metadata', type=Path, required=True)
    parser.add_argument('--output', type=Path, required=True)
    args = parser.parse_args()
    ddl = generate(json.loads(args.metadata.read_text()))
    with args.output.open('x') as stream:
        stream.write(ddl)
