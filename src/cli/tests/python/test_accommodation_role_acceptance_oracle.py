import copy
import importlib.util
from pathlib import Path
import unittest
p=Path(__file__).resolve().parents[2]/'docs/student/report-migration/stage-role-audit-2026-10-01/accommodation/verify-acceptance.py'
spec=importlib.util.spec_from_file_location('accommodation_role_oracle',p);oracle=importlib.util.module_from_spec(spec);spec.loader.exec_module(oracle)
class AccommodationRoleAcceptanceOracleTests(unittest.TestCase):
    def test_original_fixed_source_numeric_grammar_signed_capacity_and_exact_decimal_max(self):
        for raw,expected in [('',0),('bad',0),('1,000',1000),('1.0',1),('1e3',0),('2147483648',0),('-2147483649',0),('１２',0),('-2147483648',-2147483648),('+2147483647',2147483647),('(3)',-3)]:
            self.assertEqual(oracle.legacy_int(raw),expected)
        for raw,expected in [('1.23445','1.2345'),('-1.23445','-1.2345'),('66.7%','0'),('1e3','0')]:
            self.assertEqual(oracle.round4(oracle.legacy_decimal(raw)),oracle.Decimal(expected))
        limit='79228162514264337593543950335'
        self.assertEqual(oracle.legacy_decimal(limit),oracle.Decimal(limit))
        self.assertEqual(oracle.legacy_decimal('('+limit+')'),oracle.Decimal(limit).copy_negate())
        self.assertEqual(oracle.legacy_decimal('79228162514264337593543950336'),0)
    def test_dotnet_precision_rounding_and_int_fraction_tail_are_independent(self):
        for raw,expected in [('1.00000000000000000000000000001','1'),('1.23456789012345678901234567895','1.2345678901234567890123456790'),('0.00000000000000000000000000005','0'),('0.00000000000000000000000000015','0.0000000000000000000000000002'),('79228162514264337593543950335.1','79228162514264337593543950335'),('79228162514264337593543950335.5','0')]:
            self.assertEqual(oracle.legacy_decimal(raw),oracle.Decimal(expected))
        self.assertEqual(oracle.legacy_int('2147483647.0000'),2147483647)
        self.assertEqual(oracle.legacy_int('2147483647.0000000000000000000001'),0)
        self.assertEqual(oracle.legacy_int('1.00000000000000000000000000001'),0)
    def test_plan_all_fields_and_envelope_are_mandatory(self):
        planned=[dict(numberOfApplicants=-3,residencePercent=oracle.Decimal('1.2345'),countyId='')]
        artifact=dict(schema='ipweb.student.stat-accommodation-status.persistence-artifact.v1',persistence=dict(provider='json',preparedRowCount=1,committedRowCount=1,hasDatabaseSideEffects=False,artifactPath='test-plan.json'),writePlan=dict(tableName='STAT_ACCOMMODATION_STATUS',dryRun=True,rows=planned))
        oracle.verify_plan(artifact,planned)
        for change in ['numberOfApplicants','residencePercent','extra','table','dryRun','sideEffects','schema','provider','preparedRowCount','committedRowCount']:
            bad=copy.deepcopy(artifact)
            if change in planned[0]:bad['writePlan']['rows'][0][change]+=1
            elif change=='extra':bad['writePlan']['rows'][0]['unexpected']=0
            elif change=='table':bad['writePlan']['tableName']='OTHER'
            elif change=='dryRun':bad['writePlan']['dryRun']=False
            elif change=='sideEffects':bad['persistence']['hasDatabaseSideEffects']=True
            elif change=='schema':bad['schema']='incorrect'
            elif change=='provider':bad['persistence']['provider']='mssql'
            else:bad['persistence'][change]=2
            with self.assertRaises(AssertionError):oracle.verify_plan(bad,planned)
    def test_all_database_fields_audit_and_column_order_are_required(self):
        plan=dict(rptSeq=0,temporaryKey='AC0000000001',serialKey=1,dataSource='STAT',reportMasterKey='M',universityKey='U',countyId='',grade='N',numberOfApplicants=-3,ownersResidenceMale=2,ownersResidenceFemale=3,rentResidenceMale=4,rentResidenceFemale=5,outsideResidenceMale=6,outsideResidenceFemale=7,residencePercent=oracle.Decimal('1.2345'),haveData='Y',active='N',transactionUserKey='Robot',transactionUserSerialKey=1)
        planned=[copy.deepcopy(plan) for _ in range(329)]
        rows=[]
        for index in range(658):
            row={k:plan.get(v) for k,v in oracle.COLUMNS.items()};row.update(RPT_SEQ=index,ACCOMMODATION_KEY=f'{index+1:012X}',TRX_DATE='2026/10/02 01:02:03');rows.append(row)
        oracle.verify_db(rows,planned)
        for column in oracle.COLUMNS:
            bad=copy.deepcopy(rows);bad[10][column]='BROKEN'
            with self.assertRaises(AssertionError):oracle.verify_db(bad,planned)
        bad=copy.deepcopy(rows);del bad[10]['RESIDENCE_PERCENT']
        with self.assertRaises(AssertionError):oracle.verify_db(bad,planned)
        bad=copy.deepcopy(rows);bad[10]['extra']=0
        with self.assertRaises(AssertionError):oracle.verify_db(bad,planned)
    def test_rehashed_manifest_does_not_override_fixed_source_pin(self):
        pin=dict(sourceSha256='FIXED',dataChecksum='FIXED_MATRIX',sourcePath='raw',outputPath='normalized',generatedUtc='before')
        changed=dict(pin,sourcePath='elsewhere',outputPath='other',generatedUtc='after');oracle.validate_manifest_pin(changed,pin)
        for field in ['sourceSha256','dataChecksum']:
            bad=dict(changed);bad[field]='REHASHED'
            with self.assertRaises(AssertionError):oracle.validate_manifest_pin(bad,pin)
    def test_schema_probe_is_required_and_nullable_must_match(self):
        ddl=[dict(name='OUTSIDE_RESIDENCE_MALE',sql_type='int',max_length=4,is_nullable=True,precision=10,scale=0)]
        probe=dict(columns=[dict(name='OUTSIDE_RESIDENCE_MALE',clrType='Int32',nullable=True)],model=[dict(name='OUTSIDE_RESIDENCE_MALE',clrType='Int32',nullable=True)])
        oracle.validate_schema(ddl,ddl,probe)
        bad=copy.deepcopy(probe);bad['model'][0]['nullable']=False
        with self.assertRaises(AssertionError):oracle.validate_schema(ddl,ddl,bad)
        with self.assertRaises(AssertionError):oracle.validate_schema(ddl,ddl,dict(columns=[],model=[]))
if __name__=='__main__':unittest.main()
