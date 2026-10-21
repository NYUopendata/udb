import json
import sys
import unittest
from pathlib import Path
from tempfile import TemporaryDirectory
from types import SimpleNamespace

sys.path.insert(0, str(Path(__file__).resolve().parents[2] / 'tools' / 'acceptance'))
from acceptance_db.current_university import select_source_universities, snapshot_source_universities


class SourceUniversityTests(unittest.TestCase):
    def school(self, key='NEW', old='N', active='Y'):
        return dict(ID='0007', RAW_ID='0007', K=key, NAME='學校', IS_OLD=old, ACTIVE=active)

    def test_old_and_new_master_choose_non_old(self):
        masters = [self.school('OLD', 'Y'), self.school()]
        self.assertEqual([dict(ID='0007', K='NEW')], select_source_universities(masters))
        self.assertEqual(2, len(masters))

    def test_inactive_and_old_are_excluded(self):
        for school in [self.school(active='N'), self.school(old='Y')]:
            self.assertEqual([], select_source_universities([school]))

    def test_null_old_flag_remains_eligible(self):
        self.assertEqual([dict(ID='0007', K='NEW')], select_source_universities([self.school(old=None)]))

    def test_conflicting_candidates_fail_identical_projection_is_harmless(self):
        with self.assertRaises(ValueError):
            select_source_universities([self.school(), self.school('OTHER')])
        self.assertEqual([dict(ID='0007', K='NEW')], select_source_universities([self.school()] * 2))

    def test_padded_source_and_alphanumeric_ids_are_preserved(self):
        master = self.school(); master['RAW_ID'] = '7'
        other = dict(master, ID='1R03', RAW_ID='1R03', K='ALPHA')
        self.assertEqual([dict(ID='0007', K='NEW'), dict(ID='1R03', K='ALPHA')], select_source_universities([master,other]))

    def test_case_and_edge_whitespace_duplicates_return_trimmed_source_key(self):
        """Equivalent code/key/name variants collapse without rewriting key casing."""
        first = dict(self.school(' \tMiXeD\n'), ID=' 1r03\t', NAME=' School\n')
        second = dict(self.school('mixed '), ID='1R03', NAME='school ')
        self.assertEqual([dict(ID='1R03', K='MiXeD')], select_source_universities([first, second]))
        self.assertEqual(' \tMiXeD\n', first['K'])

    def test_each_candidate_field_ignores_case_and_edge_whitespace(self):
        """Code, key and name each normalize independently before comparison."""
        base = dict(self.school('Key'), ID='1R03', NAME='School')
        for field, variants in {
            'ID': ['1r03', ' 1R03', '1R03 ', '\t1r03\n'],
            'K': ['key', ' Key', 'Key ', '\tkey\n'],
            'NAME': ['school', ' School', 'School ', '\tschool\n'],
        }.items():
            for value in variants:
                with self.subTest(field=field, value=value):
                    self.assertEqual([dict(ID='1R03', K='Key')],
                                     select_source_universities([base, dict(base, **{field: value})]))

    def test_single_candidate_key_is_trimmed_without_case_conversion(self):
        """Output matches resolver trimming even when no duplicate exists."""
        self.assertEqual([dict(ID='0007', K='MixedKey')],
                         select_source_universities([self.school(' \tMixedKey\n')]))

    def test_normalized_code_still_rejects_distinct_keys_and_names(self):
        """Equivalent codes must not hide a genuinely ambiguous reference."""
        first = dict(self.school('Key'), ID='1R03', NAME='School')
        for change in ({'K': 'Other'}, {'NAME': 'Other school'}):
            with self.subTest(change=change):
                other = dict(first, ID=' 1r03 ', **change)
                with self.assertRaisesRegex(ValueError, 'Ambiguous source university reference: 1R03'):
                    select_source_universities([first, other])

    def test_internal_whitespace_and_null_are_not_erased(self):
        """Only edge whitespace and case normalize; NULL is not empty text."""
        for field, values in [('K', ('A B', 'AB')), ('NAME', ('A B', 'AB')),
                              ('K', (None, '')), ('NAME', (None, ''))]:
            with self.subTest(field=field, values=values):
                first = dict(self.school(), **{field: values[0]})
                second = dict(self.school(), **{field: values[1]})
                with self.assertRaises(ValueError):
                    select_source_universities([first, second])

    def test_eligibility_flags_keep_existing_sql_comparison(self):
        """Candidate normalization does not broaden ACTIVE/IS_OLD eligibility."""
        self.assertEqual([dict(ID='0007', K='NEW')],
                         select_source_universities([self.school(active='y ', old='n ')]))
        self.assertEqual([], select_source_universities([self.school(active=' Y')]))
        self.assertEqual([], select_source_universities([self.school(old='y ')]))

    def test_snapshot_retains_raw_values_before_candidate_normalization(self):
        """The reference receipt remains raw evidence, including excluded rows."""
        masters = [dict(self.school(' Key '), ID=' 1r03 ', NAME=' School '),
                   dict(self.school('key'), ID='1R03', NAME='school'),
                   self.school(' OLD ', old='Y')]
        with TemporaryDirectory() as directory:
            result = snapshot_source_universities(SimpleNamespace(run_dir=Path(directory)),
                                                  lambda args, sql: masters)
            self.assertEqual([dict(ID='1R03', K='Key')], result)
            snapshot = json.loads((Path(directory) / 'university-lookup-snapshot.json').read_text())
            self.assertEqual(masters, snapshot['masters'])

    def test_snapshot_never_reads_presentation_state(self):
        calls = []
        def query(args, sql):
            calls.append(sql)
            self.assertNotIn('SBRD', sql)
            return [self.school()]
        with TemporaryDirectory() as directory:
            self.assertEqual([dict(ID='0007', K='NEW')], snapshot_source_universities(SimpleNamespace(run_dir=Path(directory)), query))
            self.assertEqual(1, len(calls))
            self.assertIn('3.0.0', (Path(directory)/'university-lookup-snapshot.json').read_text())
