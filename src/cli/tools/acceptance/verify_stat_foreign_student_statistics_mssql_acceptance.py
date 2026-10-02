#!/usr/bin/env python3
"""Verify normalized foreign-student sources, JSON plans and isolated MSSQL rows.

Uses independent source expansion, full persisted column parity (except runtime
TRX_DATE), numeric totals, grouped totals, key continuity and production DDL.
Credentials are read from SQLCMDPASSWORD; no credential is written to evidence.
"""
import argparse
import collections
from decimal import Decimal, ROUND_HALF_UP
import hashlib
import json
import os
from pathlib import Path
import re
import subprocess

from openpyxl import load_workbook


def sql(args, statement, output=None):
    command = ['sqlcmd', '-S', args.server, '-U', 'sa', '-C', '-b', '-d', args.database,
               '-h', '-1', '-y', '0', '-w', '65535', '-Q', 'SET NOCOUNT ON; ' + statement]
    if output:
        with output.open('w') as stream:
            result = subprocess.run(command, stdout=stream, stderr=subprocess.PIPE, text=True)
    else:
        result = subprocess.run(command, capture_output=True, text=True)
    if result.returncode:
        raise RuntimeError('sqlcmd verification failed')
    return result.stdout.strip() if not output else None


def count(value):
    text = '' if value is None else str(value).strip().replace(',', '')
    if text in ('', '-', '--'):
        return None
    number = Decimal(text)
    assert number >= 0 and number == int(number), text
    return int(number)


def expand_source(path, kind):
    workbook = load_workbook(path, read_only=True, data_only=True)
    try:
        values = iter(workbook.active.values)
        headers = next(values)
        for cells in values:
            if not any(v is not None for v in cells):
                continue
            row = dict(zip(headers, cells))
            def text(header, default='-'):
                val = row.get(header)
                return str(val).strip() if val is not None and str(val).strip() else default
            current = kind == 'current'
            graduate = kind == 'graduate'
            percent = Decimal(text('日間學制境外學位生比例', '0').replace('%', '').replace(',', '')).quantize(Decimal('.01'), rounding=ROUND_HALF_UP) if current else Decimal(0)
            common = dict(universityKey='UNI-' + text('學校代碼').zfill(4), departmentId=text('科系代碼'),
                          departmentName=text('科系名稱'), level=text('等級別'), dns=text('日夜別'),
                          nation=text('國別代碼'), areaName='-', admission='-',
                          foreignPercent=percent, grade='-' if current else 'G' if graduate else text('年級別'),
                          dataType='PERCENTAGE' if current else 'NATION')
            def emit(identity, gender, number):
                return {**common, 'identityStatus': identity, 'gender': gender, 'count': number}
            if current and count(row.get('在學總學生')) is not None:
                yield emit('NormalTotal', '-', count(row['在學總學生']))
            summary = [count(row.get('合計' + suffix)) for suffix in ('', '男', '女')]
            if all(v is not None for v in summary):
                assert summary[0] == summary[1] + summary[2]
            if not graduate:
                for gender, number in zip(('Male', 'Female'), summary[1:]):
                    if number is not None:
                        yield emit('ForeignTotal', gender, number)
            names = ['外籍生' if current else '外國學生', '僑生', '港澳生', '大陸地區來臺學位生']
            for identity, name in zip(('Foreign', 'Overseas', 'Hk', 'China'), names):
                if graduate:
                    name = '畢業' + name
                totals = [count(row.get(name + suffix)) for suffix in ('', '男', '女')]
                if all(v is not None for v in totals):
                    assert totals[0] == totals[1] + totals[2]
                for gender, number in zip(('-', 'Male', 'Female'), totals):
                    if number is not None and (current or gender != '-'):
                        yield emit(identity, gender, number)
    finally:
        workbook.close()


COLUMNS = {
    'RPT_SEQ': 'rptSeq', 'FOREIGN_STUDENT_KEY': 'temporaryForeignStudentKey',
    'FOREIGN_STUDENT_SERIAL_KEY': 'foreignStudentSerialKey', 'RPT_MST_KEY': 'reportMasterKey',
    'DATA_SOURCE': 'dataSource', 'UNIVERSITY_KEY': 'universityKey', 'DEPARTMENT_ID': 'departmentId',
    'DEPARTMENT_NAME': 'departmentName', 'LEVEL': 'level', 'DNS': 'dns', 'NATION': 'nation',
    'AREA_NAME': 'areaName', 'IDENTITY_STATUS': 'identityStatus', 'ADMISSION': 'admission',
    'CLASS': 'class', 'FOREIGN_PERCENT': 'foreignPercent', 'GRADE': 'grade', 'GENDER': 'gender',
    'COUNT': 'count', 'HAVE_DATA': 'haveData', 'ACTIVE': 'active', 'TRX_DATE': None,
    'TRX_USER_KEY': 'transactionUserKey', 'TRX_USER_SERIAL_KEY': 'transactionUserSerialKey', 'DATA_TYPE': 'dataType',
}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--run-dir', required=True, type=Path)
    parser.add_argument('--server', required=True)
    parser.add_argument('--database', required=True)
    parser.add_argument('--ddl', required=True, type=Path)
    parser.add_argument('--output', required=True, type=Path)
    args = parser.parse_args()
    assert os.environ.get('SQLCMDPASSWORD'), 'SQLCMDPASSWORD required'
    out = args.run_dir
    export = out / 'db-ordered.jsonl'
    selection = ','.join('t.[' + c + ']' for c in COLUMNS)
    sql(args, f'SELECT (SELECT {selection} FOR JSON PATH, INCLUDE_NULL_VALUES, WITHOUT_ARRAY_WRAPPER) FROM dbo.STAT_FOREIGN_STUDENT_STATISTICS t ORDER BY t.RPT_SEQ', export)
    dbrows = (json.loads(line, parse_float=Decimal) for line in export.open() if line.strip())
    source_group = collections.defaultdict(lambda: [0, 0, Decimal(0)])
    json_group = collections.defaultdict(lambda: [0, 0, Decimal(0)])
    db_group = collections.defaultdict(lambda: [0, 0, Decimal(0)])
    def aggregate(groups, row):
        key = tuple(row[c] for c in ('dataType', 'identityStatus', 'gender', 'grade'))
        groups[key][0] += 1
        groups[key][1] += row['count'] or 0
        groups[key][2] += row['foreignPercent']
    global_seq = 0
    ledger = []
    provenance = []
    for kind in ('current', 'graduate', 'by-grade'):
        manifest_path = next((out / 'normalized').glob('*statistics-' + kind + '-*.manifest.json'))
        manifest = json.loads(manifest_path.read_text())
        source_path = next((out / 'normalized').glob('*statistics-' + kind + '-*.normalized.xlsx'))
        artifact_path = out / (kind + '-write-plan.json')
        artifact = json.loads(artifact_path.read_text(), parse_float=Decimal)
        source = iter(expand_source(source_path, kind))
        rows = artifact['writePlan']['rows']
        start = global_seq
        for local_seq, planned in enumerate(rows):
            expected = next(source)
            expected.update(reportMasterKey='RPTMST1141', dataSource='STAT', foreignStudentSerialKey=1,
                            haveData='Y', active='N', transactionUserKey='Robot', transactionUserSerialKey=1,
                            **{'class': None})
            for column, value in expected.items():
                assert planned.get(column) == value, (kind, local_seq, 'source/JSON', column)
            assert planned['rptSeq'] == local_seq
            persisted = next(dbrows)
            assert persisted['RPT_SEQ'] == global_seq
            assert persisted['FOREIGN_STUDENT_KEY'] == f'{global_seq + 1:012X}'
            for column, member in COLUMNS.items():
                if column in ('RPT_SEQ', 'FOREIGN_STUDENT_KEY', 'TRX_DATE'):
                    continue
                assert persisted[column] == planned.get(member), (kind, global_seq, 'JSON/DB', column)
            assert re.fullmatch(r'\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}', persisted['TRX_DATE'])
            aggregate(source_group, expected)
            aggregate(json_group, planned)
            aggregate(db_group, {member: persisted[column] for column, member in COLUMNS.items() if member})
            global_seq += 1
        assert next(source, None) is None
        ledger.append({'kind': kind, 'rows': len(rows), 'rptSeqStart': start, 'rptSeqEnd': global_seq - 1})
        provenance.append({'kind': kind, 'normalizedFile': source_path.name,
                           'normalizedSha256': hashlib.sha256(source_path.read_bytes()).hexdigest(),
                           'manifest': manifest, 'writePlanSha256': hashlib.sha256(artifact_path.read_bytes()).hexdigest()})
        del artifact, rows
    assert next(dbrows, None) is None
    assert source_group == json_group == db_group
    sequence = int(sql(args, "SELECT NOW_VALUE FROM SYS_SEQ WHERE ID='SEQ_RPT'"))
    assert sequence == global_seq == 488766
    schema = json.loads(sql(args, "SELECT c.name,TYPE_NAME(c.user_type_id) type,c.max_length,c.precision,c.scale,c.is_nullable FROM sys.columns c WHERE object_id=OBJECT_ID('dbo.STAT_FOREIGN_STUDENT_STATISTICS') ORDER BY c.column_id FOR JSON PATH"))
    ddl = args.ddl.read_text()
    production = re.findall(r'^    \[(\w+)\] (\w+)(?:\((\d+)(?:,\s*(\d+))?\))?( NOT NULL)?[,\n]', ddl, re.M)
    assert len(production) == len(schema) == 25
    for (name, typ, length, scale, required), actual in zip(production, schema):
        assert (name, typ.lower(), not bool(required)) == (actual['name'], actual['type'], bool(actual['is_nullable']))
        if typ.upper() in ('VARCHAR', 'NVARCHAR'):
            assert actual['max_length'] == int(length) * (2 if typ.upper() == 'NVARCHAR' else 1)
        if typ.upper() == 'DECIMAL':
            assert (actual['precision'], actual['scale']) == (int(length), int(scale))
    report = {'schema': 'ipweb.foreign-student.sop-acceptance.v1', 'success': True,
              'database': args.database, 'rows': global_seq, 'sequenceNowValue': sequence,
              'sourceJsonDbRowParity': 'PASS', 'runtimeTrxDateFormat': 'PASS',
              'schemaProductionDdlParity': 'PASS', 'schemaColumns': schema,
              'schemaSourceSha256': hashlib.sha256(args.ddl.read_bytes()).hexdigest(),
              'groupedBucketCount': len(source_group), 'groupedParity': 'PASS',
              'ledger': ledger, 'sourceProvenance': provenance,
              'numericTotals': [{'group': list(key), 'rows': val[0], 'countSum': val[1], 'foreignPercentSum': str(val[2])} for key, val in sorted(source_group.items())]}
    args.output.write_text(json.dumps(report, ensure_ascii=False, indent=2) + '\n')
    print(json.dumps({k: v for k, v in report.items() if k not in ('schemaColumns', 'sourceProvenance', 'numericTotals')}, ensure_ascii=False))


if __name__ == '__main__':
    main()
