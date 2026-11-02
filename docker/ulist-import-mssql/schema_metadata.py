#!/usr/bin/env python3
"""Read SQL Server catalog metadata only; never execute generated DDL here."""
import argparse
import json
from pathlib import Path
import sys
import xml.etree.ElementTree as ET

TARGET_TABLES = (
    'SYS_B_UNIVERSITY', 'SYS_B_UNIVERSITY_DETAIL', 'SYS_B_UNIVERSITY_AREA',
    'SYS_B_UNI_TEA', 'SYS_B_UNIT', 'SYS_B_COLLEGE', 'SYS_B_COLLEGE_WRONG',
    'SYS_B_COL_TEA', 'SYS_B_COLLEGE_GROUP', 'SYS_B_DEPARTMENT',
    'SYS_B_DEPARTMENT_WRONG', 'SYS_B_DEP_DET_WRONG', 'SYS_B_DEP_DET',
    'SYS_B_DEP_TEA', 'SYS_B_TEACHER', 'SYS_B_TEACHER_WRONG',
    'SBR_IMPORT_ERROR', 'QC_TEACHER_EXPERTISE', 'SYS_RPT_TEACHER_QUERY',
)
REFERENCE_TABLES = (
    'SYS_B_PERIOD', 'SYS_RPT_MST', 'SYS_SYSTEM_DET', 'SSYS_COMBOBOX_LIST',
    'ORAGAN_RELATION', 'SYS_QUERY_EDU_SYSTEM', 'SYS_SEQ',
)
TABLES = TARGET_TABLES + REFERENCE_TABLES

# Each query is a fixed SELECT with parameters. There are no write statements,
# stored procedure calls, dynamic SQL, or business data reads in this collector.
QUERIES = {
    'columns': """
SELECT c.column_id, c.name, ty.name AS type_name, ty.is_user_defined,
 c.max_length, c.precision, c.scale, c.is_nullable, c.collation_name,
 c.is_identity, CONVERT(bigint,ic.seed_value) AS identity_seed,
 CONVERT(bigint,ic.increment_value) AS identity_increment,
 ic.is_not_for_replication AS identity_not_for_replication,
 c.is_computed, cc.definition AS computed_definition, cc.is_persisted,
 dc.name AS default_name, dc.definition AS default_definition
FROM sys.columns c JOIN sys.types ty ON ty.user_type_id=c.user_type_id
LEFT JOIN sys.identity_columns ic ON ic.object_id=c.object_id AND ic.column_id=c.column_id
LEFT JOIN sys.computed_columns cc ON cc.object_id=c.object_id AND cc.column_id=c.column_id
LEFT JOIN sys.default_constraints dc ON dc.object_id=c.default_object_id
WHERE c.object_id=OBJECT_ID(%s,'U') ORDER BY c.column_id""",
    'indexes': """
SELECT i.name, i.type_desc, i.is_unique, i.is_primary_key, i.is_unique_constraint,
 i.is_disabled, i.has_filter, i.filter_definition, i.ignore_dup_key,
 ic.key_ordinal, ic.index_column_id, ic.is_descending_key, ic.is_included_column,
 c.name AS column_name
FROM sys.indexes i JOIN sys.index_columns ic
 ON ic.object_id=i.object_id AND ic.index_id=i.index_id
JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id
WHERE i.object_id=OBJECT_ID(%s,'U') AND i.index_id>0 AND i.is_hypothetical=0
ORDER BY i.index_id,ic.index_column_id""",
    'checks': """
SELECT name, definition, is_disabled, is_not_trusted, is_not_for_replication
FROM sys.check_constraints WHERE parent_object_id=OBJECT_ID(%s,'U') ORDER BY name""",
    'foreign_keys': """
SELECT fk.name, OBJECT_SCHEMA_NAME(fk.referenced_object_id) AS referenced_schema,
 OBJECT_NAME(fk.referenced_object_id) AS referenced_table,
 pc.name AS column_name, rc.name AS referenced_column, fkc.constraint_column_id,
 fk.delete_referential_action_desc AS on_delete, fk.update_referential_action_desc AS on_update,
 fk.is_disabled, fk.is_not_trusted, fk.is_not_for_replication
FROM sys.foreign_keys fk JOIN sys.foreign_key_columns fkc ON fkc.constraint_object_id=fk.object_id
JOIN sys.columns pc ON pc.object_id=fkc.parent_object_id AND pc.column_id=fkc.parent_column_id
JOIN sys.columns rc ON rc.object_id=fkc.referenced_object_id AND rc.column_id=fkc.referenced_column_id
WHERE fk.parent_object_id=OBJECT_ID(%s,'U') ORDER BY fk.name,fkc.constraint_column_id""",
    'triggers': """
SELECT t.name,t.is_disabled,t.is_instead_of_trigger,m.definition
FROM sys.triggers t LEFT JOIN sys.sql_modules m ON m.object_id=t.object_id
WHERE t.parent_id=OBJECT_ID(%s,'U') ORDER BY t.name""",
}


def collect(connection):
    """Same catalog projection is used against source and a fresh container."""
    with connection.cursor(as_dict=True) as cursor:
        cursor.execute("SELECT DB_NAME() AS database_name, CONVERT(nvarchar(128),DATABASEPROPERTYEX(DB_NAME(),'Collation')) AS collation_name, HAS_PERMS_BY_NAME(DB_NAME(),'DATABASE','VIEW DEFINITION') AS can_view_definition")
        database = cursor.fetchone()
        if database['can_view_definition'] != 1:
            raise ValueError('ViewDefinitionPermissionRequired')
        tables = {}
        for name in TABLES:
            table = {}
            for kind, sql in QUERIES.items():
                cursor.execute(sql, ('dbo.' + name,))
                table[kind] = cursor.fetchall()
            if not table['columns']:
                raise ValueError('RequiredTableMissing:' + name)
            tables[name] = table
        cursor.execute("SELECT m.definition FROM sys.sql_modules m WHERE m.object_id=OBJECT_ID(%s,'V')", ('dbo.ULISTBOOK_UNIVERSITY_LIST',))
        view = cursor.fetchone()
        cursor.execute("SELECT name,type_desc FROM sys.objects WHERE name=%s ORDER BY type_desc", ('SEQ_RPT',))
        sequence_objects = cursor.fetchall()
    return dict(schema_version='ulist.database-schema.v1', database=database,
                target_tables=list(TARGET_TABLES), reference_tables=list(REFERENCE_TABLES),
                tables=tables, book_view_definition=view['definition'] if view else None,
                seq_rpt_objects=sequence_objects)


def read_config(path):
    root = ET.parse(path).getroot()
    value = next(e.get('connectionString') for e in root.findall('./connectionStrings/add') if e.get('name') == 'IP_Conn')
    return {k.strip().lower(): v.strip() for k, v in (part.split('=', 1) for part in value.split(';') if '=' in part)}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--config', type=Path, required=True)
    parser.add_argument('--output', type=Path, required=True)
    args = parser.parse_args()
    if args.output.exists():
        raise ValueError('OutputAlreadyExists')
    import pymssql
    config = read_config(args.config)
    with pymssql.connect(server=config['data source'], user=config['user id'], password=config['password'],
                        database=config['initial catalog'], encryption='require', read_only=True,
                        login_timeout=10, timeout=30, appname='UlistSchemaReadOnly') as connection:
        result = collect(connection)
    with args.output.open('x') as stream:
        json.dump(result, stream, ensure_ascii=False, indent=2)
        stream.write('\n')
    args.output.chmod(0o600)
    print(json.dumps(dict(status='MetadataReadOnly', tables=len(result['tables']),
                         columns=sum(len(t['columns']) for t in result['tables'].values()))))


if __name__ == '__main__':
    try:
        main()
    except Exception as error:
        # Drivers may include server names or credentials in exception messages.
        print(json.dumps(dict(status='SchemaReadFailed', error_type=type(error).__name__)), file=sys.stderr)
        raise SystemExit(3)
