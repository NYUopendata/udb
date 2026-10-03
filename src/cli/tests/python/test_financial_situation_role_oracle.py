"""Protect the independent source oracle from historical public TRACE semantics."""
import importlib.util
import ast
from pathlib import Path
import openpyxl
import pytest

ROOT=Path(__file__).resolve().parents[4]
spec=importlib.util.spec_from_file_location('financial_source_oracle',ROOT/'src/cli/tools/acceptance/oracles/financial_situation.py')
oracle=importlib.util.module_from_spec(spec);spec.loader.exec_module(oracle)

def test_source_oracle_has_no_execution_dependencies():
    imports=set()
    for node in ast.walk(ast.parse(Path(oracle.__file__).read_text())):
        if isinstance(node,ast.Import): imports.update(a.name.split('.')[0] for a in node.names)
        elif isinstance(node,ast.ImportFrom): imports.add((node.module or '').split('.')[0])
    assert not imports.intersection({'pymssql','subprocess','argparse','os','importlib'})

def workbook(tmp_path, headers, rows):
    path=tmp_path/'會計處.xlsx'; book=openpyxl.Workbook(); sheet=book.active
    sheet.append(headers)
    for row in rows:sheet.append(row)
    book.save(path);book.close();return path

def test_public_trace_uses_result_fallback_and_null_factor(tmp_path):
    path=workbook(tmp_path,['查核年度','學校代碼','受查範圍(年度)','未發現重大異常情形','建議改進事項(件)','更正事項(件)','收回事項(件)','查明事項(件)','其他事項(件)','本部持續追蹤改善結果說明','結果'],
        [[114,'0001','113',None,0,-2,None,None,None,'追蹤文字',None],[114,'0001','113',None,None,None,None,None,None,'追蹤','明示結果']])
    rows,count=oracle.expected_rows(path,{'0001':'K1'})
    assert count==2
    assert [(r['SITUATION'],r['COUNT'],r['FACTOR'],r['RESULT']) for r in rows]==[
        ('IMPROVE',0,None,'追蹤文字'),('REVISE',-2,None,'追蹤文字'),('TRACE',0,None,'追蹤文字'),('TRACE',0,None,'明示結果')]
    assert [r['RPT_SEQ'] for r in rows]==[0,1,2,3]

def test_private_zero_label_sum_uses_positive_source_total(tmp_path):
    path=workbook(tmp_path,['檢查年度','學校代碼','受查範圍(學年度)','未發現重大異常情形','須持續追蹤改善明細','須持續追蹤改善件數','持續追蹤改善結果說明'],
        [[114,'1001','113','v','建議改進事項：0件',2,'結果']])
    rows,count=oracle.expected_rows(path,{'1001':'K2'})
    assert count==1
    assert [(r['SITUATION'],r['COUNT'],r['FACTOR']) for r in rows]==[('NONE',1,None),('IMPROVE',2,None),('TRACE',0,'建議改進事項：0件')]

def test_private_nonpositive_total_does_not_infer_counts_from_labels(tmp_path):
    path=workbook(tmp_path,['檢查年度','學校代碼','受查範圍(學年度)','未發現重大異常情形','須持續追蹤改善明細','須持續追蹤改善件數','持續追蹤改善結果說明'],
        [[114,'1001','113','','建議改進事項：9件',0,'']])
    rows,_=oracle.expected_rows(path,{})
    assert [(r['SITUATION'],r['COUNT'],r['UNIVERSITY_KEY']) for r in rows]==[('NONE',0,''),('TRACE',0,'')]

@pytest.mark.parametrize('filename,expected',[
    ('教育部.xlsx','MOE'),('高教.xlsx','HEDB'),('技專.xlsx','TVEDB'),
    ('統計處.xlsx','STAT'),('會計處.xlsx','ACCOUNTING'),('unknown.xlsx','N/A')])
def test_filename_data_source_and_explicit_sheet(tmp_path,filename,expected):
    book=openpyxl.Workbook();book.active.title='NotTheSource'
    sheet=book.create_sheet(' Source ')
    sheet.append(['查核年度','學校代碼','受查範圍(年度)','未發現重大異常情形'])
    sheet.append([114,'0007','113',1])
    path=tmp_path/filename;book.save(path);book.close()
    rows,count=oracle.expected_rows(path,{'0007':'K7'},'Source')
    assert count==1 and rows[0]['DATA_SOURCE']==expected
