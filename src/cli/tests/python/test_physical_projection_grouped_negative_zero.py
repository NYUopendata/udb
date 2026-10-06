"""Existing grouped negative-zero matches measured NPOI2.7 zh-TW display."""
from test_physical_projection_grouped_int32 import fixture,result

def test_negative_zero_keeps_grouped_legacy_sign_and_raw_value(tmp_path):
 m,rows=result(*fixture(tmp_path,'-0'));assert rows[1][3]=='-0';cell=m['sourceRowLedger'][0]['sourceCells'][1];assert cell['rawValue']=='-0' and cell['value']=='-0';assert int(rows[1][3])==0
