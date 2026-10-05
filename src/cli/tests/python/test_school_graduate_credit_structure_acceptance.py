import importlib.util,hashlib
from pathlib import Path
from decimal import Decimal
from openpyxl import Workbook
P=Path(__file__).resolve().parents[2]/'tools/acceptance/school_graduate_credit_structure_acceptance.py'
spec=importlib.util.spec_from_file_location('school3_oracle',P);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
def test_physical_retains_area_ordinal_filter_inputs(tmp_path):
 p=tmp_path/'技專.xlsx';w=Workbook();s=w.active;s.append(['學年度','學校代碼','學院名稱','學系代碼(新制統計處代碼)','學系名稱','學制名稱','畢業總學分數']);s.append(['114','1','院','I','中心','學士班','128']);s.append(['114','1','院','J','普通系','學士班','0']);w.save(p)
 rows=m.physical(dict(path=str(p),sha256=hashlib.sha256(p.read_bytes()).hexdigest(),rows=2))
 assert len(rows)==2
 assert rows[0]['ordinal']==0 and rows[1]['ordinal']==1
 assert rows[1]['year']=='114'
def test_oracle_filters_only_actual_spec_and_keeps_gaps():
 rows=[dict(year='114',school='0001',college='院',isced='I',department=None,name=n,system=[('name','學士班')],ordinal=i,subjects=[('Total','N',v)]) for i,(n,v) in enumerate([('中心','128'),('不分','0'),('普通系','0'),('不分','12')])]
 actual=m.oracle(dict(path='技專.xlsx'),rows,{'0001':'K'},{'name:學士班':'S'})
 assert len(actual)==2
 assert [r['area_ordinal'] for r in actual]==[2,3]
 assert actual[0]['YEAR']=='114' and actual[0]['DEPARTMENT_ID']=='-'
 assert actual[0]['CREDITS']==Decimal('0')
