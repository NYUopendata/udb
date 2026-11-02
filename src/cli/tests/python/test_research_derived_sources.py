"""Reusable read-only adapter and source-provenance contracts, no task state."""
from decimal import Decimal
import hashlib
from pathlib import Path
import sys

from openpyxl import Workbook
import pytest

sys.path.insert(0, str(Path(__file__).resolve().parents[2] / 'tools' / 'acceptance'))
import research_derived_acceptance as subject


class SqlDouble:
    def __init__(self, actual_database='IPWEB_SYNTHETIC'):
        self.actual_database = actual_database
        self.calls = []

    def execute(self, sql, read_json=False):
        self.calls.append(sql)
        if 'DB_NAME()' in sql:
            return [{'database':self.actual_database}]
        if 'PROJECT_REPORT_VIEW' in sql:
            row = dict(YEAR=112,UNIVERSITY_ID='0001',BUILD_TYPE_ID='公立',UNIVERSITY_TYPE_ID='技專校院',BUILD_TYPE_NAME='公立',UNIVERSITY_TYPE_NAME='技專校院',UNIVERSITY_NAME='校',D_5_COUNT=3,D_6_COUNT='9999999999999999',D_7_COUNT='9999999999999999',D_8_COUNT='0',D_9_COUNT='0',D_10_COUNT='3333333333333333.00',ACTIVE='N',UNIVERSITY_KEY=None)
            return [row, dict(row)]
        return []


def test_r11_database_mismatch_stops_before_snapshot(monkeypatch):
    sql = SqlDouble('master')
    monkeypatch.setattr(subject, 'IsolatedSql', lambda *args: sql)
    with pytest.raises(ValueError, match='database'):
        subject.DerivedReader('container','settings','127.0.0.1,14599','IPWEB_SYNTHETIC')
    assert len(sql.calls) == 1


def test_r11_delegates_explicit_target_then_fixed_eight_reads(monkeypatch):
    sql = SqlDouble()
    arguments = []
    def factory(*args):
        arguments.append(args)
        return sql
    monkeypatch.setattr(subject, 'IsolatedSql', factory)
    reader = subject.DerivedReader('container','settings','127.0.0.1,14599','IPWEB_SYNTHETIC')
    result = reader.snapshot()
    assert arguments == [('container','settings','127.0.0.1,14599','IPWEB_SYNTHETIC')]
    assert set(result) == {subject.RAW,subject.UNIVERSITY,subject.COMBO,subject.PERIOD,*subject.TEACHERS,subject.MTL}
    assert len(sql.calls) == 9
    assert all(query.startswith('SELECT ') for query in sql.calls)
    assert all('INCLUDE_NULL_VALUES' in query for query in sql.calls[1:])


def test_r11_view_decimal_null_and_duplicate_rows_preserved(monkeypatch):
    sql = SqlDouble()
    monkeypatch.setattr(subject, 'IsolatedSql', lambda *args: sql)
    rows = subject.DerivedReader('container','settings','127.0.0.1,14599','IPWEB_SYNTHETIC').view_rows()
    assert len(rows) == 2
    assert len(rows[0]) == 15
    assert rows[0] == rows[1]
    assert rows[0]['UNIVERSITY_KEY'] is None
    assert rows[0]['D_10_COUNT'] == Decimal('3333333333333333.00')
    assert isinstance(rows[0]['D_10_COUNT'],Decimal)
    assert 'CONVERT(varchar' in sql.calls[-1]


def test_r11_raw_amount_transport_is_exact_decimal_text(monkeypatch):
    class RawSqlDouble(SqlDouble):
        def execute(self, sql, read_json=False):
            if f'[{subject.RAW}]' in sql:
                self.calls.append(sql)
                return [{'NT':'999999999999'}]
            return super().execute(sql,read_json)
    sql = RawSqlDouble()
    monkeypatch.setattr(subject,'IsolatedSql',lambda *args:sql)
    rows = subject.DerivedReader('container','settings','127.0.0.1,14599','IPWEB_SYNTHETIC').snapshot()[subject.RAW]
    assert rows == [{'NT':Decimal('999999999999')}]
    assert isinstance(rows[0]['NT'],Decimal)
    assert 'CONVERT(varchar(80),NT)' in sql.calls[1]
    assert "SELECT COALESCE((SELECT" in sql.calls[1]
    assert "),N'[]')" in sql.calls[1]


def workbook(tmp_path, extra=None, header=('年度','校碼')):
    path = tmp_path/'source.xlsx'
    book = Workbook()
    book.active.title = 'data'
    book.active.append(header)
    book.active.append([112,'0001'])
    for row in extra or []:
        book.active.append(row)
    book.save(path)
    book.close()
    return path, hashlib.sha256(path.read_bytes()).hexdigest()


def test_r12_checked_source_preserves_rows_and_trailing_physical_blank(tmp_path):
    path, sha = workbook(tmp_path, [[None,None]])
    assert subject.checked_rows(path,'data',sha,['年度','校碼']) == [['112','0001']]
    assert hashlib.sha256(path.read_bytes()).hexdigest() == sha


@pytest.mark.parametrize('bad', ['hash','header','formula','inline_blank','interior_physical_blank','width'])
def test_r12_invalid_source_fails_closed(tmp_path,bad):
    extra = {'formula':[['=112','0002']], 'inline_blank':[['','']], 'interior_physical_blank':[[None,None],[112,'0002']], 'width':[[112,'0002','extra']]}.get(bad,[])
    path, sha = workbook(tmp_path,extra)
    if bad == 'hash':
        sha = '0'*64
    headers = ['wrong','校碼'] if bad == 'header' else ['年度','校碼']
    with pytest.raises(ValueError):
        subject.checked_rows(path,'data',sha,headers)


def teacher(year,code,regular,count):
    return [str(year),'公立','技專校院',code,'校','dep','系',regular,'TW','台灣','編制內','30','博士','一般','教授','男',str(count)]


def test_r13_teacher_cohort_and_regular_are_independent_of_output():
    rows = [teacher(112,'0001','專任',3),teacher(112,'0001','專任',4),teacher(112,'0001','兼任',9),teacher(111,'0001','專任',99),teacher(112,'0002','專任',99)]
    assert subject.teacher_totals(rows,112,{'0001'}) == [dict(YEAR=112,UNIVERSITY_ID='0001',REGULAR='Full',COUNT=7),dict(YEAR=112,UNIVERSITY_ID='0001',REGULAR='Part',COUNT=9)]


@pytest.mark.parametrize('row', [teacher(112,'0001','未知',1),teacher(112,'0001','專任','1.5')])
def test_r13_ambiguous_teacher_values_rejected(row):
    with pytest.raises(ValueError):
        subject.teacher_totals([row],112,{'0001'})


def test_r14_missing_historical_reference_uses_legacy_dash():
    rows = [['112','0001','校','-',*(['1']*12)],['105','0099','舊校','-',*(['2']*12)]]
    keys = {'0001':'UT-0001'}
    result = subject.raw_expected(rows,'/技專/source.xlsx',keys)
    assert len(result) == 24
    assert {row['UNIVERSITY_KEY'] for row in result[:12]} == {'UT-0001'}
    assert {row['UNIVERSITY_KEY'] for row in result[12:]} == {'-'}
    assert keys == {'0001':'UT-0001'}


@pytest.mark.parametrize('counts', [[-1],[2147483648],[2147483647,1]])
def test_r13_teacher_int32_bounds_fail_closed(counts):
    with pytest.raises(ValueError):
        subject.teacher_totals([teacher(112,'0001','專任',count) for count in counts],112,{'0001'})
