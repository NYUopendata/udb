"""Independent 教21-1 oracle: openpyxl source cells, no normalized mapping/runtime import."""
from __future__ import annotations

from decimal import Decimal, ROUND_HALF_UP
import hashlib
import json
from pathlib import Path
import sys
from openpyxl import load_workbook

ROOT = Path(__file__).resolve().parents[7]
SOURCE = Path('/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部')
CASES = {
    'tvedb': (SOURCE / '技職司/原始資料/(1階)教19~教21(技職悅音)-回填.xlsx',
              '教21-1', 8, 4215, [1, 2, 5, 6, 7, 8, 9, 11, 12, 13, 14, 15, 16, 17, 18], 'TVEDB'),
    'moe': (SOURCE / '第二次/2.xlsx', 'Sheet1', 2, 7405,
            list(range(1, 16)), 'MOE'),
}
RANK = {'教授': 'Prof', '副教授': 'Associate Prof', '助理教授': 'Assistant Prof', '講師': 'lecturer'}
PERIOD = {('113', '2'): '00001F02B421', ('114', '1'): '00002090C5F2'}


def cell(value):
    return '' if value is None else str(value)


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def check_cells(actual, expected, numeric_indices, source, source_row, label, differences=None):
    assert len(actual) == len(expected), (source, source_row, label, 'width')
    for index, (a, b) in enumerate(zip(actual, expected)):
        if a == b:
            continue
        assert index in numeric_indices, (source, source_row, label, index+1, a, b)
        try:
            assert abs(Decimal(a)-Decimal(b)) <= Decimal('1e-12'), (
                source, source_row, label, index+1, a, b)
        except Exception as exc:
            raise AssertionError((source, source_row, label, index+1, a, b)) from exc
        if differences is not None:
            differences.append({'source': source, 'sourceRow': source_row,
                'column': index+1, 'openpyxlValue': b, 'sourceXmlValue': a})


def verify(which):
    source, sheet, first, last, cols, data_source = CASES[which]
    base = next(Path('/tmp/udb-teacher21-gate3', which).glob('*.manifest.json'))
    prefix = str(base)[:-len('.manifest.json')]
    flat = Path(prefix + '.normalized.xlsx')
    cli = Path('/tmp/udb-teacher21-gate3', which, 'cli.stdout.json')
    original_wb = load_workbook(source, read_only=True, data_only=True)
    flat_wb = load_workbook(flat, read_only=True, data_only=True)
    orig = original_wb[sheet]
    normalized = flat_wb[sheet]
    flat_rows = normalized.iter_rows(min_row=2, max_row=last-first+2,
                                     max_col=15, values_only=True)
    result = json.loads(cli.read_text())
    assert result['success'] and result['totals']['original'] == last - first + 1
    assert result['totals']['expanded'] == 8 * (last - first + 1)
    expected_source_sha = {'tvedb': '5376ca612cad4c5a2ae0aad86fccfc9c683303c152f2dfffbd4fb90d9e23b1ec',
                           'moe': 'fe51bae69b850832f1e7c19c1825c530aba3d5e56b7da3fb6b32473f7b380fd4'}[which]
    assert digest(source) == expected_source_sha
    checked = 0
    residual = 0
    representation_differences = []
    raw_numeric = set(range(9, 18)) if which == 'tvedb' else set(range(7, 15))
    flat_numeric = set(range(7, 15))
    totals = Decimal(0)
    for i, original in enumerate(orig.iter_rows(min_row=first, max_row=last,
                                                  max_col=18 if which == 'tvedb' else 15,
                                                  values_only=True)):
        raw = [cell(v) for v in original]
        expected_flat = [raw[c - 1] for c in cols]
        actual_flat = [cell(v) for v in next(flat_rows)]
        check_cells(actual_flat, expected_flat, flat_numeric, which, first+i, 'flat')
        group = result['rows'][8*i:8*i+8]
        assert len(group) == 8
        sem = {'下': '2', '上': '1'}.get(expected_flat[1], expected_flat[1])
        period = PERIOD[(expected_flat[0], sem)]
        amounts = []
        for reason, row in enumerate(group, 1):
            target = row['target']
            assert row['sourceRowNumber'] == first+i and row['dataSource'] == data_source
            check_cells(row['originalCells'], raw, raw_numeric, which, first+i,
                        'originalCells', representation_differences if reason == 1 else None)
            check_cells(row['flatCells'], expected_flat, flat_numeric, which, first+i, 'flatCells')
            amount = Decimal(expected_flat[6+reason])
            canonical = amount.quantize(Decimal('0.01'), rounding=ROUND_HALF_UP)
            if amount != canonical:
                assert abs(amount-canonical) <= Decimal('1e-12')
                residual += 1
            assert (target['SerialNumber'], target['PeriodKey'], target['DataSource'],
                    target['UniversityId'], target['IscedId'], target['DepartmentName'],
                    target['Class'], target['Reasons'], Decimal(str(target['Hours'])), target['Active']) == (
                    1, period, data_source, expected_flat[2], expected_flat[4].strip(),
                    expected_flat[5].strip(), RANK[expected_flat[6].strip()], reason, canonical, 'N'), (
                    which, first+i, reason, target)
            amounts.append(canonical)
            totals += canonical
            checked += 1
        if which == 'tvedb':
            assert abs(Decimal(raw[9]) - sum(amounts)) <= Decimal('1e-12'), (
                which, first+i, 'subtotal')
    assert checked == 8*(last-first+1)
    return {'source': which, 'sourceSha256': expected_source_sha, 'originalRows': last-first+1,
            'checkedReasonRows': checked, 'floatResidualCells': residual,
            'totalHours': str(totals), 'flatSha256': digest(flat), 'cliSha256': digest(cli),
            'sourceRepresentationDifferences': len(representation_differences),
            'representationDifferenceRows': representation_differences,
            'originalToFlatCells': (last-first+1)*15,
            'originalAndFlatToCliCells': (last-first+1)*8*15}


if __name__ == '__main__':
    print(json.dumps([verify(x) for x in sys.argv[1:]], ensure_ascii=False, indent=2))
