"""Historical evidence-only byte-copy utility; current CLI requires shared normalize_excel.py fixed6 manifests."""
import argparse
import hashlib
import json
import shutil
from pathlib import Path
from openpyxl import load_workbook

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
    required = {"學年度", "學校代碼", "人數"}
    allowed = required | {"設立別", "學校類別", "學校名稱"}
    headers = [str(c.value).strip() if c.value is not None else "" for c in sheet[1]]
    if not required <= set(headers) or len(set(headers)) != len(headers) or not set(headers) <= allowed or sheet.merged_cells.ranges:
        raise ValueError("Only reviewed first-sheet flat headers are supported.")
    years = set()
    for row in sheet.iter_rows(min_row=2):
        if all(c.value is None for c in row):
            break
        for cell in row:
            if cell.data_type == "f" or (isinstance(cell.value, (int, float)) and cell.number_format not in {"General", "@", "#,##0"}):
                raise ValueError("Unsupported source cell shape.")
        years.add(str(row[headers.index("學年度")].value).strip())
    workbook.close()
    if years not in ({"113"}, {"114"}):
        raise ValueError("This normalizer accepts the two reviewed original-year profiles.")
    profile = "moe-113-hedb-flat" if years == {"113"} else "moe-114-mixed-flat"
    digest = hashlib.sha256(source.read_bytes()).hexdigest()
    for path in (output, manifest):
        path.parent.mkdir(parents=True, exist_ok=True)
    with output.open("xb") as dst, source.open("rb") as src:
        shutil.copyfileobj(src, dst)
    data = dict(schema="ipweb.school.member-of-the-board-relatives-by-blood.source-manifest.v1", profile=profile, sourcePath=str(source), sourceSha256=digest, outputPath=str(output), outputSha256=hashlib.sha256(output.read_bytes()).hexdigest())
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
