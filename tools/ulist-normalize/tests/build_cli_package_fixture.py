#!/usr/bin/env python3
"""Build synthetic CLI fixtures through the actual Python normalizer; no private input."""
import argparse
import hashlib
import json
from pathlib import Path
import sys
import tempfile

import openpyxl

TOOL_ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(TOOL_ROOT))
from normalize_ulist import normalize


def build(output):
    profile = json.loads((TOOL_ROOT/'profiles/tvedb-114-v1.json').read_text())
    contract = json.loads((TOOL_ROOT.parents[1]/'core/design/ulist-cli-migration/contracts/standard-workbook.v1.json').read_text())
    with tempfile.TemporaryDirectory(prefix='ulist-synthetic-') as temporary:
        folder = Path(temporary)
        sources = []
        for index, schema in enumerate(contract['sheets'], 1):
            name = schema['name']; spec = profile['sheets'][name]
            workbook = openpyxl.Workbook(); sheet = workbook.active; sheet.title = spec['sheet']
            sheet.append([c['header'] for c in spec['columns']])
            row = []
            for column in spec['columns']:
                target = column['target']
                value = {
                    '校庫學校唯一識別碼':'0001', '學校代碼':'0001', '學校中文名稱':'測試大學',
                    '學校名稱':'測試大學', '教師姓名':'測試人員', '校庫人員唯一識別碼':'same-id',
                    '學術專長':'  =literal("甲")  ', '畢業學分':'12345678901234567890123456789',
                    '一般修業年限':'1.50', '最高修業年限':' NULL ', '公函發送地':None,
                }.get(target, '測試值')
                row.append(value)
            if name != '沿革': sheet.append(row)
            if name == '系聘教師':
                sheet.append(row)  # Same values and external ID must remain two rows.
                rejected = list(row)
                # A source literal control byte can be represented as an Excel
                # OOXML escape; use a long text rejection instead for this fixture.
                education = next(c['column']-1 for c in spec['columns'] if c['target']=='最高學歷學系')
                rejected[education] = '文' * 32768
                sheet.append(rejected)
                # openpyxl truncates at assignment; supply OOXML text directly
                # after save below so this is a real over-limit source fixture.
            path = folder/f't{index:02}.xlsx'; workbook.save(path); workbook.close()
            if name == '系聘教師':
                from zipfile import ZipFile, ZIP_DEFLATED
                from xml.etree import ElementTree as ET
                with ZipFile(path) as archive: entries = {n:archive.read(n) for n in archive.namelist()}
                xml = ET.fromstring(entries['xl/worksheets/sheet1.xml'])
                ns = {'s':'http://schemas.openxmlformats.org/spreadsheetml/2006/main'}
                cell = xml.find(f".//s:row[@r='4']/s:c[@r='{openpyxl.utils.get_column_letter(education+1)}4']/s:is/s:t",ns)
                cell.text = '文' * 32768
                entries['xl/worksheets/sheet1.xml'] = ET.tostring(xml,encoding='utf-8')
                with ZipFile(path,'w',ZIP_DEFLATED) as archive:
                    for n,data in entries.items(): archive.writestr(n,data)
            sources.append(dict(id=f't{index:02}',provider='TVEDB',profile='tvedb-114-v1',table=name,path=str(path),sha256=hashlib.sha256(path.read_bytes()).hexdigest()))
        request = folder/'request.json'
        request.write_text(json.dumps(dict(schema_version='ulist.source-manifest.v1',year=114,semester=1,section='third',batch_id='synthetic-cli',sources=sources),ensure_ascii=False))
        result = normalize(request,output)
    manifest_path = output/'manifest.json'
    manifest = json.loads(manifest_path.read_text())
    for entry in manifest['sources']: entry['path'] = 'synthetic/' + entry['id'] + '.xlsx'
    manifest_path.write_text(json.dumps(manifest,ensure_ascii=False,indent=2)+'\n')
    print(json.dumps(dict(status=result['status'],emitted=sum(v['emitted'] for v in result['counts'].values()),rejected=sum(v['rejected'] for v in result['counts'].values())),ensure_ascii=False))


if __name__ == '__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--output',type=Path,required=True)
    build(parser.parse_args().output)
