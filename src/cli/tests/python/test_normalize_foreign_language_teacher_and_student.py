import importlib.util,hashlib,json
from pathlib import Path
import pytest
from openpyxl import Workbook
P=Path(__file__).resolve().parents[2]/'tools/excel/normalize_foreign_language_teacher_and_student.py'
s=importlib.util.spec_from_file_location('school15_normalizer',P);m=importlib.util.module_from_spec(s);s.loader.exec_module(m)
def workbook(path,tech=False):
 w=Workbook();s=w.active;s.append(['學年度','學校代碼','學校名稱','新制學系代碼','學系名稱','學制名稱','授課語言','本國學生男','本國學生女','境外學生男','境外學生女']+([]if tech else['專任師資','兼任師資']));s.append(['113','0001','大學','03143040','理工大數據','博士班','英語','1','2','3','4']+([]if tech else[5,6]));w.save(path);w.close()
@pytest.mark.parametrize('tech',[False,True])
def test_byte_copy_raw_unicode_and_explicit_legacy_teacher_default_provenance(tmp_path,tech):
 source=tmp_path/('技專.xlsx'if tech else'高教.xlsx');workbook(source,tech);output=tmp_path/'copy.xlsx';manifest=tmp_path/'manifest.json';before=source.read_bytes();m.normalize(source,output,manifest)
 assert output.exists();assert output.read_bytes()==before==source.read_bytes();data=json.loads(manifest.read_text());assert data['sourcePath']==str(source);assert data['sourceSha256']==data['outputSha256']==hashlib.sha256(before).hexdigest();assert data['schema']=='ipweb.school.foreign-language-teacher-and-student.source-manifest.v1';assert data['legacyDefaultFields']==(['FULL_TIME_TEACHER','PART_TIME_TEACHER']if tech else[])
@pytest.mark.parametrize('mode',['same_source','same_manifest','same_destinations','output_exists','manifest_exists','source_symlink','output_parent_symlink','missing_source'])
def test_paths_cannot_overwrite_original_or_existing_destinations(tmp_path,mode):
 source=tmp_path/'高教.xlsx';workbook(source);before=source.read_bytes();output=tmp_path/'out.xlsx';manifest=tmp_path/'manifest.json'
 if mode=='same_source':output=source
 if mode=='same_manifest':manifest=source
 if mode=='same_destinations':manifest=output
 if mode=='output_exists':output.write_bytes(b'keep')
 if mode=='manifest_exists':manifest.write_bytes(b'keep')
 if mode=='source_symlink':link=tmp_path/'link.xlsx';link.symlink_to(source);source=link
 if mode=='output_parent_symlink':sub=tmp_path/'sub';sub.mkdir();link=tmp_path/'link';link.symlink_to(sub,target_is_directory=True);output=link/'out.xlsx'
 if mode=='missing_source':source=tmp_path/'missing.xlsx'
 with pytest.raises((ValueError,FileExistsError)):m.normalize(source,output,manifest)
 assert (tmp_path/'高教.xlsx').read_bytes()==before
