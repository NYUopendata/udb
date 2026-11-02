"""Seven independent school17 source profiles through shared Python and isolated SQL."""
import argparse
import hashlib
import json
import sys
import zipfile
import posixpath
from pathlib import Path
from decimal import Decimal, ROUND_HALF_UP
from xml.etree import ElementTree as E
from openpyxl import load_workbook
import school_teacher_teaching_ratio_acceptance as replay

PROFILES = [('technical_raw',147),('higher_raw_113_2',74),('higher_raw_114_1',73),('technical_base',147),('technical_correction',8),('higher_113_2',74),('higher_114_1',73)]
HEADERS = ['學年度','學期','學校代碼','專任教師授課數必修','專任教師授課數選修','兼任教師授課數必修','兼任教師授課數選修','專任教師授課比率','兼任教師授課比率']
SOURCES = {}


def original_rows(path, profile):
    """Independent original-cell projection; never read normalizer mapping to derive values."""
    raw = '_raw' in profile
    sheet_name = '校17' if profile == 'technical_raw' else '工作表1' if raw else None
    book = load_workbook(path, data_only=True)
    sheet = book[sheet_name] if sheet_name else book.worksheets[0]
    sheet_name = sheet.title
    n = {'s':'http://schemas.openxmlformats.org/spreadsheetml/2006/main','r':'http://schemas.openxmlformats.org/officeDocument/2006/relationships'}
    with zipfile.ZipFile(path) as z:
        wb = E.fromstring(z.read('xl/workbook.xml'))
        rid = next(s.attrib['{'+n['r']+'}id'] for s in wb.findall('s:sheets/s:sheet',n) if s.attrib['name'] == sheet_name)
        rels = E.fromstring(z.read('xl/_rels/workbook.xml.rels'))
        target = next(r.attrib['Target'] for r in rels if r.attrib['Id'] == rid)
        target = target.lstrip('/') if target.startswith('/') else posixpath.normpath('xl/'+target)
        xml = E.fromstring(z.read(target))
        lexemes = {c.attrib['r']:c.findtext('s:v',namespaces=n) for c in xml.findall('.//s:c',n) if c.attrib.get('t','n') not in ['s','inlineStr']}
    from openpyxl.utils.cell import get_column_letter
    columns = [1,2,5,7,8,9,10,11,12] if profile == 'technical_raw' else [21,22,25,27,28,29,30,31,32] if raw else list(range(1,10))
    start = 5 if profile == 'technical_raw' else 4 if raw else 2
    result = []
    for number in range(start,sheet.max_row+1):
        cells = [sheet.cell(number,c).value for c in columns]
        if all(v is None for v in cells): break
        if profile.startswith('higher_raw') and sheet.cell(number,24).value not in ['一般大學','宗教研修學院']: continue
        key = tuple(str(v) for v in cells[:3])
        if profile == 'technical_raw' and key == ('114','上','1148'):
            assert cells[3:7] == [None]*4 and cells[7:] == ['#DIV/0!']*2
            continue
        if profile == 'higher_raw_114_1' and key == ('114','上','1R04'):
            assert cells[3:7] == [0]*4 and cells[7:] == ['#DIV/0!']*2
            continue
        values = []
        for offset,(column,value) in enumerate(zip(columns,cells)):
            text = lexemes.get(f'{get_column_letter(column)}{number}') if offset >= 3 else None
            values.append(text if text is not None else '' if value is None else str(value))
        result.append(dict(zip(HEADERS,values)))
    book.close()
    return result


def rows(path):
    if str(path) in SOURCES:
        return original_rows(path,SOURCES[str(path)])
    return replay_original_rows(path)


def manifests(args):
    profiles = json.loads((args.normalized/'profiles.json').read_text())
    assert [(p['profile'],p['sourceRows']) for p in profiles] == PROFILES
    result=[]
    for entry in profiles:
        path=Path(entry['manifestPath']);m=json.loads(path.read_text())
        assert m['schema']=='ipweb.school.normalized-sheet.v1' and m['projectionVersion']==1
        assert replay.sha(m['sourcePath'])==m['sourceSha256'] and replay.sha(m['outputPath'])==m['outputSha256']
        assert replay.sha(m['configPath'])==m['configSha256']
        SOURCES[m['sourcePath']]=entry['profile']
        original=original_rows(m['sourcePath'],entry['profile']);assert original==replay_original_rows(m['outputPath']) and len(original)==entry['sourceRows']
        m.update(profile=entry['profile'],sourceRows=entry['sourceRows'],manifestPath=str(path.resolve()));result.append(m)
    return result


def project(m,universities,periods):
    result=[[],[]]
    for i,row in enumerate(original_rows(m['sourcePath'],m['profile'])):
        year=row['學年度'];semester={'上':'1','下':'2'}[row['學期']];school=row['學校代碼'].zfill(4);key=f'{year}-S20-{school}-{semester}'
        common=dict(serialNumber=1,active='N',transactionUser='Robot',transactionUserSerialKey=1)
        ratio=dict(common,rptSeq=i,id=key,dataSource='HEDB' if m['profile'].startswith('higher') else 'TVEDB',periodKey=periods[(int(year),int(semester))],universityKey=universities[school])
        for header,field in [('專任教師授課比率','fullTimeTeacherTeachingRatio'),('兼任教師授課比率','partTimeTeacherTeachingRatio')]:ratio[field]=(Decimal(row[header])*100).quantize(Decimal('.01'),rounding=ROUND_HALF_UP)
        result[0].append(ratio)
        for j,(header,teacher,course)in enumerate(zip(HEADERS[3:7],['Full','Full','Part','Part'],['Required','Elective','Required','Elective'])):
            value=Decimal(row[header]);assert value==int(value);result[1].append(dict(common,rptSeq=i*4+j,teacherCourseId=key,teacherType=teacher,courseType=course,allocation=int(value)))
    return result

replay_original_rows=replay.rows
replay.PROFILES=PROFILES
replay.rows=rows
replay.manifests=manifests
replay.project=project

if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('action',choices=['render','replay'])
    for name in ['output','bundle','normalized','settings','cli','resume-from']:p.add_argument('--'+name,type=Path,required=name in ['output','normalized'])
    for name in ['endpoint','database','container']:p.add_argument('--'+name)
    args=p.parse_args();print(json.dumps(dict(render=replay.render,replay=replay.replay)[args.action](args),ensure_ascii=False))
