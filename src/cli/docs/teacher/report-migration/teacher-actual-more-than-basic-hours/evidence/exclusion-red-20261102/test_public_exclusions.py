"""Acceptance test of public CLI JSON; expected dispositions come from original XLSX."""
import json,os
from pathlib import Path
import pytest
from unicode_acceptance import LOCAL,expected_exclusions

@pytest.mark.parametrize('source',['tvedb','moe'])
def test_public_cli_preserves_complete_excluded_rows(source):
    phase=os.environ['TEACHER20_EXCLUSION_PHASE']
    folder=LOCAL/'runs'/(phase+'-'+source)
    response=json.loads((folder/'stdout.json').read_text())
    receipt=json.loads((folder/'receipt.json').read_text())
    assert receipt['processExit']==0
    assert receipt['target']=='json'
    assert receipt['before']['dataSha256']==receipt['after']['dataSha256']
    assert 'excludedRows' in response, 'Successful public CLI JSON must carry excludedRows, including an empty list'
    expected=expected_exclusions(source)
    assert response['excludedRows']==expected
    assert response['totals']['excluded']==len(expected)
    assert len(expected)==(4 if source=='tvedb' else 0)
