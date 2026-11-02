import importlib.util
from decimal import Decimal
from pathlib import Path
import pytest

MODULE=Path(__file__).parents[2]/'tools/acceptance/research_spin_out_acceptance.py'
spec=importlib.util.spec_from_file_location('research6_acceptance',MODULE)
m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)

def school(code='0001',system='一般大學',key='SIM-0001'):
    return dict(UniversityId=code,UniversityKey=key,EducationSystem=system)
def row():return ['111','0001','來源學校','2','123.45','6.70','0','1','2','3']
def test_original_moe_path_fills_technical_cohort_despite_source_school_kind():
    a,b,c=m.oracle([row()],'/校庫/第一次/研6.教育部學校衍生企業.xlsx',[school(),school('0002','技專校院'),school('0003')])
    assert c==dict(sourceRows=1,zeroFillRows=1,dataSource='MOE')
    assert [r['year'] for r in a]==[111,113]
    assert [r['id'] for r in a]==['111-MOE-r6-0001-1','113-MOE-r6-0002-1']
    assert [r['employees'] for r in b]==m.KINDS*2

def test_null_system_is_in_hedb_missing_cohort_and_duplicate_snapshot_fills_once():
    a,b,c=m.oracle([row(),row()],'/高教/研6.xlsx',[school(),school('0002',None),school('0002',None)])
    assert len(a)==3 and len(b)==12 and c['zeroFillRows']==1
    assert a[0]['id']==a[1]['id']

@pytest.mark.parametrize('column',['id','year','data_source','university_key','category','count','investment','feedback_fund','serial_number','active','trx_user','trx_user_serial_key'])
def test_all_parent_fields_detect_mismatch(column):
    expected,_,_=m.oracle([row()],'/高教/研6.xlsx',[school()])
    actual=[dict(expected[0],rpt_seq=101,trx_date='2026/10/05 01:02:03')]
    m.compare(actual,expected)
    actual[0][column]='wrong'
    with pytest.raises(ValueError,match='differs'):m.compare(actual,expected)

@pytest.mark.parametrize('column',['serial_number','info_id','employees','count','active','trx_user','trx_user_serial_key'])
def test_all_employee_fields_detect_mismatch(column):
    _,expected,_=m.oracle([row()],'/高教/研6.xlsx',[school()])
    actual=[dict(r,rpt_seq=1001+7*i,trx_date='2026/10/05 01:02:03') for i,r in enumerate(expected)]
    m.compare(actual,expected,seed=1001,step=7)
    actual[0][column]='wrong'
    with pytest.raises(ValueError,match='differs'):m.compare(actual,expected,seed=1001,step=7)

def test_money_sums_are_exact_decimal_not_float_tolerance():
    r=row();r[4]='0.10';expected,_,_=m.oracle([r]*3,'/高教/研6.xlsx',[school()])
    actual=[dict(v,rpt_seq=101+3*i,trx_date='2026/10/05 01:02:03') for i,v in enumerate(expected)]
    assert m.compare(actual,expected)['sums']['investment']==Decimal('0.30')

def test_identity_and_column_set_cannot_be_ignored():
    expected,_,_=m.oracle([row()],'/高教/file.xlsx',[school()]);r=dict(expected[0],rpt_seq=102,trx_date='2026/10/05 01:02:03')
    with pytest.raises(ValueError,match='identity'):m.compare([r],expected)
    r['rpt_seq']=101;r['extra']=0
    with pytest.raises(ValueError,match='column'):m.compare([r],expected)
