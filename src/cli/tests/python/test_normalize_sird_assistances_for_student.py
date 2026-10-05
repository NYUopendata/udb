"""Approved source profiles preserve source cells and expose only legacy missing-B defaults."""
import importlib.util,json,hashlib
from pathlib import Path
import openpyxl,pytest
P=Path(__file__).resolve().parents[2]/'tools/excel/normalize_sird_assistances_for_student.py'
spec=importlib.util.spec_from_file_location('assistance_normalizer',P);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
H=['學年度','學期','學校代碼','學校名稱','助學措施類別','補助人數(次)男','補助人數(次)女','教育部補助經費(A)男','教育部補助經費(A)女']
B=['學校自籌經費(B)男','學校自籌經費(B)女'];C=['經費總和(C=A+B)男','經費總和(C=A+B)女']
def source(tmp_path,headers=H,row=None):
 p=tmp_path/'source.xlsx';w=openpyxl.Workbook();s=w.active;s.title='工作表1';s.append(headers);s.append(row or ['113',1,'0001','學校','A',2,3,4,5]);w.save(p);return p
@pytest.mark.parametrize('profile',['moe-school10','hedb-school11','tvedb-school11'])
def test_exact_profiles_preserve_cells_and_only_moe_derives_B(tmp_path,profile):
 moe=profile=='moe-school10';row=['113',1,'0001','學校','A',2,3,4,5]+([] if moe else [6,7,10,12]);p=source(tmp_path,H if moe else H+B+C,row);before=p.read_bytes();o=tmp_path/'out.xlsx';manifest=tmp_path/'manifest.json'
 result=m.normalize(p,o,manifest,profile)
 assert o.exists();assert p.read_bytes()==before
 actual=list(openpyxl.load_workbook(o,data_only=False).active.values)
 assert list(actual[0])==(H+B if moe else H+B+C);assert list(actual[1])==row+([0,0]if moe else [])
 f=json.loads(manifest.read_text());assert f['sourceSha256']==hashlib.sha256(before).hexdigest();assert f['profile']==profile;assert f['derivedColumns']==({B[0]:0,B[1]:0}if moe else {})
@pytest.mark.parametrize('kind',['missing_period','department_grain','missing_B_school11','extra_column','wrong_profile'])
def test_unsupported_source_shape_rejected_without_artifacts(tmp_path,kind):
 h=H.copy();profile='moe-school10'
 if kind=='missing_period':h.remove('學期')
 if kind=='department_grain':h+=['系所','學制']
 if kind=='missing_B_school11':profile='tvedb-school11'
 if kind=='extra_column':h+=['other']
 if kind=='wrong_profile':profile='unknown'
 p=source(tmp_path,h);o=tmp_path/'out.xlsx';f=tmp_path/'manifest.json'
 with pytest.raises(ValueError):m.normalize(p,o,f,profile)
 assert not o.exists() and not f.exists()
@pytest.mark.parametrize('kind',['same_source','existing_output','existing_manifest','symlink'])
def test_source_and_existing_destination_protected(tmp_path,kind):
 p=source(tmp_path);before=p.read_bytes();o=tmp_path/'out.xlsx';f=tmp_path/'manifest.json'
 if kind=='same_source':o=p
 if kind=='existing_output':o.write_bytes(b'keep')
 if kind=='existing_manifest':f.write_bytes(b'keep')
 if kind=='symlink':link=tmp_path/'link.xlsx';link.symlink_to(p);p=link
 with pytest.raises((ValueError,FileExistsError)):m.normalize(p,o,f,'moe-school10')
 assert p.read_bytes()==before
