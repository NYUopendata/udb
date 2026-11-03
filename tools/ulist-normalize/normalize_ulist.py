#!/usr/bin/env python3
"""Normalize explicitly manifested Ulist sources; no database or business-rule IO."""
from __future__ import annotations

import argparse
from collections import Counter
from contextlib import contextmanager
from decimal import Decimal, InvalidOperation
import hashlib
import json
import math
from pathlib import Path
import re
import struct
import tempfile

import openpyxl
from openpyxl.cell import WriteOnlyCell

ROOT = Path(__file__).resolve().parents[2]
CONTRACT_PATH = ROOT / 'core/design/ulist-cli-migration/contracts/standard-workbook.v1.json'
PROFILE_ROOT = Path(__file__).resolve().parent / 'profiles'
BAD_XML = re.compile(r'[\x00-\x08\x0b\x0c\x0e-\x1f\ud800-\udfff]')
ID_PATTERN = re.compile(r'\A[A-Za-z0-9][A-Za-z0-9._-]{0,63}\Z')
CLEANING_POLICY = 'trim-whitespace-null-to-dash-v2'


class NormalizationError(Exception):
    """Public error contains a code and coordinates, never source cell values."""
    def __init__(self, code: str, source: str = '', sheet: str = '', row: int = 0, column: int = 0):
        self.detail = dict(code=code, source=source, sheet=sheet, row=row, column=column)
        super().__init__(code)


def sha(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open('rb') as stream:
        for block in iter(lambda: stream.read(1024 * 1024), b''):
            digest.update(block)
    return digest.hexdigest()


def dump(path: Path, value) -> None:
    path.write_text(json.dumps(value, ensure_ascii=False, indent=2, allow_nan=False) + '\n', encoding='utf-8')


def source_row_id(provider: str, source_id: str, sheet: str, row: int) -> str:
    # Stable across repackaging and file-list order, unique for identical values in different rows.
    data = json.dumps([provider, source_id, sheet, row], ensure_ascii=False, separators=(',', ':'))
    return hashlib.sha256(data.encode('utf-8')).hexdigest()


def semantic_feed(digest, value, kind: str) -> None:
    """Language-neutral token: one ASCII kind byte, uint32 big-endian length, UTF-8 value."""
    tag, payload = (b'n', b'') if value is None else (kind.encode('ascii'), str(value).encode('utf-8'))
    digest.update(tag + struct.pack('>I', len(payload)) + payload)


def decimal_text(raw) -> str:
    if isinstance(raw, bool):
        raise ValueError('boolean')
    text = str(raw).strip()
    # Invariant NumberStyles.Number-compatible decimal input: no exponent/currency conversion.
    if text.endswith(('+', '-')):
        if text.startswith(('+', '-')):
            raise ValueError('multiple signs')
        text = text[-1] + text[:-1].rstrip()
    text = text.replace(',', '')
    if not re.fullmatch(r'[+-]?(?:[0-9]+(?:\.[0-9]*)?|\.[0-9]+)', text):
        raise ValueError('decimal')
    value = Decimal(text)
    if not value.is_finite() or value.copy_abs() > Decimal('79228162514264337593543950335'):
        raise ValueError('overflow')
    # Keep exact significant decimal digits; Excel numerical cells otherwise round after ~15 digits.
    result = format(value, 'f')
    if '.' in result:
        result = result.rstrip('0').rstrip('.')
    if '.' in result and len(result.split('.')[1]) > 28:
        raise ValueError('decimal scale')
    return '0' if value == 0 else result


def clean_source_value(value):
    """Trim only outer whitespace, then replace a whole NULL token; preserve source separately."""
    return clean_source_steps(value)[0]


def clean_source_steps(value):
    steps = []
    if isinstance(value, str):
        trimmed = value.strip()
        if trimmed != value:
            steps.append(('TrimWhitespace', trimmed))
        value = trimmed
        if value.upper() == 'NULL':
            value = '-'
            steps.append(('NullTokenToDash', value))
    return value, steps


def standard_value(value, kind: str):
    if value is None or value == '':
        return None  # Raw empty-string vs missing-cell remains in provenance.
    if isinstance(value, str) and BAD_XML.search(value):
        raise ValueError('xml-control')
    if value == '-':
        return '-'  # Missing marker travels as text, including numeric columns; CLI validates it.
    if kind == 'decimal':
        return decimal_text(value)
    if kind == 'integer':
        number = Decimal(decimal_text(value))
        if number != number.to_integral_value():
            raise ValueError('integer')
        return int(number)
    if isinstance(value, bool):
        raise ValueError('boolean')
    if isinstance(value, (int, float)):
        if isinstance(value, float) and not math.isfinite(value):
            raise ValueError('nonfinite')
        value = str(int(value)) if value == int(value) else str(value)
    if not isinstance(value, str):
        raise ValueError('unsupported cell type')
    if len(value) > 32767:
        raise ValueError('excel text limit')
    return value


def append_values(sheet, values):
    cells = []
    for value in values:
        cell = WriteOnlyCell(sheet, value=value)
        if isinstance(value, str):
            cell.data_type = 's'  # Never infer formulas from untrusted text, including '='.
        cells.append(cell)
    sheet.append(cells)


@contextmanager
def source_book(path: Path, expected_format: str):
    if expected_format == 'xls':
        import xlrd
        from xlrd.compdoc import CompDoc
        data = CompDoc(path.read_bytes()).get_named_stream('Workbook')
        if data is None:
            raise NormalizationError('UnsupportedBiffWorkbook')
        offset = 0
        while offset + 4 <= len(data):
            code, length = struct.unpack_from('<HH', data, offset)
            offset += 4
            if offset + length > len(data):
                raise NormalizationError('InvalidBiffRecord')
            if code == 6:
                raise NormalizationError('FormulaNotAllowed')
            offset += length
        book = xlrd.open_workbook(path, formatting_info=True)
        try:
            if book.biff_version != 80:
                raise NormalizationError('UnsupportedBiffVersion')
            yield book
        finally:
            book.release_resources()
    else:
        book = openpyxl.load_workbook(path, read_only=False, data_only=False, keep_links=False)
        try:
            yield book
        finally:
            book.close()


def sheet_rows(book, name, expected_format, header_row):
    if expected_format == 'xls':
        import xlrd
        sheet = book.sheet_by_name(name)
        if any(first >= header_row or last > header_row for first, last, _, _ in sheet.merged_cells):
            raise NormalizationError('MergedData', sheet=name)
        for number, row in enumerate(sheet.get_rows(), 1):
            values, kinds, formats = [], [], []
            for cell in row:
                if cell.ctype not in (xlrd.XL_CELL_EMPTY, xlrd.XL_CELL_BLANK, xlrd.XL_CELL_TEXT, xlrd.XL_CELL_NUMBER):
                    raise NormalizationError('UnsupportedCellType', sheet=name, row=number)
                values.append(None if cell.ctype in (xlrd.XL_CELL_EMPTY, xlrd.XL_CELL_BLANK) else cell.value)
                kinds.append(str(cell.ctype))
                formats.append(book.format_map[book.xf_list[cell.xf_index].format_key].format_str)
            yield number, values, kinds, formats
    else:
        sheet = book[name]
        if any(region.max_row > header_row for region in sheet.merged_cells.ranges):
            raise NormalizationError('MergedData', sheet=name)
        for number, row in enumerate(sheet.iter_rows(), 1):
            if any(cell.data_type in ('f', 'e', 'b', 'd') for cell in row):
                raise NormalizationError('UnsupportedCellType', sheet=name, row=number)
            yield number, [cell.value for cell in row], [cell.data_type for cell in row], [cell.number_format for cell in row]


def load_request(path: Path, profiles_root: Path, contract):
    request = json.loads(path.read_text(encoding='utf-8'))
    if not isinstance(request, dict):
        raise NormalizationError('ManifestShape')
    if request.get('schema_version') != 'ulist.source-manifest.v1':
        raise NormalizationError('ManifestVersion')
    if type(request.get('year')) is not int or request['year'] < 0 or type(request.get('semester')) is not int or request['semester'] not in (1, 2):
        raise NormalizationError('ManifestPeriod')
    if request.get('section') not in ('first', 'second', 'third') or not ID_PATTERN.fullmatch(request.get('batch_id', '')):
        raise NormalizationError('ManifestScope')
    if not isinstance(request.get('sources'), list) or not request['sources']:
        raise NormalizationError('MissingSources')
    tasks, ids, covered = [], set(), set()
    table_order = {s['name']: i for i, s in enumerate(contract['sheets'])}
    for entry in request['sources']:
        if not isinstance(entry, dict):
            raise NormalizationError('SourceEntryShape')
        identifier = entry.get('id', '')
        if not isinstance(identifier, str) or not ID_PATTERN.fullmatch(identifier) or identifier in ids:
            raise NormalizationError('DuplicateOrInvalidSourceId')
        ids.add(identifier)
        profile_name = entry.get('profile', '')
        if not isinstance(profile_name, str) or not ID_PATTERN.fullmatch(profile_name):
            raise NormalizationError('InvalidProfileId', identifier)
        profile_path = profiles_root / (profile_name + '.json')
        if not profile_path.is_file():
            raise NormalizationError('MissingProfile', identifier)
        profile = json.loads(profile_path.read_text(encoding='utf-8'))
        if profile['provider'] != entry.get('provider') or profile['year'] != request['year']:
            raise NormalizationError('ProfileScopeMismatch', identifier)
        source = (path.parent / entry.get('path', '')).resolve()
        if not source.is_file() or not isinstance(entry.get('sha256'), str) or sha(source) != entry['sha256']:
            raise NormalizationError('SourceHashMismatch', identifier)
        if source.suffix.lower() != '.' + profile['format']:
            raise NormalizationError('SourceFormatMismatch', identifier)
        # Workbook format does not determine its sheet count.
        if 'table' in entry:
            names = [entry.get('table')]
        else:
            names = list(profile['sheets'])
        if any(name not in profile['sheets'] or name not in table_order for name in names):
            raise NormalizationError('UnknownTable', identifier)
        for name in names:
            key = (entry['provider'], name)
            if key in covered:
                raise NormalizationError('DuplicateSourceTable', identifier)
            covered.add(key)
        tasks.append((entry, source, profile, sha(profile_path), sorted(names, key=table_order.get)))
    providers = {e['provider'] for e, *_ in tasks}
    expected = {(p, name) for p in providers for name in table_order}
    if covered != expected:
        raise NormalizationError('MissingSourceTable')
    return request, sorted(tasks, key=lambda t: (t[0]['provider'], t[0]['id']))


def normalize(manifest_path: Path, output: Path, contract_path=CONTRACT_PATH, profiles_root=PROFILE_ROOT):
    if output.exists():
        raise NormalizationError('OutputExists')
    contract = json.loads(contract_path.read_text(encoding='utf-8'))
    request, tasks = load_request(manifest_path, profiles_root, contract)
    output.parent.mkdir(parents=True, exist_ok=True)
    staging = Path(tempfile.mkdtemp(prefix='.ulist-normalize-', dir=output.parent))
    workbook = openpyxl.Workbook(write_only=True)
    errors = openpyxl.Workbook(write_only=True)
    error_sheet = errors.create_sheet('Errors')
    append_values(error_sheet, ['來源單位', '來源檔案識別碼', '工作表', '來源列', '來源欄', '錯誤代碼'])
    sheets = {s['name']: workbook.create_sheet(s['name']) for s in contract['sheets']}
    schemas = {s['name']: s for s in contract['sheets']}
    counts = {name: Counter() for name in sheets}
    rows_written = Counter()
    cleaning_count = 0
    cleaning_rules = Counter()
    digest = hashlib.sha256(b'ulist-semantic-v1\n')
    try:
        for name, sheet in sheets.items():
            append_values(sheet, schemas[name]['headers'])
        with (staging / 'provenance.jsonl').open('w', encoding='utf-8') as provenance:
            for entry, path, profile, profile_hash, names in tasks:
                with source_book(path, profile['format']) as book:
                    actual_names = book.sheet_names() if profile['format'] == 'xls' else book.sheetnames
                    if set(actual_names) != {profile['sheets'][n]['sheet'] for n in names}:
                        raise NormalizationError('UnexpectedWorksheets', entry['id'])
                    for name in names:
                        spec, schema = profile['sheets'][name], schemas[name]
                        expected_headers = [c['header'] for c in spec['columns']]
                        header_seen = False
                        for row_number, values, kinds, formats in sheet_rows(book, spec['sheet'], profile['format'], spec['header_row']):
                            row_id = source_row_id(entry['provider'], entry['id'], spec['sheet'], row_number)
                            counts[name]['scanned'] += 1
                            record = dict(source_row_id=row_id, provider=entry['provider'], source_id=entry['id'],
                                source_sheet=spec['sheet'], source_row=row_number, standard_sheet=name,
                                raw_values=values, raw_types=kinds, raw_formats=formats, not_supplied=spec['not_supplied'])
                            if row_number <= spec['header_row']:
                                if row_number == spec['header_row'] and (values[:len(expected_headers)] != expected_headers or any(v not in (None, '') for v in values[len(expected_headers):])):
                                    raise NormalizationError('HeaderMismatch', entry['id'], spec['sheet'], row_number)
                                header_seen |= row_number == spec['header_row']
                                disposition = 'declared_header_or_note'
                            elif all(value in (None, '') for value in values):
                                disposition = 'blank'
                            else:
                                if any(v not in (None, '') for v in values[len(expected_headers):]):
                                    raise NormalizationError('UnlabelledDataColumn', entry['id'], spec['sheet'], row_number)
                                row = {h: None for h in schema['headers']}
                                row.update(dict(zip(contract['common_headers'], [entry['provider'], request['year'], request['semester'], request['batch_id'], row_id, request['section']])))
                                row_errors = []
                                record['cleanings'] = []
                                for column in spec['columns']:
                                    raw = values[column['column']-1] if len(values) >= column['column'] else None
                                    cleaned, steps = clean_source_steps(raw)
                                    if cleaned != raw:
                                        cleaning_count += 1
                                    for rule, replacement in steps:
                                        record['cleanings'].append(dict(column=column['column'], target=column['target'], rule=rule, replacement=replacement))
                                        cleaning_rules[rule] += 1
                                    if column['target'] is None:
                                        continue
                                    raw = cleaned
                                    try:
                                        kind = schema['cell_types'][column['target']]
                                        number_format = formats[column['column']-1] if len(formats) >= column['column'] else 'General'
                                        if kind == 'text' and isinstance(raw, (int, float)) and not isinstance(raw, bool):
                                            if re.fullmatch(r'0+', number_format) and raw == int(raw):
                                                raw = str(int(raw)).zfill(len(number_format))
                                            elif number_format not in ('General', '@'):
                                                raise ValueError('ambiguous numeric text format')
                                        row[column['target']] = standard_value(raw, kind)
                                    except (ValueError, InvalidOperation):
                                        row_errors.append(dict(column=column['column'], target=column['target'], code='CellRepresentation'))
                                        append_values(error_sheet, [entry['provider'], entry['id'], spec['sheet'], row_number, column['column'], 'CellRepresentation'])
                                disposition = 'rejected' if row_errors else 'emitted'
                                record['issues'] = list(row_errors)
                                if not row_errors:
                                    rows_written[name] += 1
                                    record['standard_row'] = rows_written[name] + 1
                                    append_values(sheets[name], [row[h] for h in schema['headers']])
                            record['disposition'] = disposition
                            counts[name][disposition] += 1
                            provenance.write(json.dumps(record, ensure_ascii=True, separators=(',', ':'), allow_nan=False) + '\n')
                        if not header_seen:
                            raise NormalizationError('MissingHeaderRow', entry['id'], spec['sheet'])
                if sha(path) != entry['sha256']:
                    raise NormalizationError('SourceChangedDuringRead', entry['id'])
        workbook.save(staging / 'standard.xlsx')
        errors.save(staging / 'normalization-errors.xlsx')
        # Reopen the generated workbook to validate storage, headers, row counts and formula safety.
        with_reopened = openpyxl.load_workbook(staging / 'standard.xlsx', read_only=True, data_only=False)
        try:
            if with_reopened.sheetnames != list(sheets):
                raise NormalizationError('OutputSheets')
            for name in sheets:
                # XLSX omits physically empty trailing cells; their semantic null tokens still count.
                rows = iter(with_reopened[name].iter_rows(max_col=len(schemas[name]['headers'])))
                if [c.value for c in next(rows)] != schemas[name]['headers']:
                    raise NormalizationError('OutputHeader', sheet=name)
                total = 0
                for row in rows:
                    if any(c.data_type == 'f' for c in row):
                        raise NormalizationError('OutputFormula', sheet=name)
                    semantic_feed(digest, name, 's')
                    for header, cell in zip(schemas[name]['headers'], row):
                        if header != '匯入批次':
                            semantic_feed(digest, cell.value, {'text':'s','integer':'i','decimal':'d'}[schemas[name]['cell_types'][header]])
                    total += 1
                if total != rows_written[name]:
                    raise NormalizationError('OutputCount', sheet=name)
        finally:
            with_reopened.close()
        for entry, path, *_ in tasks:
            if sha(path) != entry['sha256']:
                raise NormalizationError('SourceChangedDuringRead', entry['id'])
        sources = [dict(id=e['id'], provider=e['provider'], path=str(p), sha256=e['sha256'], profile=e['profile'], profile_sha256=ph, tables=names) for e, p, _, ph, names in tasks]
        status = 'completed_with_rejections' if any(c['rejected'] for c in counts.values()) else 'completed'
        result = dict(schema_version='ulist.normalization-result.v1', status=status,
            cleaning=dict(policy=CLEANING_POLICY, replacements=cleaning_count,
                          by_rule={rule:cleaning_rules[rule] for rule in ['TrimWhitespace','NullTokenToDash']}),
            counts={name:{k:count[k] for k in ['scanned','declared_header_or_note','blank','explicitly_excluded','emitted','rejected']} for name,count in counts.items()}, semantic_sha256=digest.hexdigest())
        dump(staging / 'normalization-result.json', result)
        fingerprint = hashlib.sha256(b'ulist-batch-v1\n')
        for value, kind in [(request['year'],'i'), (request['semester'],'i'), (request['section'],'s'), (CLEANING_POLICY,'s'), (sha(contract_path),'s'),
                            (digest.hexdigest(),'s'), (sha(staging / 'provenance.jsonl'),'s')]:
            semantic_feed(fingerprint, value, kind)
        for entry, _, _, profile_hash, names in tasks:
            for value in [entry['provider'], entry['id'], entry['profile'], profile_hash, *names]:
                semantic_feed(fingerprint, value, 's')
        out_manifest = dict(schema_version='ulist.standard-manifest.v1', contract_sha256=sha(contract_path), year=request['year'], semester=request['semester'],
            section=request['section'], batch_id=request['batch_id'], semantic_sha256=digest.hexdigest(), content_fingerprint=fingerprint.hexdigest(), decimal_encoding='invariant_text',
            cleaning_policy=CLEANING_POLICY, missing_value_marker='-',
            sources=sources, sheets=[dict(name=n, rows=rows_written[n], declared_empty=rows_written[n]==0) for n in sheets],
            artifacts={name:sha(staging / name) for name in ['standard.xlsx','provenance.jsonl','normalization-errors.xlsx','normalization-result.json']})
        dump(staging / 'manifest.json', out_manifest)
        if output.exists():
            raise NormalizationError('OutputExists')
        staging.rename(output)
        return result
    except Exception as exc:
        failure = exc.detail if isinstance(exc, NormalizationError) else {'code':'TechnicalFailure'}
        try:
            dump(staging / 'normalization-failure.json', {'status':'failed','error':failure})
            append_values(error_sheet, ['', failure.get('source',''), failure.get('sheet',''), failure.get('row',0), failure.get('column',0), failure['code']])
            if not (staging / 'normalization-errors.xlsx').exists():
                errors.save(staging / 'normalization-errors.xlsx')
            if not (staging / 'standard.xlsx').exists():
                workbook.save(staging / 'partial.xlsx')
            (staging / 'partial.xlsx').unlink(missing_ok=True)
        except Exception:
            pass  # Preserve the initiating failure if diagnostic storage is unavailable.
        if isinstance(exc, NormalizationError):
            exc.detail['diagnostic_directory'] = str(staging)
        # Do not publish a partial workbook. Keep a small failure report and provenance for diagnosis.
        for name in ('standard.xlsx', 'manifest.json'):
            (staging / name).unlink(missing_ok=True)
        raise
    finally:
        # Failed staging is a private diagnostic artifact; it is not a successful CLI input.
        workbook.close()
        errors.close()


def main():
    parser = argparse.ArgumentParser(description='將高教／技專Excel轉為單列表頭標準匯入檔')
    parser.add_argument('--manifest', type=Path, required=True)
    parser.add_argument('--output', type=Path, required=True)
    args = parser.parse_args()
    try:
        result = normalize(args.manifest, args.output)
    except NormalizationError as exc:
        print(json.dumps(dict(status='failed', error=exc.detail), ensure_ascii=False))
        return 3
    except Exception:
        print(json.dumps(dict(status='failed', error={'code':'TechnicalFailure'})))
        return 4
    print(json.dumps(result, ensure_ascii=False))
    return 0 if result['status'] == 'completed' else 2


if __name__ == '__main__':
    raise SystemExit(main())
