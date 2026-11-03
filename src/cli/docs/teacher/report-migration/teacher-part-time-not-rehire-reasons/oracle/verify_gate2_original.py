"""Independent 教16 original-vs-normalized check; does not load the mapping code/config."""

import hashlib
import json
from pathlib import Path

from openpyxl import load_workbook


SOURCE = Path('/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/人事室/教16.兼任教師不予再聘理由.xlsx')
FLAT_DIR = Path('/tmp/udb-teacher16-gate2/moe')
EVIDENCE = Path(__file__).resolve().parents[1] / 'evidence'


def as_text(value):
    return '' if value is None else str(value)


def main():
    flat = next(FLAT_DIR.glob('*.normalized.xlsx'))
    manifest_path = next(FLAT_DIR.glob('*.manifest.json'))
    report_path = next(FLAT_DIR.glob('*.validation-report.json'))
    manifest = json.loads(manifest_path.read_text())
    report = json.loads(report_path.read_text())
    original_ws = load_workbook(SOURCE, read_only=True, data_only=True)['工作表1']
    flat_ws = load_workbook(flat, read_only=True, data_only=True).active
    original_rows = list(original_ws.iter_rows(values_only=True))
    normalized_rows = list(flat_ws.iter_rows(values_only=True))
    assert len(original_rows) == len(normalized_rows) == 148
    mismatches = [{'source_row': r + 1, 'column': c + 1}
                  for r in range(148) for c in range(24)
                  if as_text(original_rows[r][c]) != as_text(normalized_rows[r][c])]
    expected_headers = [as_text(v) for v in original_rows[0][:24]]
    actual_headers = [as_text(v) for v in normalized_rows[0][:24]]
    source_rows = [r for r, cells in enumerate(original_rows, 1) if r >= 2 and cells[0] == 114]
    assert source_rows == list(range(2, 149))
    assert manifest['sourceRowMapping'] == {'kind': 'contiguous', 'sourceStartRow': 2,
                                            'outputStartRow': 2, 'count': 147}
    assert manifest['dataRowCount'] == 147
    assert report['success'] and all(c['passed'] for c in report['checks'])
    result = {
        'original_sha256': hashlib.sha256(SOURCE.read_bytes()).hexdigest(),
        'normalized_sha256': hashlib.sha256(flat.read_bytes()).hexdigest(),
        'manifest_sha256': hashlib.sha256(manifest_path.read_bytes()).hexdigest(),
        'report_sha256': hashlib.sha256(report_path.read_bytes()).hexdigest(),
        'source_rows': [2, 148], 'data_rows': 147,
        'compared_data_cells': 147 * 24,
        'compared_header_cells': 24,
        'header_mismatches': [i + 1 for i, (a, b) in enumerate(zip(expected_headers, actual_headers)) if a != b],
        'data_mismatches': [m for m in mismatches if m['source_row'] >= 2],
        'manifest_hashes_match': (manifest['sourceSha256'] == hashlib.sha256(SOURCE.read_bytes()).hexdigest()
                                  and manifest['outputSha256'] == hashlib.sha256(flat.read_bytes()).hexdigest()
                                  and manifest['validationReportSha256'] == hashlib.sha256(report_path.read_bytes()).hexdigest()),
    }
    assert not result['header_mismatches'] and not result['data_mismatches']
    assert result['manifest_hashes_match']
    EVIDENCE.mkdir(exist_ok=True)
    (EVIDENCE / 'gate2-original-parity.json').write_text(json.dumps(result, ensure_ascii=False, indent=2) + '\n')
    print(json.dumps(result, ensure_ascii=False))


if __name__ == '__main__':
    main()
