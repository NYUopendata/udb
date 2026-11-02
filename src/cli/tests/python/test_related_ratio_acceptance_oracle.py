"""RelatedRatio persistence 3.0 oracle: nonzero starting allocation and exact decimal scale."""
import sys
from decimal import Decimal
from pathlib import Path

from openpyxl import Workbook

sys.path.insert(0, str(Path(__file__).resolve().parents[2] / 'tools/acceptance'))
import verify_related_ratio_mssql_acceptance as oracle


def test_nonzero_start_is_independent_of_identity(tmp_path):
    path = tmp_path / '公立學校-會計處-財1-5.xlsx'
    book = Workbook()
    sheet = book.active
    sheet.title = '財1-5'
    sheet.append(['年度', '學校代碼', '學雜費收入占總收入比率(%)', '負債占資產比率(%)',
                  '速動比率(%)', '營運活動淨現金流量占流動負債比率(%)'])
    sheet.append(['113', '0007', '1.25', '2.5', '3.75', '4'])
    book.save(path)
    rows = oracle.read_expected_rows(path, '財1-5', 184, expected_first_rpt_seq=101, expected_rpt_seq_increment=3)
    assert [row.values['RPT_SEQ'] for row in rows] == [Decimal(101+3*i) for i in range(4)]
    assert [row.values['RELATED_RATIO_KEY'] for row in rows] == [f'{i:012X}' for i in range(185, 189)]


def test_database_query_preserves_all_five_decimal_places(monkeypatch):
    def execute(args, query):
        # The SQL projection must not round a legal decimal(15,5) before comparison.
        assert 'decimal(38,5)' in query
        return []
    monkeypatch.setattr(oracle.base, 'run_sqlcmd', execute)
    assert oracle.read_database_rows(None) == []
