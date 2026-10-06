"""Preserve approved flat school 10/11 cells; only school10 missing B receives legacy defaults."""
import argparse,hashlib,json,shutil
from pathlib import Path
from openpyxl import load_workbook

HEADERS=['學年度','學期','學校代碼','學校名稱','助學措施類別','補助人數(次)男','補助人數(次)女','教育部補助經費(A)男','教育部補助經費(A)女']
B=['學校自籌經費(B)男','學校自籌經費(B)女']
C=['經費總和(C=A+B)男','經費總和(C=A+B)女']
SOURCES={'moe-school10':'MOE','hedb-school11':'HEDB','tvedb-school11':'TVEDB','higher-a':'HEDB','higher-non-a':'HEDB','technical-a':'TVEDB','technical-non-a':'TVEDB'}

def normalize(source: Path, output: Path, manifest: Path, profile: str, year=None, semester=None):
    if profile=='moe-school10':raise ValueError('Retired MOE profile: use higher-a with HEDB sector.')
    if profile in ('higher-a','higher-non-a','technical-a','technical-non-a'):
        return normalize_current(source,output,manifest,profile,year,semester)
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
    result=dict(schema='ipweb.school.assistances.source-manifest.v1',historicalOnly=True,profile=profile,dataSource=SOURCES[profile],sourcePath=str(source),sourceSha256=digest,sourceSheet=sheet.title,sourceHeaders=expected,sourceRows=len(original)-1,outputPath=str(output),outputSha256=hashlib.sha256(output.read_bytes()).hexdigest(),headers=HEADERS+B if moe else expected,derivedColumns={h:0 for h in B}if moe else {},derivedReason='legacy_missing_header_Int32_model_default'if moe else None,sourceCellsPreserved=True)
    with manifest.open('x') as stream:json.dump(result,stream,ensure_ascii=False,indent=2);stream.write('\n')
    return result


TECH_HEADERS=['學年度','設立別','學校類別','學校代碼','學校名稱','助學措施類別','補助人數(次)男','補助人數(次)女']
DETAIL_HEADERS=['學年度','學校代碼','學校名稱','系所','學制','助學措施類別','補助人數(次)-男','補助人數(次)-女','教育部補助經費-男','教育部補助經費-女','學校自籌經費-男','學校自籌經費-女','經費總和-男','經費總和-女']
ALIASES={**{f'補助人數(次)-{s}':f'補助人數(次){s}'for s in '男女'},**{f'教育部補助經費-{s}':f'教育部補助經費(A){s}'for s in '男女'},**{f'學校自籌經費-{s}':f'學校自籌經費(B){s}'for s in '男女'},**{f'經費總和-{s}':f'經費總和(C=A+B){s}'for s in '男女'}}
def normalize_current(source,output,manifest,profile,year,semester):
    year=str(year or '');semester=str(semester or '')
    if not year.isascii() or not year.isdigit() or int(year)<=0 or semester not in ('1','2'):raise ValueError('Explicit valid batch period --year/--semester required.')
    source,output,manifest=(Path(p).absolute()for p in(source,output,manifest))
    if any(p.is_symlink()for path in(source,output,manifest)for p in(path,*path.parents)):raise ValueError('Symlinks are not supported.')
    if not source.is_file()or len({source,output,manifest})!=3:raise ValueError('Distinct original and destination paths required.')
    for p in(output,manifest):
        if p.exists():raise FileExistsError(p)
    raw=source.read_bytes();book=load_workbook(source,data_only=False);sheet=book.worksheets[0]
    expected={'higher-a':HEADERS,'higher-non-a':HEADERS+B+C,'technical-a':TECH_HEADERS,'technical-non-a':DETAIL_HEADERS}[profile]
    expected_sheet='工作表2'if profile=='technical-non-a'else '工作表1';original=list(sheet.values)
    if sheet.title!=expected_sheet or sheet.merged_cells or not original or list(original[0])!=expected:raise ValueError('Exact approved flat header and sheet required.')
    if len(original)<2 or any(not any(v is not None for v in row)for row in original[1:]):raise ValueError('Contiguous nonempty source rows required.')
    if any(c.data_type=='f'for row in sheet for c in row):raise ValueError('Formula source is outside approved profiles.')
    for row in original[1:]:
        if str(row[expected.index('學年度')]).strip()!=year:raise ValueError('Source year differs from explicit batch period.')
        if '學期'in expected and {'上':'1','下':'2'}.get(str(row[expected.index('學期')]).strip(),str(row[expected.index('學期')]).strip())!=semester:raise ValueError('Source semester differs from explicit batch period.')
    aliases={h:ALIASES[h]for h in expected if h in ALIASES};derived={}
    if '學期'not in expected:derived['學期']=semester
    if profile=='higher-a':derived.update({h:0 for h in B})
    if profile=='technical-a':derived.update({h:0 for h in HEADERS[-2:]+B})
    for i,h in enumerate(expected,1):sheet.cell(1,i,aliases.get(h,h))
    for i,(h,v)in enumerate(derived.items(),len(expected)+1):
        sheet.cell(1,i,h)
        for n in range(2,sheet.max_row+1):sheet.cell(n,i,v)
    headers=[aliases.get(h,h)for h in expected]+list(derived)
    for p in(output,manifest):p.parent.mkdir(parents=True,exist_ok=True)
    with output.open('xb')as f:book.save(f)
    book.close();verify=load_workbook(output,data_only=False);actual=list(verify.worksheets[0].values);verify.close()
    assert len(actual)==len(original) and all(list(a[:len(expected)])==list(b)for a,b in zip(actual[1:],original[1:]))
    if source.read_bytes()!=raw:raise ValueError('Source changed during normalization.')
    result=dict(schema='ipweb.school.assistances.source-manifest.v2',profile=profile,dataSource=SOURCES[profile],period={'year':year,'semester':semester},sourcePath=str(source),sourceSha256=hashlib.sha256(raw).hexdigest(),sourceSheet=expected_sheet,sourceHeaders=expected,sourceRows=len(original)-1,outputPath=str(output),outputSha256=hashlib.sha256(output.read_bytes()).hexdigest(),headers=headers,aliases=aliases,derivedColumns=derived,derivedReason='explicit_batch_period_and_approved_missing_money_zero_defaults',sourceCellsPreserved=True,aggregation='runtime_ApplyBusinessRules_only')
    with manifest.open('x')as f:json.dump(result,f,ensure_ascii=False,indent=2);f.write('\n')
    return result

if __name__=='__main__':
    p=argparse.ArgumentParser(description=__doc__)
    for name in ('source','output','manifest'):p.add_argument(name,type=Path)
    p.add_argument('--profile',choices=SOURCES,required=True);p.add_argument('--year');p.add_argument('--semester');a=p.parse_args();print(json.dumps(normalize(a.source,a.output,a.manifest,a.profile,a.year,a.semester),ensure_ascii=False))
