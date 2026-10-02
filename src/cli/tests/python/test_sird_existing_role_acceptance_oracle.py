from pathlib import Path
import json,importlib.util,tempfile,unittest
path=Path(__file__).resolve().parents[2]/'docs/student/report-migration/stage-role-audit-2026-10-01/sird-existing/verify-acceptance.py'
spec=importlib.util.spec_from_file_location('sird_existing_oracle',path);o=importlib.util.module_from_spec(spec);spec.loader.exec_module(o)
class SirdExistingOracleTests(unittest.TestCase):
 def test_int_bounds_blank_policies_and_signed_zero(self):
  self.assertEqual(o.number('2,147,483,647'),2147483647);self.assertEqual(o.number('-0'),0);self.assertEqual(o.number('',True),0)
  for raw in ['','-1','2147483648','1.5','1E2','1%','1+','+ 1']:
   with self.assertRaises(AssertionError):o.number(raw)
 def test_top1_blank_code_key_falls_back_without_skipping_to_next_code(self):
  rows=[dict(SYSTEM_DET_KEY=' ',SCHOOL_SYSTEM='RB1',SYSTEM_NAME='x'),dict(SYSTEM_DET_KEY='B',SCHOOL_SYSTEM='RB1',SYSTEM_NAME='x'),dict(SYSTEM_DET_KEY='C',SCHOOL_SYSTEM='Z',SYSTEM_NAME='fallback')]
  self.assertEqual(o.lookup_system('RB1','fallback',rows),'C')
 def test_valid_key_blank_id_is_accepted(self):
  self.assertEqual(o.lookup_system('','名',[dict(SYSTEM_DET_KEY='K',SCHOOL_SYSTEM='',SYSTEM_NAME='名')]),'K')
 def test_name_top1_blank_key_cannot_skip_later_valid(self):
  with self.assertRaises(AssertionError):o.lookup_system('','名',[dict(SYSTEM_DET_KEY=' ',SCHOOL_SYSTEM='A',SYSTEM_NAME='名'),dict(SYSTEM_DET_KEY='B',SCHOOL_SYSTEM='B',SYSTEM_NAME='名')])
 def test_same_count_wrong_gender_kind_count_and_id_rejected(self):
  expected=dict(RPT_SEQ=0,UNIVERSITY_KEY='U',STUDEY_KIND='Coures',COUNT=0,GENDER='Male')
  for delta in [dict(STUDEY_KIND='Minor'),dict(GENDER='Female'),dict(COUNT=1),dict(UNIVERSITY_KEY='OTHER')]:
   with self.assertRaises(AssertionError):o.validate_row(dict(expected,**delta,TRX_DATE='2026/10/02 00:00:00'),expected)
 def test_missing_extra_and_invalid_audit_fields_rejected(self):
  expected=dict(COUNT=0)
  for actual in [dict(COUNT=0,EXTRA=1,TRX_DATE='2026/10/02 00:00:00'),dict(TRX_DATE='2026/10/02 00:00:00'),dict(COUNT=0,TRX_DATE='invalid')]:
   with self.assertRaises(AssertionError):o.validate_row(actual,expected)
 def test_self_rehashed_manifest_cannot_replace_repository_pin(self):
  canonical=json.loads(path.with_name('source-manifests.json').read_text())[0]
  with self.assertRaises(AssertionError):o.validate_manifest_pin(dict(canonical,sourceSha256='a'*64,outputSha256='b'*64),canonical)
 def test_all_four_schema_probes_are_required_in_both_phases(self):
  with tempfile.TemporaryDirectory() as tmp:
   p=Path(tmp)
   for phase in ['before','after']:
    for kind in o.PROFILES:(p/(('before-' if phase=='before' else '')+kind+'-schema-probe.json')).write_text('{}')
    self.assertEqual(set(o.require_schema_probes(p,phase)),set(o.PROFILES))
    for kind in o.PROFILES:
     f=p/(('before-' if phase=='before' else '')+kind+'-schema-probe.json');f.unlink()
     with self.assertRaises(FileNotFoundError):o.require_schema_probes(p,phase)
     f.write_text('{}')

 def test_legacy_loss_pins_are_exactly_44_unique_study_department_nfkc_changes(self):
  pins=json.loads(path.with_name('before-text-loss-facts.json').read_text());self.assertEqual(len(o.validate_legacy_losses(pins)),44)
 def test_duplicate_loss_pin_is_rejected(self):
  pins=json.loads(path.with_name('before-text-loss-facts.json').read_text());pins[-1]=dict(pins[0])
  with self.assertRaises(AssertionError):o.validate_legacy_losses(pins)
 def test_missing_extra_loss_pin_are_rejected(self):
  pins=json.loads(path.with_name('before-text-loss-facts.json').read_text())
  for changed in [pins[:-1],pins+[dict(pins[0])]]:
   with self.assertRaises(AssertionError):o.validate_legacy_losses(changed)
 def test_wrong_report_or_column_loss_pin_is_rejected(self):
  original=json.loads(path.with_name('before-text-loss-facts.json').read_text())
  for change in [dict(kind='joint'),dict(column='COUNT')]:
   pins=[dict(v) for v in original];pins[0].update(change)
   with self.assertRaises(AssertionError):o.validate_legacy_losses(pins)
 def test_loss_conversion_must_be_nonidentity_nfkc(self):
  original=json.loads(path.with_name('before-text-loss-facts.json').read_text())
  for actual in [original[0]['source'],'?']:
   pins=[dict(v) for v in original];pins[0]['actual']=actual
   with self.assertRaises(AssertionError):o.validate_legacy_losses(pins)
