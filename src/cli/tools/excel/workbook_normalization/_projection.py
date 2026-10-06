"""JSON-declared source column projections, explicit exclusions and cached ratios."""
from __future__ import annotations
from decimal import Decimal, InvalidOperation, ROUND_HALF_UP
from ._models import NormalizationError, NormalizedSheet
from ._text import is_blank, is_metadata_row, pad_row
from ._openxml import column_name, cell_position


def fail(code, message):
    raise NormalizationError(code, message)


def validate_projection(rule):
    p = rule.projection
    if not isinstance(p, dict):
        fail('InvalidProjectionConfig', 'projection must be an object.')
    def indices(values, limit=None):
        return isinstance(values, list) and bool(values) and all(type(v) is int and v > 0 and (limit is None or v <= limit) for v in values) and len(set(values)) == len(values)
    if 'ledgerPolicy' in p and p['ledgerPolicy'] != 'all-physical-cells-v1':
        fail('InvalidProjectionConfig', 'Unknown projection ledger policy.')
    source = p.get('sourceColumns')
    output = p.get('outputColumns')
    if not indices(source) or source != sorted(source) or not indices(output, len(source)) or len(output) != len(rule.headers):
        fail('InvalidProjectionConfig', 'Source/output column indices must be unique positive in-range integers matching headers.')
    if p.get('formulaPolicy') != 'cached-value-required' or not indices(p.get('requiredNumericColumns'), len(source)):
        fail('InvalidProjectionConfig', 'Explicit numeric columns and cached-value-required formula policy are required.')
    periods = p.get('expectedPeriods')
    if not isinstance(periods, list) or not periods or any(not isinstance(v, list) or len(v) != 2 or any(not isinstance(x, str) or not x for x in v) for v in periods):
        fail('InvalidProjectionConfig', 'Expected periods must contain explicit year and semester strings.')
    selection = p.get('rowSelection')
    if selection is not None and (not isinstance(selection, dict) or not indices([selection.get('column')], len(source)) or not isinstance(selection.get('values'), list) or not selection['values'] or any(not isinstance(x, str) for x in selection['values'])):
        fail('InvalidProjectionConfig', 'Invalid row selection.')
    checks = p.get('ratioChecks')
    if not isinstance(checks, list):
        fail('InvalidProjectionConfig', 'ratioChecks must be an array.')
    seen = set()
    for check in checks:
        if not isinstance(check, dict) or not indices([check.get('column')], len(source)) or not indices(check.get('numeratorColumns'), len(source)) or not indices(check.get('denominatorColumns'), len(source)) or not set(check['numeratorColumns']) <= set(check['denominatorColumns']) or check.get('percentageDecimalPlaces') != 2 or check['column'] in seen:
            fail('InvalidProjectionConfig', 'Invalid ratio check.')
        seen.add(check['column'])
    exclusions = p.get('rowExclusions')
    if not isinstance(exclusions, list):
        fail('InvalidProjectionConfig', 'rowExclusions must be an array.')
    for exclusion in exclusions:
        if not isinstance(exclusion, dict) or not isinstance(exclusion.get('reason'), str) or not exclusion['reason']:
            fail('InvalidProjectionConfig', 'Exclusions require a reason.')
        for field in ['key', 'expectedValues']:
            values = exclusion.get(field)
            if not isinstance(values, dict) or not values or any(not k.isdigit() or not 1 <= int(k) <= len(source) or not isinstance(v, str) for k, v in values.items()):
                fail('InvalidProjectionConfig', 'Exclusion keys/expected values must reference source columns.')
    return p


def normalize_projection(matrix, rule, cell_facts, merged_ranges=None, physical_row_numbers=None):
    from ._normalization import find_header_block
    p = validate_projection(rule)
    physical = [list(row) for row in matrix]
    width = max(p['sourceColumns'])
    selected_matrix = [[pad_row(list(row), width)[col - 1] for col in p['sourceColumns']] for row in physical]
    header = find_header_block(selected_matrix, rule.source_headers)
    start = header + len(rule.source_headers)
    source_rows, output_rows, source_numbers, excluded, formulas = [], [], [], [], []
    hits = [0] * len(p['rowExclusions'])
    end = start
    ratio_by_column = {c['column']: c for c in p['ratioChecks']}
    for index in range(start, len(selected_matrix)):
        row = selected_matrix[index]
        if is_blank(row) or is_metadata_row(row, rule.stop_before):
            break
        number = index + 1
        end = number
        source_rows.append(list(physical[index]))
        def exclusion(kind, reason):
            excluded.append(dict(sourceRow=number, sourceValues=list(physical[index]), projectedSourceValues=list(row), kind=kind, reason=reason))
        selection = p.get('rowSelection')
        if selection and row[selection['column'] - 1] not in selection['values']:
            exclusion('selection', 'Source classification is outside the configured values: ' + row[selection['column'] - 1])
            continue
        omitted = False
        for n, item in enumerate(p['rowExclusions']):
            if all(row[int(k) - 1] == v for k, v in item['key'].items()):
                hits[n] += 1
                if hits[n] > 1:
                    fail('ExclusionMultipleMatches', f'Exclusion matched more than once at source row {number}.')
                if not all(row[int(k) - 1] == v for k, v in item['expectedValues'].items()):
                    fail('ExclusionValueMismatch', f'Approved exclusion values drifted at source row {number}.')
                exclusion('approved-problem', item['reason'])
                omitted = True
                break
        if omitted:
            continue
        values = [row[c - 1] for c in p['outputColumns']]
        if values[:2] not in p['expectedPeriods']:
            fail('ProjectionPeriodMismatch', f'Unexpected source period at row {number}: {values[:2]}.')
        for relative in p['outputColumns']:
            absolute = p['sourceColumns'][relative - 1]
            coordinate = f'{column_name(absolute)}{number}'
            fact = cell_facts.get(coordinate, {})
            if fact.get('formula') is not None:
                check = ratio_by_column.get(relative)
                if check is None:
                    fail('FormulaNotApproved', f'No formula contract exists for {coordinate}.')
                def total(columns):
                    return '+'.join(f'{column_name(p["sourceColumns"][c - 1])}{number}' for c in columns)
                expected = f'({total(check["numeratorColumns"])})/({total(check["denominatorColumns"])})'
                if fact['formula'] != expected:
                    fail('FormulaNotApproved', f'Formula at {coordinate} does not match same-row ratio contract.')
                if fact.get('cachedValue') in (None, ''):
                    fail('FormulaCacheMissing', f'Formula cache is absent at {coordinate}.')
                formulas.append(dict(sourceRow=number, coordinate=coordinate, formula=fact['formula'], cachedValue=fact['cachedValue'], sharedFormulaAnchor=fact.get('sharedFormulaAnchor')))
        numeric = {}
        for column in p['requiredNumericColumns']:
            try:
                value = Decimal(row[column - 1])
                if not value.is_finite():
                    raise InvalidOperation()
            except (InvalidOperation, ValueError):
                fail('InvalidProjectedNumber', f'Invalid numeric value at source row {number}, column {column}.')
            numeric[column] = value
        for check in p['ratioChecks']:
            try:
                counts = {c: Decimal(row[c - 1]) for c in check['denominatorColumns']}
                if any(not v.is_finite() or v < 0 or v != v.to_integral_value() for v in counts.values()):
                    raise InvalidOperation()
            except (InvalidOperation, ValueError):
                fail('InvalidProjectedNumber', f'Counts must be nonnegative integers at source row {number}.')
            denominator = sum(counts.values())
            if denominator == 0:
                fail('RatioDenominatorZero', f'Zero total at source row {number}.')
            expected = sum(counts[c] for c in check['numeratorColumns']) / denominator
            cached = numeric.get(check['column'], Decimal(row[check['column'] - 1]))
            quant = Decimal('.01')
            if (cached * 100).quantize(quant, rounding=ROUND_HALF_UP) != (expected * 100).quantize(quant, rounding=ROUND_HALF_UP):
                fail('RatioCacheMismatch', f'Cached ratio disagrees with counts at source row {number}, column {check["column"]}.')
        source_numbers.append(number)
        output_rows.append(values)
    if any(count != 1 for count in hits):
        fail('ExclusionNotMatched', 'Each explicit approved exclusion must match exactly one source row.')
    if not output_rows:
        fail('NoDataRows', 'Projection selected no importable rows.')
    metadata = dict(projectionVersion=1, sourceRowNumbers=source_numbers, excludedRows=excluded, formulaChecks=formulas)
    if p.get('ledgerPolicy') == 'all-physical-cells-v1':
        metadata['sourceWorksheetLedger'] = projection_ledger(p, cell_facts, physical_row_numbers, merged_ranges or [], start, end, source_numbers, excluded)
    return NormalizedSheet(rule.id, list(rule.headers), output_rows, source_rows, [list(r) for r in output_rows], list(range(header + 1, start + 1)), start + 1, end, ['configuredColumnProjection', 'configuredRowSelection', 'approvedRowQuarantine', 'validatedCachedRatios'], metadata)


def projection_ledger(p, facts, row_numbers, merges, start, end, retained, excluded):
    if row_numbers is None:
        fail('InvalidPhysicalRowInventory', 'Whole-sheet ledger requires physical row inventory.')
    kept = {n: i + 2 for i, n in enumerate(retained)}
    rejected = {x['sourceRow']: x for x in excluded}
    columns = {p['sourceColumns'][c - 1]: i + 1 for i, c in enumerate(p['outputColumns'])}
    rows = {n: dict(sourceRow=n, cells=[]) for n in row_numbers}
    for coordinate, fact in facts.items():
        row, col = cell_position(coordinate); row += 1; col += 1
        if row not in rows:
            fail('InvalidPhysicalRowInventory', 'Cell references a row outside physical inventory.')
        if row <= start: disposition = 'header'
        elif row > end: disposition = 'after-data-boundary'
        elif col not in p['sourceColumns']: disposition = 'outside-source-range'
        elif row in rejected: disposition = rejected[row]['kind']
        elif col in columns: disposition = 'retained-output'
        else: disposition = 'source-column-not-selected'
        cell = dict(coordinate=coordinate, rawValue=fact['decodedRawValue'], type=fact.get('type'), cachedValue=fact.get('cachedValue'), formula=fact.get('rawFormula') or '', formulaPresent=fact.get('formulaPresent', False), formulaAttributes=fact.get('formulaAttributes', {}), styleIndex=fact.get('styleIndex', 0), numberFormatCode=fact.get('numberFormatCode') or '', numberFormatId=fact.get('numberFormatId'), disposition=disposition)
        if disposition == 'retained-output': cell['outputColumn'] = columns[col]
        rows[row]['cells'].append(cell)
    data = []
    for n in row_numbers:
        if start < n <= end:
            if n in kept: data.append(dict(sourceRow=n, kind='retained', outputRow=kept[n]))
            elif n in rejected: data.append(dict(sourceRow=n, kind='excluded', reason=rejected[n]['reason']))
            else: fail('InvalidPhysicalRowInventory', 'Data row lacks a disposition.')
    return dict(version=1, physicalCellCount=len(facts), physicalRows=list(rows.values()), dataRows=data, merges=[f'{column_name(m.start_col + 1)}{m.start_row + 1}:{column_name(m.end_col + 1)}{m.end_row + 1}' for m in merges])
