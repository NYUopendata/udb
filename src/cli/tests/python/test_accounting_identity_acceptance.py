"""Durable identity oracle checks; no task files, external workbooks or SQL needed."""
import importlib
import json
from pathlib import Path
import sys
from argparse import Namespace
from types import SimpleNamespace
import pytest
from openpyxl import Workbook

sys.path.insert(0, str(Path(__file__).resolve().parents[2] / 'tools/acceptance'))
REPORTS = ['cash_flows','tuitions_fees_income','balance_sheet','web_address','related_ratio',
           'private_all_incomes','private_current_expenditure','private_capital_expenditure','balance_of_payments']

@pytest.mark.parametrize('report', REPORTS)
@pytest.mark.parametrize('options', [[], ['--expected-first-rpt-seq','101'],
    ['--expected-rpt-seq-increment','3'],
    ['--expected-first-rpt-seq','101','--expected-rpt-seq-increment','0'],
    ['--expected-first-rpt-seq','101','--expected-rpt-seq-increment','-1'],
    ['--expected-first-rpt-seq','2147483648','--expected-rpt-seq-increment','1'],
    ['--expected-first-rpt-seq','-2147483649','--expected-rpt-seq-increment','1']])
def test_invalid_identity_configuration_never_reads_database(report, options, monkeypatch):
    oracle=importlib.import_module('verify_'+report+'_mssql_acceptance')
    def forbidden(*args, **kwargs): pytest.fail('Invalid identity settings reached database')
    monkeypatch.setattr(oracle, 'read_database_rows', forbidden)
    try:
        code=oracle.main(['--xlsx','absent.xlsx','--sheet','S','--password','test-only']+options)
    except SystemExit as error:
        code=error.code
    assert code != 0

def web_book(tmp_path):
    book=Workbook(); sheet=book.active; sheet.title='S'
    sheet.append(['年度','學校代碼','財務公告網址'])
    sheet.append(['113','0007','https://example.invalid/a'])
    sheet.append(['114','0008','https://example.invalid/b'])
    path=tmp_path/'web.xlsx'; book.save(path); return path

@pytest.mark.parametrize('first,step', [(101,3),(-7,2),(0,1)])
def test_web_identity_is_independent_of_business_start(tmp_path, first, step):
    import verify_web_address_mssql_acceptance as oracle
    path=web_book(tmp_path)
    rows=oracle.read_expected_rows(path,'S',37,expected_first_rpt_seq=first,expected_rpt_seq_increment=step)
    assert [r.values['RPT_SEQ'] for r in rows]==[first,first+step]
    assert [r.values['WEB_ADDRESS_KEY'] for r in rows]==['000000000026','000000000027']
    plain=oracle.read_expected_rows(path,'S',37)
    assert [r.values['RPT_SEQ'] for r in plain]==[0,1]

@pytest.mark.parametrize('options',[dict(expected_first_rpt_seq=101),dict(expected_rpt_seq_increment=3),
    dict(expected_first_rpt_seq=2147483647,expected_rpt_seq_increment=1)])
def test_partial_identity_or_end_overflow_is_rejected(tmp_path,options):
    import verify_web_address_mssql_acceptance as oracle
    with pytest.raises(ValueError): oracle.read_expected_rows(web_book(tmp_path),'S',37,**options)

def test_web_string_year_sum_and_wrong_values(tmp_path):
    import verify_web_address_mssql_acceptance as oracle
    rows=oracle.read_expected_rows(web_book(tmp_path),'S',37)
    # Independently authored expected database transport, including string YEAR.
    actual=[dict(zip(oracle.OUTPUT_COLUMNS,[str(i),f'{38+i:012X}','1',str(113+i),'N/A',f'K{i}',
        'https://example.invalid/'+('a' if i==0 else 'b'),'Y','N','Robot','1'])) for i in range(2)]
    result=oracle.compare(rows,actual,{'0007':'K0','0008':'K1'},37,39)
    assert result['success'] and result['numericSums']['YEAR']['source']=='227'
    for column,value in [('RPT_SEQ','88'),('WEB_ADDRESS_KEY','wrong'),('YEAR','999')]:
        wrong=[dict(r) for r in actual]; wrong[0][column]=value
        assert not oracle.compare(rows,wrong,{'0007':'K0','0008':'K1'},37,39)['success']

@pytest.mark.parametrize('report', REPORTS)
def test_cli_wires_both_identity_options_to_source_reader(report,monkeypatch,capsys):
    oracle=importlib.import_module('verify_'+report+'_mssql_acceptance')
    seen=[]
    def source(path,sheet,start,**kwargs):
        seen.append((start,kwargs))
        raise ValueError('stop after source configuration')
    monkeypatch.setattr(oracle,'read_expected_rows',source)
    assert oracle.main(['--xlsx','fixture.xlsx','--sheet','S','--password','test-only',
        '--expected-start-now-value','37','--expected-first-rpt-seq','101','--expected-rpt-seq-increment','3'])==2
    assert seen==[(37,dict(expected_first_rpt_seq=101,expected_rpt_seq_increment=3))]
    assert not json.loads(capsys.readouterr().out)['success']

def test_sql_transport_keeps_password_out_of_arguments_and_fails_on_sql_errors(monkeypatch):
    import verify_cash_flows_mssql_acceptance as oracle
    calls=[]
    def run(command, **kwargs):
        calls.append((command,kwargs))
        return SimpleNamespace(stdout='101\tvalue\n')
    monkeypatch.setattr(oracle.subprocess,'run',run)
    args=Namespace(container='isolated-test',user='sa',password='test-secret',database='fixture')
    assert oracle.run_sqlcmd(args,'SELECT 1')==['101\tvalue']
    command,kwargs=calls[0]
    assert 'test-secret' not in command and '-P' not in command
    assert command[2:4]==['-e','SQLCMDPASSWORD'] and '-b' in command
    assert kwargs['env']['SQLCMDPASSWORD']=='test-secret' and kwargs['check'] is True
