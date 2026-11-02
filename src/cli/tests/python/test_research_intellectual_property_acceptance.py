import sys
from decimal import Decimal
from pathlib import Path

import pytest

sys.path.insert(0, str(Path(__file__).resolve().parents[2] / 'tools' / 'acceptance'))
import research_intellectual_property_acceptance as subject


def source_rows():
    return [['113', '0001', '校', '單位', kind, *([value] * 11)] for kind, value in
            [('現金金額', '1.25'), ('股票股數', '2'), ('股票股價', '3.1'),
             ('其他項目說明', '0'), ('其他合計金額', '-4')]]


def expected_rows(rows=None):
    return subject.expand_rows(rows or source_rows(), '/高教/技專/統計處/a.xlsx', {'0001': 'UT-0001'})


def test_complete_group_preserves_four_kinds_eleven_organizations_and_decimal():
    rows = expected_rows()
    assert len(rows) == 44
    assert [r['ORGANIZE'] for r in rows[:11]] == list('ABCDEHIJKLM')
    assert [rows[i]['KIND'] for i in (0, 11, 22, 33)] == ['Cash', 'Shares', 'Price of shares', 'Other']
    assert [rows[i]['DOLLAR'] for i in (0, 11, 22, 33)] == [Decimal('1.25'), Decimal('2'), Decimal('3.1'), Decimal('-4')]
    assert rows[-1]['COMMENT'] == '0'
    assert {r['DATA_SOURCE'] for r in rows} == {'STAT'}


def test_pairing_not_dependent_on_measure_row_order():
    assert expected_rows(list(reversed(source_rows()))) == expected_rows()


@pytest.mark.parametrize('change', ['missing', 'duplicate', 'unknown', 'precision'])
def test_invalid_source_cannot_create_a_passing_oracle(change):
    rows = source_rows()
    if change == 'missing': rows.pop()
    if change == 'duplicate': rows.append(rows[0])
    if change == 'unknown': rows[0][4] = '不明'
    if change == 'precision': rows[0][5] = '1.001'
    with pytest.raises(ValueError): expected_rows(rows)


def actual_rows():
    return [dict(row, RPT_SEQ=101+i*3, INTELLECTUAL_KEY=f'{8+i:012X}', TRX_DATE='2026/10/04 12:34:56')
            for i, row in enumerate(expected_rows())]


def test_all_columns_and_small_decimal_difference():
    actual = actual_rows()
    subject.compare_rows(actual, expected_rows(), 7)
    actual[0]['DOLLAR'] += Decimal('0.01')
    with pytest.raises(ValueError): subject.compare_rows(actual, expected_rows(), 7)


@pytest.mark.parametrize('column,value', [('COMMENT', 'changed'), ('REPRESENTATIVE_UNIT', '?'),
                                        ('INTELLECTUAL_KEY', 'wrong'), ('TRX_DATE', '2026/10/04')])
def test_text_key_audit_differences_are_detected(column, value):
    rows = actual_rows(); rows[0][column] = value
    with pytest.raises(ValueError): subject.compare_rows(rows, expected_rows(), 7)


def test_json_uses_zero_placeholder_not_client_identity_allocation():
    rows = [dict(r, RPT_SEQ=0, INTELLECTUAL_KEY='000000000000') for r in actual_rows()]
    subject.compare_rows(rows, expected_rows(), 0, True)
    rows[1]['RPT_SEQ'] = 1
    with pytest.raises(ValueError): subject.compare_rows(rows, expected_rows(), 0, True)


@pytest.mark.parametrize('endpoint,database', [('production,1433', 'IPWEB_TEST'),
                                            ('127.0.0.1,14349', 'master'), ('127.0.0.1,0', 'IPWEB_TEST')])
def test_nonisolated_targets_rejected(endpoint, database):
    with pytest.raises(ValueError): subject.require_endpoint(endpoint, database)


def test_explicit_loopback_target_allowed():
    subject.require_endpoint('127.0.0.1,14349', 'IPWEB_RESEARCH4')


@pytest.mark.parametrize('numeric', [True, False])
def test_raw_provenance_and_numeric_only_compatibility(tmp_path, numeric):
    import zipfile
    from openpyxl import Workbook
    path = tmp_path / 'source.xlsx'
    book = Workbook(); book.active.title = 'data'; book.active.append(subject.HEADERS)
    for row in source_rows(): book.active.append(row)
    book.active['F2'] = 1.09 if numeric else '1.0900000000000001'
    book.save(path); book.close()
    if numeric:
        with zipfile.ZipFile(path) as archive:
            parts = {name: archive.read(name) for name in archive.namelist()}
        parts['xl/worksheets/sheet1.xml'] = parts['xl/worksheets/sheet1.xml'].replace(b'<v>1.09</v>', b'<v>1.0900000000000001</v>')
        with zipfile.ZipFile(path, 'w') as archive:
            for name, data in parts.items(): archive.writestr(name, data)
    raw = subject.source_rows(path, 'data', subject.sha256(path), raw_numeric=True)
    assert raw[0][5] == '1.0900000000000001'
    cooked = subject.source_rows(path, 'data', subject.sha256(path))
    assert cooked[0][5] == ('1.09' if numeric else '1.0900000000000001')
