"""Independently compare 教15 original cells with normalized flat output."""

import hashlib
import json
import sys
from pathlib import Path

from openpyxl import load_workbook


SOURCE = Path('/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/人事室/教15.兼任教師聘任情形.xlsx')


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def main(output, manifest_path, report_path):
    source = list(load_workbook(SOURCE, read_only=True, data_only=True)['工作表1'].iter_rows(values_only=True))
    flat = list(load_workbook(output, read_only=True, data_only=True).active.iter_rows(values_only=True))
    manifest = json.loads(manifest_path.read_text())
    report = json.loads(report_path.read_text())
    assert len(source) == len(flat) == 148
    assert all(len(row) == 11 for row in source + flat)
    different = [(i + 1, j + 1, a, b) for i, (sr, fr) in enumerate(zip(source, flat))
                 for j, (a, b) in enumerate(zip(sr, fr)) if str(a) != str(b)]
    assert not different, different[:5]
    assert manifest['sourceSha256'] == sha(SOURCE)
    assert manifest['outputSha256'] == sha(output)
    assert manifest['validationReportSha256'] == sha(report_path)
    assert manifest['sourceRowMapping'] == {
        'kind': 'contiguous', 'sourceStartRow': 2, 'outputStartRow': 2, 'count': 147}
    assert manifest['dataRowCount'] == 147
    assert report['success'] and all(item['passed'] for item in report['checks'])
    print(json.dumps({'sourceSha256': sha(SOURCE), 'outputSha256': sha(output),
                      'manifestSha256': sha(manifest_path), 'reportSha256': sha(report_path),
                      'sourceRows': 147, 'comparedHeaders': 11, 'comparedDataCells': 147 * 11,
                      'mismatches': len(different), 'originalRows': [2, 148]},
                     ensure_ascii=False, indent=2))


if __name__ == '__main__':
    main(*(Path(value) for value in sys.argv[1:4]))
