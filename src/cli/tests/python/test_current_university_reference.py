import sys
import unittest
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[2] / 'tools' / "acceptance"))
from acceptance_db.current_university import select_current_universities


class CurrentUniversityTests(unittest.TestCase):
    def school(self, key='NEW', old='N', active='Y'):
        return dict(ID='0007', RAW_ID='0007', K=key, NAME='學校', IS_OLD=old, ACTIVE=active)

    def test_old_and_new_master_choose_new_with_repeated_state(self):
        masters = [self.school('OLD', 'Y'), self.school()]
        states = [dict(ID='0007', STATE=' Current ')] * 2
        self.assertEqual([dict(ID='0007', K='NEW')], select_current_universities(masters, states))
        self.assertEqual(2, len(masters))

    def test_inactive_old_missing_or_noncurrent_are_excluded(self):
        for school, states in [(self.school(active='N'), [dict(ID='0007', STATE='Current')]),
            (self.school(old='Y'), [dict(ID='0007', STATE='Current')]),
            (self.school(), []), (self.school(), [dict(ID='0007', STATE='Closed')])]:
            self.assertEqual([], select_current_universities([school], states))

    def test_null_old_flag_follows_legacy_not_old_classification(self):
        self.assertEqual([dict(ID='0007', K='NEW')], select_current_universities(
            [self.school(old=None)], [dict(ID='0007', STATE='CURRENT')]))

    def test_conflicting_keys_fail_and_identical_master_projection_is_harmless(self):
        states = [dict(ID='0007', STATE='CURRENT')]
        with self.assertRaises(ValueError):
            select_current_universities([self.school(), self.school('OTHER')], states)
        self.assertEqual([dict(ID='0007', K='NEW')], select_current_universities([self.school()] * 2, states))

    def test_state_join_uses_original_master_id_not_padded_source_id(self):
        master = self.school()
        master['RAW_ID'] = '7'
        self.assertEqual([], select_current_universities([master], [dict(ID='0007', STATE='CURRENT')]))
