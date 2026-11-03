"""教6 approved flat-source mapping and provenance checks."""

import hashlib
import json
import subprocess
import sys
from pathlib import Path

from openpyxl import Workbook, load_workbook


CLI = Path(__file__).resolve().parents[2]
CONFIG = CLI / 'docs/teacher/report-migration/teacher-growth-rate/normalization.json'
TOOL = CLI / 'tools/excel/normalize_excel.py'
HEADERS = (
    '學年度', '設立別', '學校類別', '學校代碼', '學校名稱',
    '專任教師數114學年度', '專任教師數113學年度', '專任教師數112學年度',
    '專任教師數111學年度', '專任教師增減比率114學年度',
    '專任教師增減比率113學年度', '專任教師增減比率112學年度',
)


def source(tmp_path, headers=HEADERS):
    path = tmp_path / '教6.近3學年度專任教師數增減比率-以「校」統計.xlsx'
    book = Workbook()
    sheet = book.active
    sheet.title = '工作表2'
    sheet.append(headers)
    sheet.append((114, '公立', '一般大學', '0001', '測試大學',
                  720, 722, 729, 735, -0.28, -0.96, -0.82))
    sheet.append((114, '私立', '宗教研修', '1R10', '測試學院',
                  7, 3, 0, 0, 133.33, 0, 0))
    book.save(path)
    return path


def run(source_path, output_path):
    return subprocess.run([sys.executable, str(TOOL), '--source', str(source_path),
                           '--config', str(CONFIG), '--out', str(output_path)],
                          text=True, capture_output=True, check=False)


def test_teacher6_identity_mapping_preserves_values_rows_and_hashes(tmp_path):
    original = source(tmp_path)
    result = run(original, tmp_path / 'output')
    assert result.returncode == 0, result.stderr
    batch = json.loads(result.stdout)
    assert batch['success'] and not batch['failed']
    item = batch['succeeded'][0]
    normalized = Path(item['outputPath'])
    manifest = json.loads(Path(item['manifestPath']).read_text())
    report = json.loads(Path(item['validationReportPath']).read_text())
    rows = list(load_workbook(normalized, read_only=True, data_only=True)['工作表2'].values)
    assert rows[0] == HEADERS
    assert rows[1][3] == '0001' and rows[1][9:12] == ('-0.28', '-0.96', '-0.82')
    assert rows[2][3] == '1R10' and rows[2][7:9] == ('0', '0')
    assert rows[2][10:12] == ('0', '0')
    assert manifest['sourceRowMapping'] == {'kind': 'contiguous', 'outputStartRow': 2,
                                            'sourceStartRow': 2, 'count': 2}
    assert manifest['columnMapping'] == list(range(1, 13))
    assert manifest['sourceSha256'] == hashlib.sha256(original.read_bytes()).hexdigest()
    assert manifest['configSha256'] == hashlib.sha256(CONFIG.read_bytes()).hexdigest()
    assert manifest['outputSha256'] == hashlib.sha256(normalized.read_bytes()).hexdigest()
    assert report['schema'] and manifest['dataRowCount'] == 2


def test_teacher6_identity_mapping_rejects_wrong_header(tmp_path):
    wrong = list(HEADERS)
    wrong[3] = '學校代號'
    result = run(source(tmp_path, tuple(wrong)), tmp_path / 'output')
    assert result.returncode != 0 or not json.loads(result.stdout)['success']
