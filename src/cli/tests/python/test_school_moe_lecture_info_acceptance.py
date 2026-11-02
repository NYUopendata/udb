import importlib.util,hashlib,pytest
from pathlib import Path
from openpyxl import Workbook
P=Path(__file__).resolve().parents[2]/'tools/acceptance/school_moe_lecture_info_acceptance.py'
spec=importlib.util.spec_from_file_location('school4_oracle',P);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
def row(code='0001',year='114',system='學士班(日間)'):
 return dict(year=year,semester='1',school=code,name='校',system=system,subject='共同科目',course='必修',each='12',between='2',over='1')
def test_physical_original_cells_period_and_no_padding(tmp_path):
 p=tmp_path/'高教.xlsx';w=Workbook();s=w.active;s.append(['學年度','學期','學校統計處代碼','學校名稱','學制班別','科目類別','必選修','每學期課程開課數','上課人數達100至199人','上課人數達200人以上']);s.append([114,1,'1','校','學士班(日間)','共同科目','必修',12,2,1]);w.save(p);r=m.physical(dict(path=str(p),sha256=hashlib.sha256(p.read_bytes()).hexdigest(),row_count=1));assert len(r)==1;assert r[0]['school']=='1';assert r[0]['year']=='114'
def test_oracle_current_then_accepted_dedup_first_period():
 r=m.oracle(dict(path='高教.xlsx'),[row('0000'),row('0001','113'),row('0001'),row('0002')],{'0000':'K','0001':'K','0002':'K2'},{'0001','0002'},{('113','1'):'P1131',('114','1'):'P1141'});assert len(r)==2;assert all(x['RPT_MST_KEY']=='P1131' for x in r)
def test_oracle_passthrough_signed_int_and_MOE_last_match():
 r=row(system='五專(日間部)');r['each']='-2147483648';actual=m.oracle(dict(path='教育部高教.xlsx'),[r],{'0001':'K'},{'0001'},{('114','1'):'P'});assert len(actual)==1;assert actual[0]['SYSTEM_ID']=='五專(日間部)';assert actual[0]['EACH_SEMESTER_COUNT']==-2147483648;assert actual[0]['DATA_SOURCE']=='MOE'
def test_oracle_invalid_count_rejected():
 r=row();r['each']='1.0'
 with pytest.raises(ValueError):m.oracle(dict(path='高教.xlsx'),[r],{'0001':'K'},{'0001'},{('114','1'):'P'})
def test_compare_every_column_detects_mismatch():
 with pytest.raises(ValueError):m.compare([{'RPT_MST_KEY':'WRONG'}],[{'RPT_MST_KEY':'P'}],0)
def test_compare_count_mismatch():
 with pytest.raises(ValueError):m.compare([], [{'RPT_MST_KEY':'P'}],0)
