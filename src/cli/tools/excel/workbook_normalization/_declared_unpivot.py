"""Expand declared columns without interpreting or changing their business values."""
from ._models import NormalizationError, NormalizedSheet
from ._openxml import cell_position
from ._text import pad_row


def normalize_declared_columns(matrix, rule, facts, merged):
    from ._normalization import find_header_block
    def fail(code, message):
        raise NormalizationError(code, message)
    policy = rule.unpivot
    ids, values = policy.get('idColumns'), policy.get('valueColumns')
    if (policy.get('formulaPolicy') != 'reject' or policy.get('mergedPolicy') != 'headers-only'
            or policy.get('blankValuePolicy') != 'preserve' or policy.get('ledgerPolicy') != 'all-source-cells-v1'
            or not isinstance(ids, list) or not ids or not isinstance(values, list) or not values):
        fail('InvalidUnpivotConfig', 'Explicit identity, value, blank and provenance policies are required.')
    columns = [x.get('sourceColumn') for x in ids + values]
    if any(type(c) is not int or c < 1 for c in columns) or len(set(columns)) != len(columns):
        fail('InvalidUnpivotConfig', 'Source columns must be distinct positive integers.')
    label_headers = list(values[0].get('labels', {}))
    declared_headers = [x.get('outputHeader') for x in ids] + label_headers + [policy.get(x) for x in ('valueHeader', 'sourceRowHeader', 'sourceColumnHeader')]
    if (len(set(declared_headers)) != len(declared_headers) or set(declared_headers) != set(rule.headers)
            or any(not isinstance(x, str) or not x for x in declared_headers)
            or any(set(v.get('labels', {})) != set(label_headers) or any(not isinstance(x, str) for x in v['labels'].values()) for v in values)):
        fail('InvalidUnpivotConfig', 'Declared output headers must exactly cover the standard schema.')
    header_index = find_header_block(matrix, rule.source_headers)
    start_index = header_index + len(rule.source_headers)
    width = max(map(len, rule.source_headers))
    if max(columns) > width:
        fail('InvalidUnpivotConfig', 'Declared columns exceed the source headers.')
    if any(m.end_row >= start_index for m in merged):
        fail('UnpivotDataMergedCellsNotAllowed', 'Merged cells are permitted only before the data rows.')
    cells_by_row = {}
    for coordinate, fact in facts.items():
        row, col = cell_position(coordinate)
        if row < start_index:
            continue
        if fact.get('formula') is not None:
            fail('UnpivotFormulaNotAllowed', f'Formula is not allowed at {coordinate}.')
        if fact.get('type') not in (None, 'n', 's', 'str', 'inlineStr'):
            fail('UnpivotUnsupportedCellType', f'Unsupported cell type at {coordinate}.')
        cells_by_row.setdefault(row + 1, []).append(dict(coordinate=coordinate, column=col + 1, **fact))
    last = len(matrix)
    while last > start_index and not any(str(x).strip() for x in matrix[last - 1]):
        last -= 1
    if last <= start_index:
        fail('NoDataRows', 'No original data rows exist.')
    output, ledger, original_rows, row_numbers = [], [], [], []
    for index in range(start_index, last):
        raw = pad_row(list(matrix[index]), max(width, len(matrix[index])))
        if not any(x.strip() for x in raw):
            fail('UnpivotBlankDataRow', f'Blank data row {index + 1} is not declared for exclusion.')
        outputs = []
        for value in values:
            column = value['sourceColumn']
            fields = {x['outputHeader']: raw[x['sourceColumn'] - 1] for x in ids}
            fields.update(value['labels'])
            fields.update({policy['valueHeader']: raw[column - 1], policy['sourceRowHeader']: str(index + 1), policy['sourceColumnHeader']: str(column)})
            normalized = [fields[h] for h in rule.headers]
            output.append(normalized)
            row_numbers.append([index + 1])
            outputs.append(dict(outputRow=len(output) + 1, sourceColumn=column, outputValues=normalized))
        original_rows.append(raw)
        ledger.append(dict(sourceRow=index + 1, sourceValues=raw, sourceCells=cells_by_row.get(index + 1, []), outputs=outputs))
    metadata = dict(normalizationMode='declared-column-unpivot-v1', canonicalSchema=policy['canonicalSchema'],
                    dataSource=rule.data_source, sourceRowCount=len(ledger), sourceRowLedger=ledger,
                    sourceHeaderValues=matrix[header_index:start_index], unpivotSourceColumns=[v['sourceColumn'] for v in values],
                    unpivotIdentityColumns=ids, unpivotValueColumns=values, excludedRows=[])
    return NormalizedSheet(rule.id, list(rule.headers), output, original_rows, output,
                           list(range(header_index + 1, start_index + 1)), start_index + 1, last,
                           ['unpivotDeclaredColumns'], metadata, row_numbers)
