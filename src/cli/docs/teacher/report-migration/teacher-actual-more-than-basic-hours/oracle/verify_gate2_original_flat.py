"""Independent openpyxl original-to-flat verification; no normalizer imports."""

import argparse
import hashlib
import json
from itertools import zip_longest
from pathlib import Path

from openpyxl import load_workbook


SOURCE = Path('/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部')
SPECS = {
    'TVEDB': {
        'path': SOURCE / '技職司/原始資料/(1階)教19~教21(技職悅音)-回填.xlsx',
        'sheet': '教20-1', 'first': 8, 'last': 5463, 'width': 13, 'folder': 'tvedb',
    },
    'MOE': {
        'path': SOURCE / '第二次/教20-1.專任教師實際授課時數大於規定職級之基本授課時數情形-以「系(所)」統計.xlsx',
        'sheet': '工作表3', 'first': 2, 'last': 20498, 'width': 11, 'folder': 'moe',
    },
}


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def text(value):
    return '' if value is None else str(value)


def verify_one(ds, spec, artifact_root):
    folder = artifact_root / spec['folder']
    flat_path, = folder.glob('*.normalized.xlsx')
    manifest_path, = folder.glob('*.manifest.json')
    report_path, = folder.glob('*.validation-report.json')
    manifest = json.loads(manifest_path.read_text(encoding='utf-8'))
    report = json.loads(report_path.read_text(encoding='utf-8'))
    if not report['success']:
        raise ValueError(f'{ds} normalization report failed')
    if (manifest['sourceSha256'] != sha(spec['path']) or
            manifest['outputSha256'] != sha(flat_path) or
            manifest['validationReportSha256'] != sha(report_path)):
        raise ValueError(f'{ds} artifact hash mismatch')
    if (manifest['sourceDataStartRow'], manifest['sourceDataEndRow'], manifest['dataRowCount']) != (
            spec['first'], spec['last'], spec['last'] - spec['first'] + 1):
        raise ValueError(f'{ds} source row boundary mismatch')
    if manifest['sourceRowMapping'] != {
        'kind': 'contiguous', 'outputStartRow': 2,
        'sourceStartRow': spec['first'], 'count': spec['last'] - spec['first'] + 1,
    }:
        raise ValueError(f'{ds} row lineage mismatch')
    if len(manifest['headers']) != spec['width']:
        raise ValueError(f'{ds} output width mismatch')

    source_book = load_workbook(spec['path'], read_only=True, data_only=True)
    flat_book = load_workbook(flat_path, read_only=True, data_only=True)
    try:
        original = source_book[spec['sheet']]
        flat = flat_book.active
        if tuple(text(x) for x in next(flat.iter_rows(min_row=1, max_row=1, values_only=True))[:spec['width']]) != tuple(manifest['headers']):
            raise ValueError(f'{ds} flat header mismatch')
        mismatches = [0] * spec['width']
        source_count = 0
        for original_row, flat_row in zip_longest(
                original.iter_rows(min_row=spec['first'], max_row=spec['last'], values_only=True),
                flat.iter_rows(min_row=2, values_only=True)):
            if original_row is None or flat_row is None:
                raise ValueError(f'{ds} flat row count mismatch')
            source_count += 1
            for index in range(spec['width']):
                mismatches[index] += text(original_row[index]) != text(flat_row[index])
        if source_count != manifest['dataRowCount'] or any(mismatches):
            raise ValueError(f'{ds} original-to-flat mismatch')
    finally:
        source_book.close()
        flat_book.close()

    return {
        'source_sha256': sha(spec['path']),
        'flat_sha256': sha(flat_path),
        'manifest_sha256': sha(manifest_path),
        'validation_report_sha256': sha(report_path),
        'source_start_row': spec['first'], 'source_end_row': spec['last'],
        'original_rows_compared': source_count,
        'columns_compared': spec['width'],
        'cells_compared': source_count * spec['width'],
        'different_cells_by_column': mismatches,
        'manifest_data_checksum': manifest['dataChecksum'],
        'manifest_source_data_checksum': manifest['sourceDataChecksum'],
        'manifest_config_sha256': manifest['configSha256'],
        'manifest_applied_transforms': manifest['appliedDataRowTransforms'],
        'manifest_row_mapping': manifest['sourceRowMapping'],
        'validation_report_success': report['success'],
    }


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--artifacts', required=True, type=Path)
    parser.add_argument('--output', required=True, type=Path)
    args = parser.parse_args()
    result = {'mode': 'independent original Excel to normalized flat Excel; openpyxl read-only',
              'sources': {ds: verify_one(ds, spec, args.artifacts) for ds, spec in SPECS.items()}}
    args.output.parent.mkdir(parents=True, exist_ok=True)
    args.output.write_text(json.dumps(result, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
    print(json.dumps({'sources': {ds: {'cells_compared': value['cells_compared'],
                                       'different_cells': sum(value['different_cells_by_column'])}
                                    for ds, value in result['sources'].items()}}, ensure_ascii=False))


if __name__ == '__main__':
    main()
