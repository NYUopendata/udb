import importlib.util,json,zipfile
from pathlib import Path
import pytest
TOOL=Path(__file__).resolve().parents[2]/'tools/acceptance/school_moe_tuition_fee_standard_acceptance.py'
spec=importlib.util.spec_from_file_location('school12_acceptance',TOOL);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
def test_oracle_keeps_last_moe_and_missing_key():
    rows=m.oracle({'path':'/高教技專統計處教育部/source'},[dict(year=114,school='0001',fees=[('DB1','NULL'),('DB2','')])],{})
    assert [r['FEE'] for r in rows]==['NULL','']
    assert all(r['DATA_SOURCE']=='MOE' and r['UNIVERSITY_KEY']=='' for r in rows)
def test_compare_detects_field_mutation():
    wanted=m.oracle({'path':'高教'},[dict(year=114,school='1',fees=[('DB1','1')])],{'1':'K'})
    actual=[dict(wanted[0],RPT_SEQ=0,TUITION_FEE_STANDARD_KEY='',TRX_DATE='2026/10/05 12:00:00')]
    assert m.compare(actual,wanted,0,True)['all13ColumnsCompared']
    actual[0]['FEE']='2'
    with pytest.raises(ValueError):m.compare(actual,wanted,0,True)
def test_physical_missing_is_not_blank(tmp_path):
    p=tmp_path/'source.xlsx';ns='http://schemas.openxmlformats.org/spreadsheetml/2006/main'
    def c(pos,text):return f'<c r="{pos}" t="inlineStr"><is><t>{text}</t></is></c>'
    header=''.join([c('A1','學年度'),c('B1','學校代碼'),c('C1','類一'),c('D1','類二')])
    row1=c('A2','114')+c('B2','0001')+c('C2','1')
    row2=c('A3','114')+c('B3','0001')+'<c r="D3" />'
    with zipfile.ZipFile(p,'w') as z:z.writestr('xl/worksheets/sheet1.xml',f'<worksheet xmlns="{ns}"><sheetData><row r="1">{header}</row><row r="2">{row1}</row><row r="3">{row2}</row></sheetData></worksheet>')
    result=m.physical(dict(path=str(p),sha256=m.sha(p),source_rows=2,physical_fee_rows=2),{'類一':'DB1','類二':'DB2'})
    assert result[0]['fees']==[('DB1','1')]
    assert result[1]['fees']==[('DB2','')]
@pytest.mark.parametrize('endpoint,database',[('10.1.1.1,1433','IPWEB_SCHOOL12_TEST'),('localhost,1433','IPWEB_SCHOOL12_TEST'),('127.0.0.1,14365','Production')])
def test_target_rejects_outside_scope(endpoint,database):
    from types import SimpleNamespace
    with pytest.raises(ValueError):m.target(SimpleNamespace(endpoint=endpoint,database=database))
