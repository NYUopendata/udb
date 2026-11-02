"""Mutation checks invoke the same original-Excel verifier as real acceptance."""
from pathlib import Path
import json,copy
import pytest
from openpyxl import load_workbook
from original_oracle import verify_source
ROOT=Path(__file__).resolve().parents[8]
@pytest.mark.parametrize('mutation',['drop-row','duplicate-row','same-sum-swap'])
def test_original_excel_detects_loss_or_misassignment(tmp_path,mutation):
 profiles=json.loads((ROOT/'src/cli/.local/school17-normalization/normalized-final/profiles.json').read_text());p=next(p for p in profiles if p['profile']=='higher_113_2');m=json.loads(Path(p['manifestPath']).read_text());m['profile']=p['profile'];verify_source(m)
 b=load_workbook(m['outputPath']);s=b[m['outputSheet']]
 if mutation=='drop-row':s.delete_rows(2)
 if mutation=='duplicate-row':s.append([c.value for c in s[2]])
 if mutation=='same-sum-swap':
  assert s['D2'].value!=s['D3'].value
  s['D2'].value,s['D3'].value=s['D3'].value,s['D2'].value
 out=tmp_path/'mutated.xlsx';b.save(out);b.close();m['outputPath']=str(out)
 with pytest.raises(AssertionError):verify_source(m)
