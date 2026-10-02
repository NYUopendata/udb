#!/usr/bin/env python3
"""Independent original XLSX -> normalized XLSX -> JSON -> isolated MSSQL oracle.

SQLCMDPASSWORD supplies the credential. This does not execute importer mappings.
Two complete imports verify cross-run key continuity; C=A+B is source evidence,
not an additional rule imposed on the importer.
"""
import argparse
from collections import defaultdict
from decimal import Decimal
import hashlib
import json
from pathlib import Path
import re
import subprocess
from openpyxl import load_workbook

MAPPING = {'大專校院弱勢學生助學金': 'A', '工讀助學金': 'E', '生活助學金': 'B',
           '研究生獎助學金': 'F', '緊急紓困助學金': 'C', '住宿優惠': 'D'}
COLUMNS = dict(RPT_SEQ='rptSeq', ASSISTANCES_KEY='temporaryKey', ASSISTANCES_SERIAL_KEY='serialKey',
               DATA_SOURCE='dataSource', RPT_MST_KEY='reportMasterKey', UNIVERSITY_KEY='universityKey',
               MEASURES_KIND='measuresKind', GENDER='gender', COUNT='count', MOE_DOLLAR='moeDollar',
               SCHOOL_DOLLAR='schoolDollar', HAVE_DATA='haveData', ACTIVE='active', TRX_DATE=None,
               TRX_USER_KEY='transactionUserKey', TRX_USER_SERIAL_KEY='transactionUserSerialKey')


def legacy_int(value):
    text = '' if value is None else str(value).strip()
    if not re.fullmatch(r'[+-]?[0-9]+', text):
        return 0
    value = int(text)
    return value if -(2**31) <= value <= 2**31 - 1 else 0


def rows(path, sheet):
    workbook = load_workbook(path, read_only=True, data_only=True)
    try:
        values = iter(workbook[sheet].values)
        headers = [str(v).strip() for v in next(values)]
        return [dict(zip(headers, ['' if v is None else str(v).strip() for v in cells]))
                for cells in values if any(v is not None for v in cells)]
    finally:
        workbook.close()


def expand(source):
    result = []
    for gender, suffix in [('Male', '男'), ('Female', '女')]:
        for index, row in enumerate(source):
            assert row['學年度'] == '113' and row['學期'] in ('上', '1')
            count = legacy_int(row['補助人數(次)' + suffix])
            moe = legacy_int(row['教育部補助經費(A)' + suffix])
            school = legacy_int(row['學校自籌經費(B)' + suffix])
            assert legacy_int(row['經費總和(C=A+B)' + suffix]) == moe + school, (index, suffix)
            kind = row['助學措施類別']
            result.append(dict(rptSeq=len(result), temporaryKey=f'AS{len(result)+1:010d}', serialKey=1,
                reportMasterKey='RPTMST1131', dataSource='TVEDB', universityKey='UNI-' + row['學校代碼'].zfill(4),
                measuresKind=MAPPING.get(kind, kind), gender=gender, count=count, moeDollar=moe,
                schoolDollar=school, haveData='Y', active='N', transactionUserKey='Robot', transactionUserSerialKey=1))
    return result


def sql(args, query):
    result = subprocess.run(['sqlcmd', '-S', args.server, '-U', 'sa', '-C', '-b', '-d', args.database,
        '-h', '-1', '-y', '0', '-w', '65535', '-Q', 'SET NOCOUNT ON; ' + query], capture_output=True, text=True)
    if result.returncode:
        raise RuntimeError('Isolated SQL verification failed')
    return result.stdout.strip()


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--source', required=True, type=Path)
    parser.add_argument('--normalized', required=True, type=Path)
    parser.add_argument('--sheet', default='工作表1')
    parser.add_argument('--run-dir', required=True, type=Path)
    parser.add_argument('--server', required=True)
    parser.add_argument('--database', required=True)
    parser.add_argument('--ddl', required=True, type=Path)
    parser.add_argument('--output', required=True, type=Path)
    args = parser.parse_args()
    original = rows(args.source, args.sheet)
    normalized = rows(args.normalized, args.sheet)
    assert original == normalized and len(original) == 303
    expected = expand(original)
    artifact = json.loads((args.run_dir / 'write-plan.json').read_text(), parse_float=Decimal)
    assert artifact['writePlan']['rows'] == expected and len(expected) == 606
    assert artifact['persistence']['hasDatabaseSideEffects'] is False
    for label in ['full-json', 'full-mssql', 'second-mssql']:
        outcome = json.loads((args.run_dir / (label + '-outcome.json')).read_text())
        assert outcome['success'] and outcome['sourceRowCount'] == 303 and outcome['preparedRowCount'] == 606
        assert [t['stage'] for t in outcome['stageTraces']] == ['ReadSource', 'Validate', 'ApplyBusinessRules', 'ShapeTarget', 'PrepareWrite', 'Commit', 'ProjectResult']
    exported = sql(args, '''SELECT (SELECT r.* FOR JSON PATH, WITHOUT_ARRAY_WRAPPER, INCLUDE_NULL_VALUES)
        FROM dbo.SIRD_ASSISTANCES_FOR_STUDENT r ORDER BY RPT_SEQ''')
    (args.run_dir / 'db-ordered.jsonl').write_text(exported + '\n')
    database = [json.loads(line, parse_float=Decimal) for line in exported.splitlines() if line.strip()]
    assert len(database) == 1212
    source_groups = defaultdict(lambda: [0, 0, Decimal(0), Decimal(0)])
    db_groups = defaultdict(lambda: [0, 0, Decimal(0), Decimal(0)])
    def group(groups, kind, gender, count, moe, school):
        bucket = groups[kind, gender]
        bucket[0] += 1; bucket[1] += count; bucket[2] += moe; bucket[3] += school
    for index, actual in enumerate(database):
        planned = expected[index % 606]
        assert list(actual) == list(COLUMNS)
        for column, field in COLUMNS.items():
            wanted = index if column == 'RPT_SEQ' else f'{index + 1:012X}' if column == 'ASSISTANCES_KEY' else planned.get(field)
            if column == 'TRX_DATE':
                assert re.fullmatch(r'\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}', actual[column])
            else:
                assert actual[column] == wanted, (index, column, actual[column], wanted)
        group(source_groups, planned['measuresKind'], planned['gender'], planned['count'], planned['moeDollar'], planned['schoolDollar'])
        group(db_groups, actual['MEASURES_KIND'], actual['GENDER'], actual['COUNT'], actual['MOE_DOLLAR'], actual['SCHOOL_DOLLAR'])
    assert source_groups == db_groups
    sequence = int(sql(args, "SELECT NOW_VALUE FROM SYS_SEQ WHERE ID='SEQ_RPT'"))
    assert sequence == 1212
    schema = json.loads(sql(args, '''SELECT c.name, t.name AS sqlType, c.max_length AS maxLength,
        c.precision, c.scale, c.is_nullable AS nullable FROM sys.columns c
        JOIN sys.types t ON c.user_type_id=t.user_type_id
        WHERE c.object_id=OBJECT_ID('dbo.SIRD_ASSISTANCES_FOR_STUDENT') ORDER BY c.column_id FOR JSON PATH'''))
    ddl_columns = re.findall(r'^\s*\[([A-Z_]+)\]\s+(INT|VARCHAR|DECIMAL)(?:\((\d+)(?:,\s*(\d+))?\))?(\s+NOT NULL)?', args.ddl.read_text(), re.M)
    probe = json.loads((args.run_dir / 'datatable-model-schema.json').read_text())
    assert len(ddl_columns) == len(schema) == len(probe['columns']) == len(probe['model']) == 16
    for (name, typ, length, scale, required), db, table, model in zip(ddl_columns, schema, probe['columns'], probe['model']):
        assert name == db['name'] == table['name'] == model['name']
        nullable = not bool(required)
        assert nullable == bool(db['nullable']) == table['nullable'] == model['nullable']
        clr = {'INT': 'Int32', 'VARCHAR': 'String', 'DECIMAL': 'Decimal'}[typ]
        assert clr == table['clrType'] == model['clrType'] and typ.lower() == db['sqlType']
        if typ == 'VARCHAR': assert int(length) == db['maxLength'] == table['maxLength']
        if typ == 'DECIMAL': assert int(length) == db['precision'] and int(scale) == db['scale']
    ledger = json.loads((args.run_dir / 'sequential-ledger.json').read_text())
    assert ledger[0]['before'] == ledger[0]['after'] and ledger[0]['before'].split() == ['0', '0', '-1']
    assert ledger[1]['after'].split() == ['606', '606', '605']
    assert ledger[2]['after'].split() == ['1212', '1212', '1211']
    report = dict(schema='ipweb.student.sird-assistances-for-student.acceptance.v1', success=True,
        sourceRows=303, preparedRowsPerRun=606, mssqlImports=2, databaseRows=1212, sequenceNowValue=sequence,
        normalizedSourceParity='PASS', sourceJsonDbRowParity='PASS', schemaProductionDdlParity='PASS',
        fullSourceCTotalChecks=606, groupedBucketCount=len(source_groups), groupedNumericParity='PASS',
        database=args.database, ledger=ledger, schemaColumns=schema,
        provenance={str(p): hashlib.sha256(p.read_bytes()).hexdigest() for p in [args.source, args.normalized, args.ddl]},
        totals=[dict(kind=k[0], gender=k[1], rows=v[0], count=v[1], moeDollar=str(v[2]), schoolDollar=str(v[3])) for k,v in sorted(source_groups.items())])
    args.output.write_text(json.dumps(report, ensure_ascii=False, indent=2) + '\n')
    print(json.dumps({k:v for k,v in report.items() if k not in ('schemaColumns','provenance','totals','ledger')}))


if __name__ == '__main__':
    main()
