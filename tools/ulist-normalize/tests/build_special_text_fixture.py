#!/usr/bin/env python3
"""N09 / R25: create synthetic source workbooks and run the real normalizer."""
import argparse
import hashlib
import json
from pathlib import Path
import sys
import tempfile

import openpyxl

TOOL_ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(TOOL_ROOT))
from normalize_ulist import normalize, CONTRACT_PATH


def build(output, html_encoding=False):
    profile = json.loads((TOOL_ROOT/'profiles/tvedb-114-v1.json').read_text())
    contract = json.loads(CONTRACT_PATH.read_text())
    names = ["O'Brien", '<b>系所 & 研究</b>', 'ＡＢＣ１２３', '研究😀', '=1+1']
    if html_encoding:
        names = ['&amp;', '&nbsp;', '&#123;', '&#x4E00;', '一般 & 文字']
    common = {'校庫學校唯一識別碼': '0001', '學校代碼': '0001', '學校中文名稱': '合成測試大學',
              '學校名稱': '合成測試大學', '國私立': '國立', '學校類別': '一般大學',
              '學校網址': 'https://school.test', '學校簡史': '合成簡史',
              '校庫學院唯一識別碼': 'college', '學院名稱': '測試學院',
              '校庫學系唯一識別碼': 'department', '學系代碼': '001234', '學系名稱': '測試學系',
              '校庫人員唯一識別碼': 'same-id', '性別': '男', '聘書職級': '講師',
              '專兼任': '專任', '學術專長': '研究', '借調': '否', '任職狀態': '在職'}
    with tempfile.TemporaryDirectory(prefix='ulist-special-text-') as temporary:
        folder = Path(temporary)
        sources = []
        for index, schema in enumerate(contract['sheets'], 1):
            name = schema['name']; spec = profile['sheets'][name]
            book = openpyxl.Workbook(); sheet = book.active; sheet.title = spec['sheet']
            sheet.append([c['header'] for c in spec['columns']])
            if name in ('學校', '學系', '系聘教師'):
                for teacher_name in names if name == '系聘教師' else ['']:
                    row = [teacher_name if c['target']=='教師姓名' else
                           '&AMP;' if html_encoding and teacher_name == '&amp;' and c['target']=='學術專長' else
                           common.get(c['target'], '') for c in spec['columns']]
                    sheet.append(row)
                    for cell in sheet[sheet.max_row]:
                        if isinstance(cell.value, str): cell.data_type = 's'
            path = folder/f't{index:02}.xlsx'; book.save(path); book.close()
            sources.append(dict(id=f't{index:02}', provider='TVEDB', profile='tvedb-114-v1', table=name,
                                path=str(path), sha256=hashlib.sha256(path.read_bytes()).hexdigest()))
        request = folder/'request.json'
        request.write_text(json.dumps(dict(schema_version='ulist.source-manifest.v1', year=114, semester=1,
                                            section='third', batch_id='synthetic-html-encoding' if html_encoding else 'synthetic-special-text', sources=sources), ensure_ascii=False))
        result = normalize(request, output)
    path = output/'manifest.json'
    manifest = json.loads(path.read_text())
    for entry in manifest['sources']: entry['path'] = 'synthetic/' + entry['id'] + '.xlsx'
    path.write_text(json.dumps(manifest, ensure_ascii=False, indent=2)+'\n')
    assert sum(c['emitted'] for c in result['counts'].values()) == 7
    assert sum(c['rejected'] for c in result['counts'].values()) == 0
    print(json.dumps({'status': result['status'], 'synthetic_rows': 7, 'teacher_rows': 5}))


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--output', type=Path, required=True)
    parser.add_argument('--html-encoding', action='store_true')
    args = parser.parse_args()
    build(args.output, args.html_encoding)
