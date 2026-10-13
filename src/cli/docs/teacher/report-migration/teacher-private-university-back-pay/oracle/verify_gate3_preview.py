"""Independently compare original 教18 cells and formal read-only refs with CLI JSON."""
import collections
import hashlib
import json
import sys
import xml.etree.ElementTree as ET
from pathlib import Path

import pymssql
from openpyxl import load_workbook


SOURCE = Path('/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/人事室/教18.私立學校積欠教師薪資情形.xlsx')
ROOT = Path(__file__).resolve().parents[7]


def formal():
    app = ET.parse(ROOT / 'ImportExcel/App.config').getroot()
    raw = next(x.attrib['connectionString'] for x in app.findall('.//connectionStrings/add')
               if x.attrib.get('name') == 'HEIP_Conn')
    fields = dict((k.strip().lower(), v.strip()) for k, v in
                  (p.split('=', 1) for p in raw.strip(';').split(';') if '=' in p))
    assert fields['initial catalog'] == 'HEIP_114_PRODUCTION'
    return pymssql.connect(server=fields['data source'], user=fields['user id'],
                           password=fields['password'], database=fields['initial catalog'])


def value(x):
    return '' if x is None else str(x)


def main(preview_path):
    source = list(load_workbook(SOURCE, read_only=True, data_only=True)['工作表1'].values)
    assert len(source) == 101 and len(source[0]) == 10
    expected = {i: [value(x) for x in row] for i, row in enumerate(source[1:], 2)}
    codes = sorted({row[3] for row in expected.values()})
    assert len(expected) == len(codes) == 100
    with formal() as db:
        q = db.cursor(as_dict=True)
        q.execute('SELECT UNIVERSITY_ID, UNIVERSITY_KEY, ACTIVE, IS_OLD FROM dbo.SYS_B_UNIVERSITY '
                  'WHERE UNIVERSITY_ID IN (' + ','.join(['%s'] * len(codes)) + ')', tuple(codes))
        refs = collections.defaultdict(list)
        for x in q.fetchall():
            if x['ACTIVE'] == 'Y' and x['IS_OLD'] != 'Y':
                refs[x['UNIVERSITY_ID']].append(x['UNIVERSITY_KEY'])
        assert set(refs) == set(codes) and all(len(refs[c]) == 1 for c in codes)
        q.execute("SELECT COUNT(*) n FROM dbo.sird_private_university_back_pay "
                  "WHERE [year]=114 AND data_source='MOE'")
        formal_existing = q.fetchone()['n']
        db.rollback()
    preview_bytes = Path(preview_path).read_bytes()
    result = json.loads(preview_bytes)
    assert result['success'] and result['transactionStatus'] == 'preview'
    assert result['existingConflictCheck'] == 'not_run' and not result['committable']
    assert result['totals'] == {'original': 100, 'expanded': 100, 'written': 0,
                                'ignored': 0, 'rejected': 0}
    assert len(result['rows']) == 100
    original_cells_compared = target_fields_compared = 0
    for item in result['rows']:
        row_no = item['sourceRowNumber']
        raw = expected[row_no]
        assert item['originalCells'] == raw and item['status'] == 'preview'
        original_cells_compared += 10
        t = item['target']
        model = [1, 114, 'MOE', raw[3], refs[raw[3]][0],
                 'Y' if raw[5] == '是' else 'N', *raw[6:10], 'N']
        actual = [t[x] for x in ('SerialNumber', 'Year', 'DataSource', 'UniversityId',
                                 'UniversityKey', 'BackPay', 'StartDate', 'LastDate',
                                 'ImprovementDate', 'Reason', 'Active')]
        assert actual == model, (row_no, model, actual)
        target_fields_compared += len(model)
    print(json.dumps({'rows': 100, 'sourceCellsCompared': original_cells_compared,
                      'targetFieldsCompared': target_fields_compared, 'differences': 0,
                      'formalCurrentRefs': len(refs), 'formalExistingReadOnly': formal_existing,
                      'previewSha256': hashlib.sha256(preview_bytes).hexdigest()},
                     ensure_ascii=False))


if __name__ == '__main__':
    main(sys.argv[1])
