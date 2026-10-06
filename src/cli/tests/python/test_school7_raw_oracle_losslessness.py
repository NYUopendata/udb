"""Original workbook oracle must detect loss and equal-sum value swaps."""
from copy import deepcopy
from pathlib import Path
import importlib.util
import pytest
from openpyxl import Workbook

SPEC = importlib.util.spec_from_file_location('school7_oracle', Path(__file__).resolve().parents[2] / 'tools/acceptance/school_stat_university_area_of_land_acceptance.py')
oracle = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(oracle)

@pytest.mark.parametrize('mutation', ['drop', 'duplicate', 'equal-sum-swap'])
def test_original_excel_oracle_rejects_loss_and_equal_sum_mutations(tmp_path, mutation):
    source = tmp_path / '高教-original.xlsx'
    book = Workbook()
    sheet = book.active
    sheet.append(['學年度','學校代碼','縣市別',*oracle.ITEMS])
    sheet.append(['114','0001','01-臺北市',*[str(n) for n in range(1,7)]])
    sheet.append(['114','0002','01-臺北市',*[str(n) for n in range(101,107)]])
    book.save(source)
    profile = dict(path=str(source), sha256=oracle.sha(source), row_count=2)
    expected = oracle.oracle(profile, oracle.physical(profile), {'0001':'U1','0002':'U2'},{'臺北市':'C1'})
    actual = [dict(row,RPT_SEQ=i,LAND_KEY='',TRX_DATE='2026/10/06 12:00:00') for i,row in enumerate(expected)]
    assert oracle.compare(actual, expected, 0, True)['rows'] == 12
    actual = deepcopy(actual)
    if mutation == 'drop':
        actual.pop()
    elif mutation == 'duplicate':
        actual.append(deepcopy(actual[0]))
    else:
        actual[0]['AREA'], actual[6]['AREA'] = actual[6]['AREA'], actual[0]['AREA']
    with pytest.raises(ValueError, match='Count differs|Field parity differs'):
        oracle.compare(actual, expected, 0, True)
