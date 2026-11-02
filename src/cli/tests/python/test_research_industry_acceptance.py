import hashlib
import json
import sys
from pathlib import Path

import pytest
from openpyxl import Workbook

sys.path.insert(0, str(Path(__file__).resolve().parents[2] / 'tools' / 'acceptance'))
import research_industry_acceptance as subject


@pytest.mark.parametrize(('raw', 'expected'), [('1,234.5', 1235), ('(1.5)', -2), ('-1.5', -2), ('+0.49', 0)])
def test_amount_rounding(raw, expected):
    assert subject.amount(raw) == expected


@pytest.mark.parametrize('raw', ['', '1e3', '--1', 'NaN'])
def test_amount_rejects_invalid(raw):
    with pytest.raises(ValueError):
        subject.amount(raw)


def test_twelve_buckets_preserve_total_and_negative():
    result = subject.expand_rows([['113', '0001', '校', '-', *map(str, range(-1, 11))]], '/高教/技專/統計處/file.xlsx', {'0001': 'UT-0001'})
    assert len(result) == 12
    assert [(r['FUND_CATEGORY'], r['PROJECT_CATEGORY']) for r in result] == [('T','N'),('G','A'),('G','B'),('G','C'),('G','D'),('G','E1'),('E','A'),('E','B'),('E','D'),('O','A'),('O','B'),('O','D')]
    assert result[0]['NT'] == -1
    assert {r['DATA_SOURCE'] for r in result} == {'STAT'}
    assert {r['UNIVERSITY_KEY'] for r in result} == {'UT-0001'}


def make_source(tmp_path, bad_row=None):
    path = tmp_path / 'source.xlsx'
    workbook = Workbook()
    workbook.active.title = 'data'
    workbook.active.append([str(i) for i in range(16)])
    workbook.active.append(['113','0001','校','單位', *([1]*12)])
    if bad_row:
        workbook.active.append(bad_row)
    workbook.save(path)
    return path, hashlib.sha256(path.read_bytes()).hexdigest()


def test_read_source_exact_and_hash(tmp_path):
    path, sha = make_source(tmp_path)
    assert subject.source_rows(path, 'data', sha, [str(i) for i in range(16)])[0][3] == '單位'
    with pytest.raises(ValueError, match='hash'):
        subject.source_rows(path, 'data', '0'*64, [str(i) for i in range(16)])


@pytest.mark.parametrize('bad', [[' ']*16, ['=1+1']+['x']*15])
def test_source_rejects_unproved_blank_or_formula(tmp_path, bad):
    path, sha = make_source(tmp_path, bad)
    with pytest.raises(ValueError):
        subject.source_rows(path, 'data', sha, [str(i) for i in range(16)])


def test_empty_inline_string_row_is_not_physical_blank(tmp_path):
    path, _ = make_source(tmp_path)
    from openpyxl import load_workbook
    workbook = load_workbook(path)
    workbook.active.append([''] * 16)
    workbook.active.append(['113','0001','校','後列',*([2]*12)])
    workbook.save(path)
    workbook.close()
    reopened = load_workbook(path, read_only=True, data_only=False)
    ambiguous = list(reopened.active.iter_rows())[2]
    assert all(cell.value is None and cell.data_type == 'inlineStr' for cell in ambiguous)
    reopened.close()
    with pytest.raises(ValueError, match='Text blank'):
        subject.source_rows(path, 'data', subject.sha256(path), [str(i) for i in range(16)])


def test_identity_overlay_is_explicit_and_not_business_sequence():
    source = 'CREATE TABLE [dbo].[SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT] (\n[RPT_SEQ] int NOT NULL,\n[NT] decimal(12,0));'
    result = subject.identity_overlay(source, 101, 3)
    assert '[RPT_SEQ] int IDENTITY(101,3) NOT NULL' in result
    assert 'SYS_SEQ' not in result
    with pytest.raises(ValueError):
        subject.identity_overlay(result, 101, 3)


@pytest.mark.parametrize('endpoint,database', [('production,1433','IPWEB_TEST'),('127.0.0.1,0','IPWEB_TEST'),('127.0.0.1,14346','master')])
def test_nonisolated_endpoint_rejected(endpoint, database):
    with pytest.raises(ValueError):
        subject.require_endpoint(endpoint, database)


def test_explicit_loopback_endpoint_not_fixed_to_one_run():
    subject.require_endpoint('127.0.0.1,14499', 'IPWEB_RESEARCH_OTHER')


def test_overlay_updates_manifest_hash_and_preserves_base_provenance(tmp_path):
    sql = tmp_path / '02-slice-target-schema.sql'
    sql.write_text('CREATE TABLE [dbo].[SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT] ([RPT_SEQ] int NOT NULL);')
    old_hash = subject.sha256(sql)
    manifest = tmp_path / 'bootstrap-summary.json'
    manifest.write_text(json.dumps({'artifacts': {sql.name: {'path':sql.name,'sha256':old_hash,'size':sql.stat().st_size}}}))
    subject.update_overlay_manifest(tmp_path, 101, 3)
    result = json.loads(manifest.read_text())
    assert result['artifacts'][sql.name]['sha256'] == subject.sha256(sql)
    assert result['offlineOverlay']['baseSchemaSha256'] == old_hash
    assert result['offlineOverlay']['formalMetadata'] == 'NOT_VERIFIED'
    assert result['offlineOverlay']['seed'] == 101
    assert result['offlineOverlay']['increment'] == 3


def test_overlay_rejects_stale_manifest_before_mutation(tmp_path):
    sql = tmp_path / '02-slice-target-schema.sql'
    original = 'CREATE TABLE [dbo].[SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT] ([RPT_SEQ] int NOT NULL);'
    sql.write_text(original)
    (tmp_path/'bootstrap-summary.json').write_text(json.dumps({'artifacts': {sql.name:{'sha256':'0'*64}}}))
    with pytest.raises(ValueError, match='hash'):
        subject.update_overlay_manifest(tmp_path, 101, 3)
    assert sql.read_text() == original


def full_row():
    expected = subject.expand_rows([['113','0001','校','單位',*(['1']*12)]],'/高教/a.xlsx',{'0001':'UT-0001'})
    actual = [dict(row,RPT_SEQ=101+i*3,RESEARCH_PROJECT_KEY=f'{8+i:012X}',TRX_DATE='2026/01/01 01:02:03') for i,row in enumerate(expected)]
    return actual, expected


def test_compare_all_fifteen_columns_and_sequence():
    actual, expected = full_row()
    subject.compare_rows(actual,expected,7)
    actual[3]['REPRESENTATIVE_UNIT'] = '?'
    with pytest.raises(ValueError):
        subject.compare_rows(actual,expected,7)


def test_compare_json_placeholder_and_timestamp():
    actual, expected = full_row()
    for row in actual:
        row.update(RPT_SEQ=0,RESEARCH_PROJECT_KEY='000000000000')
    subject.compare_rows(actual,expected,0,True)
    actual[0]['TRX_DATE'] = '2026/01/01'
    with pytest.raises(ValueError):
        subject.compare_rows(actual,expected,0,True)


def test_json_rejects_client_predicted_identity():
    actual, expected = full_row()
    for i, row in enumerate(actual):
        row.update(RPT_SEQ=i, RESEARCH_PROJECT_KEY='000000000000')
    with pytest.raises(ValueError, match='placeholder'):
        subject.compare_rows(actual, expected, 0, True)


def test_existing_all_rows_must_remain_identical():
    actual, _ = full_row()
    extended = [*actual, dict(actual[-1],RPT_SEQ=999)]
    subject.compare_existing(actual,extended)
    extended[5] = dict(extended[5],ACTIVE='Y')
    with pytest.raises(ValueError):
        subject.compare_existing(actual,extended)


def test_schema_identity_is_not_inferred_from_business_keys():
    sizes = [4,12,4,12,4,12,12,12,9,1,1,19,12,4,100]
    integers = {'RPT_SEQ','RESEARCH_PROJECT_SERIAL_KEY','YEAR','TRX_USER_SERIAL_KEY'}
    metadata = [dict(name=name,type='int' if name in integers else 'decimal' if name=='NT' else 'varchar',max_length=sizes[i],precision=12 if name=='NT' else 0,scale=0,is_nullable=name=='REPRESENTATIVE_UNIT',is_identity=name=='RPT_SEQ',seed=101 if name=='RPT_SEQ' else None,increment=3 if name=='RPT_SEQ' else None) for i,name in enumerate(subject.COLUMNS)]
    subject.verify_schema(metadata,101,3)
    metadata[0]['is_identity'] = False
    with pytest.raises(ValueError):
        subject.verify_schema(metadata,101,3)
