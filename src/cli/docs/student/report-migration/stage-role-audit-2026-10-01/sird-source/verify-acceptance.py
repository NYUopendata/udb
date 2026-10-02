"""Independent source / whole plan / SQL all-field oracle. Never imports runtime or writes DB."""
from pathlib import Path
from decimal import Decimal, ROUND_HALF_UP
import argparse, hashlib, json, re, zipfile, unicodedata
from xml.etree import ElementTree as ET

NS = {'s': 'http://schemas.openxmlformats.org/spreadsheetml/2006/main'}
STEM = 'student-sird-'
PROFILES = {'participation': ('participation-statistics', 'SIRD_PARTICIPATION_STATISTICS', 4), 'cooperation': ('international-university-cooperation', 'SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION', 4), 'college': ('college-grand-people-statistics-and-degree-info', 'SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO', 1)}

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

def number(raw, truncate=False):
    raw = raw.strip().replace(',', '')
    if truncate:
        value = Decimal(raw)
        assert value >= 0
        value = int(value)
    else:
        assert re.fullmatch(r'\+?\d+', raw), raw
        value = int(raw)
    assert 0 <= value <= 2147483647
    return value

def lookup_system(code, name, reference):
    if code:
        matches = sorted((r for r in reference if r['SCHOOL_SYSTEM'].strip() == code), key=lambda r: r['SYSTEM_DET_KEY'])
        if matches and matches[0]['SYSTEM_DET_KEY'].strip():
            return matches[0]['SYSTEM_DET_KEY'].strip()
    matches = sorted((r for r in reference if r['SYSTEM_NAME'].strip() == name), key=lambda r: r['SYSTEM_DET_KEY'])
    assert matches and matches[0]['SYSTEM_DET_KEY'].strip(), (code, name)
    return matches[0]['SYSTEM_DET_KEY'].strip()

def expected_plan_rows(kind, mode, source_rows, reference, headers, systems=(), masters=(), after=False):
    expected = []
    for source in source_rows:
        c = dict(zip(headers, (x.strip() for x in source)))
        year = number(c['學年度'].replace('學年度', ''))
        school_key = reference[c['學校代碼'].zfill(4)]
        base = {'dataSource': mode.upper(), 'universityKey': school_key, 'haveData': 'Y', 'active': 'N', 'transactionUserKey': 'Robot', 'transactionUserSerialKey': 1}
        targets = []
        if kind == 'cooperation':
            base.update(year=year, nationId=c['國別代碼'], cooperationSerialKey=1)
            for header, item in [('姊妹校數','Partner'), ('雙聯學制學校數','DualDegree'), ('交流計畫件數','ExchangeProgrammeCount'), ('交流計畫金額','ExchangeProgrammeAmount')]:
                targets.append({'itemType': item, 'count': number(c[header], True)})
        else:
            system = lookup_system(c.get('學制代碼', ''), c['學制名稱'], systems)
            if kind == 'participation':
                keys = sorted((x for x in masters if str(x['YEAR']).strip() == str(year) and str(x['SEMESTER']).strip() == '2' and x['ACTIVE'] == 'Y'), key=lambda x: x['RPT_MST_KEY'])
                assert keys and keys[0]['RPT_MST_KEY'].strip()
                status = c['學生在學情況']
                status = {'在學學生':'INSTUDY', '當學年度畢業生':'GRADUATE', 'INSTUDY':'INSTUDY', 'GRADUATE':'GRADUATE'}.get(status.upper(), status)
                base.update(reportMasterKey=keys[0]['RPT_MST_KEY'].strip(), departmentId=c.get('學系代碼','') or '-', departmentName=c.get('學系名稱','') or '-', systemId=system, inSchool=status, studentParticipateSerialKey=1)
                for header, item, article in [('參與競賽獲獎人次','Competition','-'), ('學生論文出版及展演活動-篇數(場數)','Thesis','ARTICLES'), ('學生論文出版及展演活動-人次','Thesis','PUBLISHING'), ('在學學生出席國際會議人次','InternationalConference','-')]:
                    targets.append({'item':item, 'area':'-', 'articles':article, 'count':number(c[header])})
            else:
                male, female = number(c['畢業總人數男']), number(c['畢業總人數女'])
                assert number(c['畢業總人數小計']) == male + female
                base.update(year=year, collegeName=c['學院'], departmentId=c['單位代碼'], departmentName=c['單位名稱'], educationSystemId=system, departmentGroup=c.get('學籍分組','') or '-', degreeChineseName=c['畢業授予學位中文名稱'] or '-', degreeEnglishName=c['畢業授予學位英文名稱全稱'] or '-', degreeEnglishShortName=re.sub(r'\s+', '',c['畢業授予學位英文名稱簡稱']) or '-', graduationMaleCount=male, graduationFemaleCount=female)
                if after:
                    for field in ['departmentName', 'degreeChineseName', 'degreeEnglishName']:
                        base[field] = unicodedata.normalize('NFKC', base[field])
                targets.append({})
        for target in targets:
            index = len(expected)
            extra = {}
            if kind != 'college':
                key_name = 'temporaryStudentParticipateKey' if kind == 'participation' else 'temporaryCooperationKey'
                key_prefix = 'SIRD-PARTICIPATION' if kind == 'participation' else 'SIRD-INTL-COOP'
                extra[key_name] = f'DRYRUN-{key_prefix}-{index+1:06d}'
            expected.append(dict(base, **target, rptSeq=index, **extra))
    return expected, len(source_rows)

def sql_expected(plan, kind, index, legacy_text=None):
    fields = {'DATA_SOURCE': 'dataSource', 'UNIVERSITY_KEY': 'universityKey', 'HAVE_DATA': 'haveData', 'ACTIVE': 'active', 'TRX_USER_KEY': 'transactionUserKey', 'TRX_USER_SERIAL_KEY': 'transactionUserSerialKey'}
    if kind == 'participation':
        fields.update(STUDENT_PARTICIPATE_SERIAL_KEY='studentParticipateSerialKey', RPT_MST_KEY='reportMasterKey', ISCED_ID='departmentId', DEPARTMENT_NAME='departmentName', SYSTEM_ID='systemId', IN_SCHOOL='inSchool', ITEM='item', AREA='area', ARTICLES='articles', COUNT='count')
    elif kind == 'cooperation':
        fields.update(COOPERATION_SERIAL_KEY='cooperationSerialKey', YEAR='year', NATION_ID='nationId', COUNT='count', ITEM_TYPE='itemType')
    else:
        fields.update(ACADEMIC_YEAR='year', COLLEGE_NAME='collegeName', ISCED_ID='departmentId', DEPARTMENT_NAME='departmentName', EDU_SYSTEM_ID='educationSystemId', DEPARTMENT_GROUP='departmentGroup', DEGREE_CHINESE_NAME='degreeChineseName', DEGREE_ENGLISH_NAME='degreeEnglishName', DEGREE_ENGLISH_SHORT_NAME='degreeEnglishShortName', GRADUATION_MALE_COUNT='graduationMaleCount', GRADUATION_FEMALE_COUNT='graduationFemaleCount')
    result = {name: plan[value] for name, value in fields.items()}
    if legacy_text is not None:
        for column in ['DEPARTMENT_NAME', 'DEGREE_CHINESE_NAME', 'DEGREE_ENGLISH_NAME']:
            result[column] = legacy_text.get((column, result[column]), result[column])
    result['RPT_SEQ'] = index
    if kind != 'college':
        result['STUDENT_PARTICIPATE_KEY' if kind == 'participation' else 'COOPERATION_KEY'] = f'{index+1:012X}'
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

def validate_manifest_pin(manifest, canonical):
    # Paths and generation time may differ in a portable replay; every source/shape/hash fact is pinned.
    ignored = {'sourcePath', 'outputPath', 'generatedUtc'}
    assert set(manifest) == set(canonical), 'manifest field set drift'
    for field in set(canonical) - ignored:
        assert manifest[field] == canonical[field], ('manifest pin drift', field)

def legacy_text_policy(snapshot, facts):
    assert snapshot[0] == facts['actualCodepage'] == [{'collation': 'Chinese_Taiwan_Stroke_CI_AS', 'codepage': 950}], 'codepage drift'
    assert len(snapshot) == 2
    conversions = facts['beforeObservedConversions']
    expected = {x['sourcePlanValue']: x['actualSqlValue'] for x in conversions}
    observed = {x['original']: x['encoded'] for x in snapshot[1]}
    assert len(observed) == len(snapshot[1]) and observed == expected, 'unexpected legacy conversion'
    return {(x['column'], x['sourcePlanValue']): x['actualSqlValue'] for x in conversions}

def validate_legacy_counts(plans, facts):
    observed = {}
    for plan in plans:
        row = sql_expected(plan, 'college', 0)
        for exception in facts['beforeObservedConversions']:
            key = (exception['column'], exception['sourcePlanValue'])
            if row[key[0]] == key[1]:
                observed[key] = observed.get(key, 0) + 1
    expected = {(x['column'], x['sourcePlanValue']): x['rows'] for x in facts['beforeObservedConversions']}
    assert observed == expected, 'legacy exception row count drift'
    totals = {}
    for (column, _), count in observed.items():
        totals[column] = totals.get(column, 0) + count
    assert totals == facts['beforeTextMismatchRowsByColumn'] == {'DEPARTMENT_NAME': 2, 'DEGREE_CHINESE_NAME': 33, 'DEGREE_ENGLISH_NAME': 7}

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
    before_combined = []
    text_changes = {}
    pins = read_json(Path(__file__).with_name('source-manifests.json'))
    manifests = [read_json(p) for p in (args.workdir/'normalized').glob('*.manifest.json')]
    for mode in ['hedb', 'tvedb']:
        config_id = STEM + suffix + '-' + mode
        selected = [m for m in manifests if m['configId'] == config_id]
        assert len(selected) == 1, 'duplicate or missing manifest'
        manifest = selected[0]
        validate_manifest_pin(manifest, next(m for m in pins if m['configId'] == config_id))
        literal = literal_rows(manifest)
        expected, accepted = expected_plan_rows(args.kind, mode, literal, reference, manifest['headers'], read_json(folder/'education-reference-snapshot.json'), read_json(folder/'report-master-reference-snapshot.json'))
        expected_before = expected
        expected, accepted = expected_plan_rows(args.kind, mode, literal, reference, manifest['headers'], read_json(folder/'education-reference-snapshot.json'), read_json(folder/'report-master-reference-snapshot.json'), after=True)
        for old, new in zip(expected_before, expected):
            for field in old:
                if old[field] != new[field]:
                    assert args.kind == 'college' and field in ['departmentName', 'degreeChineseName', 'degreeEnglishName']
                    text_changes[field] = text_changes.get(field, 0) + 1
        before, after = read_json(folder/f'before-{mode}-plan.json'), read_json(folder/f'after-{mode}-plan.json')
        assert before['schema'] == after['schema'] == f'ipweb.student.{STEM+suffix}.persistence-artifact.v1'
        whole = {'tableName': table, 'dryRun': True, 'universityResolutionMode': 'Dapper', 'rows': expected}
        if args.kind != 'cooperation':
            whole['educationSystemResolutionMode'] = 'Dapper'
        if args.kind == 'participation':
            whole['reportMasterResolutionMode'] = 'Dapper'
        whole_before = dict(whole, rows=expected_before)
        assert before['writePlan'] == whole_before, 'whole before ordered write plan differs'
        assert after['writePlan'] == whole, 'whole after ordered write plan differs'
        before_combined.extend(expected_before)
        combined.extend(expected)
        profiles.append({'mode': mode, 'rawSha256': manifest['sourceSha256'], 'normalizedSha256': manifest['outputSha256'], 'dataChecksum': manifest['dataChecksum'], 'normalizedRows': len(literal), 'acceptedSourceRows': accepted, 'targetRows': len(expected), 'columns': len(manifest['headers']), 'lexicalMatrix': 'PASS', 'wholePlan': 'PASS'})
    legacy_text = None
    if args.kind == 'college':
        facts = read_json(Path(__file__).with_name('before-text-loss-facts.json'))
        legacy_text = legacy_text_policy(read_json(folder/'codepage-snapshot.json'), facts)
        validate_legacy_counts(before_combined, facts)
    for phase, rounds in [('before', 1), ('after', 2)]:
        actual = read_json(folder/f'{phase}-db.json')
        expected = (before_combined if phase == 'before' else combined) * rounds
        assert len(actual) == len(expected)
        for index, (row, plan) in enumerate(zip(actual, expected)):
            validate_db_row(row, sql_expected(plan, args.kind, index, legacy_text if phase == 'before' else None))
        metadata = read_json(folder/f'{phase}-metadata.json')
        assert metadata['rows'] == len(expected)
        assert metadata['sequence'] == (0 if args.kind == 'college' else len(expected))
    repo = Path(__file__).resolve().parents[7]
    ddl = canonical_schema(repo / f'Docs/ERD/HEIP_114_PRODUCTION/tables/{table}.md')
    validate_schema(read_json(folder/'after-db-schema.json'), ddl, read_json(folder/'schema-probe.json'))
    print(json.dumps({'kind': args.kind, 'profiles': profiles, 'beforeRows': len(combined), 'twoRunRows': len(combined)*2, 'columns': len(ddl), 'allSourcePlanDbFields': 'PASS', 'schema': 'PASS', 'formalReference': 'NOT_RUN', 'approvedNameFieldChanges': text_changes}, ensure_ascii=False))

if __name__ == '__main__':
    main()
