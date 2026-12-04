import hashlib
import json
from pathlib import Path
import sys
import tempfile
import unittest

import openpyxl

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
import compensate_ulist as c  # noqa: E402
import normalize_ulist as n  # noqa: E402

CONTACT = {'電話區碼', '電話號碼', '傳真區碼', '傳真號碼', '電子郵件', '網址', '學系網址', '學校網址'}


class CompensateTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.root = Path(self.temp.name)
        profile = json.loads((n.PROFILE_ROOT / 'tvedb-114-v1.json').read_text())
        contract = json.loads(n.CONTRACT_PATH.read_text())
        schemas = {s['name']: s for s in contract['sheets']}
        manifest = dict(schema_version='ulist.source-manifest.v1', year=114, semester=1, section='third', batch_id='sample-1', sources=[])
        for index, (name, spec) in enumerate(profile['sheets'].items()):
            path = self.root / f'{index}.xlsx'
            book = openpyxl.Workbook()
            sheet = book.active
            sheet.title = spec['sheet']
            sheet.append([col['header'] for col in spec['columns']])
            rows = 2 if name == '校區' else 1
            for number in range(rows):
                row = [None] * len(spec['columns'])
                for col in spec['columns']:
                    target = col['target']
                    value = '4' if target and schemas[name]['cell_types'][target] == 'decimal' else f'原值{number}'
                    if target == '校庫學校唯一識別碼':
                        value = '0001'
                    if target in CONTACT:
                        value = '' if target in ('傳真區碼', '電子郵件', '網址') else ('NULL' if target == '傳真號碼' else '02')
                    if target == '公函發送地':
                        value = None
                    if target == '備註':
                        value = ''
                    if target == '分機號碼':
                        value = '' if name in ('校區', '行政單位') else ('NULL' if name == '系所主管' else '1234')
                    row[col['column'] - 1] = value
                sheet.append(row)
            book.save(path)
            book.close()
            manifest['sources'].append(dict(id=f'table-{index:02}', provider='TVEDB', profile='tvedb-114-v1', table=name, path=str(path), sha256=n.sha(path)))
        request = self.root / 'input.json'
        self.source_manifest = manifest
        request.write_text(json.dumps(manifest, ensure_ascii=False))
        self.package = self.root / 'package'
        n.normalize(request, self.package)
        self.campus_ids = self.campus_row_ids()

    def tearDown(self):
        self.temp.cleanup()

    def campus_row_ids(self):
        rows = c.read_rows(self.package / 'standard.xlsx', json.loads(n.CONTRACT_PATH.read_text()))['校區']
        headers = next(s for s in json.loads(n.CONTRACT_PATH.read_text())['sheets'] if s['name'] == '校區')['headers']
        return [row[headers.index('來源列識別碼')] for row in rows]

    def report(self, statuses, source_sha=None, baseline_rows=()):
        path = self.root / f'campus-{len(list(self.root.glob("campus-*")))}.json'
        rows = [dict(Input=dict(SourceRowId=identifier), Status=status, DeliveryFlag=flag, IssueCode=None if flag else 'CampusBaselineNotMatched',
                     BaselineCampusKey='K' + identifier[:4] if flag else None, ConfirmedDeliverySourceRowId=None)
                for identifier, (status, flag) in zip(self.campus_ids, statuses)]
        path.write_text(json.dumps(dict(Operation='CampusComparisonOnly', SourceSha256=source_sha or n.sha(self.package / 'standard.xlsx'),
                                        Baseline=dict(Year=113, Semester=1, Section='second', PeriodKey='P', Rows=list(baseline_rows)), Rows=rows), ensure_ascii=False))
        return path

    def test_blank_contacts_become_none_and_delivery_is_filled_with_traceable_log(self):
        out = self.root / 'out'
        result = c.compensate(self.package, self.report([('Filled', 'Y'), ('DerivedNonDelivery', 'N')]), out)
        contract = json.loads(n.CONTRACT_PATH.read_text())
        tables = c.read_rows(out / 'standard.xlsx', contract)
        headers = {s['name']: s['headers'] for s in contract['sheets']}
        campus = [dict(zip(headers['校區'], row)) for row in tables['校區']]
        self.assertEqual(['Y', 'N'], [row['公函發送地'] for row in campus])
        self.assertTrue(all(row['傳真區碼'] == '無' and row['傳真號碼'] == '無' and row['電話區碼'] == '02' for row in campus))
        unit = dict(zip(headers['行政單位'], tables['行政單位'][0]))
        self.assertEqual(('無', '無'), (unit['電子郵件'], unit['網址']))
        self.assertEqual(['無分機號碼'] * 2, [row['分機號碼'] for row in campus])
        self.assertEqual('無分機號碼', unit['分機號碼'])
        self.assertEqual('無分機號碼', dict(zip(headers['系所主管'], tables['系所主管'][0]))['分機號碼'])
        self.assertEqual('1234', dict(zip(headers['學系'], tables['學系'][0]))['分機號碼'])  # A filed extension is kept.
        program = dict(zip(headers['學制'], tables['學制'][0]))
        self.assertEqual('-', program['備註'])
        self.assertIn(program['系統補充'], (None, ''))  # TVEDB does not supply 系統補充; it stays blank as in 114.
        self.assertEqual('-', dict(zip(headers['沿革'], tables['沿革'][0]))['備註'])  # Not supplied by TVEDB, still "-" as in 114.
        teacher = dict(zip(headers['系聘教師'], tables['系聘教師'][0]))
        self.assertNotIn('無', [v for k, v in teacher.items() if k not in ('學校名稱',)])  # Teacher rows are untouched.
        log = json.loads((out / 'compensation-log.json').read_text())
        self.assertEqual(result['counts'], log['counts'])
        self.assertEqual(2, log['counts']['DeliveryFromPreviousPeriod'])
        records = [json.loads(line) for line in (out / 'provenance.jsonl').read_text().splitlines()]
        compensated = [r for r in records if r.get('compensations')]
        self.assertEqual({e['source_row_id'] for e in log['entries']}, {r['source_row_id'] for r in compensated})
        self.assertTrue((out / 'compensation-log.xlsx').is_file())

    def test_supplied_blank_system_note_becomes_missing_marker(self):
        self.assertTrue(c.remark_needs_marker('系統補充', '', set()))
        self.assertTrue(c.remark_needs_marker('系統補充', None, {'班別名稱'}))
        self.assertFalse(c.remark_needs_marker('系統補充', None, {'系統補充'}))
        self.assertFalse(c.remark_needs_marker('備註', '不分系', set()))
        self.assertFalse(c.remark_needs_marker('備註', '-', set()))
        self.assertTrue(c.remark_needs_marker('備註', ' ', {'備註'}))

    def test_manifest_hashes_are_recomputed_and_consistent(self):
        out = self.root / 'out'
        c.compensate(self.package, self.report([('Filled', 'Y'), ('DerivedNonDelivery', 'N')]), out)
        manifest = json.loads((out / 'manifest.json').read_text())
        base = json.loads((self.package / 'manifest.json').read_text())
        contract = json.loads(n.CONTRACT_PATH.read_text())
        self.assertEqual(c.semantic_hash(out / 'standard.xlsx', contract), manifest['semantic_sha256'])
        self.assertNotEqual(base['semantic_sha256'], manifest['semantic_sha256'])
        self.assertEqual(manifest['semantic_sha256'], json.loads((out / 'normalization-result.json').read_text())['semantic_sha256'])
        for name, digest in manifest['artifacts'].items():
            self.assertEqual(n.sha(out / name), digest)
        fingerprint = hashlib.sha256(b'ulist-batch-v1\n')
        for value, kind in [(114, 'i'), (1, 'i'), ('third', 's'), (n.CLEANING_POLICY, 's'), (n.sha(n.CONTRACT_PATH), 's'),
                            (manifest['semantic_sha256'], 's'), (n.sha(out / 'provenance.jsonl'), 's')]:
            n.semantic_feed(fingerprint, value, kind)
        for entry in manifest['sources']:
            for value in [entry['provider'], entry['id'], entry['profile'], entry['profile_sha256'], *entry['tables']]:
                n.semantic_feed(fingerprint, value, 's')
        self.assertEqual(fingerprint.hexdigest(), manifest['content_fingerprint'])
        self.assertEqual(base['content_fingerprint'], manifest['compensation']['base_content_fingerprint'])
        self.assertEqual(n.sha(out / 'compensation-log.json'), manifest['compensation']['log_sha256'])

    def test_main_campus_is_restored_from_previous_period_only_on_a_unique_match(self):
        previous = [dict(Provider='TVEDB', SchoolId='0001', Name='原值1', Address='原值1', DeliveryFlag='Y', UniversityKey='U', CampusKey='C1', Category='0'),
                    dict(Provider='TVEDB', SchoolId='0001', Name='原值0', Address='原值0', DeliveryFlag='N', UniversityKey='U', CampusKey='C0', Category='1')]
        out = self.root / 'out'
        c.compensate(self.package, self.report([('Filled', 'N'), ('Filled', 'Y')], baseline_rows=previous), out)
        contract = json.loads(n.CONTRACT_PATH.read_text())
        headers = next(s for s in contract['sheets'] if s['name'] == '校區')['headers']
        rows = c.read_rows(out / 'standard.xlsx', contract)['校區']
        self.assertEqual(['原值0', '校本部'], [row[headers.index('校區分類')] for row in rows])
        entry = next(e for e in json.loads((out / 'compensation-log.json').read_text())['entries'] if e['rule'] == 'MainCampusFromPreviousPeriod')
        self.assertEqual(('原值1', 'C1'), (entry['original'], entry['basis']['baseline_campus_key']))
        # Two previous main campuses match: ambiguous, nothing is changed.
        previous[1]['Category'] = '0'
        out2 = self.root / 'out2'
        c.compensate(self.package, self.report([('Filled', 'N'), ('Filled', 'Y')], baseline_rows=previous), out2)
        rows = c.read_rows(out2 / 'standard.xlsx', contract)['校區']
        self.assertEqual(['原值0', '原值1'], [row[headers.index('校區分類')] for row in rows])
        self.assertEqual(1, json.loads((out2 / 'compensation-log.json').read_text())['counts']['MainCampusUnresolved'])

    def test_renamed_campus_is_matched_by_address_when_the_school_then_has_exactly_one_delivery(self):
        previous = [dict(Provider='TVEDB', SchoolId='0001', Name='舊名稱', Address='原值0', DeliveryFlag='Y', UniversityKey='U', CampusKey='C0', Category='0'),
                    dict(Provider='TVEDB', SchoolId='0001', Name='原值1', Address='原值1', DeliveryFlag='N', UniversityKey='U', CampusKey='C1', Category='1')]
        out = self.root / 'out'
        c.compensate(self.package, self.report([('Unresolved', None), ('Unresolved', None)], baseline_rows=previous), out)
        contract = json.loads(n.CONTRACT_PATH.read_text())
        headers = next(s for s in contract['sheets'] if s['name'] == '校區')['headers']
        rows = c.read_rows(out / 'standard.xlsx', contract)['校區']
        self.assertEqual(['Y', 'N'], [row[headers.index('公函發送地')] for row in rows])
        self.assertEqual('校本部', rows[0][headers.index('校區分類')])  # Main campus also falls back to the address.
        entries = json.loads((out / 'compensation-log.json').read_text())['entries']
        self.assertEqual(['address', 'name-and-address'], [e['basis']['matched_by'] for e in entries if e['rule'] == 'DeliveryFromPreviousPeriodByAddress'])
        # Two previous Y campuses: the school still has no single delivery campus, nothing is filled.
        previous[1]['DeliveryFlag'] = 'Y'
        out2 = self.root / 'out2'
        c.compensate(self.package, self.report([('Unresolved', None), ('Unresolved', None)], baseline_rows=previous), out2)
        rows = c.read_rows(out2 / 'standard.xlsx', contract)['校區']
        self.assertEqual([None, None], [row[headers.index('公函發送地')] for row in rows])
        self.assertEqual(2, json.loads((out2 / 'compensation-log.json').read_text())['counts']['DeliveryUnresolved'])

    def test_school_without_any_campus_gets_the_previous_main_campus_as_a_marked_row(self):
        # Rebuild the package with the campus rows belonging to another school, so school 0001 has none.
        entry = next(e for e in self.source_manifest['sources'] if e['table'] == '校區')
        book = openpyxl.load_workbook(entry['path'])
        sheet = book.active
        profile = json.loads((n.PROFILE_ROOT / 'tvedb-114-v1.json').read_text())
        column = next(col['column'] for col in profile['sheets']['校區']['columns'] if col['target'] == '校庫學校唯一識別碼')
        for row in range(2, sheet.max_row + 1):
            sheet.cell(row=row, column=column, value='0002')
        book.save(entry['path']); book.close()
        entry['sha256'] = n.sha(Path(entry['path']))
        request = self.root / 'input2.json'
        request.write_text(json.dumps(self.source_manifest, ensure_ascii=False))
        self.package = self.root / 'package2'
        n.normalize(request, self.package)
        self.campus_ids = self.campus_row_ids()
        detail = dict(PostalCode='114001', CountyId='A1', CountyName='臺北市', ThirdDistrict='內湖區', PhoneArea='02',
                      Phone='2796-2666', Extension='', FaxArea='', Fax=None)
        previous = [dict(Provider='TVEDB', SchoolId='0001', Name='內湖校區', Address='臺北市內湖區內湖路二段177號', DeliveryFlag='Y',
                         UniversityKey='U', CampusKey='C0', Category='0', Detail=detail),
                    dict(Provider='TVEDB', SchoolId='0001', Name='木柵校區', Address='木柵', DeliveryFlag='N', UniversityKey='U', CampusKey='C1',
                         Category='1', Detail=detail)]
        out = self.root / 'out'
        c.compensate(self.package, self.report([('Filled', 'Y'), ('Filled', 'N')], baseline_rows=previous), out)
        contract = json.loads(n.CONTRACT_PATH.read_text())
        headers = next(s for s in contract['sheets'] if s['name'] == '校區')['headers']
        rows = c.read_rows(out / 'standard.xlsx', contract)['校區']
        self.assertEqual(3, len(rows))
        added = dict(zip(headers, rows[-1]))
        self.assertEqual(('0001', '內湖校區', '校本部', 'Y', '114001', '臺北市', 'A1', '02', '無', '無', '-'),
                         (added['校庫學校唯一識別碼'], added['校區名稱'], added['校區分類'], added['公函發送地'], added['郵遞區號'],
                          added['縣市別名稱'], added['縣市別代碼'], added['電話區碼'], added['傳真區碼'], added['傳真號碼'], added['校庫校區唯一識別碼']))
        record = [json.loads(line) for line in (out / 'provenance.jsonl').read_text().splitlines()][-1]
        self.assertEqual(('額外補償', 1, 'emitted', 4, added['來源列識別碼']),
                         (record['source_sheet'], record['source_row'], record['disposition'], record['standard_row'], record['source_row_id']))
        self.assertEqual(n.source_row_id('TVEDB', entry['id'], '額外補償', 1), record['source_row_id'])
        result = json.loads((out / 'normalization-result.json').read_text())
        base = json.loads((self.package / 'normalization-result.json').read_text())
        self.assertEqual(base['counts']['校區']['emitted'] + 1, result['counts']['校區']['emitted'])
        self.assertEqual(base['counts']['校區']['scanned'] + 1, result['counts']['校區']['scanned'])
        self.assertEqual(3, next(x for x in json.loads((out / 'manifest.json').read_text())['sheets'] if x['name'] == '校區')['rows'])
        # Without a unique previous main campus nothing is added.
        previous[1]['Category'] = '0'
        out2 = self.root / 'out2'
        c.compensate(self.package, self.report([('Filled', 'Y'), ('Filled', 'N')], baseline_rows=previous), out2)
        self.assertEqual(2, len(c.read_rows(out2 / 'standard.xlsx', contract)['校區']))
        self.assertEqual(1, json.loads((out2 / 'compensation-log.json').read_text())['counts']['MainCampusRowsMissing'])

    def test_unknown_county_code_is_replaced_from_the_previous_period_by_county_name(self):
        # 5035 建國科大 files "M2_1"; the previous period used "M2" for 彰化縣. Rebuild the package with that code on the first campus.
        entry = next(e for e in self.source_manifest['sources'] if e['table'] == '校區')
        book = openpyxl.load_workbook(entry['path'])
        sheet = book.active
        profile = json.loads((n.PROFILE_ROOT / 'tvedb-114-v1.json').read_text())
        columns = {col['target']: col['column'] for col in profile['sheets']['校區']['columns'] if col['target']}
        sheet.cell(row=2, column=columns['縣市別代碼'], value='M2_1'); sheet.cell(row=2, column=columns['縣市別名稱'], value='彰化縣')
        sheet.cell(row=3, column=columns['縣市別代碼'], value='N1'); sheet.cell(row=3, column=columns['縣市別名稱'], value='臺北市')
        book.save(entry['path']); book.close()
        entry['sha256'] = n.sha(Path(entry['path']))
        request = self.root / 'input3.json'
        request.write_text(json.dumps(self.source_manifest, ensure_ascii=False))
        self.package = self.root / 'package3'
        n.normalize(request, self.package)
        self.campus_ids = self.campus_row_ids()
        previous = [dict(Provider='TVEDB', SchoolId='0001', Name='原值0', Address='原值0', DeliveryFlag='Y', UniversityKey='U', CampusKey='C0', Category='0',
                         Detail=dict(CountyId='M2', CountyName='彰化縣')),
                    dict(Provider='TVEDB', SchoolId='0001', Name='原值1', Address='原值1', DeliveryFlag='N', UniversityKey='U', CampusKey='C1', Category='1',
                         Detail=dict(CountyId='N1', CountyName='臺北市'))]
        out = self.root / 'out'
        c.compensate(self.package, self.report([('Filled', 'Y'), ('Filled', 'N')], baseline_rows=previous), out)
        contract = json.loads(n.CONTRACT_PATH.read_text())
        headers = next(s for s in contract['sheets'] if s['name'] == '校區')['headers']
        rows = c.read_rows(out / 'standard.xlsx', contract)['校區']
        self.assertEqual(['M2', 'N1'], [row[headers.index('縣市別代碼')] for row in rows])
        log = json.loads((out / 'compensation-log.json').read_text())
        entry = next(e for e in log['entries'] if e['rule'] == 'CountyCodeFromCountyName')
        self.assertEqual(('M2_1', 'M2', '彰化縣'), (entry['original'], entry['value'], entry['basis']['county_name']))
        self.assertNotIn('CountyCodeUnresolved', log['counts'])
        # The real 5035 row files the district 彰化市 as the county name: the same campus of the previous period supplies M2.
        book = openpyxl.load_workbook(entry_path := Path(self.source_manifest['sources'][[e['table'] for e in self.source_manifest['sources']].index('校區')]['path']))
        book.active.cell(row=2, column=columns['縣市別名稱'], value='彰化市'); book.save(entry_path); book.close()
        self.source_manifest['sources'][[e['table'] for e in self.source_manifest['sources']].index('校區')]['sha256'] = n.sha(entry_path)
        request.write_text(json.dumps(self.source_manifest, ensure_ascii=False))
        self.package = self.root / 'package3b'
        n.normalize(request, self.package)
        self.campus_ids = self.campus_row_ids()
        out1 = self.root / 'out1'
        c.compensate(self.package, self.report([('Filled', 'Y'), ('Filled', 'N')], baseline_rows=previous), out1)
        rows = c.read_rows(out1 / 'standard.xlsx', contract)['校區']
        self.assertEqual('M2', rows[0][headers.index('縣市別代碼')])
        entry = next(e for e in json.loads((out1 / 'compensation-log.json').read_text())['entries'] if e['rule'] == 'CountyCodeFromPreviousCampus')
        self.assertEqual(('M2_1', 'M2', 'name-and-address', 'C0'), (entry['original'], entry['value'], entry['basis']['matched_by'], entry['basis']['baseline_campus_key']))
        # A name the previous period does not know: nothing is changed, the row is logged.
        sheet_book = openpyxl.load_workbook(entry_path := Path(self.source_manifest['sources'][[e['table'] for e in self.source_manifest['sources']].index('校區')]['path']))
        sheet_book.active.cell(row=2, column=columns['縣市別名稱'], value='火星')
        sheet_book.active.cell(row=2, column=columns['地址'], value='新地址')  # Neither the name nor the campus resolves.
        sheet_book.save(entry_path); sheet_book.close()
        self.source_manifest['sources'][[e['table'] for e in self.source_manifest['sources']].index('校區')]['sha256'] = n.sha(entry_path)
        request.write_text(json.dumps(self.source_manifest, ensure_ascii=False))
        self.package = self.root / 'package4'
        n.normalize(request, self.package)
        self.campus_ids = self.campus_row_ids()
        out2 = self.root / 'out2'
        c.compensate(self.package, self.report([('Filled', 'Y'), ('Filled', 'N')], baseline_rows=previous), out2)
        rows = c.read_rows(out2 / 'standard.xlsx', contract)['校區']
        self.assertEqual('M2_1', rows[0][headers.index('縣市別代碼')])
        self.assertEqual(1, json.loads((out2 / 'compensation-log.json').read_text())['counts']['CountyCodeUnresolved'])

    def test_report_without_baseline_category_is_rejected(self):
        previous = [dict(Provider='TVEDB', SchoolId='0001', Name='原值1', Address='原值1', DeliveryFlag='Y', UniversityKey='U', CampusKey='C1')]
        with self.assertRaises(n.NormalizationError) as error:
            c.compensate(self.package, self.report([('Filled', 'N'), ('Filled', 'Y')], baseline_rows=previous), self.root / 'out')
        self.assertEqual('CampusReportWithoutCategory', error.exception.detail['code'])

    def test_unresolved_delivery_stays_blank_and_is_logged(self):
        out = self.root / 'out'
        c.compensate(self.package, self.report([('Filled', 'Y'), ('Unresolved', None)]), out)
        contract = json.loads(n.CONTRACT_PATH.read_text())
        headers = next(s for s in contract['sheets'] if s['name'] == '校區')['headers']
        rows = c.read_rows(out / 'standard.xlsx', contract)['校區']
        self.assertEqual(['Y', None], [row[headers.index('公函發送地')] for row in rows])
        log = json.loads((out / 'compensation-log.json').read_text())
        self.assertEqual(1, log['counts']['DeliveryUnresolved'])

    def test_report_of_another_workbook_package_reuse_and_existing_output_are_rejected(self):
        with self.assertRaises(n.NormalizationError) as error:
            c.compensate(self.package, self.report([('Filled', 'Y')] * 2, source_sha='0' * 64), self.root / 'a')
        self.assertEqual('CampusReportMismatch', error.exception.detail['code'])
        out = self.root / 'out'
        c.compensate(self.package, self.report([('Filled', 'Y'), ('Filled', 'N')]), out)
        with self.assertRaises(n.NormalizationError) as error:
            c.compensate(self.package, self.report([('Filled', 'Y'), ('Filled', 'N')]), out)
        self.assertEqual('OutputExists', error.exception.detail['code'])
        with self.assertRaises(n.NormalizationError) as error:
            c.compensate(out, self.report([('Filled', 'Y'), ('Filled', 'N')], source_sha=n.sha(out / 'standard.xlsx')), self.root / 'b')
        self.assertEqual('AlreadyCompensated', error.exception.detail['code'])
        self.assertFalse((self.root / 'a').exists() or (self.root / 'b').exists())

    def test_tampered_package_is_rejected(self):
        (self.package / 'provenance.jsonl').write_text((self.package / 'provenance.jsonl').read_text() + '\n')
        with self.assertRaises(n.NormalizationError) as error:
            c.compensate(self.package, self.report([('Filled', 'Y'), ('Filled', 'N')]), self.root / 'out')
        self.assertEqual('ArtifactHashMismatch', error.exception.detail['code'])


if __name__ == '__main__':
    unittest.main()
