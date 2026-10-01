import copy
import importlib.util
from pathlib import Path
from decimal import Decimal
import unittest
p=Path(__file__).resolve().parents[2]/'docs/student/report-migration/stage-role-audit-2026-10-01/foreign/verify-acceptance.py'
s=importlib.util.spec_from_file_location('foreign_role_oracle',p);oracle=importlib.util.module_from_spec(s);s.loader.exec_module(oracle)
class ForeignRoleAcceptanceOracleTests(unittest.TestCase):
    def test_fixed_source_signed_count_boundaries_and_optional_missing(self):
        for raw,expected in [('0',0),('-3',-3),('2147483647',2147483647),('-2147483648',-2147483648),('1,000',1000),('',None),('-',None),('--',None)]:self.assertEqual(oracle.count(raw),expected)
        for raw in ['2147483648','-2147483649','1e3','１２','2.5']:
            with self.assertRaises(AssertionError):oracle.count(raw)
    def test_signed_percent_round2_and_target_capacity(self):
        for raw,expected in [('1.235','1.24'),('-1.235','-1.24'),('7.0000000000000007E-2','0.07'),('120.235%','120.24'),('99999999.994','99999999.99'),('-99999999.994','-99999999.99')]:self.assertEqual(oracle.round2(raw),Decimal(expected))
        for raw in ['99999999.995','-99999999.995']:
            with self.assertRaises(AssertionError):oracle.round2(raw)
    def test_exact_envelope_provider_mode_paths_and_sideeffects(self):
        path=Path('/tmp/foreign-oracle-test.json');a=dict(schema='ipweb.student.stat-foreign-student-statistics.persistence-artifact.v1',persistence=dict(provider='json',tableName='STAT_FOREIGN_STUDENT_STATISTICS',preparedRowCount=1,committedRowCount=1,artifactPath=str(path),hasDatabaseSideEffects=False),writePlan=dict(tableName='STAT_FOREIGN_STUDENT_STATISTICS',dryRun=True,universityResolutionMode='Dapper',rows=[]));oracle.verify_envelope(a,1,path)
        for field in ['schema','provider','count','path','sideeffects','mode','dryRun','extra']:
            bad=copy.deepcopy(a)
            if field=='schema':bad['schema']='bad'
            elif field=='provider':bad['persistence']['provider']='mssql'
            elif field=='count':bad['persistence']['preparedRowCount']=2
            elif field=='path':bad['persistence']['artifactPath']='/tmp/other.json'
            elif field=='sideeffects':bad['persistence']['hasDatabaseSideEffects']=True
            elif field=='mode':bad['writePlan']['universityResolutionMode']='Legacy'
            elif field=='dryRun':bad['writePlan']['dryRun']=False
            else:bad['extra']=0
            with self.assertRaises(AssertionError):oracle.verify_envelope(bad,1,path)
    def test_all25_database_fields_and_column_set_are_required(self):
        planned={field:0 for field in oracle.COLUMNS.values() if field};planned.update(count=-3,foreignPercent=Decimal('1.24'),grade='191',dataType='NATION');row={column:planned.get(field) for column,field in oracle.COLUMNS.items()};row.update(RPT_SEQ=7,FOREIGN_STUDENT_KEY='000000000008',TRX_DATE='2026/10/02 01:02:03');oracle.verify_db_row(row,planned,7)
        for column in oracle.COLUMNS:
            bad=copy.deepcopy(row);bad[column]='BAD'
            with self.assertRaises(AssertionError):oracle.verify_db_row(bad,planned,7)
        for action in ['missing','extra','order']:
            bad=copy.deepcopy(row)
            if action=='missing':del bad['COUNT']
            elif action=='extra':bad['extra']=0
            else:bad=dict(reversed(list(bad.items())))
            with self.assertRaises(AssertionError):oracle.verify_db_row(bad,planned,7)
    def test_fixed_manifest_pin_not_self_rehash_and_probe_is_mandatory(self):
        pin=dict(sourceSha256='PIN',dataChecksum='MATRIX',sourcePath='raw',outputPath='normalized',generatedUtc='before');portable=dict(pin,sourcePath='other',outputPath='elsewhere',generatedUtc='after');oracle.validate_manifest_pin(portable,pin)
        with self.assertRaises(AssertionError):oracle.validate_manifest_pin(dict(portable,sourceSha256='REHASH'),pin)
        schema=[dict(name='COUNT',sql_type='int',max_length=4,is_nullable=True,precision=10,scale=0)];probe=dict(columns=[dict(name='COUNT',clrType='Int32',nullable=True)],model=[dict(name='COUNT',clrType='Int32',nullable=True)]);oracle.validate_schema(schema,schema,probe)
        with self.assertRaises(AssertionError):oracle.validate_schema(schema,schema,dict(columns=[],model=[]))
        bad=copy.deepcopy(probe);bad['model'][0]['nullable']=False
        with self.assertRaises(AssertionError):oracle.validate_schema(schema,schema,bad)
if __name__=='__main__':unittest.main()
