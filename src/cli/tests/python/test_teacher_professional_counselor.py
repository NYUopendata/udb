import importlib.util
import json
import sys
from pathlib import Path
import pytest

ROOT = Path(__file__).resolve().parents[2]
sys.path.insert(0, str(ROOT / 'tools/excel'))
from workbook_normalization import _openxml
from workbook_normalization.orchestrator import main
spec = importlib.util.spec_from_file_location('teacher81_verification', ROOT / 'tools/acceptance/verify_teacher_professional_counselor.py')
verifier = importlib.util.module_from_spec(spec)
spec.loader.exec_module(verifier)


@pytest.mark.parametrize('ident', ['HE-T04', 'TV-28'])
def test_configs_use_shared_mapping_and_keep_equivalent_count(tmp_path, capsys, ident):
    cfg = json.loads((ROOT / f'config/current-source/1151103/{ident}.json').read_text())
    mapping = cfg['mappings'][0]
    mapping['fileNamePattern'] = '.*'
    source = tmp_path / 'original.xlsx'
    rows = mapping['sourceHeaders'] + [['115', '0001', '甲校', '8', '3'], ['115', '0002', '乙校', '2', 'NULL']]
    _openxml.write_single_sheet_xlsx(source, mapping['sheetName'], rows)
    config = tmp_path / 'config.json'
    config.write_text(json.dumps(cfg, ensure_ascii=False))
    assert main(['--source', str(source), '--config', str(config), '--out', str(tmp_path / 'out'), '--require-input-contract']) == 0
    result = json.loads(capsys.readouterr().out)['succeeded'][0]
    manifest = json.loads(Path(result['manifestPath']).read_text())
    report = json.loads(Path(result['validationReportPath']).read_text())
    assert manifest['dataRowCount'] == 2
    assert report['normalizedDataRows'][0]['outputValues'][-1] == '3'
    assert report['normalizedDataRows'][1]['outputValues'][-1] == ''
    assert report['sourceDataRows'][1]['sourceValues'][-1] == 'NULL'


def test_verifier_detects_swapped_schools_even_if_totals_match():
    expected = [{'YEAR': 115, 'UNIVERSITY_ID': '0001', 'FULL_TIME_COUNT': 8, 'PART_TIME_EQUIVALENT_COUNT': 3},
                {'YEAR': 115, 'UNIVERSITY_ID': '0002', 'FULL_TIME_COUNT': 2, 'PART_TIME_EQUIVALENT_COUNT': 1}]
    wrong = [dict(expected[0], UNIVERSITY_ID='0002'), dict(expected[1], UNIVERSITY_ID='0001')]
    assert not verifier.compare(expected, wrong)['matched']
    assert not verifier.compare(expected, expected + [expected[0]])['matched']
    assert verifier.compare(expected, expected)['matched']
