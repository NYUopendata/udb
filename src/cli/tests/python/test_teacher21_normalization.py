"""教21-1 source-specific contracts for the shared normalization entrypoint."""

import json
from pathlib import Path
import subprocess
import sys


ROOT = Path(__file__).resolve().parents[2]
DOC = ROOT / 'docs/teacher/report-migration/teacher-reducing-teaching-hours'
SOURCE = Path('/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部')
NORMALIZER = ROOT / 'tools/excel/normalize_excel.py'
sys.path.insert(0, str(ROOT / 'tools/excel'))
from workbook_normalization._openxml import read_sheet_matrix, read_workbook
HEADERS = json.loads((DOC / 'normalization-moe.json').read_text())['mappings'][0]['headers']


def run(tmp_path, source, mapping):
    process = subprocess.run([sys.executable, str(NORMALIZER), '--source', str(source),
                              '--config', str(DOC / mapping), '--out', str(tmp_path)],
                             capture_output=True, text=True, timeout=60)
    return process, json.loads(process.stdout)


def test_T21_PY_RED_01_tvedb_original_projects_15_columns_and_4208_rows(tmp_path):
    source = SOURCE / '技職司/原始資料/(1階)教19~教21(技職悅音)-回填.xlsx'
    process, result = run(tmp_path, source, 'normalization-tvedb.json')
    assert process.returncode == 0, result
    item = result['succeeded'][0]
    manifest = json.loads(Path(item['manifestPath']).read_text())
    report = json.loads(Path(item['validationReportPath']).read_text())
    output = Path(item['outputPath'])
    matrix = read_sheet_matrix(output, read_workbook(output)['教21-1'])
    assert manifest['dataRowCount'] == 4208
    assert matrix[0] == HEADERS
    assert matrix[1] == ['113', '下', '0022', '國立臺灣科技大學', '06132043',
                         '人工智慧跨域科技研究所', '副教授', '0', '3', '0', '0', '0', '0', '0', '0']
    assert report['sourceRowMapping'] == {'kind': 'contiguous', 'outputStartRow': 2,
                                          'sourceStartRow': 8, 'count': 4208}
    assert report['columnMappings'][2]['sourceColumn'] == 5
    assert len(report['sourceDataRows']) == 4208
    assert report['sourceDataRows'][0]['sourceRowNumber'] == 8
    assert len(report['sourceDataRows'][0]['sourceValues']) == 18


def test_T21_PY_REGRESSION_moe_flat_preserves_7404_source_rows(tmp_path):
    source = SOURCE / '第二次/2.xlsx'
    process, result = run(tmp_path, source, 'normalization-moe.json')
    assert process.returncode == 0, result
    item = result['succeeded'][0]
    manifest = json.loads(Path(item['manifestPath']).read_text())
    report = json.loads(Path(item['validationReportPath']).read_text())
    assert manifest['dataRowCount'] == 7404
    assert manifest['headers'] == HEADERS
    assert report['sourceRowMapping'] == {'kind': 'contiguous', 'outputStartRow': 2,
                                          'sourceStartRow': 2, 'count': 7404}
