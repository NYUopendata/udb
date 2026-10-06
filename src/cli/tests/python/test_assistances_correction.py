import importlib.util,json
from pathlib import Path
import pytest,openpyxl
P=Path(__file__).resolve().parents[2]/'tools/excel/normalize_sird_assistances_for_student.py'
s=importlib.util.spec_from_file_location('correction_normalizer',P);m=importlib.util.module_from_spec(s);s.loader.exec_module(m)
H=['學年度','學期','學校代碼','學校名稱','助學措施類別','補助人數(次)男','補助人數(次)女','教育部補助經費(A)男','教育部補助經費(A)女']
B=['學校自籌經費(B)男','學校自籌經費(B)女'];C=['經費總和(C=A+B)男','經費總和(C=A+B)女']
TECH=['學年度','設立別','學校類別','學校代碼','學校名稱','助學措施類別','補助人數(次)男','補助人數(次)女']
DETAIL=['學年度','學校代碼','學校名稱','系所','學制','助學措施類別','補助人數(次)-男','補助人數(次)-女','教育部補助經費-男','教育部補助經費-女','學校自籌經費-男','學校自籌經費-女','經費總和-男','經費總和-女']
def make(tmp,profile):
 p=tmp/'source.xlsx';w=openpyxl.Workbook();s=w.active;s.title='工作表2' if profile=='technical-non-a' else '工作表1'
 if profile=='higher-a':h=H;r=['113',1,'0001','校','A',2,3,4,5]
 elif profile=='higher-non-a':h=H+B+C;r=['113',1,'0001','校','B',2,3,4,5,6,7,10,12]
 elif profile=='technical-a':h=TECH;r=['113','公立','科技','0001','校','大專校院弱勢學生助學金',2,3]
 else:h=DETAIL;r=['113','0001','校','系','學制','生活助學金',2,3,4,5,6,7,10,12]
 s.append(h);s.append(r);w.save(p);return p
@pytest.mark.parametrize('profile',['higher-a','higher-non-a','technical-a','technical-non-a'])
def test_new_profile_preserves_detail_and_explicit_period(tmp_path,profile):
 p=make(tmp_path,profile);before=p.read_bytes();o=tmp_path/'out.xlsx';f=tmp_path/'manifest.json';err=None
 try:result=m.normalize(p,o,f,profile,year='113',semester='1')
 except Exception as e:err=e
 assert err is None,str(err)
 assert p.read_bytes()==before
 assert result['schema']=='ipweb.school.assistances.source-manifest.v2'
 assert result['dataSource']==('HEDB' if profile.startswith('higher') else 'TVEDB')
 assert result['period']=={'year':'113','semester':'1'}
 rows=list(openpyxl.load_workbook(o).active.values);assert len(rows)==2
 if profile=='technical-non-a':assert '系所' in rows[0] and '學制' in rows[0]
 if profile=='technical-a':assert result['derivedColumns']['學期']=='1';assert len(result['derivedColumns'])==5
 if profile=='higher-a':assert result['derivedColumns']=={B[0]:0,B[1]:0}
@pytest.mark.parametrize('year,semester',[('', '1'),('113',''),('114','1'),('113','3')])
def test_period_validation_is_explicit(tmp_path,year,semester):
 p=make(tmp_path,'technical-a');err=None
 try:m.normalize(p,tmp_path/'o.xlsx',tmp_path/'m.json','technical-a',year=year,semester=semester)
 except ValueError as e:err=e
 assert err is not None and 'period' in str(err).lower()
def test_old_moe_profile_has_actionable_rejection(tmp_path):
 p=make(tmp_path,'higher-a');err=None
 try:m.normalize(p,tmp_path/'o.xlsx',tmp_path/'m.json','moe-school10')
 except ValueError as e:err=e
 assert err is not None and 'higher-a' in str(err)

@pytest.mark.parametrize('change',['header','formula','symlink','existing','collision'])
def test_new_profile_protection(tmp_path,change):
 p=make(tmp_path,'higher-a');o=tmp_path/'o.xlsx';f=tmp_path/'m.json'
 if change in ('header','formula'):
  w=openpyxl.load_workbook(p);w.active['A1' if change=='header' else 'F2']='unexpected' if change=='header' else '=1+1';w.save(p)
 if change=='symlink':q=tmp_path/'link.xlsx';q.symlink_to(p);p=q
 if change=='existing':o.write_bytes(b'keep')
 if change=='collision':o=p
 err=None
 try:m.normalize(p,o,f,'higher-a',year='113',semester='1')
 except (ValueError,FileExistsError)as e:err=e
 assert err is not None and 'Unsupported profile' not in str(err)
