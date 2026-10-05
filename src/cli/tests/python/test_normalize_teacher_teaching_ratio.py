import importlib.util
import json
from pathlib import Path
import pytest
from openpyxl import Workbook
TOOL = Path(__file__).resolve().parents[2] / "tools/excel/normalize_teacher_teaching_ratio.py"
spec = importlib.util.spec_from_file_location("school17normalizer", TOOL)
module = importlib.util.module_from_spec(spec)
spec.loader.exec_module(module)
HEADERS = ["學年度","學期","學校代碼","專任教師授課數必修","專任教師授課數選修","兼任教師授課數必修","兼任教師授課數選修","專任教師授課比率","兼任教師授課比率"]
def source(tmp_path, profile="technical_base", mode=""):
    name = {"technical_base":"技職司-校17.xlsx", "technical_correction":"技職司-校17 - 修正.xlsx", "higher_113_2":"高教-校17-113-2.xlsx", "higher_114_1":"高教-校17-114-1.xlsx"}[profile]
    p = tmp_path / name
    w = Workbook();s=w.active;s.title="工作表1";s.append(HEADERS)
    s.append([114 if profile == "higher_114_1" else 113,"上" if profile == "higher_114_1" else "下","0001",1,2,3,4,0.8518072289156626,0.14819277108433734])
    if mode == "formula":s["H2"]="=1/3"
    if mode == "merged":s.merge_cells("A3:B3")
    if mode == "header":s["A1"]="年度"
    if mode == "percentstyle":s["H2"].number_format="0.00%"
    w.save(p);return p
@pytest.mark.parametrize("profile",["technical_base","technical_correction","higher_113_2","higher_114_1"])
def test_four_profiles_are_independent_bytecopy_preserving_ratio_precision(tmp_path,profile):
    p=source(tmp_path,profile);before=p.read_bytes();out=tmp_path/"normalized.xlsx";manifest=tmp_path/"manifest.json"
    module.normalize(p,out,manifest)
    assert out.exists()
    assert out.read_bytes()==before==p.read_bytes()
    data=json.loads(manifest.read_text())
    assert data["schema"]=="ipweb.school.teacher-teaching-ratio.source-manifest.v1"
    assert data["sourcePath"]==str(p.resolve())
    assert data["sourceSha256"]==data["outputSha256"]
    assert data["profile"]==profile
@pytest.mark.parametrize("mode",["formula","merged","header","percentstyle"])
def test_unsupported_original_shapes_are_not_silently_projected(tmp_path,mode):
    p=source(tmp_path,mode=mode)
    with pytest.raises(ValueError):module.normalize(p,tmp_path/"out.xlsx",tmp_path/"manifest.json")
@pytest.mark.parametrize("mode",["same","existing","symlink"])
def test_new_paths_cannot_overwrite_or_follow_links(tmp_path,mode):
    p=source(tmp_path);out=tmp_path/"out.xlsx"
    if mode=="same":out=p
    if mode=="existing":out.write_text("sentinel")
    if mode=="symlink":out.symlink_to(p)
    with pytest.raises(ValueError):module.normalize(p,out,tmp_path/"manifest.json")
