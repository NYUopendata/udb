"""Adversarial thesis source / full parent-detail oracle controls."""
import importlib.util,unittest
from decimal import Decimal
from pathlib import Path
path=Path(__file__).resolve().parents[2]/'docs/student/report-migration/stage-role-audit-2026-10-01/thesis/verify-acceptance.py'
spec=importlib.util.spec_from_file_location('thesis_oracle',path);o=importlib.util.module_from_spec(spec);spec.loader.exec_module(o)

class ThesisOracleTests(unittest.TestCase):
    def test_fraction_literal_scientific_blank_and_above_100_remain_distinct(self):
        for raw,value in [('0.25','25'),('25%','25'),('3.85E-2','3.85'),('','0'),('200%','200')]:
            with self.subTest(raw=raw):self.assertEqual(o.metric(raw,True),Decimal(value))
        self.assertEqual(o.metric('0.25',False),Decimal('.25'))
    def test_rounding_at_SQL_capacity_rejects_only_out_of_capacity(self):
        for raw in ['9999999.999','9999999.9994']:self.assertEqual(o.metric(raw,False),Decimal('9999999.999'))
        for raw in ['9999999.9995','10000000','-1']:
            with self.subTest(raw=raw),self.assertRaises(AssertionError):o.metric(raw,False)
        with self.assertRaises(AssertionError):o.metric('79228162514264337593543950335',True)
    def test_lookup_name_priority_blank_top_key_and_sorted_code_fallback(self):
        rows=[{'SYSTEM_DET_KEY':'Z','SCHOOL_SYSTEM':'RD1','SYSTEM_NAME':'博士班'}, {'SYSTEM_DET_KEY':'A','SCHOOL_SYSTEM':'RM1','SYSTEM_NAME':'博士班'}]
        self.assertEqual(o.lookup_system('RD1','博士班',rows),'A')
        rows.append({'SYSTEM_DET_KEY':'','SCHOOL_SYSTEM':'other','SYSTEM_NAME':'博士班'})
        self.assertEqual(o.lookup_system('RD1','博士班',rows),'Z')
        with self.assertRaises(AssertionError):o.lookup_system('','博士班',rows)
    def test_parent_key_mutation_is_detected_despite_equal_row_and_metric(self):
        p={'graudatedThesisDetailSerialKey':1,'dataType':'Thesis','dataItem':'C1','value':Decimal(0)}
        expected=o.detail_sql(p,13);actual=dict(expected);actual['GraudatedThesisMasterKey']='000000000001'
        with self.assertRaises(AssertionError):o.validate_row(actual,expected)
        self.assertEqual(expected['GraudatedThesisMasterKey'],'00000000000F')
        self.assertEqual(expected['GraudatedThesisDetailKey'],'000000000010')
    def test_bucket_swap_and_missing_column_cannot_pass_same_numeric_sum(self):
        p={'graudatedThesisDetailSerialKey':1,'dataType':'Thesis','dataItem':'C1','value':Decimal(5)};expected=o.detail_sql(p,0)
        for change in ['item','column']:
            actual=dict(expected)
            if change=='item':actual['DataItem']='C2'
            else:del actual['Value']
            with self.subTest(change=change),self.assertRaises(AssertionError):o.validate_row(actual,expected)
    def test_source_pins_reject_self_rehashed_wrong_slice(self):
        pin=o.read_json(path.with_name('source-manifests.json'))[0]
        for field,value in [('sourceSha256','0'*64),('sourceSheet','wrong'),('sourceDataEndRow',1),('appliedDataRowTransforms',['skipBlankSpacerRows'])]:
            changed=dict(pin);changed[field]=value
            with self.subTest(field=field),self.assertRaises(AssertionError):o.validate_manifest_pin(changed,pin)
    def test_unicode_schema_nullability_and_scale_are_exact(self):
        canonical=[{'name':'Value','sql_type':'decimal','max_length':9,'is_nullable':False,'precision':10,'scale':3}]
        probe={'columns':[{'name':'Value','clrType':'Decimal','nullable':False,'maxLength':-1}],'model':[{'name':'Value','clrType':'Decimal','nullable':False}]}
        o.validate_schema(canonical,canonical,probe)
        for change in [dict(canonical[0],scale=2),dict(canonical[0],is_nullable=True)]:
            with self.assertRaises(AssertionError):o.validate_schema([change],canonical,probe)

if __name__=='__main__':unittest.main()
