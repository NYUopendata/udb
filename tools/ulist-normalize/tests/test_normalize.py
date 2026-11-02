import hashlib
import json
from pathlib import Path
import struct
import sys
import tempfile
import unittest

import openpyxl
sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
import normalize_ulist as n


class NormalizeTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.root = Path(self.temp.name)
        self.profile = json.loads((n.PROFILE_ROOT / 'tvedb-114-v1.json').read_text())
        self.contract = json.loads(n.CONTRACT_PATH.read_text())
        self.schemas = {s['name']:s for s in self.contract['sheets']}
        self.manifest = dict(schema_version='ulist.source-manifest.v1', year=114, semester=1,
                             section='third', batch_id='sample-1', sources=[])
        for index, (name, spec) in enumerate(self.profile['sheets'].items()):
            path = self.root / f'{index}.xlsx'
            book = openpyxl.Workbook()
            sheet = book.active
            sheet.title = spec['sheet']
            sheet.append([c['header'] for c in spec['columns']])
            row = [None] * len(spec['columns'])
            for c in spec['columns']:
                target = c['target']
                row[c['column']-1] = '4' if target and self.schemas[name]['cell_types'][target]=='decimal' else '原值'
                if target == '校庫學校唯一識別碼': row[c['column']-1] = '0001'
            sheet.append(row)
            book.save(path);book.close()
            self.manifest['sources'].append(dict(id=f'table-{index:02}',provider='TVEDB',profile='tvedb-114-v1',table=name,path=str(path),sha256=n.sha(path)))
        self.manifest_path = self.root/'input.json'
        self.save_manifest()

    def tearDown(self):
        self.temp.cleanup()

    def save_manifest(self):
        self.manifest_path.write_text(json.dumps(self.manifest,ensure_ascii=False))

    def change(self, table, change):
        item = next(e for e in self.manifest['sources'] if e['table']==table)
        path = Path(item['path'])
        book = openpyxl.load_workbook(path)
        change(book.active,self.profile['sheets'][table])
        book.save(path);book.close()
        item['sha256'] = n.sha(path)
        self.save_manifest()

    def run_normalizer(self, name='out'):
        return n.normalize(self.manifest_path,self.root/name)

    def test_full_workbook_single_headers_source_order_and_source_hashes(self):
        before = {e['path']:n.sha(Path(e['path'])) for e in self.manifest['sources']}
        result = self.run_normalizer()
        self.assertEqual('completed', result['status'])
        book = openpyxl.load_workbook(self.root/'out/standard.xlsx',read_only=True)
        self.assertEqual([s['name'] for s in self.contract['sheets']],book.sheetnames)
        for sheet in book:
            rows = list(sheet.values)
            self.assertEqual(self.schemas[sheet.title]['headers'],list(rows[0]))
            self.assertEqual(2,len(rows))
            self.assertEqual(('TVEDB',114,1,'sample-1'),rows[1][:4])
            self.assertEqual('third',rows[1][5])
            self.assertEqual('0001',rows[1][6])
        book.close()
        self.assertEqual(before,{e['path']:n.sha(Path(e['path'])) for e in self.manifest['sources']})
        self.manifest['sources'].reverse();self.save_manifest()
        rerun = self.run_normalizer('out2')
        self.assertEqual(result['semantic_sha256'],rerun['semantic_sha256'])
        for count in result['counts'].values():
            self.assertEqual(count['scanned'],sum(count[k] for k in ['declared_header_or_note','blank','explicitly_excluded','emitted','rejected']))
        output = json.loads((self.root/'out/manifest.json').read_text())
        for name,digest in output['artifacts'].items():self.assertEqual(digest,n.sha(self.root/'out'/name))

    def test_duplicate_values_are_two_rows_and_blank_row_does_not_stop_reader(self):
        def change(sheet,spec):
            sheet.append([None]*len(spec['columns']))
            sheet.append([c.value for c in sheet[2]])
        self.change('系聘教師',change)
        result = self.run_normalizer()
        count = result['counts']['系聘教師']
        self.assertEqual(2,count['emitted']);self.assertEqual(1,count['blank'])
        rows = [json.loads(s) for s in (self.root/'out/provenance.jsonl').read_text().splitlines()]
        teachers = [r for r in rows if r['standard_sheet']=='系聘教師' and r['disposition']=='emitted']
        self.assertEqual([2,4],[r['source_row'] for r in teachers])
        self.assertEqual(2,len({r['source_row_id'] for r in teachers}))

    def test_literal_formula_prefix_is_text_in_output(self):
        def change(sheet,spec):
            index = next(c['column'] for c in spec['columns'] if c['target']=='教師姓名')
            cell=sheet.cell(2,index,'=1+1');cell.data_type='s'
        self.change('系聘教師',change);self.run_normalizer()
        book = openpyxl.load_workbook(self.root/'out/standard.xlsx',data_only=False)
        column=self.schemas['系聘教師']['headers'].index('教師姓名')+1
        cell=book['系聘教師'].cell(2,column)
        self.assertEqual('=1+1',cell.value);self.assertEqual('s',cell.data_type)
        book.close()

    def test_numeric_parse_failure_has_row_error_and_no_fabricated_zero(self):
        def change(sheet,spec):
            sheet.cell(2,next(c['column'] for c in spec['columns'] if c['target']=='一般修業年限'),'invalid')
        self.change('學制',change)
        result=self.run_normalizer()
        self.assertEqual('completed_with_rejections',result['status'])
        self.assertEqual(1,result['counts']['學制']['rejected'])
        self.assertEqual(0,result['counts']['學制']['emitted'])
        book=openpyxl.load_workbook(self.root/'out/normalization-errors.xlsx',read_only=True)
        self.assertEqual('CellRepresentation',list(book.active.values)[1][-1]);book.close()

    def test_missing_person_id_is_not_invented(self):
        self.run_normalizer()
        book=openpyxl.load_workbook(self.root/'out/standard.xlsx',read_only=True)
        column=self.schemas['學院主管']['headers'].index('校庫人員唯一識別碼')
        self.assertIsNone(list(book['學院主管'].values)[1][column]);book.close()
        rows=[json.loads(s) for s in (self.root/'out/provenance.jsonl').read_text().splitlines()]
        person=next(r for r in rows if r['standard_sheet']=='學院主管' and r['disposition']=='emitted')
        self.assertIn('校庫人員唯一識別碼',person['not_supplied'])

    def test_structure_failures_do_not_publish_partial_workbook(self):
        scenarios=[('header',lambda s,p:s.cell(1,1,'未知欄')),('formula',lambda s,p:s.cell(2,1,'=1+1')),
                   ('merge',lambda s,p:s.merge_cells('A2:B2')),('unlabelled',lambda s,p:s.cell(2,len(p['columns'])+1,'extra'))]
        for name,change in scenarios:
            with self.subTest(name=name):
                # Each negative case restores the original input before the next case.
                item=next(e for e in self.manifest['sources'] if e['table']=='學校');path=Path(item['path']);original=path.read_bytes()
                self.change('學校',change)
                with self.assertRaises(n.NormalizationError): self.run_normalizer(name)
                self.assertFalse((self.root/name/'standard.xlsx').exists())
                path.write_bytes(original);item['sha256']=n.sha(path);self.save_manifest()

    def test_hash_drift_is_rejected(self):
        self.manifest['sources'][0]['sha256']='0'*64;self.save_manifest()
        with self.assertRaises(n.NormalizationError) as error:self.run_normalizer()
        self.assertEqual('SourceHashMismatch',error.exception.detail['code'])
        self.assertFalse((self.root/'out').exists())

    def test_N08_missing_physical_source_fails_before_publishing(self):
        # A complete manifest does not make an absent workbook a legitimate empty table.
        Path(self.manifest['sources'][0]['path']).unlink()
        with self.assertRaises(n.NormalizationError) as error:
            self.run_normalizer()
        self.assertEqual('SourceHashMismatch', error.exception.detail['code'])
        self.assertFalse((self.root/'out').exists())

    def test_N08_header_only_source_is_explicitly_empty_with_header_provenance(self):
        self.change('沿革', lambda sheet, spec: sheet.delete_rows(2, sheet.max_row))
        result = self.run_normalizer()
        self.assertEqual('completed', result['status'])
        self.assertEqual(dict(scanned=1, declared_header_or_note=1, blank=0,
                              explicitly_excluded=0, emitted=0, rejected=0), result['counts']['沿革'])
        manifest = json.loads((self.root/'out/manifest.json').read_text())
        self.assertEqual(dict(name='沿革', rows=0, declared_empty=True),
                         next(s for s in manifest['sheets'] if s['name']=='沿革'))
        book = openpyxl.load_workbook(self.root/'out/standard.xlsx', read_only=True)
        self.assertEqual([tuple(self.schemas['沿革']['headers'])], list(book['沿革'].values))
        book.close()
        records = [json.loads(line) for line in (self.root/'out/provenance.jsonl').read_text().splitlines()]
        history = [r for r in records if r['standard_sheet']=='沿革']
        self.assertEqual(1, len(history))
        self.assertEqual((1, 'declared_header_or_note'), (history[0]['source_row'], history[0]['disposition']))

    def test_N04_duplicate_alias_header_is_rejected_without_partial_workbook(self):
        # The fixed TVEDB profile has one 姓名 column; a second cannot replace 性別.
        self.change('學院主管', lambda sheet, spec: sheet.cell(1, 6, '姓名'))
        with self.assertRaises(n.NormalizationError) as error:
            self.run_normalizer()
        self.assertEqual('HeaderMismatch', error.exception.detail['code'])
        self.assertFalse((self.root/'out').exists())
        diagnostics = Path(error.exception.detail['diagnostic_directory'])
        self.assertFalse((diagnostics/'standard.xlsx').exists())
        self.assertFalse((diagnostics/'manifest.json').exists())

    def test_N05_sparse_cells_and_formatted_tail_keep_absolute_columns_and_zero(self):
        def change(sheet, spec):
            sheet.cell(2, 2).value = None
            sheet.cell(2, 3, '中間空格後的校名')
            sheet.cell(2, 4, '0')
            sheet.cell(8, 4).number_format = '@'
        self.change('學校', change)
        result = self.run_normalizer()
        self.assertEqual(1, result['counts']['學校']['emitted'])
        self.assertEqual(6, result['counts']['學校']['blank'])
        book = openpyxl.load_workbook(self.root/'out/standard.xlsx', read_only=True)
        values = dict(zip(self.schemas['學校']['headers'], list(book['學校'].values)[1]))
        book.close()
        self.assertEqual('0001', values['校庫學校唯一識別碼'])
        self.assertIsNone(values['學校代碼'])
        self.assertEqual('中間空格後的校名', values['學校中文名稱'])
        self.assertEqual('0', values['學校英文名稱'])
        records = [json.loads(line) for line in (self.root/'out/provenance.jsonl').read_text().splitlines()]
        self.assertEqual(list(range(3, 9)), [r['source_row'] for r in records
                                           if r['standard_sheet']=='學校' and r['disposition']=='blank'])

    def test_N06_unknown_subtotal_is_preserved_for_cli_instead_of_silently_skipped(self):
        self.change('學校', lambda sheet, spec: sheet.append(['小計']))
        result = self.run_normalizer()
        self.assertEqual(2, result['counts']['學校']['emitted'])
        self.assertEqual(0, result['counts']['學校']['explicitly_excluded'])
        records = [json.loads(line) for line in (self.root/'out/provenance.jsonl').read_text().splitlines()]
        row = next(r for r in records if r['standard_sheet']=='學校' and r['source_row']==3)
        self.assertEqual('emitted', row['disposition'])
        self.assertEqual('小計', row['raw_values'][0])
        book = openpyxl.load_workbook(self.root/'out/standard.xlsx', read_only=True)
        self.assertEqual('小計', list(book['學校'].values)[2][6])
        book.close()

    def test_N09_special_text_roundtrips_without_sql_escaping_or_formula_execution(self):
        expected = ["O'Brien", '<b>系所 & 研究</b>', 'ＡＢＣ１２３', '研究😀', '=1+1']
        def change(sheet, spec):
            template = [c.value for c in sheet[2]]
            column = next(c['column'] for c in spec['columns'] if c['target']=='教師姓名')
            sheet.delete_rows(2, sheet.max_row)
            for value in expected:
                row = template.copy(); row[column-1] = value
                sheet.append(row)
                sheet.cell(sheet.max_row, column).data_type = 's'
        self.change('系聘教師', change)
        result = self.run_normalizer()
        self.assertEqual(5, result['counts']['系聘教師']['emitted'])
        book = openpyxl.load_workbook(self.root/'out/standard.xlsx', data_only=False)
        column = self.schemas['系聘教師']['headers'].index('教師姓名')+1
        cells = [book['系聘教師'].cell(row, column) for row in range(2, 7)]
        self.assertEqual(expected, [cell.value for cell in cells])
        self.assertEqual(['s']*5, [cell.data_type for cell in cells])
        book.close()
        records = [json.loads(line) for line in (self.root/'out/provenance.jsonl').read_text().splitlines()]
        rows = [r for r in records if r['standard_sheet']=='系聘教師' and r['disposition']=='emitted']
        self.assertEqual(expected, [r['raw_values'][7] for r in rows])
        self.assertEqual(5, len({r['source_row_id'] for r in rows}))

    def test_N11_N12_aliases_missing_fields_and_manifest_period_are_explicit(self):
        self.change('學院主管', lambda sheet, spec: [sheet.cell(2, 4, '工程學院'),
                                                   sheet.cell(2, 5, '測試院長'), sheet.cell(2, 9, '02')])
        self.change('系聘教師', lambda sheet, spec: [sheet.cell(2, 4, '工程學院'), sheet.cell(2, 6, '資訊學系')])
        self.run_normalizer()
        book = openpyxl.load_workbook(self.root/'out/standard.xlsx', read_only=True)
        def row(table):
            headers = self.schemas[table]['headers']
            values = next(book[table].iter_rows(min_row=2, max_row=2, max_col=len(headers), values_only=True))
            return dict(zip(headers, values))
        manager, teacher, department = row('學院主管'), row('系聘教師'), row('學系')
        self.assertEqual(('工程學院', '測試院長', '02', None),
                         tuple(manager[h] for h in ['學院名稱', '教師姓名', '電話區碼', '校庫人員唯一識別碼']))
        self.assertEqual(('工程學院', '資訊學系'), (teacher['學院名稱'], teacher['學系名稱']))
        self.assertEqual((114, 1, 'third'), tuple(department[h] for h in ['學年度', '學期', '匯入版本']))
        self.assertIsNone(department['單位類別'])
        book.close()
        records = [json.loads(line) for line in (self.root/'out/provenance.jsonl').read_text().splitlines()]
        for table, field in [('學院主管', '校庫人員唯一識別碼'), ('學系', '單位類別')]:
            record = next(r for r in records if r['standard_sheet']==table and r['disposition']=='emitted')
            self.assertIn(field, record['not_supplied'])

    def test_missing_table_is_not_declared_empty(self):
        self.manifest['sources'].pop();self.save_manifest()
        with self.assertRaises(n.NormalizationError) as error:self.run_normalizer()
        self.assertEqual('MissingSourceTable',error.exception.detail['code'])

    def test_output_directory_is_never_overwritten(self):
        self.run_normalizer()
        before=n.sha(self.root/'out/standard.xlsx')
        with self.assertRaises(n.NormalizationError) as error:self.run_normalizer()
        self.assertEqual('OutputExists',error.exception.detail['code'])
        self.assertEqual(before,n.sha(self.root/'out/standard.xlsx'))

    def test_semantic_hash_is_independent_of_batch_id_but_changes_with_data(self):
        first=self.run_normalizer()
        self.manifest['batch_id']='sample-2';self.save_manifest()
        second=self.run_normalizer('second')
        self.assertEqual(first['semantic_sha256'],second['semantic_sha256'])
        self.change('學校',lambda s,p:s.cell(2,3,'改變的學校名稱'))
        third=self.run_normalizer('third')
        self.assertNotEqual(first['semantic_sha256'],third['semantic_sha256'])

    def test_decimal_encoding_is_exact_and_not_excel_float(self):
        self.assertEqual('3.5',n.decimal_text('3.500'))
        self.assertEqual('-12',n.decimal_text('12-'))
        self.assertEqual('12',n.decimal_text('1,2'))
        for invalid in ('1e3','NaN','Infinity','abc','1.12345678901234567890123456789'):
            with self.subTest(invalid=invalid),self.assertRaises(ValueError):n.decimal_text(invalid)

    def test_numeric_identifier_display_zeros_are_preserved(self):
        def change(sheet,spec):
            sheet.cell(2,1,1).number_format='0000'
        self.change('學校',change);self.run_normalizer()
        book=openpyxl.load_workbook(self.root/'out/standard.xlsx',read_only=True)
        self.assertEqual('0001',list(book['學校'].values)[1][6]);book.close()

    def test_unrepresentable_text_is_rejected_without_truncation(self):
        for text in ('abc\x08def', 'a'*32768):
            with self.assertRaises(ValueError):n.standard_value(text,'text')

    def test_null_token_cleaning_preserves_raw_and_emits_numeric_placeholder(self):
        # User-directed cleaning is a representation change, not permission to accept missing credits.
        def change(sheet,spec):
            sheet.cell(2,next(c['column'] for c in spec['columns'] if c['target']=='畢業學分'),'NULL')
        self.change('學制',change)
        self.change('系聘教師',lambda sheet,spec:sheet.cell(2,next(c['column'] for c in spec['columns'] if c['target']=='教師姓名'),' null '))
        result=self.run_normalizer()
        self.assertEqual('completed',result['status'])
        self.assertEqual(2,result['cleaning']['replacements'])
        rows=[json.loads(s) for s in (self.root/'out/provenance.jsonl').read_text().splitlines()]
        row=next(r for r in rows if r['standard_sheet']=='學制' and r['disposition']=='emitted')
        self.assertIn('NULL',row['raw_values'])
        self.assertEqual('NullTokenToDash',row['cleanings'][0]['rule'])
        self.assertEqual('-',row['cleanings'][0]['replacement'])
        self.assertEqual('畢業學分',row['cleanings'][0]['target'])
        book=openpyxl.load_workbook(self.root/'out/standard.xlsx',read_only=True)
        for table,header in [('學制','畢業學分'),('系聘教師','教師姓名')]:
            self.assertEqual('-',list(book[table].values)[1][self.schemas[table]['headers'].index(header)])
        book.close()
        manifest=json.loads((self.root/'out/manifest.json').read_text())
        self.assertEqual('-',manifest['missing_value_marker'])

    def test_null_cleaning_is_exact_token_only_and_idempotent(self):
        for raw in ('NULL','null',' Null\t','\nNULL '):
            self.assertEqual('-',n.clean_source_value(raw))
        for raw in (None,'','NULL研究室','ANNULLED','(NULL)','0',0,'-'):
            self.assertEqual(raw,n.clean_source_value(raw))
        for kind in ('text','decimal','integer'):
            self.assertEqual('-',n.standard_value(n.clean_source_value('NULL'),kind))
        with self.assertRaises(ValueError):n.decimal_text('-')

    def test_trim_outer_whitespace_preserves_inner_spaces_and_numeric_values(self):
        for raw, expected in [('　 0001\t', '0001'), ('\r\n中正路 172 號　', '中正路 172 號'),
                              ('\u00a0姓名\u00a0', '姓名'), ('　 \t', ''), ('  NULL研究室  ', 'NULL研究室'),
                              (' \t null　', '-'), (None, None), (12, 12)]:
            with self.subTest(raw=raw):
                self.assertEqual(expected, n.clean_source_value(raw))
                self.assertEqual(expected, n.clean_source_value(n.clean_source_value(raw)))

    def test_trim_is_written_to_workbook_and_raw_value_remains_traceable(self):
        raw='　新北市蘆洲區中正路 172 號　\t'
        self.change('校區',lambda sheet,spec:sheet.cell(2,next(c['column'] for c in spec['columns'] if c['target']=='地址'),raw))
        result=self.run_normalizer()
        book=openpyxl.load_workbook(self.root/'out/standard.xlsx',read_only=True)
        self.assertEqual('新北市蘆洲區中正路 172 號',list(book['校區'].values)[1][self.schemas['校區']['headers'].index('地址')]);book.close()
        records=[json.loads(line) for line in (self.root/'out/provenance.jsonl').read_text().splitlines()]
        row=next(r for r in records if r['standard_sheet']=='校區' and r['disposition']=='emitted')
        self.assertIn(raw,row['raw_values'])
        self.assertEqual('TrimWhitespace',row['cleanings'][0]['rule'])
        self.assertEqual(1,result['cleaning']['by_rule']['TrimWhitespace'])

    def test_rejected_value_changes_batch_fingerprint_even_when_valid_rows_match(self):
        def replace_credit(value):
            return lambda sheet,spec:sheet.cell(2,next(c['column'] for c in spec['columns'] if c['target']=='畢業學分'),value)
        self.change('學制',replace_credit('bad-a'));first=self.run_normalizer()
        self.change('學制',replace_credit('bad-b'));second=self.run_normalizer('second')
        a=json.loads((self.root/'out/manifest.json').read_text())
        b=json.loads((self.root/'second/manifest.json').read_text())
        self.assertEqual(first['semantic_sha256'],second['semantic_sha256'])
        self.assertNotEqual(a['content_fingerprint'],b['content_fingerprint'])

    def test_semantic_token_format_has_literal_expected_bytes(self):
        actual=hashlib.sha256();n.semantic_feed(actual,'中','s');n.semantic_feed(actual,None,'s')
        expected=hashlib.sha256(b's\x00\x00\x00\x03\xe4\xb8\xadn\x00\x00\x00\x00')
        self.assertEqual(expected.hexdigest(),actual.hexdigest())

    def test_semantic_hash_includes_trailing_empty_columns(self):
        self.change('學校',lambda sheet,spec: [setattr(sheet.cell(2,c['column']),'value',None) for c in spec['columns'] if c['target'] not in ('校庫學校唯一識別碼',)])
        result=self.run_normalizer()
        expected=hashlib.sha256(b'ulist-semantic-v1\n')
        def token(value,kind):
            payload=b'' if value is None else str(value).encode('utf-8')
            return (b'n' if value is None else kind.encode())+struct.pack('>I',len(payload))+payload
        book=openpyxl.load_workbook(self.root/'out/standard.xlsx',read_only=False)
        for schema in self.contract['sheets']:
            for row in book[schema['name']].iter_rows(min_row=2,max_col=len(schema['headers']),values_only=True):
                expected.update(token(schema['name'],'s'))
                for header,value in zip(schema['headers'],row):
                    if header!='匯入批次':expected.update(token(value,{'text':'s','integer':'i','decimal':'d'}[schema['cell_types'][header]]))
        book.close()
        self.assertEqual(expected.hexdigest(),result['semantic_sha256'])


if __name__=='__main__':unittest.main()
