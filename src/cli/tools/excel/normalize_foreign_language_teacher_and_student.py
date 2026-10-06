"""Historical evidence-only byte-copy utility; current CLI requires shared normalize_excel.py fixed17 manifests."""
import argparse,hashlib,json,shutil
from pathlib import Path
from openpyxl import load_workbook

def normalize(source: Path, output: Path, manifest: Path):
    source, output, manifest = (p.absolute() for p in (source, output, manifest))
    if any(parent.is_symlink() for path in (source, output, manifest) for parent in (path, *path.parents)):
        raise ValueError('Symlinks are not supported in source or destination paths.')
    if not source.is_file():
        raise ValueError('Source must be a regular existing file.')
    if len({source, output, manifest}) != 3:
        raise ValueError('Source, output and manifest must be different paths.')
    for path in (output, manifest):
        if path.exists() or path.is_symlink():
            raise FileExistsError(path)
    with source.open('rb') as stream:
        workbook=load_workbook(stream,read_only=True,data_only=False)
        headers=[str(cell.value).strip() for cell in next(workbook.worksheets[0].iter_rows())]
        workbook.close()
    full,part='專任師資' in headers,'兼任師資' in headers
    if full != part:
        raise ValueError('Teacher count headers must both exist or both be absent.')
    defaults=[] if full else ['FULL_TIME_TEACHER','PART_TIME_TEACHER']
    digest = hashlib.sha256(source.read_bytes()).hexdigest()
    for path in (output, manifest):
        path.parent.mkdir(parents=True, exist_ok=True)
    with output.open('xb') as stream, source.open('rb') as original:
        shutil.copyfileobj(original, stream)
    data = dict(schema='ipweb.school.foreign-language-teacher-and-student.source-manifest.v1',
                sourcePath=str(source), sourceSha256=digest, outputPath=str(output), legacyDefaultFields=defaults,
                outputSha256=hashlib.sha256(output.read_bytes()).hexdigest())
    if data['sourceSha256'] != data['outputSha256']:
        raise ValueError('Source changed during copy.')
    with manifest.open('x') as stream:
        json.dump(data, stream, ensure_ascii=False, indent=2)
        stream.write('\n')
    return data

if __name__ == '__main__':
    p=argparse.ArgumentParser(description=__doc__)
    p.add_argument('source',type=Path);p.add_argument('output',type=Path);p.add_argument('manifest',type=Path)
    a=p.parse_args();normalize(a.source,a.output,a.manifest)
