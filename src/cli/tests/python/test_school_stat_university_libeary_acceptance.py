import importlib.util,hashlib,pytest
from pathlib import Path
from openpyxl import Workbook
P=Path(__file__).resolve().parents[2]/'tools/acceptance/school_stat_university_libeary_acceptance.py'
spec=importlib.util.spec_from_file_location('school5_oracle',P);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
def test_physical_original_cells_padleft_and_order(tmp_path):
 p=tmp_path/'統計處.xlsx';w=Workbook();s=w.active;s.append(['學年度','學校代碼','電子書(種)','總類']);s.append([114,'1',12,2]);w.save(p);r=m.physical(dict(path=str(p),sha256=hashlib.sha256(p.read_bytes()).hexdigest(),row_count=1));assert len(r)==1;assert r[0]['school']=='0001';assert r[0]['year']=='114';assert r[0]['items']==[('E4','12'),('C1','2')]
def test_oracle_no_filter_no_dedup_each_year_and_item_order():
 rows=[dict(year='114',school='0001',items=[('E4','12'),('C1','-2')]),dict(year='113',school='0001',items=[('E4','12'),('C1','-2')])];r=m.oracle(dict(path='教育部高教技專統計處.xlsx'),rows,{'0001':'K'});assert len(r)==4;assert [x['YEAR'] for x in r]==[114,114,113,113];assert [x['MIDEA'] for x in r]==['E4','C1','E4','C1'];assert r[0]['DATA_SOURCE']=='STAT';assert r[1]['COUNT']==-2
@pytest.mark.parametrize('value',['1.0','1,000','2147483648',''])
def test_oracle_invalid_count_rejected(value):
 with pytest.raises(ValueError):m.oracle(dict(path='高教.xlsx'),[dict(year='114',school='0001',items=[('C1',value)])],{'0001':'K'})
def test_compare_every_column_detects_mismatch():
 with pytest.raises(ValueError):m.compare([{'YEAR':113}],[{'YEAR':114}],0)
def test_compare_count_mismatch():
 with pytest.raises(ValueError):m.compare([], [{'YEAR':114}],0)
