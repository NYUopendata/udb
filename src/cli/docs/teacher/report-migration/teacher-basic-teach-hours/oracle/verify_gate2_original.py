"""Independent source-to-flat parity; does not import the normalizer or mappings."""

import hashlib
import json
from pathlib import Path

import openpyxl


ROOT = Path('/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部')
DOC = Path(__file__).resolve().parents[1]
CASES = {
    'tvedb': (ROOT / '技職司/原始資料/(1階)教19~教21(技職悅音)-回填.xlsx', '教19', 6, 152,
              ['學年度', '學期', '設立別', '學校類別', '學校代碼', '學校名稱', '教授', '副教授', '助理教授', '講師']),
    'moe': (ROOT / '第二次/教19.專任教師基本授課時數-以「校」統計.xlsx', '工作表2', 2, 150,
            ['學年度', '學期', '學校代碼', '學校名稱', '教授', '副教授', '助理教授', '講師']),
}


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def cell_text(value):
    return '' if value is None else str(value)


def main():
    result = {'mode': 'independent original XLSX comparison; no mapping or normalizer import', 'cases': {}}
    for kind, (source, sheet, start, end, headers) in CASES.items():
        artifacts = Path('/tmp/udb-teacher19-gate2') / kind
        manifest_path, = artifacts.glob('*.manifest.json')
        report_path, = artifacts.glob('*.validation-report.json')
        flat_path, = artifacts.glob('*.normalized.xlsx')
        manifest = json.loads(manifest_path.read_text())
        report = json.loads(report_path.read_text())
        assert manifest['sourceSha256'] == sha(source)
        assert manifest['configSha256'] == sha(DOC / f'normalization-{kind}.json')
        assert manifest['outputSha256'] == sha(flat_path)
        assert manifest['validationReportSha256'] == sha(report_path)
        assert manifest['sourceRowMapping'] == {'kind': 'contiguous', 'sourceStartRow': start,
                                               'outputStartRow': 2, 'count': end - start + 1}
        assert report['success'] is True
        orig = openpyxl.load_workbook(source, read_only=True, data_only=True)[sheet]
        flat = openpyxl.load_workbook(flat_path, read_only=True, data_only=True).active
        flat_rows = list(flat.values)
        assert flat_rows[0] == tuple(headers)
        assert len(flat_rows) == end - start + 2
        compared = 0
        for original_row_number in range(start, end + 1):
            actual = flat_rows[original_row_number - start + 1]
            expected = list(orig.iter_rows(min_row=original_row_number,
                                           max_row=original_row_number, values_only=True))[0]
            assert [cell_text(v) for v in expected[:len(headers)]] == [cell_text(v) for v in actual]
            compared += len(headers)
        result['cases'][kind] = {
            'original_sha256': sha(source), 'mapping_sha256': sha(DOC / f'normalization-{kind}.json'),
            'flat_sha256': sha(flat_path), 'report_sha256': sha(report_path),
            'manifest_sha256': sha(manifest_path), 'source_sheet': sheet,
            'source_first_row': start, 'source_last_row': end,
            'rows': end - start + 1, 'columns': len(headers),
            'compared_cells': compared, 'different_cells': 0,
        }
    print(json.dumps(result, ensure_ascii=False, indent=2))


if __name__ == '__main__':
    main()
