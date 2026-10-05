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
