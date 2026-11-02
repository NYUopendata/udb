"""Direct original-cell grouping and sex expansion detect unchanged-total corruption."""
from pathlib import Path
from copy import deepcopy
import importlib.util
import pytest
from openpyxl import Workbook
p=Path(__file__).resolve().parents[2]/'docs/school/report-migration/sird-assistances-for-student/school11-normalization/reproduce/run_acceptance.py'
spec=importlib.util.spec_from_file_location('school11_oracle',p);oracle=importlib.util.module_from_spec(spec);spec.loader.exec_module(oracle)
@pytest.mark.parametrize('mutation',['drop','duplicate','equal-sum-swap'])
def test_original_projection_detects_loss_and_equal_sum_swap(tmp_path,mutation):
 headers=['學年度','學期','學校代碼','學校名稱','助學措施類別','補助人數(次)男','補助人數(次)女','教育部補助經費(A)男','教育部補助經費(A)女']
 source=tmp_path/'source.xlsx';w=Workbook();s=w.active;s.title='工作表1';s.append(headers)
 s.append([113,1,'0001','校1','B',11,12,100,101]);s.append([113,1,'0001','校1','B',2,3,4,5]);s.append([113,1,'0002','校2','B',23,24,200,201]);w.save(source);w.close()
 expected=oracle.project(dict(sourcePath=str(source),sourceSheet='工作表1',sourceHeaders=[headers],profile='higher-non-a',dataSource='HEDB'),{'0001':'U1','0002':'U2'})
 assert len(expected)==4 and expected[0]['count']==13 and expected[2]['count']==15
 actual=deepcopy(expected);oracle.verify_original_projection(actual,expected)
 if mutation=='drop':actual.pop()
 elif mutation=='duplicate':actual.append(deepcopy(actual[0]))
 else:actual[0]['count'],actual[1]['count']=actual[1]['count'],actual[0]['count']
 with pytest.raises(ValueError,match='Count differs|Field parity differs'):oracle.verify_original_projection(actual,expected)
