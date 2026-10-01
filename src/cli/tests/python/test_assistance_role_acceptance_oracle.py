import copy
import importlib.util
from pathlib import Path
import unittest
p=Path(__file__).resolve().parents[2]/'docs/student/report-migration/stage-role-audit-2026-10-01/assistance/verify-acceptance.py'
spec=importlib.util.spec_from_file_location('assistance_role_oracle',p);oracle=importlib.util.module_from_spec(spec);spec.loader.exec_module(oracle)
class AssistanceRoleAcceptanceOracleTests(unittest.TestCase):
    def test_original_numeric_failure_is_per_cell_zero_and_signed_ascii_only(self):
        for raw,expected in [('',0),('bad',0),('1,000',0),('1.0',0),('1e3',0),('2147483648',0),('-2147483649',0),('１２',0),('-2147483648',-2147483648),('+2147483647',2147483647),(' -3 ',-3)]:
            self.assertEqual(oracle.legacy_int(raw),expected)
    def test_plan_all_fields_and_envelope_are_mandatory(self):
        planned=[dict(count=3,moeDollar=4,schoolDollar=5)]
        artifact=dict(schema='ipweb.student.sird-assistances-for-student.persistence-artifact.v1',persistence=dict(provider='json',preparedRowCount=1,committedRowCount=1,hasDatabaseSideEffects=False,artifactPath='test-plan.json'),writePlan=dict(tableName='SIRD_ASSISTANCES_FOR_STUDENT',dryRun=True,rows=planned))
        oracle.verify_plan(artifact,planned)
        for change in ['count','moeDollar','schoolDollar','extra','table','dryRun','sideEffects','schema','provider','preparedRowCount','committedRowCount']:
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
        plan=dict(rptSeq=0,temporaryKey='AS0000000001',serialKey=1,dataSource='TVEDB',reportMasterKey='M',universityKey='U',measuresKind='B',gender='Male',count=-3,moeDollar=200,schoolDollar=300,haveData='Y',active='N',transactionUserKey='Robot',transactionUserSerialKey=1)
        planned=[copy.deepcopy(plan) for _ in range(606)]
        rows=[]
        for index in range(1212):
            row={k:plan.get(v) for k,v in oracle.COLUMNS.items()};row.update(RPT_SEQ=index,ASSISTANCES_KEY=f'{index+1:012X}',TRX_DATE='2026/10/02 01:02:03');rows.append(row)
        oracle.verify_db(rows,planned)
        for column in oracle.COLUMNS:
            bad=copy.deepcopy(rows);bad[10][column]='BROKEN'
            with self.assertRaises(AssertionError):oracle.verify_db(bad,planned)
        bad=copy.deepcopy(rows);del bad[10]['COUNT']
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
        ddl=[dict(name='COUNT',sql_type='int',max_length=4,is_nullable=True,precision=10,scale=0)]
        probe=dict(columns=[dict(name='COUNT',clrType='Int32',nullable=True)],model=[dict(name='COUNT',clrType='Int32',nullable=True)])
        oracle.validate_schema(ddl,ddl,probe)
        bad=copy.deepcopy(probe);bad['model'][0]['nullable']=False
        with self.assertRaises(AssertionError):oracle.validate_schema(ddl,ddl,bad)
        with self.assertRaises(AssertionError):oracle.validate_schema(ddl,ddl,dict(columns=[],model=[]))
if __name__=='__main__':unittest.main()
