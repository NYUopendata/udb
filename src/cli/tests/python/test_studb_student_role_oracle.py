import copy
import importlib.util
from pathlib import Path
import unittest
p=Path(__file__).resolve().parents[2]/'docs/student/report-migration/stage-role-audit-2026-10-01/studb-student/verify-acceptance.py'
s=importlib.util.spec_from_file_location('studb_student_role_oracle',p);oracle=importlib.util.module_from_spec(s);s.loader.exec_module(oracle)
class StudbStudentRoleOracleTests(unittest.TestCase):
    def test_signed_int32_fixed_source_boundaries(self):
        for raw,wanted in [('-2147483648',-(2**31)),('2147483647',2**31-1),('+3',3),(' -3 ',-3)]:self.assertEqual(oracle.count(raw),wanted)
        self.assertEqual(oracle.count(''),0)
        for raw in ['2147483648','-2147483649','1,000','1e3','2.5','１２']:
            with self.assertRaises(AssertionError):oracle.count(raw)
    def test_artifact_identity_and_envelope_cannot_drift(self):
        path=Path('/tmp/student-test.json');artifact=dict(schema='ipweb.student.studb-student-statistics.persistence-artifact.v1',persistence=dict(provider='json',preparedRowCount=1,committedRowCount=1,hasDatabaseSideEffects=False,artifactPath=str(path)),writePlan=dict(tableName='STUDB_STUDENT_STATISTICS',dryRun=True,rows=[]));oracle.envelope(artifact,1,path)
        for field in ['schema','count','provider','path','effects','table','dry','extra']:
            bad=copy.deepcopy(artifact)
            if field=='schema':bad['schema']='ipweb.student.stat-accommodation-status.persistence-artifact.v1'
            elif field=='count':bad['persistence']['preparedRowCount']=2
            elif field=='provider':bad['persistence']['provider']='mssql'
            elif field=='path':bad['persistence']['artifactPath']='/tmp/other.json'
            elif field=='effects':bad['persistence']['hasDatabaseSideEffects']=True
            elif field=='table':bad['writePlan']['tableName']='BAD'
            elif field=='dry':bad['writePlan']['dryRun']=False
            else:bad['extra']=True
            with self.assertRaises(AssertionError):oracle.envelope(bad,1,path)
    def test_all13_database_fields_and_full_column_set(self):
        planned={field:1 for field in oracle.COLUMNS.values() if field};planned.update(educationSystemId='D',year=114);row={column:planned.get(field) for column,field in oracle.COLUMNS.items()};row.update(RPT_SEQ=17,STUDB_STUDENT_KEY='000000000012',TRX_DATE='2026/10/02 00:00:00');oracle.db_row(row,planned,17)
        for column in oracle.COLUMNS:
            bad=copy.deepcopy(row);bad[column]='BAD'
            with self.assertRaises(AssertionError):oracle.db_row(bad,planned,17)
        for operation in ['extra','missing','order']:
            bad=copy.deepcopy(row)
            if operation=='extra':bad['STATUS']='DropOut'
            elif operation=='missing':del bad['COUNT']
            else:bad=dict(reversed(list(bad.items())))
            with self.assertRaises(AssertionError):oracle.db_row(bad,planned,17)
    def test_pins_are_not_self_rehash_and_model_probe_is_mandatory(self):
        pin=dict(sourcePath='raw',outputPath='norm',generatedUtc='time',sourceSha256='PIN');oracle.validate_manifest_pin(dict(pin,sourcePath='else',outputPath='other',generatedUtc='later'),pin)
        with self.assertRaises(AssertionError):oracle.validate_manifest_pin(dict(pin,sourceSha256='SELF_REHASH'),pin)
        schema=[dict(name='YEAR',sql_type='int',max_length=4,is_nullable=False,precision=10,scale=0)];probe=dict(columns=[dict(name='YEAR',clrType='Int32',nullable=False)],model=[dict(name='YEAR',clrType='Int32',nullable=False)]);oracle.validate_schema(schema,schema,probe)
        with self.assertRaises(AssertionError):oracle.validate_schema(schema,schema,dict(columns=[],model=[]))
if __name__=='__main__':unittest.main()
