"""Adversarial checks for the independent SIRD source / DB acceptance oracle."""
import copy, importlib.util, unittest
from pathlib import Path

path=Path(__file__).resolve().parents[2]/'docs/student/report-migration/stage-role-audit-2026-10-01/sird-source/verify-acceptance.py'
spec=importlib.util.spec_from_file_location('sird_acceptance_oracle',path)
o=importlib.util.module_from_spec(spec);spec.loader.exec_module(o)

class SirdOracleTests(unittest.TestCase):
    headers=['學年度','學校代碼','學院','單位代碼','單位名稱','學制名稱','學籍分組','畢業授予學位中文名稱','畢業授予學位英文名稱全稱','畢業授予學位英文名稱簡稱','畢業總人數小計','畢業總人數男','畢業總人數女']
    cells=['113','0001','理學院','１２３','統計與數據','學士班','','管理學學士','Bachelor\u00a0of Science','Ｐｈ. Ｄ.','3','1','2']
    def plans(self):
        args=('college','hedb',[self.cells],{'0001':'UNI-0001'},self.headers,[{'SYSTEM_DET_KEY':'S','SCHOOL_SYSTEM':'RB1','SYSTEM_NAME':'學士班'}],[])
        return o.expected_plan_rows(*args)[0][0],o.expected_plan_rows(*args,after=True)[0][0]
    def test_only_three_names_normalize_and_other_identifiers_remain_literal(self):
        before,after=self.plans()
        changed={k for k in before if before[k]!=after[k]}
        self.assertEqual(changed,{'departmentName','degreeChineseName','degreeEnglishName'})
        self.assertEqual(after['departmentId'],'１２３');self.assertEqual(after['collegeName'],'理學院');self.assertEqual(after['degreeEnglishShortName'],'Ｐｈ.Ｄ.')
    def test_source_question_mark_is_legal_but_codepage_replacement_is_detected(self):
        before,after=self.plans();expected=o.sql_expected(after,'college',0)
        row=dict(expected,TRX_DATE='2026/10/02 00:00:00');o.validate_db_row(row,expected)
        row['DEGREE_ENGLISH_NAME']='Bachelor?of Science'
        with self.assertRaises(AssertionError):o.validate_db_row(row,expected)
        expected['DEGREE_ENGLISH_NAME']=row['DEGREE_ENGLISH_NAME'];o.validate_db_row(row,expected)
    def test_cooperation_truncates_before_upper_bound_and_never_wraps(self):
        self.assertEqual(o.number('2147483647.999',True),2147483647)
        self.assertEqual(o.number('42.9',True),42)
        for bad in ['2147483648','2147483648.1','-0.1']:
            with self.assertRaises(AssertionError):o.number(bad,True)
    def test_nullable_DB_column_omission_is_not_accepted(self):
        _,after=self.plans();expected=o.sql_expected(after,'college',0)
        row=dict(expected,TRX_DATE='2026/10/02 00:00:00');del row['DEGREE_CHINESE_NAME']
        with self.assertRaises(AssertionError):o.validate_db_row(row,expected)
    def test_same_count_measure_swap_is_detected(self):
        _,after=self.plans();expected=o.sql_expected(after,'college',0)
        row=dict(expected,TRX_DATE='2026/10/02 00:00:00');row['GRADUATION_MALE_COUNT'],row['GRADUATION_FEMALE_COUNT']=row['GRADUATION_FEMALE_COUNT'],row['GRADUATION_MALE_COUNT']
        with self.assertRaises(AssertionError):o.validate_db_row(row,expected)
    def test_SQL_unicode_type_change_is_not_hidden_by_same_capacity(self):
        canonical=[{'name':'NAME','sql_type':'nvarchar','max_length':24,'is_nullable':False,'precision':0,'scale':0}]
        actual=[dict(canonical[0],sql_type='varchar',max_length=12)]
        probe={'columns':[{'name':'NAME','clrType':'String','nullable':False,'maxLength':12}],'model':[{'name':'NAME','clrType':'String','nullable':False}]}
        with self.assertRaises(AssertionError):o.validate_schema(actual,canonical,probe)

    def test_lookup_selects_top_key_before_blank_fallback(self):
        rows=[{'SYSTEM_DET_KEY':'B','SCHOOL_SYSTEM':'RB1','SYSTEM_NAME':'other'},
              {'SYSTEM_DET_KEY':'','SCHOOL_SYSTEM':'RB1','SYSTEM_NAME':'other'},
              {'SYSTEM_DET_KEY':'A','SCHOOL_SYSTEM':'other','SYSTEM_NAME':'學士班'}]
        self.assertEqual(o.lookup_system('RB1','學士班',rows),'A')
        with self.assertRaises(AssertionError):o.lookup_system('RB1','missing',rows)

    def test_lookup_sorts_unsorted_rows_and_does_not_skip_blank_name_key(self):
        rows=[{'SYSTEM_DET_KEY':'B','SCHOOL_SYSTEM':'RB1','SYSTEM_NAME':'學士班'},
              {'SYSTEM_DET_KEY':'A','SCHOOL_SYSTEM':'RB1','SYSTEM_NAME':'學士班'}]
        self.assertEqual(o.lookup_system('RB1','學士班',rows),'A')
        self.assertEqual(o.lookup_system('','學士班',rows),'A')
        rows.append({'SYSTEM_DET_KEY':'','SCHOOL_SYSTEM':'other','SYSTEM_NAME':'學士班'})
        with self.assertRaises(AssertionError):o.lookup_system('','學士班',rows)

    def test_master_uses_sorted_top_key(self):
        headers=['學年度','學校代碼','學制名稱','學生在學情況','參與競賽獲獎人次','學生論文出版及展演活動-篇數(場數)','學生論文出版及展演活動-人次','在學學生出席國際會議人次']
        cells=['113','0001','學士班','在學學生','0','0','0','0']
        systems=[{'SYSTEM_DET_KEY':'S','SCHOOL_SYSTEM':'','SYSTEM_NAME':'學士班'}]
        masters=[{'YEAR':113,'SEMESTER':2,'ACTIVE':'Y','RPT_MST_KEY':k} for k in ['B','A']]
        result,_=o.expected_plan_rows('participation','hedb',[cells],{'0001':'U'},headers,systems,masters)
        self.assertEqual(result[0]['reportMasterKey'],'A')

    def legacy_fixture(self):
        facts=o.read_json(path.with_name('before-text-loss-facts.json'))
        snapshot=[facts['actualCodepage'],[{'original':x['sourcePlanValue'],'encoded':x['actualSqlValue']} for x in facts['beforeObservedConversions']]]
        return facts,snapshot

    def test_legacy_policy_rejects_extra_mapping_wrong_codepage_and_duplicate(self):
        facts,snapshot=self.legacy_fixture();o.legacy_text_policy(snapshot,facts)
        for change in ['extra','codepage','duplicate']:
            altered=copy.deepcopy(snapshot)
            if change=='extra':altered[1].append({'original':'normal name','encoded':'corrupted'})
            elif change=='codepage':altered[0][0]['codepage']=1252
            else:altered[1].append(altered[1][0])
            with self.subTest(change=change),self.assertRaises(AssertionError):o.legacy_text_policy(altered,facts)

    def test_legacy_conversion_is_scoped_to_exact_column_and_value(self):
        facts,snapshot=self.legacy_fixture();policy=o.legacy_text_policy(snapshot,facts)
        before,_=self.plans();before['degreeChineseName']='管理學學士';before['departmentName']='管理學學士'
        row=o.sql_expected(before,'college',0,policy)
        self.assertEqual(row['DEGREE_CHINESE_NAME'],'管理學學士')
        self.assertEqual(row['DEPARTMENT_NAME'],'管理學學士')

    def test_legacy_policy_rejects_exception_count_drift(self):
        facts,_=self.legacy_fixture();before,_=self.plans();plans=[]
        fields={'DEPARTMENT_NAME':'departmentName','DEGREE_CHINESE_NAME':'degreeChineseName','DEGREE_ENGLISH_NAME':'degreeEnglishName'}
        for x in facts['beforeObservedConversions']:
            for _ in range(x['rows']):
                plan=dict(before,departmentName='normal',degreeChineseName='normal',degreeEnglishName='normal')
                plan[fields[x['column']]]=x['sourcePlanValue'];plans.append(plan)
        o.validate_legacy_counts(plans,facts)
        with self.assertRaises(AssertionError):o.validate_legacy_counts(plans+plans[:1],facts)

    def test_source_manifest_pins_reject_hash_sheet_range_header_transform_drift(self):
        canonical=o.read_json(path.with_name('source-manifests.json'))[0]
        portable=dict(canonical,sourcePath='/portable/raw.xlsx',outputPath='/portable/normalized.xlsx',generatedUtc='later')
        o.validate_manifest_pin(portable,canonical)
        for field,value in [('sourceSha256','0'*64),('outputSha256','0'*64),('sourceSheet','wrong'),('sourceDataStartRow',3),('headers',['wrong']),('appliedDataRowTransforms',['skipBlankSpacerRows']),('dataChecksum','0'*64)]:
            mutated=dict(portable);mutated[field]=value
            with self.subTest(field=field),self.assertRaises(AssertionError):o.validate_manifest_pin(mutated,canonical)

if __name__=='__main__':unittest.main()
