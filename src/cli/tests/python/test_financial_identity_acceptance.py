"""Long-lived upsert acceptance cases, independent of task data and SQL."""
import copy
import json
from pathlib import Path
import sys
import pytest

sys.path.insert(0, str(Path(__file__).resolve().parents[2] / 'tools/acceptance'))
import verify_financial_situation_mssql_acceptance as verifier

DATE='2025/01/02 03:04:05'
NOW='2026/01/02 12:34:56'

def row(key='OLD', identity=101, school='K1', **changes):
    return dict(RPT_SEQ=identity,FINANCIAL_SITUATION_KEY=key,FINANCIAL_SITUATION_SERIAL_KEY=1,
        YEAR=114,DATA_SOURCE='ACCOUNTING',UNIVERSITY_KEY=school,AUDIT_RANGE='113',SITUATION='NONE',
        FACTOR=None,COUNT=2,RESULT='old',COMMENT=None,HAVE_DATA='Y',ACTIVE='N',TRX_DATE=DATE,
        TRX_USER_KEY='Robot',TRX_USER_SERIAL_KEY=1,**{}) | changes

def scenario(mode):
    before=dict(main=[row(),row('OLD2',104,COUNT=9),row('OTHER',107,ACTIVE='Y')],
        log=[row('PRIOR',11,LOG_DATE=DATE)],sequence=37)
    source=[row(RESULT='first',COUNT=99),row(RESULT='ignored'),row(school='K2',RESULT='new')]
    for r in source:
        r.pop('FINANCIAL_SITUATION_KEY');r.pop('TRX_DATE')
    main=[row(FINANCIAL_SITUATION_SERIAL_KEY=2,RESULT='first',TRX_DATE=NOW),
          row('OLD2',104,COUNT=9,FINANCIAL_SITUATION_SERIAL_KEY=2,RESULT='first',TRX_DATE=NOW),
          row('OTHER',107,ACTIVE='Y'),row('000000000026',110,'K2',RESULT='new',TRX_DATE=NOW)]
    log=copy.deepcopy(before['log'])+[row(LOG_DATE=NOW),row('OLD2',104,COUNT=9,LOG_DATE=NOW)]
    if mode=='identity':
        log[1]['RPT_SEQ']=1008;log[2]['RPT_SEQ']=1001 # deliberately unordered by business key
    return before,source,dict(main=main,log=log,sequence=38)

def expectation(before,source,mode):
    return verifier.project_upsert(source,before,main_first=110,main_increment=3,
        log_mode=mode,log_first=1001 if mode=='identity' else None,log_increment=7 if mode=='identity' else None)

@pytest.mark.parametrize('mode',['copy','identity'])
def test_mixed_upsert_preserves_old_business_values_and_independent_log_identity(mode):
    before,source,actual=scenario(mode); original=copy.deepcopy(before)
    wanted=expectation(before,source,mode)
    assert verifier.compare_state(wanted,actual)['success']
    assert before==original

@pytest.mark.parametrize('mode',['copy','identity'])
@pytest.mark.parametrize('target,column,value',[
    ('main','COUNT',99),('main','RPT_SEQ',999),('main','FINANCIAL_SITUATION_KEY','WRONG'),
    ('main','COMMENT',''),('main','TRX_DATE',DATE),('log','RESULT','new'),
    ('log','RPT_SEQ',999),('log','TRX_DATE',NOW),('log','LOG_DATE',DATE)])
def test_wrong_main_or_old_snapshot_values_fail(mode,target,column,value):
    before,source,actual=scenario(mode); wanted=expectation(before,source,mode)
    actual[target][0 if target=='main' else 1][column]=value
    assert not verifier.compare_state(wanted,actual)['success']

def test_prior_log_identity_and_unaffected_main_are_not_ignored():
    before,source,actual=scenario('identity'); wanted=expectation(before,source,'identity')
    actual['log'][0]['RPT_SEQ']=12
    actual['main'][2]['RESULT']='wrong'
    assert not verifier.compare_state(wanted,actual)['success']

@pytest.mark.parametrize('damage',['missing','type','duplicate'])
def test_invalid_before_state_is_rejected(damage):
    before,source,_=scenario('copy')
    if damage=='missing': del before['main'][0]['COMMENT']
    if damage=='type': before['main'][0]['COUNT']='2'
    if damage=='duplicate':before['main'].append(copy.deepcopy(before['main'][0]))
    with pytest.raises(ValueError):expectation(before,source,'copy')

@pytest.mark.parametrize('options',[
    dict(main_first=2147483648),dict(main_increment=0),dict(main_first=2147483647),
    dict(log_mode='identity'),dict(log_mode='identity',log_first=1001),
    dict(log_mode='identity',log_first=2147483647,log_increment=7),dict(log_first=1001)])
def test_invalid_identity_settings_fail(options):
    before,source,_=scenario('copy')
    source.append(dict(source[-1])) # two inserts exercise end overflow
    args=dict(main_first=110,main_increment=3,log_mode='copy')|options
    with pytest.raises(ValueError):verifier.project_upsert(source,before,**args)

@pytest.mark.parametrize('damage',['missing','type','duplicate'])
def test_cli_rejects_bad_snapshot_before_any_database_access(tmp_path,monkeypatch,damage):
    before,_,_=scenario('copy')
    if damage=='missing':del before['main'][0]['COMMENT']
    if damage=='type':before['sequence']='37'
    if damage=='duplicate':before['log'].append(dict(before['log'][0]))
    path=tmp_path/'before.json';path.write_text(json.dumps(before))
    def forbidden(*a,**kw):pytest.fail('Invalid snapshot reached DB')
    monkeypatch.setattr(verifier,'read_query',forbidden)
    assert verifier.main(['--xlsx','absent.xlsx','--sheet','S','--before',str(path),
        '--server','127.0.0.1,14343','--database','test','--expected-first-rpt-seq','110',
        '--expected-rpt-seq-increment','3','--log-mode','copy'])==2

def test_unaffected_year_and_prior_log_remain_exact():
    before,source,actual=scenario('copy')
    untouched=row('OTHER_YEAR',200,YEAR=113)
    before['main'].append(untouched);actual['main'].append(dict(untouched))
    wanted=expectation(before,source,'copy')
    assert verifier.compare_state(wanted,actual)['success']
    actual['main'][-1]['COMMENT']=''
    assert not verifier.compare_state(wanted,actual)['success']

def test_empty_insert_and_update_only_keep_independent_sequences():
    _,source,_=scenario('identity')
    empty=dict(main=[],log=[],sequence=37)
    inserted=expectation(empty,source,'identity')
    assert inserted['inserted']==3 and inserted['updated']==0 and inserted['state']['sequence']==40
    before,source,actual=scenario('copy')
    source=source[:2]
    wanted=expectation(before,source,'copy')
    actual['main'].pop();actual['sequence']=37
    assert verifier.compare_state(wanted,actual)['success']

def test_duplicate_or_extra_actual_rows_fail():
    before,source,actual=scenario('identity'); wanted=expectation(before,source,'identity')
    actual['log'].append(dict(actual['log'][1]))
    assert not verifier.compare_state(wanted,actual)['success']

def test_literal_clock_marker_in_business_text_is_not_a_placeholder():
    before,source,actual=scenario('copy')
    source[0]['RESULT']='__IMPORT_TIME__'
    actual['main'][0]['RESULT']=actual['main'][1]['RESULT']='__IMPORT_TIME__'
    wanted=expectation(before,source,'copy')
    assert verifier.compare_state(wanted,actual)['success']
    actual['main'][0]['RESULT']=NOW
    assert not verifier.compare_state(wanted,actual)['success']

def test_state_reader_preserves_empty_tables_and_nulls(monkeypatch):
    def query(args,sql):
        if 'SYS_SEQ' in sql:return [{'value':37}]
        assert "COALESCE" in sql and "N'[]'" in sql
        assert 'INCLUDE_NULL_VALUES' in sql
        return [{'payload':'[]'}]
    monkeypatch.setattr(verifier,'read_query',query)
    assert verifier.read_state(None)==dict(main=[],log=[],sequence=37)

@pytest.mark.parametrize('present',[True,False])
def test_cli_distinguishes_excluded_school_from_missing_reference(tmp_path,monkeypatch,present,capsys):
    before=dict(main=[],log=[],sequence=0)
    path=tmp_path/'before.json';path.write_text(json.dumps(before))
    workbook=tmp_path/'source.xlsx';workbook.write_bytes(b'fixture')
    source=row(school='',_school='0007',RESULT='new')
    source.pop('FINANCIAL_SITUATION_KEY');source.pop('TRX_DATE')
    actual=dict(main=[row('000000000001',101,'',RESULT='new',TRX_DATE=NOW)],log=[],sequence=1)
    monkeypatch.setenv('MSSQL_SA_PASSWORD','test-only')
    monkeypatch.setattr(verifier,'expected_rows',lambda *a:([source],1))
    monkeypatch.setattr(verifier,'read_university_map',lambda *a:{})
    monkeypatch.setattr(verifier,'read_query',lambda *a:[{'code':'0007'}] if present else [])
    def read(*a):
        assert present,'Missing reference reached target read'
        return actual
    monkeypatch.setattr(verifier,'read_state',read)
    result=verifier.main(['--xlsx',str(workbook),'--sheet','S','--before',str(path),
        '--server','127.0.0.1,14343','--database','test','--expected-first-rpt-seq','101',
        '--expected-rpt-seq-increment','3','--log-mode','copy'])
    assert result==(0 if present else 2)
    report=json.loads(capsys.readouterr().out)
    if present:assert report['excludedSourceMasters']==['0007']
