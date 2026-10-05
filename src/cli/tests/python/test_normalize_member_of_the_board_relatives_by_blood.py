import importlib.util
import json
from pathlib import Path
import pytest
from openpyxl import Workbook
TOOL = Path(__file__).resolve().parents[2] / "tools/excel/normalize_member_of_the_board_relatives_by_blood.py"
spec = importlib.util.spec_from_file_location("school16normalizer", TOOL)
module = importlib.util.module_from_spec(spec)
spec.loader.exec_module(module)

def source(tmp_path, year=113, mode=""):
    p = tmp_path / "original.xlsx"
    w = Workbook()
    s = w.active
    s.title = "工作表1"
    s.append(["學年度", "設立別", "學校類別", "學校代碼", "學校名稱", "人數"])
    s.append([year, "私立", "一般大學", "0001", "大學", 7])
    if mode == "formula": s["F2"] = "=1+1"
    if mode == "merged": s.merge_cells("A3:B3")
    if mode == "header": s["A1"] = "年度別名"
    if mode == "numericstyle": s["F2"].number_format = "#,##0"
    w.save(p)
    return p

@pytest.mark.parametrize("year", [113, 114])
def test_bytecopy_manifest_preserves_original_year_and_MOE(tmp_path, year):
    p = source(tmp_path, year)
    out, manifest = tmp_path / "normalized.xlsx", tmp_path / "manifest.json"
    before = p.read_bytes()
    module.normalize(p, out, manifest)
    assert out.exists()
    assert out.read_bytes() == before == p.read_bytes()
    data = json.loads(manifest.read_text())
    assert data["schema"] == "ipweb.school.member-of-the-board-relatives-by-blood.source-manifest.v1"
    assert data["profile"] == ("moe-113-hedb-flat" if year == 113 else "moe-114-mixed-flat")
    assert data["sourcePath"] == str(p.resolve())
    assert data["sourceSha256"] == data["outputSha256"]

@pytest.mark.parametrize("mode", ["formula", "merged", "header"])
def test_unsupported_profiles_do_not_guess(tmp_path, mode):
    p = source(tmp_path, mode=mode)
    with pytest.raises(ValueError): module.normalize(p, tmp_path / "out.xlsx", tmp_path / "manifest.json")

@pytest.mark.parametrize("mode", ["same", "existing", "symlink"])
def test_paths_are_new_distinct_and_not_links(tmp_path, mode):
    p = source(tmp_path)
    out = tmp_path / "out.xlsx"
    if mode == "same": out = p
    if mode == "existing": out.write_text("sentinel")
    if mode == "symlink": out.symlink_to(p)
    with pytest.raises(ValueError): module.normalize(p, out, tmp_path / "manifest.json")

def test_selected_grouped_numeric_style_is_preserved(tmp_path):
    p = source(tmp_path, mode="numericstyle")
    out = tmp_path / "out.xlsx"
    module.normalize(p, out, tmp_path / "manifest.json")
    assert out.exists()
    assert out.read_bytes() == p.read_bytes()
