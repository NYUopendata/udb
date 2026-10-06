"""Direct OOXML expected detects loss, duplicate and equal-total value exchange."""
from copy import deepcopy
from pathlib import Path
import importlib.util
import pytest
from openpyxl import Workbook

SPEC=importlib.util.spec_from_file_location('school8_original_oracle',Path(__file__).resolve().parents[2]/'docs/student/report-migration/stage-role-audit-2026-10-01/accommodation/verify-acceptance.py')
oracle=importlib.util.module_from_spec(SPEC);SPEC.loader.exec_module(oracle)

@pytest.mark.parametrize('mutation',['drop','duplicate','equal-sum-swap'])
def test_original_excel_plan_oracle_rejects_loss(tmp_path,mutation):
    path=tmp_path/'original.xlsx';book=Workbook();sheet=book.active;sheet.title='校8 '
    for _ in range(5):sheet.append(['original header'])
    for school,value in [('0001',11),('0002',23)]:sheet.append([114,'公立','一般','校名','臺北市',value,7,3,4,11,5,6,15,7,8,66.7,school])
    book.save(path);book.close()
    source=oracle.worksheet(path,'校8 ',17)
    expected=oracle.project_rows([source[6],source[7]],'N',0,{'0001':'U1','0002':'U2'},{'臺北市':'C1'},'M1')
    artifact=dict(schema='ipweb.student.stat-accommodation-status.persistence-artifact.v1',persistence=dict(provider='json',preparedRowCount=2,committedRowCount=2,hasDatabaseSideEffects=False,artifactPath='fixture.json'),writePlan=dict(tableName='STAT_ACCOMMODATION_STATUS',dryRun=True,rows=deepcopy(expected)))
    oracle.verify_plan(artifact,expected)
    actual=artifact['writePlan']['rows']
    if mutation=='drop':actual.pop()
    elif mutation=='duplicate':actual.append(deepcopy(actual[0]))
    else:actual[0]['numberOfApplicants'],actual[1]['numberOfApplicants']=actual[1]['numberOfApplicants'],actual[0]['numberOfApplicants']
    with pytest.raises(AssertionError):oracle.verify_plan(artifact,expected)
