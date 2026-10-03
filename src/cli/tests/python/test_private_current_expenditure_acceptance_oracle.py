"""PrivateCurrentExpenditure persistence 3.0 independent source oracle."""
import sys
from decimal import Decimal
from pathlib import Path
from openpyxl import Workbook
import pytest

sys.path.insert(0, str(Path(__file__).resolve().parents[2] / 'tools/acceptance'))
import verify_private_current_expenditure_mssql_acceptance as oracle

def test_nonzero_allocation_is_independent_of_identity(tmp_path):
    book = Workbook()
    sheet = book.active
    sheet.title = '財2-7'
    sheet.append(['學年度', '學校代碼', '人事費支出(含退休撫卹+超額年金)金額', '人事費支出(含退休撫卹+超額年金)%', '業務費(不含折舊及攤銷)金額', '業務費(不含折舊及攤銷)%', '折舊及攤銷金額', '折舊及攤銷%', '獎學金支出金額', '獎學金支出%', '補助弱勢清寒學生之助學性支出金額', '補助弱勢清寒學生之助學性支出%', '建築物及設備之維護費用金額', '建築物及設備之維護費用%', '利息費用金額', '利息費用%', '各項投資、基金及附屬機構損失金額', '各項投資、基金及附屬機構損失%', '其他校務支出金額', '其他校務支出%', '合計金額', '合計%'])
    sheet.append(['113','0007'] + [str(i) for i in range(1,21)])
    path = tmp_path / '私立學校-會計處.xlsx'
    book.save(path)
    rows, count = oracle.read_expected_rows(path, '財2-7', 1020, expected_first_rpt_seq=101, expected_rpt_seq_increment=3)
    assert count == 1
    assert [r.values['RPT_SEQ'] for r in rows] == [Decimal(101+3*i) for i in range(10)]
    assert [r.values['CURRENT_EXPENDITURE_KEY'] for r in rows] == [f'{i:012X}' for i in range(1021,1031)]

def test_nt_projection_preserves_sql_fifth_decimal(monkeypatch):
    def execute(args, query):
        assert 'CAST(NT AS decimal(38,5))' in query
        return []
    monkeypatch.setattr(oracle.base, 'run_sqlcmd', execute)
    assert oracle.read_database_rows(None) == []

@pytest.mark.parametrize('actual_nt,matched', [('1.23456', True), ('1.23455', False)])
def test_fifth_decimal_survives_source_database_comparison(tmp_path, monkeypatch, actual_nt, matched):
    book = Workbook()
    sheet = book.active
    sheet.title = '財2-7'
    sheet.append(['學年度', '學校代碼', '人事費支出(含退休撫卹+超額年金)金額', '人事費支出(含退休撫卹+超額年金)%', '業務費(不含折舊及攤銷)金額', '業務費(不含折舊及攤銷)%', '折舊及攤銷金額', '折舊及攤銷%', '獎學金支出金額', '獎學金支出%', '補助弱勢清寒學生之助學性支出金額', '補助弱勢清寒學生之助學性支出%', '建築物及設備之維護費用金額', '建築物及設備之維護費用%', '利息費用金額', '利息費用%', '各項投資、基金及附屬機構損失金額', '各項投資、基金及附屬機構損失%', '其他校務支出金額', '其他校務支出%', '合計金額', '合計%'])
    sheet.append(['113', '0007'] + ['1.23456', '2.34'] * 10)
    path = tmp_path / '私立學校-會計處.xlsx'
    book.save(path)
    expected, count = oracle.read_expected_rows(path, '財2-7', 0)
    kinds = ['PERSONNEL', 'AGENCY', 'DEPRECIATION', 'SCHOLARSHIP', 'SUBSIDIZE',
             'MAINTENANCE', 'INTEREST_EXPENSE', 'INVESTMENT_LOSS', 'OTHER', 'TOTAL']
    lines = ['\t'.join([str(i), f'{i+1:012X}', '1', '113', 'SY', 'ACCOUNTING', 'KEY-0007', kind,
                        actual_nt if i == 0 else '1.23456', '2.3400', 'Y', 'N', 'Robot', '1'])
             for i, kind in enumerate(kinds)]
    monkeypatch.setattr(oracle.base, 'run_sqlcmd', lambda args, query: lines)
    actual = oracle.read_database_rows(None)
    result = oracle.compare(expected, count, actual, {'0007': 'KEY-0007'}, 0, 10)
    assert result['success'] is matched
    assert result['numericSums']['NT']['source'] == '12.3456'
    assert result['numericSums']['NT']['matched'] is matched
    if not matched:
        assert any(m.get('column') == 'NT' and m.get('expected') == '1.23456'
                   and m.get('actual') == '1.23455' for m in result['mismatches'])

@pytest.mark.parametrize('value,expected',[('1.225','1.22'),('-1.225','-1.22'),('1.235','1.24'),('-1.235','-1.24')])
def test_oracle_keeps_legacy_to_even(value, expected):
    assert oracle.parse_percent(value, 2, 'TotalPercent') == Decimal(expected)
