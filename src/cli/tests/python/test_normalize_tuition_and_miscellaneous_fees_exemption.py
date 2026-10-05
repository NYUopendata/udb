import importlib.util,hashlib,json
from pathlib import Path
import pytest
P=Path(__file__).resolve().parents[2]/'tools/excel/normalize_tuition_and_miscellaneous_fees_exemption.py'
s=importlib.util.spec_from_file_location('exemption_normalizer',P);m=importlib.util.module_from_spec(s);s.loader.exec_module(m)
def test_byte_copy_and_both_hashes_preserve_original_path(tmp_path):
 source=tmp_path/'高教.xlsx';source.write_bytes(b'unchanged workbook bytes');output=tmp_path/'技專-copy.xlsx';manifest=tmp_path/'manifest.json';before=source.read_bytes();m.normalize(source,output,manifest)
 assert output.exists();assert output.read_bytes()==before==source.read_bytes();data=json.loads(manifest.read_text());assert data['sourcePath']==str(source);assert data['outputPath']==str(output);assert data['sourceSha256']==data['outputSha256']==hashlib.sha256(before).hexdigest();assert data['schema']=='ipweb.school.tuition-and-miscellaneous-fees-exemption.source-manifest.v1'
@pytest.mark.parametrize('mode',['same_source','same_manifest','same_destinations','output_exists','manifest_exists','source_symlink','output_parent_symlink','missing_source'])
def test_paths_cannot_overwrite_original_or_existing_destinations(tmp_path,mode):
 source=tmp_path/'source.xlsx';source.write_bytes(b'original');output=tmp_path/'out.xlsx';manifest=tmp_path/'manifest.json'
 if mode=='same_source':output=source
 if mode=='same_manifest':manifest=source
 if mode=='same_destinations':manifest=output
 if mode=='output_exists':output.write_bytes(b'keep')
 if mode=='manifest_exists':manifest.write_bytes(b'keep')
 if mode=='source_symlink':link=tmp_path/'link.xlsx';link.symlink_to(source);source=link
 if mode=='output_parent_symlink':sub=tmp_path/'sub';sub.mkdir();link=tmp_path/'link';link.symlink_to(sub,target_is_directory=True);output=link/'out.xlsx'
 if mode=='missing_source':source=tmp_path/'missing.xlsx'
 with pytest.raises((ValueError,FileExistsError)):m.normalize(source,output,manifest)
 assert (tmp_path/'source.xlsx').read_bytes()==b'original'
