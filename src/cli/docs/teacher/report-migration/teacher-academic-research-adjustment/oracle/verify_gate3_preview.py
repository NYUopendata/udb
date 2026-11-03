"""Independently compare 教17 original cells and expected business values to CLI JSON."""

import json
import sys
from collections import Counter
from pathlib import Path

from openpyxl import load_workbook


SOURCE = Path('/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/人事室/教17.私立學校調整學術研究加給情形.xlsx')
PERIODS = {(113, '下'): '00001F02B421', (114, '上'): '00002090C5F2'}
ADJUSTMENT = {'是': 'Y', '否': 'N'}
PAYMENT = {'調高': 'h', '調低': 'l', '-': '-'}
AGREEMENT = {'全部完成': 'finished', '部分完成': 'partially_finished', '-': '-'}


def main(preview_path):
    preview = json.loads(preview_path.read_text())
    source = list(load_workbook(SOURCE, read_only=True, data_only=True)['工作表1'].iter_rows(values_only=True))
    rows = preview['rows']
    assert len(source) == 201 and len(rows) == 200
    assert preview['totals'] == {'original': 200, 'expanded': 200, 'written': 0,
                                 'ignored': 0, 'rejected': 0}
    assert preview['existingConflictCheck'] == 'not_run' and not preview['committable']
    different = []
    for i, item in enumerate(rows, 2):
        original = source[i - 1]
        target = item['target']
        if item['sourceRowNumber'] != i:
            different.append((i, 'sourceRowNumber'))
        for j in range(9):
            if str(original[j]) != str(item['originalCells'][j]):
                different.append((i, j + 1))
        expected = {
            'SerialNumber': 1, 'PeriodKey': PERIODS[(original[0], original[1])],
            'DataSource': 'MOE', 'UniversityId': str(original[4]).zfill(4),
            'Adjustment': ADJUSTMENT[original[6]], 'Payment': PAYMENT[original[7]],
            'Agreement': AGREEMENT[original[8]], 'Active': 'N'}
        for field, value in expected.items():
            if target[field] != value:
                different.append((i, field))
        if len(target['UniversityKey']) != 12:
            different.append((i, 'UniversityKey'))
    assert not different, different[:10]
    print(json.dumps({'sourceRows': 200, 'comparedOriginalCells': 1800,
                      'comparedTargetFields': 200 * 9, 'mismatches': 0,
                      'periods': dict(Counter(str(source[i - 1][0]) + source[i - 1][1]
                                              for i in range(2, 202))),
                      'partialFinished': sum(x['target']['Agreement'] == 'partially_finished'
                                             for x in rows)}, ensure_ascii=False, indent=2))


if __name__ == '__main__':
    main(Path(sys.argv[1]))
