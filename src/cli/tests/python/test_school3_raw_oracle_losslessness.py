"""Original workbook oracle must detect loss and equal-sum value swaps."""
from copy import deepcopy
from pathlib import Path
import importlib.util
import pytest
from openpyxl import Workbook

SPEC = importlib.util.spec_from_file_location('school3_oracle', Path(__file__).resolve().parents[2] / 'tools/acceptance/school_graduate_credit_structure_acceptance.py')
oracle = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(oracle)

@pytest.mark.parametrize('mutation', ['drop', 'duplicate', 'equal-sum-swap'])
def test_original_excel_oracle_rejects_loss_and_equal_sum_mutations(tmp_path, mutation):
    source = tmp_path / '高教-original.xlsx'
    book = Workbook()
    sheet = book.active
    sheet.append(['學年度', '學校代碼', '學院名稱', '學系代碼(舊制統計處)', '學系代碼(新制統計處代碼)', '學系名稱', '學制代碼', '畢業專業學分數必修', '畢業總學分數'])
    sheet.append(['114', '0001', '院', '01', '011', '系一', 'B', '1.25', '10'])
    sheet.append(['114', '0001', '院', '02', '012', '系二', 'B', '3.75', '20'])
    book.save(source)
    profile = dict(path=str(source), sha256=oracle.sha(source), rows=2, area_allocation=2)
    expected = oracle.oracle(profile, oracle.physical(profile), {'0001': 'U'}, {'code:B': 'S'})
    actual = [dict(row, RPT_SEQ=i, CREDIT_STRUCTURE_KEY='', AREA_ID='', TRX_DATE='2026/10/06 12:00:00') for i, row in enumerate(expected)]
    assert oracle.compare(actual, expected, 0, 2, True)['rows'] == 4
    actual = deepcopy(actual)
    if mutation == 'drop':
        actual.pop()
    elif mutation == 'duplicate':
        actual.append(deepcopy(actual[0]))
    else:
        actual[0]['CREDITS'], actual[2]['CREDITS'] = actual[2]['CREDITS'], actual[0]['CREDITS']
    with pytest.raises(ValueError, match='Count differs|Field parity differs'):
        oracle.compare(actual, expected, 0, 2, True)
