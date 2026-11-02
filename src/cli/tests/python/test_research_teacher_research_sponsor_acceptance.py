import importlib.util
from pathlib import Path
import pytest

MODULE=Path(__file__).parents[2]/'tools/acceptance/research_teacher_research_sponsor_acceptance.py'
spec=importlib.util.spec_from_file_location('research5_acceptance',MODULE)
oracle=importlib.util.module_from_spec(spec)
spec.loader.exec_module(oracle)

def source(amount='1',director='專任教師'):
    return ['113','0001','大學','00123','學系',director,'計畫']+[amount]*9

def test_ordered_nine_sponsors_and_source_identity():
    rows=oracle.expand_rows([source()],'/高教/file.xlsx',{'0001':'MASTER1'})
    assert [r['SPONSOR'] for r in rows]==['G1','G2','G3','G4','G5','G6','E','O','S']
    assert all(r['UNIVERSITY_KEY']=='MASTER1' and r['DEPARTMENT_ID']=='00123' and r['ISCED_ID']=='00123' for r in rows)

@pytest.mark.parametrize('raw,expected',[('',0),('bad',0),('1.5',0),('1.0',0),('2,000',0),('2147483648',0),('-5',-5),('2147483647',2147483647)])
def test_legacy_integer_semantics(raw,expected):
    assert oracle.amount(raw)==expected

def test_duplicate_projects_are_not_merged():
    assert len(oracle.expand_rows([source(),source()],'/技專/file.xlsx',{'0001':'MASTER1'}))==18

def test_missing_reference_is_not_a_successful_fixture():
    with pytest.raises(ValueError,match='reference'):
        oracle.expand_rows([source()],'/高教/file.xlsx',{})

@pytest.mark.parametrize('column',['DOLLAR','PROJECT_NAME','UNIVERSITY_KEY','ISCED_ID','DIRECTOR_TYPE','SPONSOR'])
def test_every_business_field_is_compared(column):
    expected=oracle.expand_rows([source()],'/高教/file.xlsx',{'0001':'MASTER1'})
    actual=[dict(r,RPT_SEQ=101+3*i,RESEARCH_SPONSOR_KEY=f'{i+1:012X}',TRX_DATE='2026/10/05 01:02:03') for i,r in enumerate(expected)]
    oracle.compare_rows(actual,expected,0)
    actual[0][column]=999 if column=='DOLLAR' else 'wrong'
    with pytest.raises(ValueError,match='differs'):
        oracle.compare_rows(actual,expected,0)

def test_wide_numeric_sum():
    rows=oracle.expand_rows([source('2147483647')],'/高教/file.xlsx',{'0001':'MASTER1'})
    assert sum(r['DOLLAR'] for r in rows)==19327352823

def test_twenty_column_schema_uses_int_and_unicode_and_source_lookup():
    lengths=[4,12,4,4,24,24,24,24,300,20,50,100,1600,12,4,1,1,19,12,4]
    cols=[]
    for i,name in enumerate(oracle.COLUMNS):
        kind='int' if i in (0,2,3,14,19) else 'nvarchar' if i in (4,5,6,7,8,12) else 'varchar'
        cols.append(dict(name=name,type=kind,max_length=lengths[i],is_nullable=i in (6,7,10,11),is_identity=i==0,collation_name=None if kind=='int' else 'Chinese_Taiwan_Stroke_CI_AS',seed=101 if i==0 else None,increment=3 if i==0 else None))
    db=object.__new__(oracle.IsolatedSql);db.database='IPWEB_TEST'
    def execute(sql,read_json=False):
        if 'DB_NAME()' in sql:return [dict(database='IPWEB_TEST',collation='Chinese_Taiwan_Stroke_CI_AS')]
        if 'sys.columns' in sql:return cols
        assert 'CURRENT' not in sql and 'SBRD' not in sql
        return [dict(code='1195',key='MASTER1195')]
    db.execute=execute
    assert db.schema_gate({'1195':'MASTER1195'})['sourceSchools']==1
