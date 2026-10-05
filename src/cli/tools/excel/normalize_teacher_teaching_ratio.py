"""Byte-copy reviewed school17 flat profiles; corrections remain independent append inputs."""
import argparse
import hashlib
import json
import shutil
from pathlib import Path
from openpyxl import load_workbook

HEADERS = ["學年度", "學期", "學校代碼", "專任教師授課數必修", "專任教師授課數選修", "兼任教師授課數必修", "兼任教師授課數選修", "專任教師授課比率", "兼任教師授課比率"]

def normalize(source, output, manifest):
    source, output, manifest = (Path(p).absolute() for p in (source, output, manifest))
    if any(parent.is_symlink() for p in (source, output, manifest) for parent in (p, *p.parents)):
        raise ValueError("Symlinks are not supported.")
    if not source.is_file() or len({source, output, manifest}) != 3:
        raise ValueError("Source must exist and all paths must differ.")
    if output.exists() or manifest.exists():
        raise ValueError("Output and manifest must be new paths.")
    workbook = load_workbook(source, data_only=False)
    sheet = workbook.worksheets[0]
    headers = [str(c.value).strip() if c.value is not None else "" for c in sheet[1]]
    if headers != HEADERS or sheet.merged_cells.ranges:
        raise ValueError("Only reviewed first-sheet nine-column flat profiles are supported.")
    periods = set()
    for row in sheet.iter_rows(min_row=2):
        if all(c.value is None for c in row):
            break
        for cell in row:
            if cell.data_type == "f" or (isinstance(cell.value, (int, float)) and cell.number_format not in {"General", "@"}):
                raise ValueError("Formula/cache and styled numeric projections are deferred.")
        periods.add((str(row[0].value).strip(), str(row[1].value).strip()))
    workbook.close()
    if not periods or not periods <= {("113", "下"), ("114", "上")}:
        raise ValueError("Only reviewed source periods are supported; no period inference.")
    if "高教" in str(source):
        if len(periods) != 1:
            raise ValueError("Higher-education profiles are separate semester workbooks.")
        profile = "higher_113_2" if periods == {("113", "下")} else "higher_114_1"
    else:
        profile = "technical_correction" if "修正" in source.name else "technical_base"
    digest = hashlib.sha256(source.read_bytes()).hexdigest()
    for path in (output, manifest):
        path.parent.mkdir(parents=True, exist_ok=True)
    with output.open("xb") as dst, source.open("rb") as src:
        shutil.copyfileobj(src, dst)
    data = dict(schema="ipweb.school.teacher-teaching-ratio.source-manifest.v1", profile=profile, sourcePath=str(source), sourceSha256=digest, outputPath=str(output), outputSha256=hashlib.sha256(output.read_bytes()).hexdigest())
    if data["sourceSha256"] != data["outputSha256"]:
        raise ValueError("Source changed during byte-copy.")
    with manifest.open("x") as stream:
        json.dump(data, stream, ensure_ascii=False, indent=2)
        stream.write("\n")
    return data

def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("source", type=Path)
    p.add_argument("output", type=Path)
    p.add_argument("manifest", type=Path)
    a = p.parse_args()
    normalize(a.source, a.output, a.manifest)
    return 0
if __name__ == "__main__":
    raise SystemExit(main())
