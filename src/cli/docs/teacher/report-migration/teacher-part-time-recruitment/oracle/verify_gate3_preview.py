"""Independent original Excel -> 教15 CLI JSON comparison (read-only school refs)."""

import hashlib
import json
import sys
import xml.etree.ElementTree as ET
from collections import Counter
from pathlib import Path

import pymssql
from openpyxl import load_workbook


ROOT = Path(__file__).resolve().parents[7]
SOURCE = Path('/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/人事室/教15.兼任教師聘任情形.xlsx')
KINDS = [('fired', 'Y'), ('fired', 'N'), ('rehired', 'Y'),
         ('rehired', 'N'), ('new', 'Y'), ('new', 'N')]


def reference_keys(codes):
    app = ET.parse(ROOT / 'ImportExcel/App.config').getroot()
    raw = next(x.attrib['connectionString'] for x in app.findall('.//connectionStrings/add')
               if x.attrib.get('name') == 'HEIP_Conn')
    fields = dict((k.strip().lower(), v.strip()) for k, v in
                  (part.split('=', 1) for part in raw.strip(';').split(';') if '=' in part))
    assert fields['initial catalog'] == 'HEIP_114_PRODUCTION'
    db = pymssql.connect(server=fields['data source'], user=fields['user id'],
                         password=fields['password'], database=fields['initial catalog'])
    try:
        cur = db.cursor(as_dict=True)
        cur.execute("SELECT UNIVERSITY_ID,UNIVERSITY_KEY FROM dbo.SYS_B_UNIVERSITY "
                    "WHERE ACTIVE='Y' AND IS_OLD='N' AND UNIVERSITY_ID IN (" +
                    ','.join(['%s'] * len(codes)) + ')', tuple(codes))
        found = cur.fetchall()
    finally:
        db.rollback()
        db.close()
    counts = Counter(row['UNIVERSITY_ID'] for row in found)
    assert set(counts) == set(codes) and all(counts[code] == 1 for code in codes)
    return {row['UNIVERSITY_ID']: row['UNIVERSITY_KEY'] for row in found}


def main(preview_path):
    original = list(load_workbook(SOURCE, read_only=True, data_only=True)['工作表1'].iter_rows(values_only=True))
    assert len(original) == 148 and len(original[0]) == 11
    data = original[1:]
    codes = [str(row[3]) for row in data]
    assert len(codes) == len(set(codes)) == 147
    keys = reference_keys(codes)
    preview = json.loads(preview_path.read_text())
    assert preview['success'] and preview['transactionStatus'] == 'preview'
    assert preview['existingConflictCheck'] == 'not_run' and preview['committable'] is False
    assert preview['totals'] == {'original': 147, 'expanded': 882, 'written': 0,
                                 'ignored': 0, 'rejected': 0, 'rolledBack': 0}
    actual = preview['rows']
    assert len(actual) == 882
    differences = []
    total = Counter()
    for i, source in enumerate(data):
        source_cells = [str(value) if value is not None else '' for value in source]
        code = str(source[3])
        for j, (situation, major_job) in enumerate(KINDS):
            item = actual[i * 6 + j]
            target = item['target']
            expected = {'SerialNumber': 1, 'Year': 114, 'DataSource': 'MOE',
                        'UniversityId': code, 'UniversityKey': keys[code],
                        'Situation': situation, 'MajorJob': major_job,
                        'Count': source[5 + j], 'Active': 'N'}
            if (item['sourceRowNumber'] != i + 2 or item['originalCells'] != source_cells
                    or item['status'] != 'preview' or target != expected):
                differences.append({'sourceRow': i + 2, 'column': j + 6})
            total[f'{situation}:{major_job}'] += source[5 + j]
    assert not differences, differences[:5]
    result = {'sourceSha256': hashlib.sha256(SOURCE.read_bytes()).hexdigest(),
              'previewSha256': hashlib.sha256(preview_path.read_bytes()).hexdigest(),
              'sourceRows': 147, 'sourceCellsChecked': 147 * 11,
              'targetRowsChecked': 882, 'targetFieldsChecked': 882 * 9,
              'mismatches': len(differences), 'school0007TargetKey': keys['0007'],
              'totals': dict(total), 'formalMode': 'reference SELECT only'}
    print(json.dumps(result, ensure_ascii=False, indent=2))


if __name__ == '__main__':
    main(Path(sys.argv[1]))
