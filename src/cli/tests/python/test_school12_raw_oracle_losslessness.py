"""Original workbook expected catches loss, duplicates, and equal-total field swaps."""
from pathlib import Path
from copy import deepcopy
import importlib.util
import pytest
from openpyxl import Workbook
p=Path(__file__).resolve().parents[2]/'docs/school/report-migration/tuition-and-miscellaneous-fees-exemption/physical-projection/reproduce/run_acceptance.py'
spec=importlib.util.spec_from_file_location('school12_oracle',p);oracle=importlib.util.module_from_spec(spec);spec.loader.exec_module(oracle)
@pytest.mark.parametrize('mutation',['drop','duplicate','equal-sum-swap'])
def test_original_projection_detects_loss_and_equal_sum_swap(tmp_path,mutation):
 source=tmp_path/'source.xlsx';w=Workbook();s=w.active;s.title='工作表2';s.append(['學年度','學期','學校代碼','名稱',*oracle.KIND_HEADERS]);s.append([113,1,'1195','原校',1,2,3,4,5]);s.append([113,2,'1085','新校',11,12,13,14,15]);w.save(source);w.close()
 expected=oracle.project(dict(sourcePath=str(source),sourceRows=2,dataSource='HEDB'),{'1195':'U1195','1085':'U1085'})
 assert len(expected)==10 and expected[0]['universityKey']=='U1195' and expected[5]['universityKey']=='U1085'
 actual=deepcopy(expected);oracle.verify_original_projection(actual,expected)
 if mutation=='drop':actual.pop()
 elif mutation=='duplicate':actual.append(deepcopy(actual[0]))
 else:actual[0]['count'],actual[1]['count']=actual[1]['count'],actual[0]['count']
 with pytest.raises(ValueError,match='Count differs|Field parity differs'):oracle.verify_original_projection(actual,expected)
