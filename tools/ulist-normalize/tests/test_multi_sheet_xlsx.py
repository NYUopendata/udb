"""多工作表 XLSX 按來源設定處理，保留完整來源列與未映射欄位。"""
import copy
import json
import tempfile
import unittest
from pathlib import Path
import sys
import openpyxl
sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
import normalize_ulist as n
import verify_source_replay as replay


class MultiSheetXlsxTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.root = Path(self.temp.name)
        self.profiles = self.root / 'profiles'
        self.profiles.mkdir()
        self.profile = json.loads((n.PROFILE_ROOT / 'tvedb-114-v1.json').read_text())
        self.profile.update(provider='HEDB', profile_id='hedb-multi-xlsx-test')
        schemas = {s['name']: s for s in json.loads(n.CONTRACT_PATH.read_text())['sheets']}
        book = openpyxl.Workbook()
        book.remove(book.active)
        for name, spec in self.profile['sheets'].items():
            spec['sheet'] = name
            if name == '行政主管':
                spec['columns'].append(dict(column=len(spec['columns'])+1, header=None,
                                            target=None, disposition='preserved-unmapped'))
            sheet = book.create_sheet(name)
            sheet.append([c['header'] for c in spec['columns']])
            row = []
            for col in spec['columns']:
                target = col['target']
                row.append('4' if target and schemas[name]['cell_types'][target] == 'decimal' else '原值')
            sheet.append(row)
        self.path = self.root / 'source.xlsx'
        book.save(self.path)
        book.close()
        (self.profiles/'hedb-multi-xlsx-test.json').write_text(json.dumps(self.profile, ensure_ascii=False))
        self.request = dict(schema_version='ulist.source-manifest.v1', year=114, semester=1,
                            section='first', batch_id='multi-xlsx', sources=[dict(
                                id='single-workbook', provider='HEDB', profile='hedb-multi-xlsx-test',
                                path=str(self.path), sha256=n.sha(self.path))])
        self.manifest = self.root/'input.json'
        self.save_request()

    def tearDown(self):
        self.temp.cleanup()

    def save_request(self):
        self.request['sources'][0]['sha256'] = n.sha(self.path)
        self.manifest.write_text(json.dumps(self.request, ensure_ascii=False))

    def test_all_declared_sheets_roundtrip_with_raw_unmapped_values(self):
        result = n.normalize(self.manifest, self.root/'out', profiles_root=self.profiles)
        self.assertEqual('completed', result['status'])
        self.assertEqual(12, sum(c['emitted'] for c in result['counts'].values()))
        manifest = json.loads((self.root/'out/manifest.json').read_text())
        self.assertEqual(1, len(manifest['sources']))
        self.assertEqual(12, len(manifest['sources'][0]['tables']))
        rows = [json.loads(line) for line in (self.root/'out/provenance.jsonl').read_text().splitlines()]
        self.assertEqual(24, len(rows))
        admin = next(r for r in rows if r['standard_sheet']=='行政主管' and r['disposition']=='emitted')
        self.assertEqual('原值', admin['raw_values'][-1])
        original_root = replay.PROFILE_ROOT
        try:
            replay.PROFILE_ROOT = self.profiles
            replay.verify(self.manifest, self.root/'out', self.root/'replay.json')
        finally:
            replay.PROFILE_ROOT = original_root
        self.assertEqual('pass', json.loads((self.root/'replay.json').read_text())['status'])

    def test_extra_or_missing_physical_sheet_is_rejected(self):
        original = self.path.read_bytes()
        for mode in ('extra', 'missing'):
            with self.subTest(mode=mode):
                self.path.write_bytes(original)
                book = openpyxl.load_workbook(self.path)
                if mode=='extra': book.create_sheet('未宣告工作表')
                else: book.remove(book[book.sheetnames[-1]])
                book.save(self.path)
                book.close()
                self.save_request()
                with self.assertRaises(n.NormalizationError) as error:
                    n.normalize(self.manifest, self.root/mode, profiles_root=self.profiles)
                self.assertEqual('UnexpectedWorksheets', error.exception.detail['code'])
                self.assertFalse((self.root/mode/'standard.xlsx').exists())


if __name__ == '__main__':
    unittest.main()
