"""Mutation controls for ordered original-derived final-row comparison."""
import copy,importlib.util
from pathlib import Path
import pytest
spec=importlib.util.spec_from_file_location('accept',Path(__file__).with_name('run_acceptance.py'));m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
ROOT=m.ROOT
SOURCE='/home/cys/external/plan-work/匯入資料/11410/資訊公開/高教/第三次/校務類/114-高教校13.私立學校董事、監察人名單及其任期資訊.xlsx'
@pytest.mark.parametrize('mode',['drop','duplicate','same-total-swap'])
def test_original_oracle_rejects_loss_duplication_and_equal_total_permutation(mode):
 original=m.rows(SOURCE);refs={r['學校代碼'].zfill(4):'U'+r['學校代碼'] for r in original};expected=m.project(dict(sourcePath=SOURCE,profile='hedb',dataSource='HEDB'),refs);actual=copy.deepcopy(expected)
 if mode=='drop':actual.pop()
 elif mode=='duplicate':actual.append(copy.deepcopy(actual[-1]))
 else:
  pair=next((i,j)for i in range(len(actual))for j in range(i+1,len(actual))if actual[i]['name']!=actual[j]['name']);i,j=pair;actual[i]['name'],actual[j]['name']=actual[j]['name'],actual[i]['name'];assert len(actual)==len(expected);assert sorted(x['name']for x in actual)==sorted(x['name']for x in expected)
 with pytest.raises(AssertionError):m.verify_original_projection(actual,expected)
