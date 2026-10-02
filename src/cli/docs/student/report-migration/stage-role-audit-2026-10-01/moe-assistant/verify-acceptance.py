"""Independent source / whole plan / SQL all-field oracle. Never imports runtime or writes DB."""
from pathlib import Path
from decimal import Decimal, ROUND_HALF_UP
import argparse, hashlib, json, re, zipfile
from xml.etree import ElementTree as ET

NS = {'s': 'http://schemas.openxmlformats.org/spreadsheetml/2006/main'}
STEM = 'student-moe-part-time-student-assistant'
PROFILES = {'headcount': ('', 'MOE_PART_TIME_STUDENT_ASSISTANT', 2), 'implementation': ('-implementation', 'MOE_PART_TIME_STUDENT_ASSISTANT_IMPLEMENTATION', 5), 'salary': ('-avg-salary', 'MOE_PART_TIME_STUDENT_ASSISTANT_AVG_SALARY', 12)}

def read_json(path):
    return json.loads(Path(path).read_text(), parse_float=Decimal)

def sha(path):
    return hashlib.sha256(Path(path).read_bytes()).hexdigest()

def worksheet(path, name, width):
    """Read lexical XML cells independently, including numeric cached text and merged anchors."""
    with zipfile.ZipFile(path) as z:
        strings = []
        if 'xl/sharedStrings.xml' in z.namelist():
            strings = [''.join(x.itertext()) for x in ET.fromstring(z.read('xl/sharedStrings.xml'))]
        workbook = ET.fromstring(z.read('xl/workbook.xml'))
        sheet = next(x for x in workbook.findall('s:sheets/s:sheet', NS) if x.get('name') == name)
        rid = sheet.get('{http://schemas.openxmlformats.org/officeDocument/2006/relationships}id')
        rels = ET.fromstring(z.read('xl/_rels/workbook.xml.rels'))
        target = next(x.get('Target') for x in rels if x.get('Id') == rid)
        entry = target.lstrip('/') if target.startswith('/') else 'xl/' + target
        xml = ET.fromstring(z.read(entry))
        rows = {}
        for row in xml.findall('s:sheetData/s:row', NS):
            cells = [''] * width
            for cell in row:
                ref = cell.get('r', '')
                letters = re.match(r'[A-Z]+', ref).group()
                index = 0
                for ch in letters:
                    index = index * 26 + ord(ch) - 64
                if index > width:
                    continue
                text = cell.findtext('s:v', '', NS)
                if cell.get('t') == 's':
                    text = strings[int(text)]
                elif cell.get('t') == 'inlineStr':
                    inline = cell.find('s:is', NS)
                    text = ''.join(inline.itertext()) if inline is not None else ''
                cells[index - 1] = text
            rows[int(row.get('r'))] = cells
        return rows

def literal_rows(manifest):
    width = len(manifest['headers'])
    assert sha(manifest['sourcePath']) == manifest['sourceSha256']
    assert sha(manifest['outputPath']) == manifest['outputSha256']
    assert manifest['appliedDataRowTransforms'] in ([], ['skipBlankSpacerRows'])
    raw = worksheet(manifest['sourcePath'], manifest['sourceSheet'], width)
    selected = [raw.get(i, [''] * width) for i in range(manifest['sourceDataStartRow'], manifest['sourceDataEndRow'] + 1)]
    if 'skipBlankSpacerRows' in manifest['appliedDataRowTransforms']:
        selected = [row for row in selected if any(x.strip() for x in row)]
    normalized = worksheet(manifest['outputPath'], manifest['sourceSheet'], width)
    assert normalized[1] == manifest['headers']
    actual = [row for number, row in sorted(normalized.items()) if number > 1]
    assert selected == actual, 'raw/normalized lexical matrix differs'
    assert len(actual) == manifest['dataRowCount']
    return selected

def number(raw, scale=None, allow_zero=True):
    raw = raw.strip().replace(',', '')
    if allow_zero and (not raw or raw.upper() == 'NULL'):
        raw = '0'
    if scale is None:
        assert re.fullmatch(r'\+?\d+', raw)
        value = int(raw)
        assert 0 <= value <= 2147483647
        return value
    value = Decimal(raw)
    assert value >= 0
    value = value.quantize(Decimal(1).scaleb(-scale), rounding=ROUND_HALF_UP)
    assert value <= (Decimal('9999999999') if scale == 0 else Decimal('99999999.99'))
    return value

def expected_plan_rows(kind, mode, source_rows, reference):
    expected = []
    year = ''
    accepted = 0
    for source in source_rows:
        c = [x.strip() for x in source]
        if kind != 'headcount':
            measure_start = 5 if kind == 'implementation' else 6
            if not c[3] and not c[4] and not any(c[measure_start:]) and (kind != 'salary' or not c[5]):
                continue
            if c[0]:
                year = c[0]
            else:
                c[0] = year
        accepted += 1
        uid = c[3].zfill(4)
        school_key = reference[uid]
        base = {'year': number(c[0].replace('學年度', ''), allow_zero=False), 'dataSource': mode.upper(), 'universityKey': school_key, 'haveData': 'Y', 'active': 'N', 'transactionUserKey': 'Robot', 'transactionUserSerialKey': 1}
        targets = []
        if kind == 'headcount':
            targets = [{'assistantType': typ, 'count': number(c[5+i], allow_zero=False)} for i, typ in enumerate(['AWARD', 'LABOR'])]
        elif kind == 'implementation':
            specs = [('工讀助學金', '純助學型'), ('工讀助學金', '勞僱型'), ('工讀助學金', '附服務負擔型'), ('生活助學金', '純助學型'), ('生活助學金', '附服務負擔型')]
            for i, (category, typ) in enumerate(specs):
                off = 5 + 3 * i
                targets.append({'category': category, 'type': typ, 'count': number(c[off]), 'nt': number(c[off+1], 0), 'hour': number(c[off+2], 2)})
        else:
            month = int(re.fullmatch(r'(\d{1,2})個月(?:內)?', re.sub(r'\s+', '', c[5])).group(1))
            assert 1 <= month <= 12
            for i in range(12):
                targets.append({'workingMonth': '12個月內' if month == 12 else f'{month}個月', 'assistantType': '獎助生' if i < 6 else '勞僱型學生兼任助理', 'salaryType': ['3000', '6000', '9000', '9000-half', 'half-base', 'base'][i % 6], 'count': number(c[6+i])})
        for target in targets:
            index = len(expected)
            head = kind == 'headcount'
            key_name = 'temporaryStudentAssistantKey' if head else 'temporaryAssistantImplementationKey'
            serial_name = 'studentAssistantSerialKey' if head else 'assistantImplementationSerialKey'
            key_prefix = 'MOE-PART-TIME-STUDENT-ASSISTANT' + ('-IMPLEMENTATION' if kind == 'implementation' else '-AVG-SALARY' if kind == 'salary' else '')
            expected.append(dict(base, **target, rptSeq=index, **{key_name: f'DRYRUN-{key_prefix}-{index+1:06d}', serial_name: 1}))
    return expected, accepted

def sql_expected(plan, kind, index):
    head = kind == 'headcount'
    fields = {'YEAR': 'year', 'DATA_SOURCE': 'dataSource', 'UNIVERSITY_KEY': 'universityKey', 'COUNT': 'count', 'HAVE_DATA': 'haveData', 'ACTIVE': 'active', 'TRX_USER_KEY': 'transactionUserKey', 'TRX_USER_SERIAL_KEY': 'transactionUserSerialKey'}
    fields['STUDENT_ASSISTANT_SERIAL_KEY' if head else 'ASSISTANT_IMPLEMENTATION_SERIAL_KEY'] = 'studentAssistantSerialKey' if head else 'assistantImplementationSerialKey'
    if kind == 'implementation':
        fields.update(CATEGORY='category', TYPE='type', NT='nt', HOUR='hour')
    else:
        fields['ASSISTANT_TYPE'] = 'assistantType'
        if kind == 'salary':
            fields.update(WORKING_MONTH='workingMonth', SALARY_TYPE='salaryType')
    result = {name: plan[value] for name, value in fields.items()}
    result.update(RPT_SEQ=index)
    result['STUDENT_ASSISTANT_KEY' if head else 'ASSISTANT_IMPLEMENTATION_KEY'] = f'{index+1:012X}'
    return result

def validate_db_row(actual, expected):
    assert set(actual) == set(expected) | {'TRX_DATE'}, 'exact SQL column set mismatch'
    for name, value in expected.items():
        assert actual[name] == value, (name, actual[name], value)
    assert re.fullmatch(r'\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}', actual['TRX_DATE'])

def canonical_schema(path):
    text = Path(path).read_text().split('CREATE TABLE', 1)[1]
    columns = []
    for match in re.finditer(r'^\s*\[(\w+)\]\s+(INT|VARCHAR|NVARCHAR|DECIMAL)(?:\((\d+)(?:,\s*(\d+))?\))?\s*(NOT NULL)?\s*,?\s*$', text, re.M):
        name, typ, size, scale, required = match.groups()
        columns.append({'name': name, 'sql_type': typ.lower(), 'max_length': 4 if typ == 'INT' else 9 if typ == 'DECIMAL' else int(size) * (2 if typ == 'NVARCHAR' else 1), 'is_nullable': not bool(required), 'precision': 10 if typ == 'INT' else int(size) if typ == 'DECIMAL' else 0, 'scale': int(scale or 0)})
    return columns

def validate_schema(actual, canonical, probe):
    assert len(actual) == len(canonical) == len(probe['columns']) == len(probe['model'])
    for sql, ddl, column, model in zip(actual, canonical, probe['columns'], probe['model']):
        assert sql == ddl, (sql, ddl)
        assert sql['name'] == column['name'] == model['name']
        clr = 'Int32' if sql['sql_type'] == 'int' else 'Decimal' if sql['sql_type'] == 'decimal' else 'String'
        assert clr == column['clrType'] == model['clrType']
        assert bool(sql['is_nullable']) == column['nullable'] == model['nullable']
        if clr == 'String':
            size = sql['max_length'] // (2 if sql['sql_type'] == 'nvarchar' else 1)
            assert size == column['maxLength']

def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--kind', choices=PROFILES, required=True)
    parser.add_argument('--workdir', type=Path, required=True)
    args = parser.parse_args()
    suffix, table, width = PROFILES[args.kind]
    folder = args.workdir / args.kind
    reference = {x['UNIVERSITY_ID'].strip(): x['UNIVERSITY_KEY'] for x in read_json(folder/'reference-snapshot.json')}
    profiles = []
    combined = []
    for mode in ['hedb', 'tvedb']:
        manifests = [read_json(p) for p in (args.workdir/'normalized').glob('*.manifest.json')]
        manifest = next(m for m in manifests if m['configId'] == STEM + suffix + '-' + mode)
        literal = literal_rows(manifest)
        expected, accepted = expected_plan_rows(args.kind, mode, literal, reference)
        before, after = read_json(folder/f'before-{mode}-plan.json'), read_json(folder/f'after-{mode}-plan.json')
        assert before['schema'] == after['schema'] == f'ipweb.student.{STEM+suffix}.persistence-artifact.v1'
        whole = {'tableName': table, 'dryRun': True, 'universityResolutionMode': 'Dapper', 'rows': expected}
        assert before['writePlan'] == after['writePlan'] == whole, 'whole source-derived ordered write plan differs'
        combined.extend(expected)
        profiles.append({'mode': mode, 'rawSha256': manifest['sourceSha256'], 'normalizedSha256': manifest['outputSha256'], 'dataChecksum': manifest['dataChecksum'], 'normalizedRows': len(literal), 'acceptedSourceRows': accepted, 'targetRows': len(expected), 'columns': len(manifest['headers']), 'lexicalMatrix': 'PASS', 'wholePlan': 'PASS'})
    for phase, rounds in [('before', 1), ('after', 2)]:
        actual = read_json(folder/f'{phase}-db.json')
        expected = combined * rounds
        assert len(actual) == len(expected)
        for index, (row, plan) in enumerate(zip(actual, expected)):
            validate_db_row(row, sql_expected(plan, args.kind, index))
        metadata = read_json(folder/f'{phase}-metadata.json')
        assert metadata['rows'] == metadata['sequence'] == len(expected)
    repo = Path(__file__).resolve().parents[7]
    ddl = canonical_schema(repo / f'Docs/ERD/HEIP_114_PRODUCTION/tables/{table}.md')
    validate_schema(read_json(folder/'after-db-schema.json'), ddl, read_json(folder/'schema-probe.json'))
    print(json.dumps({'kind': args.kind, 'profiles': profiles, 'beforeRows': len(combined), 'twoRunRows': len(combined)*2, 'columns': len(ddl), 'allSourcePlanDbFields': 'PASS', 'schema': 'PASS', 'formalReference': 'NOT_RUN'}, ensure_ascii=False))

if __name__ == '__main__':
    main()
