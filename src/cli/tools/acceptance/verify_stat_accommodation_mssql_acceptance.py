#!/usr/bin/env python3
"""Independent workbook -> normalized -> JSON -> MSSQL acceptance.

Credentials come from SQLCMDPASSWORD. Expected lookup keys come from a database
snapshot, so later real-reference replay does not assume simulated keys.
"""
import argparse
from collections import defaultdict
from decimal import Decimal, InvalidOperation, ROUND_HALF_UP
import hashlib
import json
from pathlib import Path
import re
import subprocess
from openpyxl import load_workbook
from acceptance_db.current_university import snapshot_current_universities

COLUMNS = dict(RPT_SEQ='rptSeq', ACCOMMODATION_KEY='temporaryKey', ACCOMMODATION_SERIAL_KEY='serialKey',
    DATA_SOURCE='dataSource', RPT_MST_KEY='reportMasterKey', UNIVERSITY_KEY='universityKey', COUNTY_ID='countyId',
    NUMBER_OF_APPLICANTS='numberOfApplicants', OWNERS_RESIDENCE_MALE='ownersResidenceMale',
    OWNERS_RESIDENCE_FEMALE='ownersResidenceFemale', RENT_RESIDENCE_MALE='rentResidenceMale',
    RENT_RESIDENCE_FEMALE='rentResidenceFemale', RESIDENCE_PERCENT='residencePercent', HAVE_DATA='haveData',
    ACTIVE='active', TRX_DATE=None, TRX_USER_KEY='transactionUserKey', TRX_USER_SERIAL_KEY='transactionUserSerialKey',
    GRADE='grade', OUTSIDE_RESIDENCE_MALE='outsideResidenceMale', OUTSIDE_RESIDENCE_FEMALE='outsideResidenceFemale')
NUMERIC = ['numberOfApplicants', 'ownersResidenceMale', 'ownersResidenceFemale', 'rentResidenceMale',
           'rentResidenceFemale', 'outsideResidenceMale', 'outsideResidenceFemale', 'residencePercent']


def legacy_decimal(raw):
    value = '' if raw is None else str(raw).strip()
    # Contract NumberStyles: parentheses/thousands/decimal/leading sign only.
    negative = value.startswith('(') and value.endswith(')')
    if negative:
        value = value[1:-1]
        if value.startswith(('+', '-')):
            return Decimal(0)
    if not re.fullmatch(r'[+-]?(?:\d[\d,]*(?:\.\d*)?|\.\d+)', value):
        return Decimal(0)
    try:
        number = Decimal(value.replace(',', ''))
        return -number if negative else number
    except InvalidOperation:
        return Decimal(0)


def legacy_int(raw):
    number = legacy_decimal(raw)
    return int(number) if number == number.to_integral_value() and -(2**31) <= number <= 2**31-1 else 0


def round4(value):
    return value.quantize(Decimal('.0001'), rounding=ROUND_HALF_UP)


def clean(raw):
    return '' if raw is None else str(raw).strip()


def source_rows(path, sheet, skip):
    workbook = load_workbook(path, read_only=True, data_only=True)
    try:
        return [[clean(v) for v in row[:17]] for row in list(workbook[sheet].values)[skip:] if any(v is not None for v in row)]
    finally:
        workbook.close()


def cells_equal(left, right):
    if len(left) != len(right):
        return False
    for index, (original, normalized) in enumerate(zip(left, right)):
        if original == normalized:
            continue
        if not 5 <= index <= 15:
            return False
        try:
            # Same IEEE-754 value, not a tolerance; text identifiers stay exact.
            if float(original) != float(normalized):
                return False
        except ValueError:
            return False
    return True


def project(row, grade, index, universities, counties, master):
    numeric = [legacy_int(row[i]) for i in [5, 7, 8, 10, 11, 13, 14]]
    return dict(rptSeq=index, temporaryKey=f'AC{index+1:010d}', serialKey=1,
        reportMasterKey=master, dataSource='STAT', universityKey=universities[row[16].zfill(4)],
        countyId=counties.get(re.sub(r'[\d-]', '', row[4]).strip(), ''), grade=grade,
        **dict(zip(NUMERIC, numeric+[round4(legacy_decimal(row[15]))])),
        haveData='Y', active='N', transactionUserKey='Robot', transactionUserSerialKey=1)


def sql(args, query):
    result = subprocess.run(['sqlcmd', '-S', args.server, '-U', 'sa', '-C', '-b', '-d', args.database,
        '-h', '-1', '-y', '0', '-w', '65535', '-Q', 'SET NOCOUNT ON; '+query], capture_output=True, text=True)
    if result.returncode:
        raise RuntimeError('Isolated SQL verification failed; credentials omitted')
    return result.stdout.strip()


def sql_json(args, query):
    # SQL Server streams FOR JSON in 2033-character chunks; sqlcmd adds line breaks.
    return json.loads("".join(sql(args, query).splitlines()))


def reference_status(mode, source_counties, counties):
    missing = sorted(name for name in source_counties if not counties.get(name))
    return dict(referenceCoverageComplete=not missing, missingCountyNames=missing,
        realReferenceAcceptance='NOT_RUN' if mode == 'simulated' else 'INCOMPLETE' if missing else 'PASS')


def main():
    parser = argparse.ArgumentParser()
    for name in ['source', 'all-normalized', 'freshman-normalized', 'run-dir', 'ddl', 'output']:
        parser.add_argument('--'+name, type=Path, required=True)
    for name in ['server', 'database']:
        parser.add_argument('--'+name, required=True)
    parser.add_argument('--reference-mode', choices=['simulated', 'real'], required=True)
    parser.add_argument('--reference-fixture', type=Path)
    args = parser.parse_args()
    if args.reference_mode == 'simulated' and not args.reference_fixture:
        parser.error('simulated mode requires an explicit reference fixture')
    counties_raw = sql_json(args, "SELECT DATA_NAME, DATA_ID FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE='CITY' FOR JSON PATH")
    universities_raw = snapshot_current_universities(args, sql_json)
    masters = sql_json(args, "SELECT RPT_MST_KEY FROM SYS_RPT_MST WHERE YEAR='114' AND SEMESTER='1' AND ACTIVE='Y' FOR JSON PATH")
    assert len(masters) == 1, 'Replay requires an unambiguous active report master'
    assert len({r['DATA_NAME'] for r in counties_raw}) == len(counties_raw), 'Ambiguous CITY reference'
    assert len({r['ID'] for r in universities_raw}) == len(universities_raw), 'Ambiguous university reference'
    counties = {r['DATA_NAME']:r['DATA_ID'] for r in counties_raw}
    universities = {r['ID']:r['K'] for r in universities_raw}
    master = masters[0]['RPT_MST_KEY']
    if args.reference_mode == 'simulated':
        fixture = json.loads(args.reference_fixture.read_text())
        assert fixture['mode'] == 'simulated'
        assert counties == {r['data_name']:r['data_id'] for r in fixture['rows']}
    refs = dict(referenceMode=args.reference_mode, counties=counties_raw, universities=universities_raw, masters=masters)
    (args.run_dir/'reference-snapshot.json').write_text(json.dumps(refs, ensure_ascii=False, indent=2)+'\n')
    source_counties = set()
    expected = []; subtotal_checks = 0; ratio_checks = 0; ratio_exceptions = []
    for sheet, grade, normalized_path, count in [('校8 ', 'N', args.all_normalized, 166), ('校9', '1', args.freshman_normalized, 163)]:
        original = source_rows(args.source, sheet, 5)
        normalized = source_rows(normalized_path, sheet, 1)
        assert len(original) == len(normalized) == count and all(cells_equal(a,b) for a,b in zip(original,normalized))
        for index, row in enumerate(original):
            source_counties.add(re.sub(r"[\d-]", "", row[4]).strip())
            for total, male, female in [(6,7,8),(9,10,11),(12,13,14)]:
                assert legacy_int(row[total]) == legacy_int(row[male])+legacy_int(row[female]), (sheet,index,total)
                subtotal_checks += 1
            a,b,c = (legacy_int(row[i]) for i in [6,9,12])
            percent = legacy_decimal(row[15])
            calculated = Decimal(100)*(a+b)/(a+b+c) if a+b+c else Decimal(0)
            # Formula checks report anomalies; importer preserves supplied values.
            if abs(calculated-percent) > Decimal('.051'):
                ratio_exceptions.append(dict(sheet=sheet, sourceRow=index+6, sourcePercent=str(percent), calculatedPercent=str(calculated)))
            ratio_checks += 1
            expected.append(project(row, grade, len(expected), universities, counties, master))
    artifact = json.loads((args.run_dir/'write-plan.json').read_text(), parse_float=Decimal)
    assert artifact['writePlan']['rows'] == expected and len(expected) == 329
    assert artifact['persistence']['hasDatabaseSideEffects'] is False
    for label in ['full-json', 'full-mssql', 'second-mssql']:
        outcome = json.loads((args.run_dir/(label+'-outcome.json')).read_text())
        assert outcome['success'] and outcome['sourceRowCount'] == outcome['preparedRowCount'] == 329
        assert [t['stage'] for t in outcome['stageTraces']] == ['ReadSource','Validate','ApplyBusinessRules','ShapeTarget','PrepareWrite','Commit','ProjectResult']
    exported = sql(args, 'SELECT (SELECT r.* FOR JSON PATH, WITHOUT_ARRAY_WRAPPER, INCLUDE_NULL_VALUES) FROM STAT_ACCOMMODATION_STATUS r ORDER BY RPT_SEQ')
    (args.run_dir/'db-ordered.jsonl').write_text(exported+'\n')
    database = [json.loads(line, parse_float=Decimal) for line in exported.splitlines() if line.strip()]
    assert len(database) == 658
    expected_groups = defaultdict(lambda:[Decimal(0)]*9); actual_groups = defaultdict(lambda:[Decimal(0)]*9)
    for index, actual in enumerate(database):
        planned = expected[index%329]
        assert list(actual) == list(COLUMNS)
        for column, field in COLUMNS.items():
            wanted = index if column == 'RPT_SEQ' else f'{index+1:012X}' if column == 'ACCOMMODATION_KEY' else planned.get(field)
            if column == 'TRX_DATE':
                assert re.fullmatch(r'\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}',actual[column])
            else:
                assert actual[column] == wanted,(index,column,actual[column],wanted)
        bucket = (planned['grade'],planned['countyId'])
        expected_groups[bucket] = [x+y for x,y in zip(expected_groups[bucket],[1]+[planned[f] for f in NUMERIC])]
        actual_groups[bucket] = [x+y for x,y in zip(actual_groups[bucket],[1]+[actual[next(c for c,f in COLUMNS.items() if f==field)] for field in NUMERIC])]
    assert expected_groups == actual_groups
    sequence = int(sql(args,"SELECT NOW_VALUE FROM SYS_SEQ WHERE ID='SEQ_RPT'"));assert sequence == 658
    schema = sql_json(args, "SELECT c.name,t.name AS sqlType,c.max_length AS maxLength,c.precision,c.scale,c.is_nullable AS nullable FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id WHERE c.object_id=OBJECT_ID('dbo.STAT_ACCOMMODATION_STATUS') ORDER BY c.column_id FOR JSON PATH")
    ddl_columns = re.findall(r'^\s*\[([A-Z_]+)\]\s+(INT|VARCHAR|DECIMAL)(?:\((\d+)(?:,\s*(\d+))?\))?(\s+NOT NULL)?',args.ddl.read_text(),re.M)
    probe = json.loads((args.run_dir/'datatable-model-schema.json').read_text())
    assert len(ddl_columns)==len(schema)==len(probe['columns'])==len(probe['model'])==21
    for (name,typ,length,scale,required), db, table, model in zip(ddl_columns,schema,probe['columns'],probe['model']):
        assert name==db['name']==table['name']==model['name']
        assert (not bool(required))==bool(db['nullable'])==table['nullable']==model['nullable']
        assert {'INT':'Int32','VARCHAR':'String','DECIMAL':'Decimal'}[typ]==table['clrType']==model['clrType']
        assert typ.lower()==db['sqlType']
        if typ=='VARCHAR':assert int(length)==db['maxLength']==table['maxLength']
        if typ=='DECIMAL':assert int(length)==db['precision'] and int(scale)==db['scale']
    ledger=json.loads((args.run_dir/'sequential-ledger.json').read_text())
    assert ledger[0]['before'].split()==ledger[0]['after'].split()==['0','0','-1']
    assert ledger[1]['after'].split()==['329','329','328']
    assert ledger[2]['after'].split()==['658','658','657']
    paths=[args.source,args.all_normalized,args.freshman_normalized,args.ddl,args.run_dir/'reference-snapshot.json',args.run_dir/'university-lookup-snapshot.json']
    if args.reference_fixture:paths.append(args.reference_fixture)
    coverage = reference_status(args.reference_mode, source_counties, counties)
    report=dict(schema='ipweb.student.stat-accommodation.acceptance.v1',
        success=coverage['referenceCoverageComplete'], referenceMode=args.reference_mode, **coverage,
        sourceRows=329,preparedRowsPerRun=329,databaseRows=658,sequenceNowValue=sequence,
        normalizedSourceParity='PASS',full21ColumnSourceJsonDbParity='PASS',schemaProductionDdlParity='PASS',
        numericBucketCount=len(expected_groups),groupedNumericParity='PASS',subtotalChecks=subtotal_checks,
        sourceRatioFormulaChecks=ratio_checks,sourceRatioFormulaExceptions=ratio_exceptions,
        database=args.database,ledger=ledger,schemaColumns=schema,
        provenance={str(p):hashlib.sha256(p.read_bytes()).hexdigest() for p in paths},
        groupedTotals=[dict(grade=k[0],countyId=k[1],values=[str(x) for x in v]) for k,v in sorted(expected_groups.items())])
    args.output.write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n')
    print(json.dumps({k:v for k,v in report.items() if k not in ('schemaColumns','provenance','groupedTotals','ledger','sourceRatioFormulaExceptions')}))

    return 0 if report['success'] else 2

if __name__=='__main__':
    raise SystemExit(main())
