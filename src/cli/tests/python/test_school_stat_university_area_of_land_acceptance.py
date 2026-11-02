import importlib.util,hashlib,pytest
from pathlib import Path
from openpyxl import Workbook
P=Path(__file__).resolve().parents[2]/'tools/acceptance/school_stat_university_area_of_land_acceptance.py'
spec=importlib.util.spec_from_file_location('school7_oracle',P);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
def test_physical_county_unicode_and_six_order(tmp_path):
 p=tmp_path/'統計處.xlsx';w=Workbook();s=w.active;s.append(['學年度','學校代碼','縣市別','無法使用校地','小計','校舍總樓地板面積']);s.append([114,'1',' １２-臺北市٣ ',12,'ignored',2]);w.save(p);r=m.physical(dict(path=str(p),sha256=hashlib.sha256(p.read_bytes()).hexdigest(),row_count=1));assert len(r)==1;assert r[0]['school']=='0001';assert r[0]['county']=='臺北市';assert r[0]['items']==[('I','12'),('A','2')]
def test_oracle_county_untrimmed_missing_duplicate_year_and_item_order():
 rows=[dict(year='114',school='0001',county='臺北市',items=[('I','12'),('A','(2.0)')]),dict(year='113',school='0001',county='missing',items=[('I','12'),('A','-2')])];r=m.oracle(dict(path='教育部高教技專統計處.xlsx'),rows,{'0001':'K'},{'臺北市':' C01 '});assert len(r)==4;assert [x['YEAR'] for x in r]==[114,114,113,113];assert [x['ARCHITECTRUE_TYPE'] for x in r]==['I','A','I','A'];assert r[0]['COUNTY_ID']==' C01 ';assert r[2]['COUNTY_ID']=='';assert r[0]['DATA_SOURCE']=='STAT';assert r[1]['AREA']==-2
@pytest.mark.parametrize('raw,value',[('1,000.00',1000),('(1,234)',-1234),('+12',12),('-99999999',-99999999),('99999999',99999999)])
def test_area_legacy_styles(raw,value):assert m.area(raw)==value
@pytest.mark.parametrize('value',['1.5','100000000','-100000000','2147483648','','1e2','1-'])
def test_area_invalid(value):
 with pytest.raises(ValueError):m.area(value)
@pytest.mark.parametrize('value',['114.0','1,114'])
def test_year_integer_style(value):
 with pytest.raises(ValueError):m.oracle(dict(path='統計處'),[dict(year=value,school='1',county='C',items=[('A','1')])],{}, {})
def test_compare_every_column_detects_mismatch():
 with pytest.raises(ValueError):m.compare([{'YEAR':113}],[{'YEAR':114}],0)
def test_compare_count_mismatch():
 with pytest.raises(ValueError):m.compare([], [{'YEAR':114}],0)
