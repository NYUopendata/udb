"""Adversarial independent source/whole-field/schema oracle guards."""
from pathlib import Path
import importlib.util,json,unittest,tempfile
from decimal import Decimal
path=Path(__file__).resolve().parents[2]/'docs/student/report-migration/stage-role-audit-2026-10-01/internship/verify-acceptance.py'
spec=importlib.util.spec_from_file_location('internship_oracle',path);oracle=importlib.util.module_from_spec(spec);spec.loader.exec_module(oracle)
class InternshipOracleTests(unittest.TestCase):
 def test_decimal_rounded_capacity_and_unsupported_forms(self):
  for raw in ['99,999,999.99','99999999.994']:self.assertEqual(oracle.hours(raw),Decimal('99999999.99'))
  for raw in ['99999999.995','100000000','1e2','10%','-1']:
   with self.assertRaises(AssertionError):oracle.hours(raw)
 def test_int_capacity(self):
  self.assertEqual(oracle.count('2,147,483,647'),2147483647)
  for raw in ['2147483648','-1','1.0']:
   with self.assertRaises(AssertionError):oracle.count(raw)
 def test_lookup_does_not_skip_invalid_top1_key_or_id(self):
  good={'SYSTEM_DET_KEY':'Z','SCHOOL_SYSTEM':'SYS','SYSTEM_NAME':'名'}
  for invalid in [{'SYSTEM_DET_KEY':' ','SCHOOL_SYSTEM':'SYS','SYSTEM_NAME':'名'},{'SYSTEM_DET_KEY':'A','SCHOOL_SYSTEM':' ','SYSTEM_NAME':'名'}]:
   with self.assertRaises(AssertionError):oracle.lookup_system('名',[good,invalid])
  self.assertEqual(oracle.lookup_system('名',[good]),'Z')
 def test_stable_id_uses_original_compatibility_text_not_storage_NFKC(self):
  c={'學年度':'113','學校代碼':'0001','學系代碼':'D1','學系名稱':'領航Ａ系','學制名稱':'學士班','實習機構行業別':'教育業'}
  self.assertEqual(oracle.business_id('institution',c),'113-S21-0001-D1-088752421609-3DFD801FEC55-9CF95E85A0FD')
  normalized=dict(c,學系名稱='領航A系');self.assertNotEqual(oracle.business_id('institution',c),oracle.business_id('institution',normalized))
 def test_same_count_wrong_parent_and_bucket_are_rejected(self):
  expected={'situation_id':'parent1','internship':'winter','gender':'Male','count':0}
  for delta in [{'situation_id':'parent2'},{'internship':'summer'},{'gender':'Female'},{'count':1}]:
   with self.assertRaises(AssertionError):oracle.validate_row(dict(expected,**delta,trx_date='2026/10/02 00:00:00'),expected)
 def test_missing_or_extra_column_is_rejected(self):
  expected={'id':'p','count':1}
  for actual in [{'id':'p','trx_date':'2026/10/02 00:00:00'},dict(expected,extra=1,trx_date='2026/10/02 00:00:00')]:
   with self.assertRaises(AssertionError):oracle.validate_row(actual,expected)
 def test_self_rehashed_workdir_manifest_cannot_replace_repo_pins(self):
  canonical=json.loads(path.with_name('source-manifests.json').read_text())[0];changed=dict(canonical,sourceSha256='a'*64,outputSha256='b'*64)
  with self.assertRaises(AssertionError):oracle.validate_manifest_pin(changed,canonical)

 def test_original_Number_and_Integer_nonnegative_zero_and_sign_forms(self):
  for raw,value in [('.5','0.5'),('1.','1'),('1+','1'),('1 +','1'),('-0','0'),('0-','0')]:self.assertEqual(oracle.hours(raw),Decimal(value))
  self.assertEqual(oracle.count('-0'),0)
  for raw in ['+1+','+ 1','+0-','1-','']:
   with self.assertRaises(AssertionError):oracle.hours(raw)
 def test_every_schema_probe_is_required(self):
  with tempfile.TemporaryDirectory() as directory:
   w=Path(directory)
   for tag in oracle.TAGS:(w/f'{tag}-schema-probe.json').write_text('{}')
   self.assertEqual(set(oracle.require_schema_probes(w)),set(oracle.TAGS))
   for tag in oracle.TAGS:
    q=w/f'{tag}-schema-probe.json';q.unlink()
    with self.assertRaises(FileNotFoundError):oracle.require_schema_probes(w)
    q.write_text('{}')
