import importlib.util,hashlib,pytest
from pathlib import Path
from openpyxl import Workbook
P=Path(__file__).resolve().parents[2]/'tools/acceptance/school_stat_university_libeary_avg_fee_acceptance.py'
spec=importlib.util.spec_from_file_location('school6_oracle',P);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
def test_physical_original_padleft(tmp_path):
 p=tmp_path/'統計處.xlsx';w=Workbook();s=w.active;s.append(['學年度','學校代碼','112學年度購買圖書經費']);s.append([114,'1',12]);w.save(p);r=m.physical(dict(path=str(p),sha256=hashlib.sha256(p.read_bytes()).hexdigest(),row_count=1));assert len(r)==1;assert r[0]['school']=='0001';assert r[0]['cells'][2]==('112學年度購買圖書經費','12')
def test_oracle_dynamic_round_default_no_recompute_or_dedup():
 row=dict(school='0001',cells=[('學年度','114'),('學校代碼','1'),('110學年度購買圖書經費','(12.5)'),('112學年度學生數','1.0'),('112學年度每生平均圖書經費','888.5'),('近3學年度圖書經費之平均','987')]);r=m.oracle(dict(path='教育部高教技專統計處.xlsx'),[row,row],{'0001':'K'});assert len(r)==2;assert r[0]['NEARLY_2_BOOK_FEE']==-13;assert r[0]['CURRENT_STUDENT_COUNT']==1;assert r[0]['CURRENT_STUDENT_AVG_FEE']==889;assert r[0]['NEARLY_3_BOOK_FEE']==987;assert r[0]['NEARLY_1_BOOK_FEE']==0;assert r[0]['DATA_SOURCE']=='STAT'
@pytest.mark.parametrize('header,raw',[('112學年度學生數','1.5'),('112學年度購買圖書經費','999999999999999999.5'),('112學年度購買圖書經費','')])
def test_oracle_invalid_numeric(header,raw):
 with pytest.raises(ValueError):m.oracle(dict(path='統計處'),[dict(school='0001',cells=[('學年度','114'),(header,raw)])],{'0001':'K'})
def test_metadata_before_year_rejects():
 with pytest.raises(ValueError):m.oracle(dict(path='統計處'),[dict(school='0001',cells=[('設立別','公立'),('學年度','114')])],{'0001':'K'})
def test_compare_every_column_detects_mismatch():
 with pytest.raises(ValueError):m.compare([{'YEAR':113}],[{'YEAR':114}],0)
def test_compare_count_mismatch():
 with pytest.raises(ValueError):m.compare([], [{'YEAR':114}],0)
