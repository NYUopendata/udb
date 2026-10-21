"""PrivateAllIncomes persistence 3.0 independent source oracle."""
import sys
from decimal import Decimal
from pathlib import Path
from openpyxl import Workbook
import pytest

sys.path.insert(0, str(Path(__file__).resolve().parents[2] / 'tools/acceptance'))
import verify_private_all_incomes_mssql_acceptance as oracle

def test_nonzero_allocation_is_independent_of_identity(tmp_path):
    book = Workbook()
    sheet = book.active
    sheet.title = '財2-6'
    sheet.append(['學年度','學校代碼','學雜費收入金額','學雜費收入%','推廣及產學收入金額','推廣及產學收入%',
        '補助收入金額','補助收入%','受贈收入金額','受贈收入%','利息收入金額','利息收入%',
        '投資、基金及附屬機構收益金額','投資、基金及附屬機構收益%','其他收入金額','其他收入%','合計金額','合計%'])
    sheet.append(['113','0007'] + [str(i) for i in range(1,17)])
    path = tmp_path / '私立學校-會計處.xlsx'
    book.save(path)
    rows, count = oracle.read_expected_rows(path, '財2-6', 816, expected_first_rpt_seq=101, expected_rpt_seq_increment=3)
    assert count == 1
    assert [r.values['RPT_SEQ'] for r in rows] == [Decimal(101+3*i) for i in range(8)]
    assert [r.values['PRIVATE_ALL_INCOMES_KEY'] for r in rows] == [f'{i:012X}' for i in range(817,825)]

def test_nt_projection_preserves_sql_fifth_decimal(monkeypatch):
    def execute(args, query):
        assert 'CAST(NT AS decimal(38,5))' in query
        return []
    monkeypatch.setattr(oracle.base, 'run_sqlcmd', execute)
    assert oracle.read_database_rows(None) == []

@pytest.mark.parametrize('value,expected',[('1.225','1.22'),('-1.225','-1.22'),('1.235','1.24'),('-1.235','-1.24')])
def test_oracle_keeps_legacy_to_even(value, expected):
    assert oracle.parse_percent(value, 2, 'TotalPercent') == Decimal(expected)
