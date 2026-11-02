"""Acceptance oracle rejects loss, duplication and equal-sum field swaps."""
from copy import deepcopy
from pathlib import Path
import importlib.util
import pytest
from openpyxl import Workbook
SPEC=importlib.util.spec_from_file_location('school2_oracle',Path(__file__).resolve().parents[2]/'tools/acceptance/school_compulsory_course_credits_acceptance.py')
oracle=importlib.util.module_from_spec(SPEC);SPEC.loader.exec_module(oracle)
@pytest.mark.parametrize('mutation',['drop','duplicate','equal-sum-swap'])
def test_original_excel_oracle_rejects_loss_and_equal_sum_mutations(tmp_path,mutation):
 source=tmp_path/'高教-original.xlsx';book=Workbook();sheet=book.active
 sheet.append(['學年度','學期','學校代碼','學院名稱','學系代碼','學系名稱','學制代碼','專業必修學分數','專業選修學分數'])
 sheet.append(['113','1','0001','院','01','系一','B','1.25','2.5'])
 sheet.append(['113','1','0001','院','02','系二','B','3.75','4.5']);book.save(source)
 profile={'path':str(source),'sha256':oracle.sha(source),'rows':2}
 expected=oracle.oracle(profile,oracle.physical(profile),{'0001':'U'},{'code:B':'S'},{'113/1':'M'})
 actual=[dict(row,RPT_SEQ=i,COURSE_CREDITS_KEY='',TRX_DATE='2026/10/06 12:00:00') for i,row in enumerate(expected)]
 assert oracle.compare(actual,expected,0,True)['rows']==2
 actual=deepcopy(actual)
 if mutation=='drop':actual.pop()
 elif mutation=='duplicate':actual.append(deepcopy(actual[0]))
 else:actual[0]['COMPULSORY_CREDITS'],actual[1]['COMPULSORY_CREDITS']=actual[1]['COMPULSORY_CREDITS'],actual[0]['COMPULSORY_CREDITS']
 with pytest.raises(ValueError,match='Count differs|Field parity differs'):oracle.compare(actual,expected,0,True)
