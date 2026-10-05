"""Preserve approved flat school 10/11 cells; only school10 missing B receives legacy defaults."""
import argparse,hashlib,json,shutil
from pathlib import Path
from openpyxl import load_workbook

HEADERS=['學年度','學期','學校代碼','學校名稱','助學措施類別','補助人數(次)男','補助人數(次)女','教育部補助經費(A)男','教育部補助經費(A)女']
B=['學校自籌經費(B)男','學校自籌經費(B)女']
C=['經費總和(C=A+B)男','經費總和(C=A+B)女']
SOURCES={'moe-school10':'MOE','hedb-school11':'HEDB','tvedb-school11':'TVEDB'}

def normalize(source: Path, output: Path, manifest: Path, profile: str):
    source,output,manifest=(p.absolute() for p in (source,output,manifest))
    if profile not in SOURCES:raise ValueError('Unsupported profile.')
    if any(p.is_symlink() for path in (source,output,manifest) for p in (path,*path.parents)):raise ValueError('Symlinks are not supported.')
    if not source.is_file():raise ValueError('Source must exist.')
    if len({source,output,manifest})!=3:raise ValueError('Source and destinations must differ.')
    for p in (output,manifest):
        if p.exists():raise FileExistsError(p)
    raw=source.read_bytes();digest=hashlib.sha256(raw).hexdigest();book=load_workbook(source,data_only=False);sheet=book.worksheets[0]
    moe=profile=='moe-school10';expected=HEADERS if moe else HEADERS+B+C
    original=list(sheet.values)
    if sheet.title!='工作表1' or sheet.merged_cells or not original or list(original[0])!=expected:raise ValueError('Exact approved flat header and sheet required.')
    if len(original)<2 or any(not any(v is not None for v in r) for r in original[1:]):raise ValueError('Nonempty contiguous data rows required.')
    if any(c.data_type=='f' for row in sheet for c in row):raise ValueError('Formula source is outside approved profiles.')
    for p in (output,manifest):p.parent.mkdir(parents=True,exist_ok=True)
    if moe:
        for i,h in enumerate(B,10):
            sheet.cell(1,i,h)
            for row in range(2,sheet.max_row+1):sheet.cell(row,i,0)
        with output.open('xb') as stream:book.save(stream)
    else:
        with output.open('xb') as stream:stream.write(raw)
    book.close()
    verification=load_workbook(output,data_only=False)
    projected=list(verification.worksheets[0].values);verification.close()
    assert all(list(a[:len(expected)])==list(b)for a,b in zip(projected,original)) and len(projected)==len(original)
    if source.read_bytes()!=raw:raise ValueError('Source changed during normalization.')
    result=dict(schema='ipweb.school.assistances.source-manifest.v1',profile=profile,dataSource=SOURCES[profile],sourcePath=str(source),sourceSha256=digest,sourceSheet=sheet.title,sourceHeaders=expected,sourceRows=len(original)-1,outputPath=str(output),outputSha256=hashlib.sha256(output.read_bytes()).hexdigest(),headers=HEADERS+B if moe else expected,derivedColumns={h:0 for h in B}if moe else {},derivedReason='legacy_missing_header_Int32_model_default'if moe else None,sourceCellsPreserved=True)
    with manifest.open('x') as stream:json.dump(result,stream,ensure_ascii=False,indent=2);stream.write('\n')
    return result

if __name__=='__main__':
    p=argparse.ArgumentParser(description=__doc__)
    for name in ('source','output','manifest'):p.add_argument(name,type=Path)
    p.add_argument('--profile',choices=SOURCES,required=True);a=p.parse_args();print(json.dumps(normalize(a.source,a.output,a.manifest,a.profile),ensure_ascii=False))
