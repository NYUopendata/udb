"""Verify true 教16 CLI JSON preview against original XLSX, without mapping or CLI code."""

import hashlib
import json
from collections import Counter
from pathlib import Path

from openpyxl import load_workbook


SOURCE = Path('/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/人事室/教16.兼任教師不予再聘理由.xlsx')
EVIDENCE = Path(__file__).resolve().parents[1] / 'evidence'
PREVIEW = EVIDENCE / 'gate3-preview.stdout.json'


def as_text(value):
    return '' if value is None else str(value)


def main():
    ws = load_workbook(SOURCE, read_only=True, data_only=True)['工作表1']
    source_rows = [(n, tuple(v[:24])) for n, v in enumerate(ws.iter_rows(values_only=True), 1)
                   if n >= 2 and v[0] == 114]
    assert [n for n, _ in source_rows] == list(range(2, 149))
    source = {n: values for n, values in source_rows}
    doc = json.loads(PREVIEW.read_text())
    expected = {(n, str(reason)): int(values[5 + reason])
                for n, values in source_rows for reason in range(1, 19)}
    actual = {(row['sourceRowNumber'], row['target']['Reason']): row['target']['Count']
              for row in doc['rows']}
    source_mismatches = []
    target_invariants = []
    for row in doc['rows']:
        n = row['sourceRowNumber']
        cells = [as_text(v) for v in source[n]]
        if row['originalCells'] != cells:
            source_mismatches.append(n)
        t = row['target']
        if (t['SerialNumber'], t['Year'], t['DataSource'], t['UniversityId'], t['Active']) != \
                (1, 114, 'MOE', cells[3], 'N') or len(t['UniversityKey']) != 12 \
                or row['status'] != 'preview':
            target_invariants.append((n, t['Reason']))
    mismatches = sorted(k for k in expected.keys() & actual.keys() if expected[k] != actual[k])
    reason_count = Counter(row['target']['Reason'] for row in doc['rows'])
    result = {
        'preview_sha256': hashlib.sha256(PREVIEW.read_bytes()).hexdigest(),
        'original_sha256': hashlib.sha256(SOURCE.read_bytes()).hexdigest(),
        'success': doc['success'],
        'transaction_status': doc['transactionStatus'],
        'existing_conflict_check': doc['existingConflictCheck'],
        'committable': doc['committable'],
        'totals': doc['totals'],
        'source_rows': len(source_rows), 'preview_rows': len(doc['rows']),
        'source_cells_compared': len(source_rows) * 24,
        'preview_source_cell_checks': len(doc['rows']) * 24,
        'source_mismatches': sorted(set(source_mismatches)),
        'target_count_cells_compared': len(expected),
        'target_missing_keys': sorted(expected.keys() - actual.keys()),
        'target_extra_keys': sorted(actual.keys() - expected.keys()),
        'target_count_mismatches': mismatches,
        'target_invariant_mismatches': target_invariants,
        'reason_count_distribution': dict(sorted(reason_count.items(), key=lambda x: int(x[0]))),
        'reason_count_sum': sum(actual.values()),
        'school_0007_target_keys': sorted({row['target']['UniversityKey'] for row in doc['rows']
                                           if row['target']['UniversityId'] == '0007'}),
    }
    assert result['success'] and result['transaction_status'] == 'preview'
    assert result['existing_conflict_check'] == 'not_run' and result['committable'] is False
    assert result['totals'] == {'original': 147, 'expanded': 2646, 'written': 0,
                                'ignored': 0, 'rejected': 0, 'rolledBack': 0}
    assert len(doc['rows']) == len(actual) == len(expected) == 2646
    assert not (source_mismatches or mismatches or target_invariants
                or result['target_missing_keys'] or result['target_extra_keys'])
    assert set(reason_count.values()) == {147}
    assert result['reason_count_sum'] == 9480
    assert result['school_0007_target_keys'] == ['00001820B2E6']
    (EVIDENCE / 'gate3-preview-summary.json').write_text(json.dumps(result, ensure_ascii=False, indent=2) + '\n')
    print(json.dumps({k: v for k, v in result.items() if k not in ('reason_count_distribution',)}, ensure_ascii=False))


if __name__ == '__main__':
    main()
