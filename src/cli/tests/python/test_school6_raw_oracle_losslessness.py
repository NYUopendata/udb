"""Original workbook oracle must detect loss and equal-sum value swaps."""
from copy import deepcopy
from pathlib import Path
import importlib.util
import pytest
from openpyxl import Workbook

SPEC = importlib.util.spec_from_file_location('school6_oracle', Path(__file__).resolve().parents[2] / 'tools/acceptance/school_stat_university_libeary_avg_fee_acceptance.py')
oracle = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(oracle)

@pytest.mark.parametrize('mutation', ['drop', 'duplicate', 'equal-sum-swap'])
def test_original_excel_oracle_rejects_loss_and_equal_sum_mutations(tmp_path, mutation):
    source = tmp_path / '高教-original.xlsx'
    book = Workbook()
    sheet = book.active
    sheet.append(['學年度','學校代碼',*[f'{y}學年度{suffix}' for y in (110,111,112) for suffix in ('購買圖書經費','學生數','每生平均圖書經費')],'近3學年度圖書經費之平均'])
    sheet.append(['114','0001',*[str(n) for n in range(1,11)]])
    sheet.append(['114','0002',*[str(n) for n in range(101,111)]])
    book.save(source)
    profile = dict(path=str(source), sha256=oracle.sha(source), row_count=2)
    expected = oracle.oracle(profile, oracle.physical(profile), {'0001':'U1','0002':'U2'})
    actual = [dict(row,RPT_SEQ=i,LIBEARY_AVG_FEE_KEY='',TRX_DATE='2026/10/06 12:00:00') for i,row in enumerate(expected)]
    assert oracle.compare(actual, expected, 0, True)['rows'] == 2
    actual = deepcopy(actual)
    if mutation == 'drop':
        actual.pop()
    elif mutation == 'duplicate':
        actual.append(deepcopy(actual[0]))
    else:
        actual[0]['CURRENT_BOOK_FEE'], actual[1]['CURRENT_BOOK_FEE'] = actual[1]['CURRENT_BOOK_FEE'], actual[0]['CURRENT_BOOK_FEE']
    with pytest.raises(ValueError, match='Count differs|Field parity differs'):
        oracle.compare(actual, expected, 0, True)
