#!/usr/bin/env python3
"""Pre-import compensation (額外補償) for a normalized Ulist standard package.

Fills values that used to be adjusted by hand before each import, then writes a new package whose
hashes the CLI verifies as usual. Inputs are a standard package produced by normalize_ulist.py and the
read-only campus comparison report of `ulist import --compare-campuses-only` made from that package.
No database IO; previous-period values come only from the CLI report.

Rules (user decision 2026-11-09, decisions.md U19):
- BlankContactToNone: a blank (empty, the missing marker "-", or NULL) phone/fax area code or number,
  e-mail or website is filled with "無".
- BlankExtensionToNoExtension (2026-12-01): a blank 分機號碼 of a campus, unit, department or manager row is
  filled with "無分機號碼", the value every published SECOND period through 114 used (the 114 TVEDB integration
  file filled the blank raw cells by hand). 傳真分機 is not stored and is left as filed.
- BlankRemarkToDash (2026-12-01): a blank 備註 of 沿革 and 學制 is filled with the missing marker "-", and so is a
  blank 系統補充 of 學制 when the source supplies that column (HEDB). This is what every published SECOND through 114
  stored; TVEDB has no 系統補充 column and its value stayed blank, so a column the source does not supply is left as is.
- DeliveryFromPreviousPeriod: a blank 公函發送地 is filled with the flag the CLI derived from the
  previous published period. For a school the CLI left unresolved, rows are matched to the previous period by
  name and address, falling back to address only (DeliveryFromPreviousPeriodByAddress); flags are filled only
  when the school then has exactly one Y. Remaining rows are logged and left blank; the CLI still checks them.
- MainCampusFromPreviousPeriod: a school with campus rows but no 校本部 gets 校本部 on the single row that matches
  the previous period's main campus (same school, name and address, else same address). Otherwise it is logged
  (MainCampusUnresolved).
- MainCampusAddedFromPreviousPeriod: a school without any campus row gets one row copied from the previous
  period's unique main campus, marked in provenance with source_sheet=額外補償 (else MainCampusRowsMissing).
- CountyCodeFromCountyName (U25, 2026-12-01): a 縣市別代碼 outside the previous period's county code set
  (e.g. 5035 "M2_1", fixed by hand in the database every year) is replaced by the code the previous period used
  for the row's 縣市別名稱. When the name does not resolve (5035 files the district 彰化市 as the county name), the
  same campus of the previous period (school, name and address, else address) supplies its county code
  (CountyCodeFromPreviousCampus). Otherwise it is logged as CountyCodeUnresolved and left as filed.
Every filled value is recorded in provenance.jsonl ("compensations") and in compensation-log.json/xlsx.
"""
from __future__ import annotations

import argparse
import hashlib
import json
from pathlib import Path
import shutil
import tempfile

import openpyxl

from normalize_ulist import (CLEANING_POLICY, CONTRACT_PATH, NormalizationError, append_values, dump,
                             semantic_feed, sha, source_row_id)

COMPENSATION_POLICY = 'pre-import-compensation-v1'
COMPENSATION_SHEET = '額外補償'  # source_sheet of rows added by compensation; never a real worksheet name.
NONE = '無'
TELECOM = ['電話區碼', '電話號碼', '傳真區碼', '傳真號碼']
CONTACT_COLUMNS = {
    '學校': ['學校網址'],
    '校區': TELECOM,
    '學系': TELECOM + ['電子郵件', '學系網址'],
    '行政單位': TELECOM + ['電子郵件', '網址'],
    '行政主管': TELECOM + ['電子郵件'],
    '學院主管': TELECOM + ['電子郵件'],
    '系所主管': TELECOM + ['電子郵件'],
}
NO_EXTENSION = '無分機號碼'
EXTENSION_SHEETS = ('校區', '學系', '行政單位', '行政主管', '學院主管', '系所主管')
MISSING = '-'
REMARK_COLUMNS = {'沿革': ['備註'], '學制': ['備註', '系統補充']}
REMARK_ONLY_WHEN_SUPPLIED = {'系統補充'}
DELIVERY_STATUSES = ('Filled', 'DerivedNonDelivery')
MAIN_CAMPUS = ('本部', '校本部')  # CampusCategory id 0 in the CLI.
ARTIFACTS = ['standard.xlsx', 'provenance.jsonl', 'normalization-errors.xlsx', 'normalization-result.json']
KIND = {'text': 's', 'integer': 'i', 'decimal': 'd'}


def is_blank(value) -> bool:
    if value is None:
        return True
    if not isinstance(value, str):
        return False
    text = value.strip()
    return text in ('', '-') or text.upper() == 'NULL'


def remark_needs_marker(column, value, not_supplied) -> bool:
    """BlankRemarkToDash: blank remark gets "-"; 系統補充 only when the source supplies the column."""
    if value is not None and str(value).strip() != '':
        return False
    return not (column in REMARK_ONLY_WHEN_SUPPLIED and column in not_supplied)


def read_rows(path: Path, contract):
    book = openpyxl.load_workbook(path, read_only=True, data_only=False)
    try:
        tables = {}
        for schema in contract['sheets']:
            headers = schema['headers']
            rows = iter(book[schema['name']].iter_rows(max_col=len(headers), values_only=True))
            if list(next(rows)) != headers:
                raise NormalizationError('OutputHeader', sheet=schema['name'])
            tables[schema['name']] = [list(row) + [None] * (len(headers) - len(row)) for row in rows]
        return tables
    finally:
        book.close()


def semantic_hash(path: Path, contract) -> str:
    """Same token stream as normalize_ulist.normalize, read back from the written workbook."""
    digest = hashlib.sha256(b'ulist-semantic-v1\n')
    for name, rows in read_rows(path, contract).items():
        schema = next(s for s in contract['sheets'] if s['name'] == name)
        for row in rows:
            semantic_feed(digest, name, 's')
            for header, value in zip(schema['headers'], row):
                if header != '匯入批次':
                    semantic_feed(digest, value, KIND[schema['cell_types'][header]])
    return digest.hexdigest()


def compensate(package: Path, campus_report: Path, output: Path, contract_path=CONTRACT_PATH):
    if output.exists():
        raise NormalizationError('OutputExists')
    contract = json.loads(contract_path.read_text(encoding='utf-8'))
    manifest = json.loads((package / 'manifest.json').read_text(encoding='utf-8'))
    if manifest.get('cleaning_policy') != CLEANING_POLICY or manifest.get('contract_sha256') != sha(contract_path):
        raise NormalizationError('ManifestContractMismatch')
    if 'compensation' in manifest:
        raise NormalizationError('AlreadyCompensated')
    for name in ARTIFACTS:
        if sha(package / name) != manifest['artifacts'][name]:
            raise NormalizationError('ArtifactHashMismatch', name)
    report = json.loads(campus_report.read_text(encoding='utf-8'))
    if report.get('Operation') != 'CampusComparisonOnly' or report.get('SourceSha256') != manifest['artifacts']['standard.xlsx']:
        raise NormalizationError('CampusReportMismatch')
    deliveries = {}
    for row in report['Rows']:
        identifier = row['Input']['SourceRowId']
        if identifier in deliveries:
            raise NormalizationError('CampusReportDuplicateRow')
        deliveries[identifier] = row
    baseline = report['Baseline']
    county_codes, county_by_name = known_counties(baseline)

    tables = read_rows(package / 'standard.xlsx', contract)
    not_supplied = {}
    with (package / 'provenance.jsonl').open(encoding='utf-8') as source:
        for line in source:
            record = json.loads(line)
            not_supplied[record['source_row_id']] = set(record.get('not_supplied') or ())
    schemas = {s['name']: s for s in contract['sheets']}
    log = []
    by_row = {}
    unresolved = {}
    for name, rows in tables.items():
        headers = schemas[name]['headers']
        index = {h: i for i, h in enumerate(headers)}
        for number, row in enumerate(rows, start=2):
            row_id = row[index['來源列識別碼']]

            def fill(column, value, rule, basis):
                entry = dict(standard_sheet=name, standard_row=number, source_row_id=row_id, column=column,
                             original=row[index[column]], value=value, rule=rule, basis=basis)
                row[index[column]] = value
                log.append(entry)
                by_row.setdefault(row_id, []).append({k: entry[k] for k in ('column', 'original', 'value', 'rule', 'basis')})

            for column in CONTACT_COLUMNS.get(name, []):
                if is_blank(row[index[column]]):
                    fill(column, NONE, 'BlankContactToNone', 'blank-means-none')
            if name in EXTENSION_SHEETS and is_blank(row[index['分機號碼']]):
                fill('分機號碼', NO_EXTENSION, 'BlankExtensionToNoExtension', 'blank-means-no-extension')
            for column in REMARK_COLUMNS.get(name, []):
                if remark_needs_marker(column, row[index[column]], not_supplied.get(row_id, ())):
                    fill(column, MISSING, 'BlankRemarkToDash', 'blank-means-missing-marker')
            if name == '校區' and county_codes and not is_blank(row[index['縣市別代碼']]) \
                    and str(row[index['縣市別代碼']]).strip() not in county_codes:
                # CountyCodeFromCountyName (U25): a county code outside the previous period's code set (e.g. 5035 "M2_1")
                # is replaced by the code the previous period used for the same county name; otherwise it is logged.
                county = str(row[index['縣市別名稱']] or '').strip()
                code = county_by_name.get(county)
                period = dict(baseline_year=baseline['Year'], baseline_semester=baseline['Semester'], baseline_section=baseline['Section'])
                # 5035 actually files the district 彰化市 as the county name, so the name alone does not resolve it; the
                # same campus of the previous period (school, name and address) then supplies the code.
                previous, matched = previous_campus(baseline, str(row[index['來源單位']] or '').strip(), str(row[index['校庫學校唯一識別碼']] or '').strip(),
                                                    row[index['校區名稱']], row[index['地址']]) if not code else (None, None)
                previous_code = str(((previous or {}).get('Detail') or {}).get('CountyId') or '').strip()
                if code:
                    fill('縣市別代碼', code, 'CountyCodeFromCountyName', dict(county_name=county, **period))
                elif previous_code in county_codes:
                    fill('縣市別代碼', previous_code, 'CountyCodeFromPreviousCampus',
                         dict(county_name=county, matched_by=matched, baseline_campus_key=previous.get('CampusKey'), **period))
                else:
                    log.append(dict(standard_sheet=name, standard_row=number, source_row_id=row_id, column='縣市別代碼', original=row[index['縣市別代碼']],
                                    value=None, rule='CountyCodeUnresolved', basis=dict(county_name=county, known_codes=sorted(county_codes))))
            if name == '校區' and is_blank(row[index['公函發送地']]):
                result = deliveries.get(row_id)
                if result is None:
                    raise NormalizationError('CampusReportMissingRow', sheet=name, row=number)
                if result['Status'] in DELIVERY_STATUSES and result.get('DeliveryFlag') in ('Y', 'N'):
                    fill('公函發送地', result['DeliveryFlag'], 'DeliveryFromPreviousPeriod',
                         dict(status=result['Status'], baseline_year=baseline['Year'], baseline_semester=baseline['Semester'],
                              baseline_section=baseline['Section'], baseline_campus_key=result.get('BaselineCampusKey'),
                              confirmed_delivery_source_row_id=result.get('ConfirmedDeliverySourceRowId')))
                else:
                    unresolved[row_id] = result

    compensate_delivery_by_address(tables, schemas, baseline, unresolved, log, by_row)
    added = compensate_main_campus(tables, schemas, baseline, log, by_row, manifest)

    output.parent.mkdir(parents=True, exist_ok=True)
    staging = Path(tempfile.mkdtemp(prefix='.ulist-compensate-', dir=output.parent))
    try:
        workbook = openpyxl.Workbook(write_only=True)
        try:
            for name, rows in tables.items():
                sheet = workbook.create_sheet(name)
                append_values(sheet, schemas[name]['headers'])
                for row in rows:
                    append_values(sheet, row)
            workbook.save(staging / 'standard.xlsx')
        finally:
            workbook.close()
        semantic = semantic_hash(staging / 'standard.xlsx', contract)
        if read_rows(staging / 'standard.xlsx', contract) != tables:
            raise NormalizationError('OutputRoundTrip')
        with (package / 'provenance.jsonl').open(encoding='utf-8') as source, \
                (staging / 'provenance.jsonl').open('w', encoding='utf-8') as target:
            seen = set()
            for line in source:
                record = json.loads(line)
                if record['source_row_id'] in by_row:
                    record['compensations'] = by_row[record['source_row_id']]
                    seen.add(record['source_row_id'])
                target.write(json.dumps(record, ensure_ascii=True, separators=(',', ':'), allow_nan=False) + '\n')
            for record in added:
                record['compensations'] = by_row[record['source_row_id']]
                seen.add(record['source_row_id'])
                target.write(json.dumps(record, ensure_ascii=True, separators=(',', ':'), allow_nan=False) + '\n')
            if seen != set(by_row):
                raise NormalizationError('ProvenanceMissingCompensatedRow')
        shutil.copyfile(package / 'normalization-errors.xlsx', staging / 'normalization-errors.xlsx')
        result = json.loads((package / 'normalization-result.json').read_text(encoding='utf-8'))
        result['semantic_sha256'] = semantic
        for record in added:
            # Added rows are counted as emitted provenance rows; provenance marks them source_sheet=額外補償.
            result['counts'][record['standard_sheet']]['scanned'] += 1
            result['counts'][record['standard_sheet']]['emitted'] += 1
        dump(staging / 'normalization-result.json', result)
        counts = {}
        for item in log:
            counts[item['rule']] = counts.get(item['rule'], 0) + 1
        compensation_log = dict(schema_version='ulist.compensation-log.v1', policy=COMPENSATION_POLICY,
                                base_semantic_sha256=manifest['semantic_sha256'],
                                base_content_fingerprint=manifest['content_fingerprint'],
                                campus_report_sha256=sha(campus_report), baseline=baseline, counts=counts, entries=log)
        dump(staging / 'compensation-log.json', compensation_log)
        write_log_workbook(staging / 'compensation-log.xlsx', log)

        fingerprint = hashlib.sha256(b'ulist-batch-v1\n')
        for value, kind in [(manifest['year'], 'i'), (manifest['semester'], 'i'), (manifest['section'], 's'), (CLEANING_POLICY, 's'),
                            (sha(contract_path), 's'), (semantic, 's'), (sha(staging / 'provenance.jsonl'), 's')]:
            semantic_feed(fingerprint, value, kind)
        for entry in manifest['sources']:
            for value in [entry['provider'], entry['id'], entry['profile'], entry['profile_sha256'], *entry['tables']]:
                semantic_feed(fingerprint, value, 's')
        sheets = [dict(item, rows=len(tables[item['name']]), declared_empty=len(tables[item['name']]) == 0) for item in manifest['sheets']]
        manifest = dict(manifest, semantic_sha256=semantic, content_fingerprint=fingerprint.hexdigest(), sheets=sheets,
                        artifacts={name: sha(staging / name) for name in ARTIFACTS},
                        compensation=dict(policy=COMPENSATION_POLICY, counts=counts,
                                          log_sha256=sha(staging / 'compensation-log.json'),
                                          base_content_fingerprint=compensation_log['base_content_fingerprint']))
        dump(staging / 'manifest.json', manifest)
        if output.exists():
            raise NormalizationError('OutputExists')
        staging.rename(output)
        return dict(status='completed', counts=counts, semantic_sha256=semantic, content_fingerprint=manifest['content_fingerprint'])
    except Exception:
        shutil.rmtree(staging, ignore_errors=True)
        raise


def known_counties(baseline):
    """County codes of the previous period and a county-name to code map from the baseline campus details.
    Names that map to more than one code are dropped so the rule never guesses."""
    codes, by_name, ambiguous = set(), {}, set()
    for row in baseline.get('Rows', []):
        detail = row.get('Detail') or {}
        code = str(detail.get('CountyId') or '').strip()
        county = str(detail.get('CountyName') or '').strip()
        if not code:
            continue
        codes.add(code)
        if county:
            if county in by_name and by_name[county] != code:
                ambiguous.add(county)
            by_name[county] = code
    for county in ambiguous:
        by_name.pop(county, None)
    return codes, by_name


def previous_campus(baseline, provider, school, name, address):
    """Previous-period campus: same school, name and address (the CLI key); if none, same school and address.
    Returns the unique match and how it matched, or (None, reason)."""
    rows = [r for r in baseline['Rows'] if r['Provider'] == provider and r['SchoolId'] == school]
    exact = [r for r in rows if r['Name'] == name and r['Address'] == address]
    if len(exact) == 1:
        return exact[0], 'name-and-address'
    if exact:
        return None, 'ambiguous-name-and-address'
    by_address = [r for r in rows if r['Address'] == address]
    if len(by_address) == 1:
        return by_address[0], 'address'
    return None, 'ambiguous-address' if by_address else 'not-matched'


def compensate_delivery_by_address(tables, schemas, baseline, unresolved, log, by_row):
    """DeliveryFromPreviousPeriodByAddress (user decision 2026-11-09): for a school the CLI left unresolved, match
    every campus row to the previous period by name and address, falling back to address only. Fill the blank
    flags only when the whole school then has exactly one Y; otherwise log DeliveryUnresolved."""
    headers = schemas['校區']['headers']
    index = {h: i for i, h in enumerate(headers)}
    schools = {}
    for number, row in enumerate(tables['校區'], start=2):
        schools.setdefault((row[index['來源單位']], row[index['校庫學校唯一識別碼']]), []).append((number, row))
    for (provider, school), rows in schools.items():
        if not any(row[index['來源列識別碼']] in unresolved for _, row in rows):
            continue
        flags, bases = [], []
        for _, row in rows:
            if not is_blank(row[index['公函發送地']]):
                flags.append(row[index['公函發送地']]); bases.append(None)
                continue
            match, how = previous_campus(baseline, provider, school, row[index['校區名稱']], row[index['地址']])
            flags.append(match['DeliveryFlag'] if match else None)
            bases.append(dict(matched_by=how, baseline_campus_key=match['CampusKey'] if match else None))
        resolved = all(f in ('Y', 'N') for f in flags) and flags.count('Y') == 1
        for (number, row), flag, basis in zip(rows, flags, bases):
            row_id = row[index['來源列識別碼']]
            if basis is None:
                continue
            if resolved:
                entry = dict(standard_sheet='校區', standard_row=number, source_row_id=row_id, column='公函發送地', original=row[index['公函發送地']],
                             value=flag, rule='DeliveryFromPreviousPeriodByAddress',
                             basis=dict(basis, baseline_year=baseline['Year'], baseline_semester=baseline['Semester'], baseline_section=baseline['Section']))
                row[index['公函發送地']] = flag
                log.append(entry)
                by_row.setdefault(row_id, []).append({k: entry[k] for k in ('column', 'original', 'value', 'rule', 'basis')})
            elif row_id in unresolved:
                log.append(dict(standard_sheet='校區', standard_row=number, source_row_id=row_id, column='公函發送地', original=row[index['公函發送地']],
                                value=None, rule='DeliveryUnresolved',
                                basis=dict(basis, status=unresolved[row_id]['Status'], issue=unresolved[row_id].get('IssueCode'), school_flags=flags)))


def compensate_main_campus(tables, schemas, baseline, log, by_row, manifest):
    """MainCampusFromPreviousPeriod: a school whose campus rows have no 校本部 gets 校本部 on the one row that
    matches the previous period's main campus by school, campus name and address (the CLI delivery-lookup key).
    Schools without any campus row cannot be compensated here (the package cannot gain rows); they are logged."""
    if any('Category' not in row for row in baseline['Rows']):
        raise NormalizationError('CampusReportWithoutCategory')
    headers = schemas['校區']['headers']
    index = {h: i for i, h in enumerate(headers)}
    schools = {}
    for number, row in enumerate(tables['校區'], start=2):
        schools.setdefault((row[index['來源單位']], row[index['校庫學校唯一識別碼']]), []).append((number, row))

    def record(number, row, value, rule, basis):
        entry = dict(standard_sheet='校區', standard_row=number, source_row_id=row[index['來源列識別碼']], column='校區分類',
                     original=row[index['校區分類']], value=value, rule=rule, basis=basis)
        log.append(entry)
        if value is not None:
            row[index['校區分類']] = value
            by_row.setdefault(entry['source_row_id'], []).append({k: entry[k] for k in ('column', 'original', 'value', 'rule', 'basis')})

    for (provider, school), rows in schools.items():
        if any(isinstance(row[index['校區分類']], str) and row[index['校區分類']].strip() in MAIN_CAMPUS for _, row in rows):
            continue
        matches = []
        for number, row in rows:
            match, how = previous_campus(baseline, provider, school, row[index['校區名稱']], row[index['地址']])
            if match is not None and match['Category'] == '0':
                matches.append((number, row, dict(match, matched_by=how)))
        if len(matches) == 1:
            number, row, match = matches[0]
            record(number, row, '校本部', 'MainCampusFromPreviousPeriod',
                   dict(baseline_year=baseline['Year'], baseline_semester=baseline['Semester'], baseline_section=baseline['Section'],
                        baseline_campus_key=match['CampusKey'], matched_by=match['matched_by']))
        else:
            number, row = rows[0]
            record(number, row, None, 'MainCampusUnresolved', dict(provider=provider, school=school, matches=len(matches)))
    return add_missing_main_campus(tables, schemas, baseline, log, by_row, manifest, set(schools))


def add_missing_main_campus(tables, schemas, baseline, log, by_row, manifest, schools_with_campus):
    """MainCampusAddedFromPreviousPeriod (user decision 2026-11-09, option A): a school without any campus row
    gets one 校本部 row copied from the previous period's unique main campus. The row is marked in provenance
    with source_sheet=額外補償; a school without a unique previous main campus is logged MainCampusRowsMissing."""
    headers = schemas['校區']['headers']
    school_headers = schemas['學校']['headers']
    school_index = {h: i for i, h in enumerate(school_headers)}
    source_ids = {}
    for entry in manifest['sources']:
        if '校區' in entry['tables']:
            source_ids[entry['provider']] = entry['id']
    added, sequence = [], {}
    for number, school in enumerate(tables['學校'], start=2):
        provider, school_id = school[school_index['來源單位']], school[school_index['校庫學校唯一識別碼']]
        if (provider, school_id) in schools_with_campus:
            continue
        mains = [r for r in baseline['Rows'] if r['Provider'] == provider and r['SchoolId'] == school_id and r['Category'] == '0']
        if len(mains) != 1 or mains[0].get('Detail') is None:
            log.append(dict(standard_sheet='學校', standard_row=number, source_row_id=school[school_index['來源列識別碼']], column='校區',
                            original=None, value=None, rule='MainCampusRowsMissing',
                            basis=dict(provider=provider, school=school_id, previous_main_campuses=len(mains))))
            continue
        main, detail = mains[0], mains[0]['Detail']
        sequence[provider] = sequence.get(provider, 0) + 1
        row_id = source_row_id(provider, source_ids[provider], COMPENSATION_SHEET, sequence[provider])
        def text(value):
            return '-' if value is None or str(value).strip() == '' else str(value)
        values = {h: school[school_index[h]] for h in ('來源單位', '學年度', '學期', '匯入批次', '匯入版本', '校庫學校唯一識別碼')}
        values.update({'來源列識別碼': row_id, '學校名稱': school[school_index['學校中文名稱']] if '學校中文名稱' in school_index else school[school_index['學校名稱']],
                       '校庫校區唯一識別碼': '-', '校區名稱': text(main['Name']), '校區分類': '校本部',
                       '第三級行政區': text(detail.get('ThirdDistrict')), '郵遞區號': text(detail.get('PostalCode')),
                       '縣市別名稱': text(detail.get('CountyName')), '縣市別代碼': text(detail.get('CountyId')), '地址': text(main['Address']),
                       '電話區碼': detail.get('PhoneArea'), '電話號碼': detail.get('Phone'), '分機號碼': text(detail.get('Extension')),
                       '傳真區碼': detail.get('FaxArea'), '傳真號碼': detail.get('Fax'), '傳真分機': '-', '公函發送地': 'Y'})
        for column in CONTACT_COLUMNS['校區']:
            if is_blank(values[column]):
                values[column] = NONE
        if is_blank(values['分機號碼']):
            values['分機號碼'] = NO_EXTENSION
        row = [values.get(h) for h in headers]
        tables['校區'].append(row)
        standard_row = len(tables['校區']) + 1
        basis = dict(baseline_year=baseline['Year'], baseline_semester=baseline['Semester'], baseline_section=baseline['Section'],
                     baseline_campus_key=main['CampusKey'], previous_delivery_flag=main['DeliveryFlag'],
                     delivery_rule='only campus of the school, so it is the delivery campus')
        entry = dict(standard_sheet='校區', standard_row=standard_row, source_row_id=row_id, column='校區', original=None,
                     value=dict(校區名稱=values['校區名稱'], 地址=values['地址']), rule='MainCampusAddedFromPreviousPeriod', basis=basis)
        log.append(entry)
        by_row.setdefault(row_id, []).append({k: entry[k] for k in ('column', 'original', 'value', 'rule', 'basis')})
        added.append(dict(source_row_id=row_id, provider=provider, source_id=source_ids[provider], source_sheet=COMPENSATION_SHEET,
                          source_row=sequence[provider], standard_sheet='校區', raw_values=[], raw_types=[], raw_formats=[],
                          not_supplied=[], cleanings=[], issues=[], disposition='emitted', standard_row=standard_row,
                          compensation_origin=dict(rule='MainCampusAddedFromPreviousPeriod', school_source_row_id=school[school_index['來源列識別碼']])))
    return added


def write_log_workbook(path: Path, log):
    book = openpyxl.Workbook(write_only=True)
    try:
        sheet = book.create_sheet('補償紀錄')
        append_values(sheet, ['標準工作表', '標準列', '來源列識別碼', '欄位', '原值', '補值', '規則', '依據'])
        for item in log:
            basis = item['basis'] if isinstance(item['basis'], str) else json.dumps(item['basis'], ensure_ascii=False)
            value = item['value'] if item['value'] is None or isinstance(item['value'], str) else json.dumps(item['value'], ensure_ascii=False)
            append_values(sheet, [item['standard_sheet'], item['standard_row'], item['source_row_id'], item['column'],
                                  None if item['original'] is None else str(item['original']),
                                  value, item['rule'], basis])
        book.save(path)
    finally:
        book.close()


def main():
    parser = argparse.ArgumentParser(description='一覽表匯入前額外補償：空白聯絡欄位補「無」、依上一期補公函發送地')
    parser.add_argument('--package', type=Path, required=True, help='normalize_ulist.py輸出目錄')
    parser.add_argument('--campus-report', type=Path, required=True, help='ulist import --compare-campuses-only 報告')
    parser.add_argument('--output', type=Path, required=True)
    args = parser.parse_args()
    try:
        result = compensate(args.package, args.campus_report, args.output)
    except NormalizationError as exc:
        print(json.dumps(dict(status='failed', error=exc.detail), ensure_ascii=False))
        return 3
    except Exception:
        print(json.dumps(dict(status='failed', error={'code': 'TechnicalFailure'})))
        return 4
    print(json.dumps(result, ensure_ascii=False))
    return 0


if __name__ == '__main__':
    raise SystemExit(main())
