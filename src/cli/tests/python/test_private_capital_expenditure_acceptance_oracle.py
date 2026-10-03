"""PrivateCapitalExpenditure 3.0 source oracle: offset and fifth-decimal parity."""
import sys
from decimal import Decimal
from pathlib import Path
from openpyxl import Workbook
import pytest

sys.path.insert(0, str(Path(__file__).resolve().parents[2] / 'tools/acceptance'))
import verify_private_capital_expenditure_mssql_acceptance as oracle


def workbook(tmp_path):
    book = Workbook()
    sheet = book.active
    sheet.title = '財2-8'
    sheet.append(['學年度', '學校代碼', '機械儀器及設備', '圖書及博物', '無形資產', '土地及土地改良物', '房屋及建築', '其他動產及不動產', '合計'])
    sheet.append(['113', '0007', '1.23456', '-2.34567', '0', '4', '5', '6', '99.99999'])
    path = tmp_path / '私立學校-會計處.xlsx'
    book.save(path)
    return path


def test_nonzero_allocation_is_independent_of_identity(tmp_path):
    rows, count = oracle.read_expected_rows(workbook(tmp_path), '財2-8', 714, expected_first_rpt_seq=101, expected_rpt_seq_increment=3)
    assert count == 1
    assert [r.values['RPT_SEQ'] for r in rows] == [Decimal(101+3*i) for i in range(7)]
    assert [r.values['CAPITAL_EXPENDITURE_KEY'] for r in rows] == [f'{i:012X}' for i in range(715, 722)]


def test_nt_projection_preserves_sql_fifth_decimal(monkeypatch):
    def execute(args, query):
        assert 'CAST(NT AS decimal(38,5))' in query
        return []
    monkeypatch.setattr(oracle.base, 'run_sqlcmd', execute)
    assert oracle.read_database_rows(None) == []


@pytest.mark.parametrize('actual_nt,matched', [('1.23456', True), ('1.23455', False)])
def test_fifth_decimal_survives_source_database_comparison(tmp_path, monkeypatch, actual_nt, matched):
    expected, count = oracle.read_expected_rows(workbook(tmp_path), '財2-8', 0)
    kinds = ['EQUIPMENT', 'LIBEARY', 'INTANGIBLE', 'LAND', 'BUILDING', 'OTHER', 'TOTAL']
    amounts = [actual_nt, '-2.34567', '0', '4', '5', '6', '99.99999']
    lines = ['\t'.join([str(i), f'{i+1:012X}', '1', '113', 'SY', 'ACCOUNTING', 'KEY-0007', kind,
                        amounts[i], 'Y', 'N', 'Robot', '1']) for i, kind in enumerate(kinds)]
    monkeypatch.setattr(oracle.base, 'run_sqlcmd', lambda args, query: lines)
    result = oracle.compare(expected, count, oracle.read_database_rows(None), {'0007': 'KEY-0007'}, 0, 7)
    assert result['success'] is matched
    assert result['numericSums']['NT']['source'] == '113.88888'
    assert result['numericSums']['NT']['matched'] is matched
    if not matched:
        assert any(m.get('column') == 'NT' and m.get('expected') == '1.23456'
                   and m.get('actual') == '1.23455' for m in result['mismatches'])
