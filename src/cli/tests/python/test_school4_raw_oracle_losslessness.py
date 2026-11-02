"""Original workbook oracle must detect loss and equal-sum value swaps."""
from copy import deepcopy
from pathlib import Path
import importlib.util
import pytest
from openpyxl import Workbook

SPEC = importlib.util.spec_from_file_location('school4_oracle', Path(__file__).resolve().parents[2] / 'tools/acceptance/school_moe_lecture_info_acceptance.py')
oracle = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(oracle)

@pytest.mark.parametrize('mutation', ['drop', 'duplicate', 'equal-sum-swap'])
def test_original_excel_oracle_rejects_loss_and_equal_sum_mutations(tmp_path, mutation):
    source = tmp_path / '高教-original.xlsx'
    book = Workbook()
    sheet = book.active
    sheet.append(['學年度','學期','學校統計處代碼','學校名稱','學制班別','科目類別','必選修','每學期課程開課數','上課人數達100至199人','上課人數達200人以上'])
    sheet.append(['114','1','0001','校一','學士班(日間)','專業科目','必修','10','2','1'])
    sheet.append(['114','1','0002','校二','學士班(日間)','專業科目','選修','20','3','2'])
    book.save(source)
    profile = dict(path=str(source), sha256=oracle.sha(source), row_count=2)
    expected = oracle.oracle(profile, oracle.physical(profile), {'0001':'U1','0002':'U2'}, {'0001','0002'}, {('114','1'):'P'})
    actual = [dict(row,RPT_SEQ=i,LECTURE_INFO_KEY='',TRX_DATE='2026/10/06 12:00:00') for i,row in enumerate(expected)]
    assert oracle.compare(actual, expected, 0, True)['rows'] == 2
    actual = deepcopy(actual)
    if mutation == 'drop':
        actual.pop()
    elif mutation == 'duplicate':
        actual.append(deepcopy(actual[0]))
    else:
        actual[0]['EACH_SEMESTER_COUNT'], actual[1]['EACH_SEMESTER_COUNT'] = actual[1]['EACH_SEMESTER_COUNT'], actual[0]['EACH_SEMESTER_COUNT']
    with pytest.raises(ValueError, match='Count differs|Field parity differs'):
        oracle.compare(actual, expected, 0, True)
