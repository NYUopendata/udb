import importlib.util
from pathlib import Path
import hashlib
from openpyxl import Workbook
HERE=Path(__file__).resolve().parents[2]
spec=importlib.util.spec_from_file_location('school2',HERE/'tools/acceptance/school_compulsory_course_credits_acceptance.py')
m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
def test_physical_original_decimal_and_null(tmp_path):
    p=tmp_path/'高教.xlsx';w=Workbook();s=w.active;s.append(['學年度','學期','學校代碼','學院名稱','學系代碼','學系名稱','學制代碼','專業必修學分數','專業選修學分數']);s.append(['113','上','1','院','I','系','RB1',1.25,'2.50']);w.save(p)
    rows=m.physical(dict(path=str(p),sha256=hashlib.sha256(p.read_bytes()).hexdigest(),rows=1))
    assert len(rows)==1
    assert rows[0]['compulsory']=='1.25'
    assert rows[0]['department'] is None
    assert rows[0]['semester']=='1'
def test_oracle_missing_university_and_no_moe():
    r=dict(year='113',semester='1',school='0001',college='院',isced='I',department=None,name='系',system=[('code','RB1')],compulsory='1.25',elective='2.50')
    rows=m.oracle(dict(path='/教育部/高教.xlsx'),[r],{}, {'code:RB1':'S'}, {'113/1':'M'})
    assert len(rows)==1
    assert rows[0]['ISCED_ID']=='-'
    assert rows[0]['DATA_SOURCE']=='HEDB'
    assert rows[0]['SYSTEM_ID']=='S'
    assert rows[0]['RPT_MST_KEY']=='M'
