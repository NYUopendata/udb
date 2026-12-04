#!/usr/bin/env python3
"""Verify original DataTable business columns after a fresh isolated CLI import. No production connection option."""
import argparse
from collections import Counter, defaultdict
from decimal import Decimal, ROUND_HALF_UP
import hashlib
import importlib.util
import json
from pathlib import Path
import re
import pymssql

HERE = Path(__file__).resolve().parent


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def verify_quality(cursor, oracle, verification):
    quality=verification.get('Quality')
    if quality is None:return None  # Older I13 oracle records only business-field projections.
    assert quality['MismatchCount']==0 and quality['OriginalLoopExecuted']
    path=oracle/'expected-quality-issues.jsonl'
    assert digest(path)==quality['ExpectedIssuesSha256']
    columns=('SourceRowId','UniversitySourceRowId','DataKeyToken','Table','Form','Kind','Message')
    expected=Counter(tuple(row[k] for k in columns) for row in (json.loads(line) for line in path.read_text().splitlines()))
    cursor.execute('''SELECT m.SOURCE_ROW_ID,u.SOURCE_ROW_ID,d.TOKEN,t.TABLE_NAME,t.ERROR_DATA_FORM,t.ERROR_DATA_KIND,
        CONVERT(nvarchar(max),t.COMMENT),t.DATA_KEY,
        CASE WHEN EXISTS (SELECT 1 FROM dbo.ULIST_IMPORT_ISSUE i
            WHERE i.BATCH_ID=m.BATCH_ID AND i.SOURCE_ROW_ID=m.SOURCE_ROW_ID AND i.CODE='UL-R23'
            AND i.LEGACY_TABLE=t.TABLE_NAME AND i.LEGACY_FORM=t.ERROR_DATA_FORM
            AND i.LEGACY_KIND=t.ERROR_DATA_KIND AND i.MESSAGE=CONVERT(nvarchar(max),t.COMMENT)) THEN 1 ELSE 0 END
        FROM dbo.SBR_IMPORT_ERROR t
        JOIN dbo.ULIST_IMPORT_ROW_MAP m ON m.TARGET_KEY=t.IMPORT_ERROR_KEY AND m.TARGET_TABLE='SBR_IMPORT_ERROR'
        LEFT JOIN dbo.ULIST_IMPORT_ROW_MAP u ON u.BATCH_ID=m.BATCH_ID AND u.TARGET_KEY=t.UNIVERSITY_KEY AND u.TARGET_TABLE='SYS_B_UNIVERSITY'
        LEFT JOIN dbo.ULIST_IMPORT_ROW_MAP d ON d.BATCH_ID=m.BATCH_ID AND d.TARGET_KEY=t.DATA_KEY
        WHERE m.BATCH_ID=%s''',(verification['Scope']['BatchId'],))
    actual=Counter(); url_issues=0
    for row in cursor.fetchall():
        assert row[1] is not None,'QualityUniversityReferenceMissing'
        if row[7]=='':assert row[2] is None
        else:assert row[2] is not None,'QualityDataReferenceMissing'
        if row[8]: url_issues+=1
        else: actual[(row[0],row[1],row[2] or '',*row[3:7])]+=1
    # Network observations have no legacy equivalent. Parent verifies full source/Excel/ledger
    # coverage; here require exactly one stored URL error per accepted target, without dropping extra rows.
    cursor.execute('''SELECT COUNT(*) FROM dbo.ULIST_IMPORT_ISSUE i
        JOIN dbo.ULIST_IMPORT_ROW_MAP m ON m.BATCH_ID=i.BATCH_ID AND m.SOURCE_ROW_ID=i.SOURCE_ROW_ID AND m.TARGET_TABLE=i.LEGACY_TABLE
        WHERE i.BATCH_ID=%s AND i.CODE='UL-R23' ''',(verification['Scope']['BatchId'],))
    assert url_issues==cursor.fetchone()[0], 'UrlQualityTargetCountMismatch'
    assert actual==expected,'OriginalQualityIssueMismatch'
    assert sum(actual.values())==quality['ExpectedIssueCount']==quality['ActualIssueCount']
    return dict(original_loop_executed=True,normal_membership_supplied_by_candidate_plan=True,
                original_issues=quality['OriginalIssueCount'],verified_issues=sum(actual.values()),
                fields_compared=list(columns),all_values_references_and_multiplicity_equal=True,
                approved_differences=quality['ApprovedDifferences'],expected_sha256=quality['ExpectedIssuesSha256'],
                approved_url_issue_rows_verified_separately=url_issues)


def verify(port, reader_password, results, oracle):
    verification = json.loads((oracle/'verification.json').read_text())
    assert verification['Status']=='Passed' and verification['MismatchCount']==verification['OracleErrors']==0
    assert digest(oracle/'expected-business-rows.jsonl')==verification['ExpectedBusinessRowsSha256']
    imported = json.loads((results/'import-result.json').read_text())
    assert imported['ContentFingerprint']==verification['ContentFingerprint'] and imported['Scope']==verification['Scope']
    assert digest(results/'reference-snapshot.json')==verification['ReferenceSha256'], 'ReferenceScopeChanged'
    assert digest(results/'campus-comparison.json')==verification['CampusSha256'], 'CampusScopeChanged'
    expected = defaultdict(dict)
    with (oracle/'expected-business-rows.jsonl').open() as stream:
        for line in stream:
            row=json.loads(line,parse_float=Decimal)
            table=expected[row['Table']]
            assert row['SourceRowId'] not in table, 'RepeatedProjectionIdentity'
            table[row['SourceRowId']]=row['Values']
    schema=json.loads((HERE/'full-schema-source.json').read_text())['tables']
    cells=0; numeric_changes=0; dates=set(); counts={}
    with pymssql.connect('127.0.0.1','import_reader',reader_password,database='UlistImportCommit',port=port,encryption='require') as connection:
        with connection.cursor() as cursor:
            # This account is created by the parent runner in a new loopback Docker container.
            cursor.execute("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_BATCH")
            assert cursor.fetchone()[0]==1
            for table, rows in expected.items():
                assert table in schema and table!='SBR_IMPORT_ERROR'
                columns={c['name']:c for c in schema[table]['columns']}
                names=sorted(next(iter(rows.values())))
                assert all(sorted(r)==names for r in rows.values()) and all(n in columns for n in names)
                cursor.execute('SELECT DISTINCT KEY_COLUMN FROM dbo.ULIST_IMPORT_ROW_MAP WHERE BATCH_ID=%s AND TARGET_TABLE=%s',
                               (verification['Scope']['BatchId'],table))
                keys=cursor.fetchall();assert len(keys)==1 and keys[0][0] in columns
                def column(name):
                    value='t.['+name+']'
                    return 'CONVERT(nvarchar(max),'+value+')' if columns[name]['type_name'] in ('char','varchar') else value
                sql='SELECT m.SOURCE_ROW_ID,'+','.join(column(n) for n in names)+' FROM dbo.['+table+'] t JOIN dbo.ULIST_IMPORT_ROW_MAP m ON m.TARGET_KEY=t.['+keys[0][0]+'] WHERE m.BATCH_ID=%s AND m.TARGET_TABLE=%s'
                cursor.execute(sql,(verification['Scope']['BatchId'],table))
                seen=set()
                while batch:=cursor.fetchmany(1000):
                    for record in batch:
                        source_id=record[0]
                        assert source_id in rows and source_id not in seen, 'StoredProjectionIdentityMismatch'
                        seen.add(source_id)
                        for name,actual in zip(names,record[1:]):
                            wanted=rows[source_id][name]
                            if name=='TRX_DATE':
                                assert isinstance(actual,str) and re.fullmatch(r'\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}',actual)
                                dates.add(actual);continue
                            if wanted is not None and columns[name]['type_name'] in ('numeric','decimal'):
                                before=Decimal(str(wanted))
                                wanted=before.quantize(Decimal(1).scaleb(-columns[name]['scale']),rounding=ROUND_HALF_UP)
                                numeric_changes+=before!=wanted
                            # No source values enter an assertion message or stdout.
                            assert actual==wanted, f'LegacyProjectionColumnMismatch:{table}:{name}:{source_id}'
                            cells+=1
                assert seen==set(rows), 'StoredProjectionCoverageMismatch'
                assert len(seen)==verification['Tables'][table]==imported['CandidateTables'][table]
                counts[table]=len(seen)
            quality=verify_quality(cursor,oracle,verification)
    assert len(dates)==1, 'ImportTransactionTimestampMismatch'
    assert sum(counts.values())==verification['CheckedRows']
    return dict(status='Passed',original_datatable_business_columns_verified=True,verified_rows=sum(counts.values()),
                verified_cells=cells,tables=counts,numeric_storage_adjustments=numeric_changes,
                timestamp_format_and_single_batch_value_verified=True,reference_and_campus_snapshot_hashes_matched=True,
                original_issue_rows_verified_by_parent_runner=True,relational_keys_verified_by_parent_runner=True,
                compatibility_differences=verification['CompatibilityDifferences'],
                original_quality=quality,
                oracle_sha256=digest(oracle/'verification.json'),expected_rows_sha256=verification['ExpectedBusinessRowsSha256'])


if __name__=='__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--package',type=Path,required=True)
    parser.add_argument('--references',type=Path,required=True)
    parser.add_argument('--campuses',type=Path,required=True)
    parser.add_argument('--oracle',type=Path,required=True)
    parser.add_argument('--output',type=Path,required=True)
    parser.add_argument('--skip-campus-schools',default='')
    args=parser.parse_args()
    spec=importlib.util.spec_from_file_location('import_commit',HERE/'test-import-commit.py')
    parent=importlib.util.module_from_spec(spec);spec.loader.exec_module(parent)
    parent.run(args.package.resolve(),args.references.resolve(),args.campuses.resolve(),args.output.resolve(),args.skip_campus_schools,
                      after_import=lambda port,password,reader_password,env,manifest,results:verify(port,reader_password,results,args.oracle.resolve()))
