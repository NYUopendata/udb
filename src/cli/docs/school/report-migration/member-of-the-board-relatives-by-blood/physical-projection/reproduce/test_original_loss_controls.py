"""Mutation controls for ordered original-derived final-row comparison."""
import copy,importlib.util
from pathlib import Path
import pytest
spec=importlib.util.spec_from_file_location('accept',Path(__file__).with_name('run_acceptance.py'));m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
ROOT=m.ROOT
SOURCE='/home/cys/external/plan-work/匯入資料/11310/資訊公開/教育部/高教司/校16.私立學校董事會成員三親等於學校之任職情形-以「校」統計.xlsx'
@pytest.mark.parametrize('mode',['drop','duplicate','same-total-swap'])
def test_original_oracle_rejects_loss_duplication_and_equal_total_permutation(mode):
 original=m.rows(SOURCE);refs={r['學校代碼'].zfill(4):'U'+r['學校代碼'] for r in original};expected=m.project(dict(sourcePath=SOURCE,profile='hedb',dataSource='HEDB'),refs);actual=copy.deepcopy(expected)
 if mode=='drop':actual.pop()
 elif mode=='duplicate':actual.append(copy.deepcopy(actual[-1]))
 else:
  pair=next((i,j)for i in range(len(actual))for j in range(i+1,len(actual))if actual[i]['count']!=actual[j]['count']);i,j=pair;actual[i]['count'],actual[j]['count']=actual[j]['count'],actual[i]['count'];assert len(actual)==len(expected);assert sorted(x['count']for x in actual)==sorted(x['count']for x in expected)
 with pytest.raises(AssertionError):m.verify_original_projection(actual,expected)
