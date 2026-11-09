"""Declarative physical-cell unpivot; business classification remains downstream."""
from decimal import Decimal, InvalidOperation

from ._models import NormalizationError, NormalizedSheet
from ._openxml import cell_position
from ._text import pad_row


def fail(code, message):
    raise NormalizationError(code, message)


def normalize_unpivot(matrix, rule, facts, merged):
    from ._normalization import find_header_block
    policy = rule.unpivot
    if isinstance(policy, dict) and policy.get("mode") == "declared-columns-v1":
        from ._declared_unpivot import normalize_declared_columns
        return normalize_declared_columns(matrix, rule, facts, merged)
    expected_formats = {"0": "invariant-general", "3": "integer-grouped", "49": "text"}
    if not isinstance(policy, dict) or policy.get('formulaPolicy') != 'reject' or policy.get('mergedPolicy') != 'reject' or policy.get('numericFormats') != expected_formats or policy.get('blankTailPolicy') != 'stop-when-blank-column-index-exceeds-physical-cell-count':
        fail('InvalidUnpivotConfig', 'Explicit physical-cell and display policies are required.')
    ids, values = policy.get('idColumns'), policy.get('valueColumns')
    def indices(items):
        return isinstance(items, list) and bool(items) and all(type(x) is int and x > 0 for x in items) and len(set(items)) == len(items)
    if not indices(ids) or len(ids) != 2 or not indices(values) or set(ids) & set(values) or values != sorted(values) or len(rule.headers) != 5 or len(rule.source_headers) != 1:
        fail('InvalidUnpivotConfig', 'Two identity columns, ordered unique value columns and five output headers are required.')
    if merged:
        fail('UnpivotMergedCellsNotAllowed', 'Unpivot source must not contain merged cells.')
    header_index = find_header_block(matrix, rule.source_headers)
    raw_headers = list(matrix[header_index])
    if max(ids + values) > len(raw_headers):
        fail('InvalidUnpivotConfig', 'Configured columns exceed source headers.')
    cells_by_row = {}
    for coordinate, fact in facts.items():
        row, column = cell_position(coordinate)
        row += 1
        if row <= header_index + 1:
            continue
        raw = pad_row(list(matrix[row - 1]) if row <= len(matrix) else [], column + 1)[column]
        if fact.get('formula') is not None:
            fail('UnpivotFormulaNotAllowed', f'Formula is not allowed at {coordinate}.')
        if fact.get('type') not in (None, 'n', 's', 'str', 'inlineStr'):
            fail('UnpivotUnsupportedCellType', f'Unsupported cell type at {coordinate}.')
        display = raw
        if not fact.get('physicalBlank') and fact.get('type') in (None, 'n') and raw:
            number_format = str(fact.get('numberFormatId'))
            if number_format not in expected_formats:
                fail('UnpivotUnsupportedNumericFormat', f'Unreviewed numeric format at {coordinate}.')
            try:
                number = Decimal(raw)
                if not number.is_finite():
                    raise InvalidOperation()
                if number_format == '3':
                    if number != number.to_integral_value():
                        fail('UnpivotUnsupportedNumericFormat', f'Fractional integer format at {coordinate}.')
                    display = format(number, ',.0f')
                else:
                    display = format(number, 'f')
                    if '.' in display:
                        display = display.rstrip('0').rstrip('.')
            except InvalidOperation:
                fail('UnpivotUnsupportedNumericFormat', f'Invalid numeric value at {coordinate}.')
        cells_by_row.setdefault(row, []).append(dict(coordinate=coordinate, column=column + 1, value=display,
            rawValue=raw, physicalBlank=bool(fact.get('physicalBlank')), numberFormatId=fact.get('numberFormatId'), type=fact.get('type')))
    if not cells_by_row:
        fail('NoDataRows', 'No original data rows exist.')
    first, last = header_index + 2, max(cells_by_row)
    output, ledger, source_rows = [], [], []
    for number in range(first, last + 1):
        cells = sorted(cells_by_row.get(number, []), key=lambda c: c['column'])
        if not cells or all(c['physicalBlank'] for c in cells):
            fail('UnpivotBlankDataRow', f'Unreviewed physical blank row {number}.')
        lookup = {c['column']: c for c in cells}
        id_values = [lookup.get(column, {}).get('value', '') for column in ids]
        outputs, omitted = [], []
        stopped = False
        for cell in cells:
            if cell['physicalBlank'] and cell['column'] - 1 > len(cells):
                stopped = True
            if stopped:
                omitted.append(dict(coordinate=cell['coordinate'], reason='after-physical-blank-tail-break'))
            elif cell['column'] in values:
                heading = raw_headers[cell['column'] - 1].strip()
                output.append([str(number), *id_values, heading, cell['value']])
                outputs.append(dict(outputRow=len(output) + 1, sourceColumn=cell['column'], sourceHeader=heading, value=cell['value']))
            else:
                omitted.append(dict(coordinate=cell['coordinate'], reason='identity-column' if cell['column'] in ids else 'not-selected-value-column'))
        raw_values = list(matrix[number - 1]) if number <= len(matrix) else []
        source_rows.append(raw_values)
        ledger.append(dict(sourceRow=number, idValues=id_values, sourceValues=raw_values, sourceCells=cells, outputs=outputs, omittedCells=omitted))
    metadata = dict(normalizationMode='unpivot', sourceRowCount=len(ledger), sourceRowLedger=ledger,
                    sourceRowNumbers=[int(row[0]) for row in output], excludedRows=[])
    return NormalizedSheet(rule.id, list(rule.headers), output, source_rows, output, [header_index + 1], first, last,
                           ['unpivotPresentPhysicalCells'], metadata)
