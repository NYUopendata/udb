"""Independent 教17 original-versus-flat check; does not load the mapping or normalizer."""

import hashlib
import json
import sys
from pathlib import Path

from openpyxl import load_workbook


SOURCE = Path('/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/人事室/教17.私立學校調整學術研究加給情形.xlsx')


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def main(output, manifest_path, report_path):
    source = list(load_workbook(SOURCE, read_only=True, data_only=True)['工作表1'].iter_rows(values_only=True))
    flat = list(load_workbook(output, read_only=True, data_only=True).active.iter_rows(values_only=True))
    manifest = json.loads(manifest_path.read_text())
    report = json.loads(report_path.read_text())
    assert len(source) == len(flat) == 201
    assert all(len(row) == 9 for row in source + flat)
    different = [(i + 1, j + 1, a, b) for i, (sr, fr) in enumerate(zip(source, flat))
                 for j, (a, b) in enumerate(zip(sr, fr)) if str(a) != str(b)]
    assert not different, different[:5]
    assert manifest['sourceSha256'] == digest(SOURCE)
    assert manifest['outputSha256'] == digest(output)
    assert manifest['validationReportSha256'] == digest(report_path)
    assert manifest['sourceRowMapping'] == {
        'kind': 'contiguous', 'sourceStartRow': 2, 'outputStartRow': 2, 'count': 200}
    assert manifest['dataRowCount'] == 200
    assert report['success'] and all(item['passed'] for item in report['checks'])
    print(json.dumps({'sourceSha256': digest(SOURCE), 'outputSha256': digest(output),
                      'manifestSha256': digest(manifest_path), 'reportSha256': digest(report_path),
                      'sourceRows': 200, 'comparedHeaders': 9, 'comparedDataCells': 200 * 9,
                      'mismatches': len(different), 'originalRows': [2, 201]},
                     ensure_ascii=False, indent=2))


if __name__ == '__main__':
    main(*(Path(value) for value in sys.argv[1:4]))
