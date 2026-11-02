import importlib.util
from pathlib import Path
import pytest
MODULE=Path(__file__).parents[2]/'tools/acceptance/research_authorization_acceptance.py'
spec=importlib.util.spec_from_file_location('research3_acceptance',MODULE)
m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
@pytest.mark.parametrize('raw,numeric,value',[('0',False,0),('-2147483648',False,-2147483648),('2147483647',True,2147483647),('1.0',True,1),('1e2',True,100),('  +2  ',False,2)])
def test_exact_counts(raw,numeric,value):assert m.count(raw,numeric)==value
@pytest.mark.parametrize('raw,numeric',[('1.0000000000000001',True),('-0.00000000000000000000001',True),('2147483648',True),('-2147483649',False),('1.0',False),('1e2',False),('',False),('oops',False)])
def test_invalid_counts_never_round_or_fallback(raw,numeric):
 with pytest.raises(ValueError):m.count(raw,numeric)
def sample():return [('113',False),('0001',False),('校',False),('單位',False)]+[(str(i),False) for i in range(7)]
def test_seven_rows_preserve_zero_duplicate_unit_and_source_year():
 rows=m.oracle([sample(),sample()],'/高教/研3.xlsx',{'0001':'SIM-0001'})
 assert len(rows)==14 and rows[:7]==rows[7:] and rows[0]['COUNT']==0
 assert [r['INVESTIGATE']+'/'+r['TYPE'] for r in rows[:7]]==m.KINDS
 assert all(r['YEAR']==113 and r['REPRESENTATIVE_UNIT']=='單位' for r in rows)
def test_unknown_no_padding_and_no_fill():
 r=sample();r[1]=('1',False)
 assert {x['UNIVERSITY_KEY'] for x in m.oracle([r],'/技專/x.xlsx',{'0001':'SIM-0001'})}=={'-'}
@pytest.mark.parametrize('field',['RESEARCH_AUTH_SERIAL_KEY','DATA_SOURCE','YEAR','UNIVERSITY_KEY','INVESTIGATE','TYPE','COUNT','HAVE_DATA','ACTIVE','TRX_USER_KEY','TRX_USER_SERIAL_KEY','REPRESENTATIVE_UNIT'])
def test_fullcolumn_compare_detects_each_field(field):
 want=m.oracle([sample()],'/高教/x.xlsx',{'0001':'SIM-0001'})
 actual=[dict(r,RPT_SEQ=101+3*i,RESEARCH_AUTH_KEY=f'{i+1:012X}',TRX_DATE='2026/10/05 00:00:00') for i,r in enumerate(want)]
 assert m.compare(actual,want,0)['sums']==list(range(7))
 actual[0][field]='wrong'
 with pytest.raises(ValueError):m.compare(actual,want,0)

def test_raw_parity_allows_only_original_numeric_to_text_without_changing_digits():
 assert m.raw_parity([[('1.0000000000000001',True)]],[[('1.0000000000000001',False)]])
 assert not m.raw_parity([[('1.0000000000000001',True)]],[[('1',False)]])
 assert not m.raw_parity([[('1.0',False)]],[[('1.0',True)]])
