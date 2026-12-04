#!/usr/bin/env python3
"""R14: synthetic HEDB BIFF workbook through the real normalizer.

Requires runtime requirements.txt plus test-only xlwt==1.3.0.
"""
import argparse
import hashlib
import json
from pathlib import Path
import sys
import tempfile

import xlwt

TOOL_ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(TOOL_ROOT))
from normalize_ulist import normalize


def build(output):
    profile = json.loads((TOOL_ROOT/'profiles/hedb-114-v1.json').read_text())
    common = {'校庫學校唯一識別碼': '0001', '學校代碼': '0001', '學校中文名稱': '合成欄位大學',
              '學校名稱': '合成欄位大學', '國私立': '國立', '學校類別': '一般大學',
              '學校網址': 'https://school.test', '學校簡史': '合成簡史',
              '校庫學院唯一識別碼': 'college', '學院名稱': '測試學院',
              '校庫學系唯一識別碼': 'department', '學系代碼': '001234', '學系名稱': '測試學系',
              '電話區碼': '02', '電話號碼': '12345678', '傳真區碼': '03', '傳真號碼': '87654321',
              '電子郵件': 'unit@example.test'}
    specific = {
        '學校': {},
        '行政單位': {'校庫單位唯一識別碼': 'unit', '單位名稱': '測試行政處', '單位類型': '一級行政單位',
                 '是否獨立聘任教師': '是', '是否有獨立研究成效者': '否', '分機號碼': '011', '傳真分機': ' 991 ',
                 '網址': 'https://unit.test'},
        '學系': {'分機號碼': '012', '傳真分機': ' 992 ', '學系網址': 'https://department.test',
               '系統補充': ' 對內招生 ', '單位類別': ' 特殊專班 '},
        '學制': {'學制代碼': 'B', '學制名稱': '學士', '班別名稱': '日間班', '畢業學分': 128,
               '一般修業年限': 4, '最高修業年限': 6, '學制狀態': 'Y',
               '系統補充': ' 不分系 ', '單位類別': ' 院設班別 '}
    }
    with tempfile.TemporaryDirectory(prefix='ulist-nonempty-fields-') as temporary:
        folder = Path(temporary)
        book = xlwt.Workbook()
        for name, spec in profile['sheets'].items():
            sheet = book.add_sheet(spec['sheet'])
            sheet.write(0, 0, '合成測試資料')
            for column in spec['columns']:
                sheet.write(spec['header_row']-1, column['column']-1, column['header'])
                if name in specific:
                    values = common | specific[name]
                    sheet.write(spec['header_row'], column['column']-1, values.get(column['target'], ''))
        source = folder/'hedb.xls'; book.save(str(source))
        request = folder/'request.json'
        request.write_text(json.dumps(dict(schema_version='ulist.source-manifest.v1', year=114, semester=1,
            section='third', batch_id='synthetic-nonempty-fields', sources=[dict(id='hedb', provider='HEDB',
            profile='hedb-114-v1', path=str(source), sha256=hashlib.sha256(source.read_bytes()).hexdigest())]), ensure_ascii=False))
        result = normalize(request, output)
    path = output/'manifest.json'; manifest = json.loads(path.read_text())
    manifest['sources'][0]['path'] = 'synthetic/hedb.xls'
    path.write_text(json.dumps(manifest, ensure_ascii=False, indent=2)+'\n')
    assert sum(c['emitted'] for c in result['counts'].values()) == 4
    assert sum(c['rejected'] for c in result['counts'].values()) == 0
    print(json.dumps({'status': result['status'], 'synthetic_rows': 4, 'format': 'BIFF'}))


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--output', type=Path, required=True)
    build(parser.parse_args().output)
